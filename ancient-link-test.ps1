& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 if(!$types['TestMode']::IsOn){$types['TestMode']::TurnOnInternal()}
 function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
 if(!$combat){. ./energy-test.ps1}
 . ./combat-targets-test.ps1
 $relics=[Collections.Generic.List[MegaCrit.Sts2.Core.Models.RelicModel]]::new()
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Owner=$pc
 $relics.Add($egg)
 $types.Player.GetField('_relics',52).SetValue($pc,$relics)
 $powers=$types.Creature.GetField('_powers',52).GetValue($actor)
 $block=$types.Creature.GetField('_block',52)
 $playMethod=[WhiteHawk.FalconCard].GetMethod('OnPlay',52)
 $bind=[WhiteHawk.PledgePower].GetMethod('Bind',52)
 $preview=[WhiteHawk.CrimsonEgg].GetMethod('PreviewHits',52)
 $pick=[WhiteHawk.CrimsonEgg].GetMethod('PreviewPledge',52)
 $hint=[WhiteHawk.CrimsonEgg].GetMethod('BeforeText',52)
 $power=$types.ModelDb::Power[WhiteHawk.PledgePower]().ToMutable()
 $count=[Collections.Generic.List[int]]::new()
 $observe=[System.Action[int,int]]{param($a,$b)$count.Add($a-$b)}
 $target.add_CurrentHpChanged($observe)
 $before=$tf.GetValue($mgr)
 try{
  $state=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['CombatState'])
  $enemies=[Collections.Generic.List[MegaCrit.Sts2.Core.Entities.Creatures.Creature]]::new()
  $types['Creature'].GetField('<Side>k__BackingField',52).SetValue($target,$types['CombatSide']::Enemy)
  $enemies.Add($target)
  $types['CombatState'].GetField('_enemies',52).SetValue($state,$enemies)
  $liveTurn=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($tf.FieldType)
  $tf.FieldType.GetField('<State>k__BackingField',52).SetValue($liveTurn,$state)
  $tf.FieldType.GetField('<IsInProgress>k__BackingField',52).SetValue($liveTurn,$true)
  $tf.SetValue($mgr,$liveTurn)
  function Set-LinkCase([int]$id,[int]$route=0){
   $powers.Clear()
   $egg.Fate=$route
   $egg.Vanguard=$egg.Captain=$egg.Reserves=0
   $egg.Recruits=2
   $egg.Apostles=0
   $egg.ResetBattle()
   if($id -ge 0){
    $powers.Add($power)
    $bind.Invoke($power,@($id))
   }
   $block.SetValue($actor,0)
   $hp.SetValue($target,100)
   $count.Clear()
  }
  function Invoke-Blade([int]$key,[bool]$auto=$false,[int]$index=0,[bool]$plus=$false,[bool]$copy=$false){
   $c=$baseDeck[$key].ToMutable()
   $c.Owner=$pc
   $types.CardPile.GetField('_cards',52).GetValue($playPile).Add($c)
   if($plus){$c.GetType().GetMethod('UpgradeInternal',52).Invoke($c,@($false))}
   if($copy){$types.CardModel.GetField("_cloneOf",52).SetValue($c,$baseDeck[$key])}
   $play=$types.CardPlay::new()
   $play.Player=$pc
   $play.Card=$c
   $play.Target=$target
   $play.IsAutoPlay=$auto
   $play.PlayIndex=$index
   $play.PlayCount=$index+1
   $null=$playMethod.Invoke($c,@($ctx.PSObject.BaseObject,$play.PSObject.BaseObject)).GetAwaiter().GetResult()
   $null=$egg.AfterCardPlayed($ctx,$play).GetAwaiter().GetResult()
  }
  $meter=[WhiteHawk.FalconCard].GetMethod('PreviewX',52)
  $bar=$types.PlayerCombatState.GetField('_energy',52)
  Set-LinkCase 0
  foreach($phase in 0,1){
   if($phase){Invoke-Blade 0}
   $bar.SetValue($pc.PlayerCombatState,3)
   foreach($key in 10,58,83){
    $xc=$baseDeck[$key].ToMutable()
    $xc.Owner=$pc
    $seen=$meter.Invoke($xc,@($egg,$null))
    $extra=if($key -eq 83){0}else{$phase}
    $times=if($key -eq 58){6+$phase}else{3}
    Assert-HawkTest ($seen.Item1 -eq 3 -and $seen.Item2 -eq $times -and $seen.Item3 -eq $extra) "Pledge and X card $key phase $phase got $seen"
   }
  }
  'PASS X at 3 Energy before and after a pledged Sword Art, action and Exhaust counters distinct'
  foreach($id in -1,0,1,7){
   Set-LinkCase $id ([int]($id -eq 7))
   $n=$preview.Invoke($egg,@(31))
   Invoke-Blade 0
   Assert-HawkTest (!$egg.Used(0) -and $egg.Sorties -eq [int]($id -ge 0)) "regular opportunity lost ($id)"
   Invoke-Blade 31
   $want=@{(-1)=18;0=31;1=24;7=42}[$id]
   "ally=$id hits=$n damage=$($count -join '+') block=$($actor.Block) regular=$($egg.Used(0))"
   Assert-HawkTest ($egg.Used(0) -and 100-$target.CurrentHp -eq $want -and $n -eq (2+[int]($id -in 0,7))) "pair $id expected $want"
   if($id -eq 1){Assert-HawkTest ($actor.Block -eq 10) 'Casca guard'}
  }
  foreach($id in -1,0,1){
   Set-LinkCase $id
   $n=$preview.Invoke($egg,@(89))
   Invoke-Blade 89
   $want=@{(-1)=30;0=24;1=23}[$id]
   "alone ally=$id hits=$n damage=$($count -join '+') block=$($actor.Block)"
   Assert-HawkTest (100-$target.CurrentHp -eq $want -and $n -eq (2+[int]($id -eq -1))) "alone $id"
  }
  Set-LinkCase 0
  Invoke-Blade 0
  Invoke-Blade 0
  Assert-HawkTest ($egg.Sorties -eq 2 -and $power.DisplayAmount -eq 1 -and $target.CurrentHp -eq 80) 'same name'
  $egg.Rearm()
  Assert-HawkTest ($egg.CanAct(0) -and $pick.Invoke($egg,@(0)) -eq -1 -and $pick.Invoke($egg,@(31)) -eq 0) 'rearm restores normal only'
  $egg.NewTurn()
  Assert-HawkTest ($pick.Invoke($egg,@(0)) -eq 0 -and $power.DisplayAmount -eq 0) 'turn resets, ally persists'
  Invoke-Blade 0 $false 0 $true
  Assert-HawkTest ($pick.Invoke($egg,@(0)) -eq -1 -and $power.DisplayAmount -eq 1) 'upgrade shares key'
  Set-LinkCase 0
  Invoke-Blade 0 $true
  Assert-HawkTest ($power.DisplayAmount -eq 0 -and $egg.Sorties -eq 0) 'auto'
  $egg.NewTurn()
  Invoke-Blade 0 $false 1
  Assert-HawkTest ($power.DisplayAmount -eq 0 -and $egg.Sorties -eq 0) 'repeat'
  $egg.NewTurn()
  $egg.Reserves=1
  Invoke-Blade 31
  Assert-HawkTest ($egg.Sorties -eq 0 -and $power.DisplayAmount -eq 0 -and $preview.Invoke($egg,@(31)) -eq 2) 'bench'
  $egg.Reserves=0
  $egg.Fate=1
  Assert-HawkTest ($pick.Invoke($egg,@(31)) -eq -1) 'absent Guts must not turn into Zodd'
  Set-LinkCase 0
  $egg.Learn(52,2)
  Invoke-Blade 31
  Assert-HawkTest (($count -join ',') -eq '6,4,4,4' -and $egg.CanAct(0)) 'Dragon Slayer bonus per contact'
  Set-LinkCase 1 2
  Assert-HawkTest ($preview.Invoke($egg,@(31)) -eq 3) 'oath preview'
  Invoke-Blade 31
  Assert-HawkTest (($count -join ',') -eq '3,4,4,4,4' -and $egg.Sorties -eq 2 -and $egg.CanAct(0)) 'oath response'
  Set-LinkCase 0
  $ready=$power.GetType().GetMethod('Reserve',52)
  foreach($k in 0..91){
   $isSword=[WhiteHawk.CrimsonEgg]::Sword($k)
   Assert-HawkTest (($pick.Invoke($egg,@([int]$k)) -eq 0) -eq $isSword) "preview $k"
   Assert-HawkTest ($ready.Invoke($power,@([int]$k,$true,$false)) -eq $isSword -and !$ready.Invoke($power,@([int]$k,$true,$false))) "once $k"
  }
  Assert-HawkTest ($power.DisplayAmount -eq 12) 'all 12 swords'
  Set-LinkCase 0
  Invoke-Blade 31 $false 0 $false $true
  Assert-HawkTest ($power.DisplayAmount -eq 0 -and $egg.Sorties -eq 0 -and $target.CurrentHp -eq 92) 'clone must not consume name'
  Set-LinkCase 0
  $book=$x.CardPool.AllCards[93].ToMutable()
  $book.Owner=$pc
  $can=$book.GetType().GetProperty('IsPlayable',52)
  Assert-HawkTest (!$can.GetValue($book)) 'duplicate'
  $powers.Clear()
  Assert-HawkTest ($can.GetValue($book)) 'available'
  $egg.Reserves=3
  Assert-HawkTest (!$can.GetValue($book)) 'no ally'
  Set-LinkCase 0
  $ambush=$baseDeck[3].ToMutable()
  $ambush.Owner=$pc
  $null=$egg.GetType().GetMethod('Fire',52).Invoke($egg,@($ctx.PSObject.BaseObject,$ambush.PSObject.BaseObject)).GetAwaiter().GetResult()
  Assert-HawkTest ($power.DisplayAmount -eq 0 -and $target.CurrentHp -eq 94 -and $egg.Sorties -eq 0) 'ambush should never pay a sword name'
  Invoke-Blade 3
  Assert-HawkTest ($power.DisplayAmount -eq 1 -and $egg.Sorties -eq 2 -and $target.CurrentHp -eq 79) 'manual after ambush'
  Set-LinkCase 4
  $egg.Recruits=16
  $beforeEnergy=$pcs.Energy
  Invoke-Blade 0
  Assert-HawkTest ($pcs.Energy -eq $beforeEnergy+1 -and $egg.CanAct(4) -and $egg.Sorties -eq 1) 'Corkus extra'
  'PASS copy, duplicate power, absent team, ambush -> real sword, Corkus energy'
  Set-LinkCase 0
  $egg.ManualAmbush=1
  $a1=$baseDeck[1].ToMutable()
  $a2=$baseDeck[73].ToMutable()
  $arrivals=[WhiteHawk.FalconCard[]]@($a1,$a2,$a1,$baseDeck[31])
  $egg.GetType().GetMethod('RegisterCity',52).Invoke($egg,(,$arrivals))
  Assert-HawkTest ($egg.Pending -eq 2 -and !$egg.SupplyReady -and $egg.Sorties -eq 0) 'City must queue only, no mill or attack'
  $batch=$egg.GetType().GetMethod('ReserveBatch',52).Invoke($egg,$null)
  Assert-HawkTest ($batch.Count -eq 2 -and $batch[0] -eq $a1 -and $batch[1] -eq $a2) 'selection order, same source once'
  $egg.ManualAmbush=0
  Set-LinkCase 9 1
  $egg.Apostles=512
  $types.ModelDb::Init([type[]]@($types.StrengthPower))
  $levels=[Collections.Generic.List[int]]::new()
  $atHit=[System.Action[int,int]]{param($a,$b)$levels.Add($actor.GetPowerAmount[MegaCrit.Sts2.Core.Models.Powers.StrengthPower]())}
  $target.add_CurrentHpChanged($atHit)
  try{Invoke-Blade 0}finally{$target.remove_CurrentHpChanged($atHit)}
  Assert-HawkTest (($levels -join ',') -eq '1') 'first strength must be present when sword hits'
  $str=$actor.GetPowerAmount[MegaCrit.Sts2.Core.Models.Powers.StrengthPower]()
  Assert-HawkTest ($str -eq 2 -and $egg.Used(9) -and $egg.Sorties -eq 2) "Locus extra plus regular strength $str"
  'PASS Locus gains 2 strength by two separate actions'
  'PASS 92 card classification, prior kill gates covered separately, Guts/Casca/Zodd, refused oath, reserves, armor bonus, rearm, turn reset, auto, repeat, upgraded identity'
 }finally{$target.remove_CurrentHpChanged($observe);$tf.SetValue($mgr,$before)}
}
