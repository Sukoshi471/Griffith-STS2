if(!('WhiteHawk.WarpState' -as [type])){
 Add-Type -TypeDefinition @"
namespace WhiteHawk {
 public class WarpState:System.Reflection.DispatchProxy {
  public object rosterStub;
  protected override object Invoke(System.Reflection.MethodInfo method,object[] args){
   if(method.Name=="get_PlayerCreatures")return rosterStub;
   throw new System.NotSupportedException(method.Name);
  }
 }
}
"@
}
$state=[Reflection.DispatchProxy]::Create($types['ICombatState'],[WhiteHawk.WarpState])
function New-WarpCreature($side){
 $unit=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
 $types['Creature'].GetField('_currentHp',52).SetValue($unit,50)
 $types['Creature'].GetField('<Side>k__BackingField',52).SetValue($unit,[MegaCrit.Sts2.Core.Combat.CombatSide]$side)
 $types['Creature'].GetField('<CombatState>k__BackingField',52).SetValue($unit,$state)
 if($side -eq 'Enemy'){
  $foe=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['CeremonialBeast'])
  $types['MonsterModel'].GetField('_creature',52).SetValue($foe,$unit)
  $types['Creature'].GetField('<Monster>k__BackingField',52).SetValue($unit,$foe)
 }
 return $unit
}
$victim=New-WarpCreature Player
$friend=New-WarpCreature Player
$attacker=New-WarpCreature Enemy
$other=New-WarpCreature Enemy
$state.rosterStub=[MegaCrit.Sts2.Core.Entities.Creatures.Creature[]]@($victim)
$owner=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Player'])
$types['Player'].GetField('<Creature>k__BackingField',52).SetValue($owner,$victim)
$egg=$x.StartingRelics[0].ToMutable()
$egg.Owner=$owner
$egg.Fate=1
$egg.ResetBattle()
Assert-HawkTest ($egg.WarpCharges -eq 1) 'one initial charge'
$targets=$types['AttackCommand'].GetMethod('GetPossibleTargets',52)
function New-WarpAttack(){return $types['DamageCmd']::Attack([decimal]12).FromMonster($attacker.Monster).WithHitCount(3)}
$cmd=New-WarpAttack
Assert-HawkTest ($cmd.IsMultiTargeted -and !$cmd.SingleTarget -and $targets.Invoke($cmd,$null)[0] -eq $victim) 'vanilla monster default'
$threw=$false
try{$null=$cmd.Targeting($victim)}catch{$threw=$_.Exception.InnerException -is [InvalidOperationException]}
Assert-HawkTest $threw 'old duplicate boss target'
$egg.ResetBattle()
Assert-HawkTest ($egg.RedirectAttack($cmd) -and $cmd.TargetSide -eq 'Enemy' -and !$cmd.IsMultiTargeted) 'reflect'
foreach($i in 1..3){Assert-HawkTest ($targets.Invoke($cmd,$null)[0] -eq $attacker) 'all hits reflected'}
Assert-HawkTest (!$egg.RedirectAttack((New-WarpAttack))) 'one charge per battle'
$egg.NewTurn()
Assert-HawkTest ($egg.WarpCharges -eq 0 -and !$egg.RedirectAttack((New-WarpAttack))) 'no turn recharge'
$egg.GainWarp()
Assert-HawkTest ($egg.RedirectAttack((New-WarpAttack)) -and $egg.WarpCharges -eq 0) 'restore after spent'
$egg.ResetBattle()
$state.rosterStub=[MegaCrit.Sts2.Core.Entities.Creatures.Creature[]]@($victim,$friend)
Assert-HawkTest (!$egg.RedirectAttack((New-WarpAttack))) 'skip group'
$state.rosterStub=[MegaCrit.Sts2.Core.Entities.Creatures.Creature[]]@($victim)
$cmd=New-WarpAttack
$types['AttackCommand'].GetProperty('IsRandomlyTargeted').SetValue($cmd,$true)
Assert-HawkTest (!$egg.RedirectAttack($cmd)) 'skip random'
$egg.GainWarp($other)
$egg.GainWarp()
$egg.NewTurn()
Assert-HawkTest ($egg.WarpCharges -eq 3) 'base plus both cards carry across turns'
$cmd=New-WarpAttack
Assert-HawkTest ($egg.RedirectAttack($cmd) -and $targets.Invoke($cmd,$null)[0] -eq $other) 'aim'
foreach($left in 1,0){
 $cmd=New-WarpAttack
 Assert-HawkTest ($egg.RedirectAttack($cmd) -and $targets.Invoke($cmd,$null)[0] -eq $attacker -and $egg.WarpCharges -eq $left) 'charges consumed individually'
}
Assert-HawkTest (!$egg.RedirectAttack((New-WarpAttack))) 'empty after three'
$egg.ResetBattle()
$egg.GainWarp($other)
$types['Creature'].GetField('_currentHp',52).SetValue($other,0)
$cmd=New-WarpAttack
Assert-HawkTest ($egg.RedirectAttack($cmd) -and $targets.Invoke($cmd,$null)[0] -eq $attacker) 'dead aim fallback'
$egg.ResetBattle()
$cmd=$types['DamageCmd']::Attack([decimal]7).Targeting($victim)
$types['AttackCommand'].GetProperty('Attacker').SetValue($cmd,$attacker)
Assert-HawkTest ($egg.RedirectAttack($cmd) -and $targets.Invoke($cmd,$null)[0] -eq $attacker) 'explicit solo target'
$egg.GainWarp()
$egg.GainWarp()
$egg.ResetBattle()
Assert-HawkTest ($egg.WarpCharges -eq 1) 'unused extra charges expire'
$egg.Fate=0
$egg.ResetBattle()
$egg.GainWarp()
Assert-HawkTest ($egg.WarpCharges -eq 0) 'no charge outside sacrifice'
Assert-HawkTest (!$egg.RedirectAttack((New-WarpAttack))) 'no hawk redirect'
$r=$types['DamageResult']::new($attacker,'Move')
$types['DamageResult'].GetField('<BlockedDamage>k__BackingField',52).SetValue($r,2)
$types['DamageResult'].GetField('<UnblockedDamage>k__BackingField',52).SetValue($r,10)
Assert-HawkTest ([WhiteHawk.CrimsonEgg]::WarpResult('目标',[MegaCrit.Sts2.Core.Entities.Creatures.DamageResult[]]@($r,$r,$r)) -eq '扭曲 → 目标 · 伤害 30 · 格挡 6') 'multi-hit summary'
'PASS native monster targeting, duplicate boss error, three hits, charge, group, random, aim, fallback, route and results'
& {
 $types['Creature'].GetField('_powers',52).SetValue($victim,[System.Collections.Generic.List[MegaCrit.Sts2.Core.Models.PowerModel]]::new())
 $sync=[WhiteHawk.CrimsonEgg].GetMethod('SyncWarpCounter',52)
 $sync.Invoke($egg,@($false))
 Assert-HawkTest ($victim.Powers.Count -eq 0) 'no native warp icon before sacrifice'
 $egg.SacrificeBand()
 $egg.ResetBattle()
 $sync.Invoke($egg,@($false))
 $icon=$victim.Powers[0]
 Assert-HawkTest ($icon -is [WhiteHawk.HawkWarpCounter] -and $icon.IsVisible -and $icon.DisplayAmount -eq 1 -and !$icon.ShouldReceiveCombatHooks -and $icon.CustomPackedIconPath -match 'hand.ctex$') 'native counter initial'
 $egg.GainWarp()
 $sync.Invoke($egg,@($false))
 Assert-HawkTest ($victim.Powers.Count -eq 1 -and $icon.DisplayAmount -eq 2) 'one native power stacked'
 Assert-HawkTest ($egg.RedirectAttack((New-WarpAttack)) -and $icon.DisplayAmount -eq 1) 'native charge spent'
 Assert-HawkTest ($egg.RedirectAttack((New-WarpAttack)) -and $victim.Powers.Count -eq 0) 'no zero count icon'
 $egg.GainWarp()
 $sync.Invoke($egg,@($true))
 Assert-HawkTest ($victim.Powers.Count -eq 0) 'counter removed at end'
 $relics=[System.Collections.Generic.List[MegaCrit.Sts2.Core.Models.RelicModel]]::new()
 $relics.Add($egg)
 $types['Player'].GetField('_relics',52).SetValue($owner,$relics)
 $borrow=($x.CardPool.AllCards|Where-Object Key -eq 14).ToMutable()
 $borrow.Owner=$owner
 foreach($route in 0,2,1,0){
  $egg.Fate=$route
  $name=if($route -eq 1){'佐德破阵'}else{'佐德借刀'}
  $pose=if($route -eq 1){'Siege'}else{'Heavy'}
  Assert-HawkTest ($borrow.Label -eq $name -and $borrow.Key -eq 14) "borrow route $route"
  if($route -eq 1){Assert-HawkTest ($borrow.Title -eq $name) 'displayed new card title'}
  foreach($id in 14,58){Assert-HawkTest ([WhiteHawk.Motion]::RouteGesture($id,($route -eq 1)) -eq $pose) "hand gesture $route $id"}
 }
 Assert-HawkTest ([WhiteHawk.Motion]::SignCount(14,0,$true) -eq 1) 'one hit on the replaced blade'
 'PASS native visible Warp 1/2/1/0, no duplicate effect, Zodd route label and actor'
 $take=[WhiteHawk.CrimsonEgg].GetMethod('TakeRickertVisit',52)
 $egg.Fate=1
 Assert-HawkTest (!$take.Invoke($egg,$null)) 'no replay on legacy save'
 $n=0
 foreach($seed in 1..1000){
  $egg.InviteRickert($seed)
  $a=$egg.RickertVisit
  $egg.InviteRickert($seed)
  Assert-HawkTest ($egg.RickertVisit -eq $a) "stable visit $seed"
  if($take.Invoke($egg,$null)){$n++}
  Assert-HawkTest (!$take.Invoke($egg,$null)) "no repeat $seed"
 }
 Assert-HawkTest ($n -gt 150 -and $n -lt 250) "visit rate $n"
 $egg.InviteRickert(1)
 $next=$types['ModelDb']::Relic[WhiteHawk.AwakenedEgg]().ToMutable()
 [WhiteHawk.EggTransfer]::Prefix($egg,$next)
 Assert-HawkTest ($take.Invoke($next,$null) -and !$take.Invoke($next,$null)) 'pending visit preserved across relic swap'
 $egg.Fate=2
 $egg.InviteRickert(1)
 Assert-HawkTest (!$take.Invoke($egg,$null)) 'refusal does not draw a visit'
 "PASS Rickert $n/1000 seeds, single visit after sacrifice, relic swap, no refusal or legacy replay"
}
