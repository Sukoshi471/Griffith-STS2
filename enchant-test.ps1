# Runs after energy-test.ps1. Use real game commands and in-memory targets, no saves or renderer.
$ErrorActionPreference='Stop'
$types['ModelDb']::Init([type[]]@($types['Sharp'],$types['Nimble']))
$run=[Reflection.DispatchProxy]::Create($types['IRunState'],[WhiteHawk.XHooksTest])
$run.listeners=[MegaCrit.Sts2.Core.Models.AbstractModel[]]@()
$combat.listeners=$run.listeners
$combat.testTargets=[MegaCrit.Sts2.Core.Entities.Creatures.Creature[]]@(foreach($i in 1..2){
 [Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
})
$types['Player'].GetField('_runState',52).SetValue($pc,$run)
$types['Player'].GetField('<Character>k__BackingField',52).SetValue($pc,$x)
$types['Player'].GetField('<ExtraFields>k__BackingField',52).SetValue($pc,$types['ExtraPlayerFields']::new())
$hp=$types['Creature'].GetField('_currentHp',52)
foreach($unit in @($actor)+$combat.testTargets){
 $hp.SetValue($unit,100)
 $types['Creature'].GetField('_maxHp',52).SetValue($unit,100)
 $types['Creature'].GetField('<CombatState>k__BackingField',52).SetValue($unit,$combat)
 $types['Creature'].GetField('_powers',52).SetValue($unit,[System.Collections.Generic.List[MegaCrit.Sts2.Core.Models.PowerModel]]::new())
}
$target,$other=$combat.testTargets
$ctx=$types['ThrowingPlayerChoiceContext']::new()
$mode=[MegaCrit.Sts2.Core.Entities.Cards.CardPreviewMode]::Normal
$preview=$types['CardModel'].GetMethod('UpdateDynamicVarPreview',52)
$upgrade=$types['CardModel'].GetMethod('UpgradeInternal',52)
$body=[WhiteHawk.FalconCard].GetProperty('BodyText',52)
$fire=[WhiteHawk.FalconCard].GetMethod('DealAmbushDamage',52)
$attackCount=$blockCount=$ambushCount=0
foreach($model in $x.CardPool.AllCards){
 $key=$model.Key
 if($model.Type.ToString() -eq 'Attack'){
  foreach($level in 0,1){
   $card=$model.ToMutable()
   $card.Owner=$pc
   if($level){$upgrade.Invoke($card,@($false))}
   $baseHit=$card.Amount
   $baseTrap=$card.TrapAmount
   $bonus=$card.Bonus
   $sharp=[MegaCrit.Sts2.Core.Commands.CardCmd]::Enchant[MegaCrit.Sts2.Core.Models.Enchantments.Sharp]($card,3)
   $preview.Invoke($card,@($mode,$null,$card.DynamicVars.PSObject.BaseObject))
   Assert-HawkTest ($body.GetValue($card).Contains('{Damage}') -and $card.DynamicVars.Damage.PreviewValue -eq $baseHit+3) "Sharp printed $key $level"
   Assert-HawkTest ($card.Amount -eq $baseHit -and $card.Bonus -eq $bonus) "Sharp changed base or extra effect $key"
   if($key -eq 64){
    Assert-HawkTest ($body.GetValue($card).Contains('{HawkCharge}') -and $card.DynamicVars['HawkCharge'].PreviewValue -eq 7) 'charging cavalry'
   }
   if($key -eq 33){Assert-HawkTest ($card.DynamicVars.Block.PreviewValue -eq 8) 'Sharp cannot raise Block'}
   if($key -in 3,46,66){
    $expected=$baseTrap+3
    $var=$card.DynamicVars['HawkTrap']
    Assert-HawkTest ($var.BaseValue -eq $baseTrap -and $var.PreviewValue -eq $expected -and $card.TrapAmount -eq $expected) "Ambush Sharp preview $key"
    Assert-HawkTest (($card.ResolvedText -split '伏击：')[1].Contains("$expected") -and [WhiteHawk.CrimsonEgg]::Trap($key,$card.TrapAmount).EndsWith("$expected")) "Ambush text $key"
    $hp.SetValue($target,100)
    $hp.SetValue($other,100)
    foreach($pass in 1,2){
     $null=$fire.Invoke($card,@($ctx.PSObject.BaseObject,$target.PSObject.BaseObject)).GetAwaiter().GetResult()
     Assert-HawkTest ($target.CurrentHp -eq 100-$pass*$expected -and $other.CurrentHp -eq 100-$pass*$expected*[int]($key -eq 46)) "Ambush HP $key $level $pass"
     $ambushCount++
    }
    # A previously enchanted card can be reconstructed from its saved ID, level and amount.
    $saved=$types['SerializableCard']::new()
    $saved.Id=$card.Id
    $saved.CurrentUpgradeLevel=$level
    $saved.Enchantment=$types['SerializableEnchantment']::new()
    $saved.Enchantment.Id=$sharp.Id
    $saved.Enchantment.Amount=3
    $loaded=$types['CardModel']::FromSerializable($saved)
    Assert-HawkTest ($loaded.ResolvedText -eq $card.ResolvedText -and $loaded.TrapAmount -eq $expected) "Sharp reloaded $key $level"
    if(!$level){
     $upgrade.Invoke($card,@($false))
     $expected+=if($key -eq 46){2}else{3}
     Assert-HawkTest ($card.TrapAmount -eq $expected -and $card.ResolvedText.Contains("$($baseHit+6)点伤害")) "upgrade after Sharp $key"
    }
   }else{Assert-HawkTest ($card.TrapAmount -eq $baseTrap) "Sharp changed non-damage trap $key"}
   if($key -in 3,31,46,66 -and $level){
    $play=$types['CardPlay']::new()
    $play.Card=$card
    $play.Target=$target
    $counts=if($key -eq 31){2,3}else{1}
    foreach($hits in $counts){
     $hp.SetValue($target,100)
     $cmd=$types['DamageCmd']::Attack($card.Amount).FromCard($card,$play).Targeting($target).WithHitCount($hits).WithNoAttackerAnim()
     $null=$cmd.Execute($ctx).GetAwaiter().GetResult()
     Assert-HawkTest ($target.CurrentHp -eq 100-$hits*($baseHit+3)) "Sharp Attack HP $key x$hits"
    }
   }
   $types['CardCmd']::ClearEnchantment($card)
   $preview.Invoke($card,@($mode,$null,$card.DynamicVars.PSObject.BaseObject))
   Assert-HawkTest ($card.DynamicVars.Damage.PreviewValue -eq $card.Amount) "Sharp removed $key"
   $attackCount++
  }
 }
 if($model.GainsBlock){
  $card=$model.ToMutable()
  $card.Owner=$pc
  $baseBlock=$card.DynamicVars.Block.IntValue
  $baseTrap=$card.TrapAmount
  $null=[MegaCrit.Sts2.Core.Commands.CardCmd]::Enchant[MegaCrit.Sts2.Core.Models.Enchantments.Nimble]($card,2)
  $preview.Invoke($card,@($mode,$null,$card.DynamicVars.PSObject.BaseObject))
  Assert-HawkTest ($card.DynamicVars.Block.PreviewValue -eq $baseBlock+2 -and $card.TrapAmount -eq $baseTrap+2*[int]($key -in 1,36,73)) "Nimble $key"
  $blockCount++
 }
}
Assert-HawkTest ($ambushCount -eq 12) 'damage ambush coverage'
"PASS Sharp $attackCount attack variants, $ambushCount ambush hits / passes, $blockCount Nimble cards, reload and multi-hit HP"
& {
 # Play the real power and subsequent chase through the native damage command.
 # No Strength or enemy mitigation. Measure enemy HP, not just the tooltip.
 $relics=[System.Collections.Generic.List[MegaCrit.Sts2.Core.Models.RelicModel]]::new()
 $rf=$types['Player'].GetField('_relics',52)
 $prior=$rf.GetValue($pc)
 $rf.SetValue($pc,$relics)
 $onPlay=[WhiteHawk.FalconCard].GetMethod('OnPlay',52)
 # Each row lists the pre-play counter and the three expected Guts ranks.
 # These examples are independent of the runtime formula, including promotions.
 $promotions=@{0=@(0,0,1);1=@(0,1,1);3=@(1,1,1);5=@(1,2,2);8=@(2,2,2)}
 function Assert-NextChase($step,$bonus,$boost=0){
  $rank=$promotions[$start][$step]
  $hits=$(if($route -eq 1 -or $rank -eq 2){2}else{1})+$awake+$armor
  $raw=if($route -eq 1){4}elseif($rank -eq 1){5}elseif($rank -eq 2 -and $hits -eq 2){3}else{4}
  $expectedText=if($bonus){"($raw+$bonus) × $hits"}else{"$raw × $hits"}
  $leader=if($route -eq 1){7}else{0}
  $priorOrders=$egg.Vanguard
  Assert-HawkTest ($egg.AllyBase($leader).Contains($expectedText) -and $egg.BandReadout().Contains($expectedText)) "chase text route=$route start=$start step=$step expected=$expectedText"
  Assert-HawkTest ($priorOrders -eq $egg.Vanguard) 'preview must not advance rank'
  return ($raw+$bonus+$boost)*$hits
 }
 $cases=0
 try{
  foreach($route in 0,1,2){foreach($start in 0,1,3,5,8){foreach($awake in 0,1){foreach($armor in 0,1){foreach($level in 0,1){
   $egg=if($awake){$types['ModelDb']::Relic[WhiteHawk.AwakenedEgg]().ToMutable()}else{$x.StartingRelics[0].ToMutable()}
   $egg.Owner=$pc
   $relics.Clear()
   $relics.Add($egg)
   $egg.Fate=$route
   $egg.Vanguard=$start
   $egg.ResetBattle()
   if($armor){$egg.Learn(76,1)}
   $advance=[int]($route -ne 1)
   $dragon=$baseDeck[52].ToMutable()
   $dragon.Owner=$pc
   if($level){$upgrade.Invoke($dragon,@($false))}
   $cast=$types['CardPlay']::new()
   $cast.Card=$dragon
   $delta=2+2*$level
   foreach($copies in 1,2){
    $expected=Assert-NextChase ($copies-1) (($copies-1)*$delta) $delta
    $hp.SetValue($target,100)
    $null=$onPlay.Invoke($dragon,@($ctx.PSObject.BaseObject,$cast.PSObject.BaseObject)).GetAwaiter().GetResult()
    Assert-HawkTest ($egg.Vanguard -eq $start+$copies*$advance) 'only Guts advances the counter'
    Assert-HawkTest ($target.CurrentHp -eq (100-$expected) -and !$egg.Used(0)) "instant blade route=$route start=$start awakened=$awake armor=$armor level=$level copies=$copies expected=$expected hp=$($target.CurrentHp)"
    $cases++
   }
   $egg.NewTurn()
   $hp.SetValue($target,100)
   $cast.Card=$baseDeck[0].ToMutable()
   $cast.Card.Owner=$pc
   $cast.Target=$target
   $expected=Assert-NextChase 2 (2*$delta)
   $null=$egg.Rally($ctx,$cast,0,$false).GetAwaiter().GetResult()
   Assert-HawkTest ($target.CurrentHp -eq 100-$expected -and $egg.Used(0) -and $egg.Vanguard -eq $start+3*$advance) "subsequent chase route=$route armor=$armor start=$start"
   $cases++
  }}}}}
  # Check both targets through the normal command and through direct rallies.
  foreach($beast in 0,1){foreach($direct in 0,1){foreach($reserve in 0,1){
   $egg=$x.StartingRelics[0].ToMutable()
   $egg.Owner=$pc
   $egg.Fate=1
   $egg.Apostles=1 -shl 8
   $relics.Clear()
   $relics.Add($egg)
   $egg.ResetBattle()
   $egg.Learn(52,2)
   if($beast){$null=$egg.War.Record(7,6,$egg.Team,$true)}
   if($reserve){$egg.Reserves=1 -shl 7}
   $hp.SetValue($target,100)
   $hp.SetValue($other,100)
   $action=if($direct){$null}else{$cast}
   $null=$egg.Rally($ctx,$action,0,$false).GetAwaiter().GetResult()
   $loss=12*(1-$reserve)
   Assert-HawkTest ($target.CurrentHp -eq 100-$loss -and $other.CurrentHp -eq 100-$beast*$loss -and $egg.Used(0) -eq !$reserve) "Zodd form=$beast direct=$direct reserve=$reserve"
  }}}
  'PASS 8 Zodd target checks, normal / released, active / reserve, card / direct'
  # A 2 HP popup on a partially blocked swing is different from a 2 damage attack.
  # Check the order of actual block and HP events, including subsequent swings.
  $blockField=$types['Creature'].GetField('_block',52)
  $changes=[System.Collections.Generic.List[string]]::new()
  $onHp=[System.Action[int,int]]{param($a,$b)$changes.Add("H$a>$b")}
  $onBlock=[System.Action[int,int]]{param($a,$b)$changes.Add("B$a>$b")}
  $target.add_CurrentHpChanged($onHp)
  $target.add_BlockChanged($onBlock)
  try{
   foreach($row in @(@(0,0,3,'B3>0,H100>98,H98>93'),@(0,1,4,'B4>0,H100>98,H98>92,H92>86'),@(1,0,4,'B4>0,H100>98,H98>92'))){
    $route,$armor,$guard,$wanted=$row
    $egg=$x.StartingRelics[0].ToMutable()
    $egg.Owner=$pc
    $relics.Clear()
    $relics.Add($egg)
    $egg.Fate=$route
    $egg.Vanguard=8
    $egg.ResetBattle()
    if($armor){$egg.Learn(76,1)}
    $hp.SetValue($target,100)
    $blockField.SetValue($target,$guard)
    $changes.Clear()
    $dragon=$baseDeck[52].ToMutable()
    $dragon.Owner=$pc
    $cast=$types['CardPlay']::new()
    $cast.Card=$dragon
    $null=$onPlay.Invoke($dragon,@($ctx.PSObject.BaseObject,$cast.PSObject.BaseObject)).GetAwaiter().GetResult()
    $actual=$changes -join ','
    Assert-HawkTest ($actual -eq $wanted) "Dragon route=$route armor=$armor expected=$wanted got=$actual"
    "PASS Dragon route=$route armor=$armor $actual"
   }
  }finally{
   $target.remove_CurrentHpChanged($onHp)
   $target.remove_BlockChanged($onBlock)
  }
 }finally{$rf.SetValue($pc,$prior)}
 "PASS Dragon Slayer $cases native HP checks, two stacked plays and next-turn chase, all routes and ranks, armor and awakened relic"
}
