# Can run independently or after energy-test.ps1 in validate. No UI or saved run.
& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 if(!$types['TestMode']::IsOn){$types['TestMode']::TurnOnInternal()}
 function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
 if(!$combat){. ./energy-test.ps1}
 . ./combat-targets-test.ps1
 $relics=[Collections.Generic.List[MegaCrit.Sts2.Core.Models.RelicModel]]::new()
 $rf=$types['Player'].GetField('_relics',52)
 $prior=$rf.GetValue($pc)
 $relic=$types['ModelDb']::Relic[WhiteHawk.SideBySide]().ToMutable()
 $relic.Owner=$pc
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Owner=$pc
 $relics.Add($egg)
 $relics.Add($relic)
 $rf.SetValue($pc,$relics)
 $block=$types['Creature'].GetField('_block',52)
 $max=$types['Creature'].GetField('_maxHp',52)
 $oldMax=$max.GetValue($target)
 $beforeBlock=$block.GetValue($actor)
 $count=[Collections.Generic.List[int]]::new()
 $observe=[System.Action[int,int]]{param($a,$b)$count.Add($a-$b)}
 $target.add_CurrentHpChanged($observe)
 $tf.SetValue($mgr,$turn)
 try {
  $max.SetValue($target,2000)
  $hp.SetValue($target,2000)
  $onPlay=[WhiteHawk.FalconCard].GetMethod('OnPlay',52)
  $upgrade=$types['CardModel'].GetMethod('UpgradeInternal',52)
  $card=$baseDeck[1].ToMutable()
  $card.Owner=$pc
  $foreign=$baseDeck[0].ToMutable()
  $foreign.Owner=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Player'])
  $cases=0
  foreach($route in 0,1,2){
   $egg.Fate=$route
   $egg.ResetBattle()
   $null=$egg.AfterCardDiscarded($ctx,$card).GetAwaiter().GetResult()
   $null=$egg.ObserveMove($card,'Draw','Discard')
   $null=$egg.AfterCardExhausted($ctx,$foreign,$false).GetAwaiter().GetResult()
   Assert-HawkTest ($egg.Burned -eq 0) 'Discard, milling and foreign exhaust must not count'
   foreach($n in 0,2,8,9,12,50){
    for($i=$egg.Burned;$i -lt $n;$i++){
     $null=$egg.AfterCardExhausted($ctx,$card,($i%2 -eq 1)).GetAwaiter().GetResult()
    }
    $egg.NewTurn()
    Assert-HawkTest ($egg.Burned -eq $n) 'Exhaust persists through turn start'
    foreach($level in 0,1){foreach($energy in 0,3){
     $c=$baseDeck[83].ToMutable()
     $c.Owner=$pc
     $types['CardPile'].GetField('_cards',52).GetValue($playPile).Add($c)
     if($level){$upgrade.Invoke($c,@($false))}
     $c.EnergyCost.CapturedXValue=$energy
     $play=$types['CardPlay']::new()
     $play.Card=$c
     $play.Target=$target
     $hp.SetValue($target,2000)
     $count.Clear()
     $expected=$energy+$n
     $single=5+2*$level
     $null=$onPlay.Invoke($c,@($ctx.PSObject.BaseObject,$play.PSObject.BaseObject)).GetAwaiter().GetResult()
     Assert-HawkTest ($count.Count -eq $expected -and $target.CurrentHp -eq (2000-$expected*$single) -and !@($count|Where-Object {$_ -ne $single}).Count) "Abyss route=$route X=$energy exhausted=$n level=$level contacts=$($count.Count) HP=$($target.CurrentHp)"
     Assert-HawkTest ($egg.Burned -eq $n -and [WhiteHawk.Motion]::ForecastBonus(83,0,0,$n) -eq $n) 'Cast consumed its own bonus or preview drifted'
     if($route -eq 0 -and $energy -eq 3){"Abyss X=3 upgrade=$level burned=$n contacts=$($count.Count) loss=$(2000-$target.CurrentHp)"}
     $cases++
    }}
   }
  }
  "PASS Abyss $cases OnPlay HP and hit counts, 3 routes, 0/2/8/9/12/50 exhausts, X=0/3, base/upgraded, reset, discard, milling and foreign owner"
  # CreatureCmd.GainBlock returns zero if the manager sees an ended fight.
  # Give it an in-progress turn and a live primary enemy. Leave the command intact.
  $state=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['CombatState'])
  $enemies=[Collections.Generic.List[MegaCrit.Sts2.Core.Entities.Creatures.Creature]]::new()
  $types['Creature'].GetField('<Side>k__BackingField',52).SetValue($target,$types['CombatSide']::Enemy)
  $enemies.Add($target)
  $types['CombatState'].GetField('_enemies',52).SetValue($state,$enemies)
  $liveTurn=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($tf.FieldType)
  $tf.FieldType.GetField('<State>k__BackingField',52).SetValue($liveTurn,$state)
  $tf.FieldType.GetField('<IsInProgress>k__BackingField',52).SetValue($liveTurn,$true)
  $tf.SetValue($mgr,$liveTurn)
  Assert-HawkTest (!$mgr.IsOverOrEnding) 'Missing in-progress test battle'
  $egg.Fate=0
  $egg.Recruits=6
  $egg.DawnShield=20
  $egg.ResetBattle()
  $refuse=[WhiteHawk.CrimsonEgg].GetMethod('RefuseSacrifice',52)
  $refuse.Invoke($egg,$null)
  Assert-HawkTest ($egg.Defiant -and $egg.DawnShield -eq 0 -and $egg.Team -eq 7 -and $relic.Rarity.ToString() -eq 'Event') 'Refusal lost roster or retained initial shield'
  function Test-Action($id,$extra,$amount,$shown){
   $null=$egg.Rally($ctx,$null,$id,$extra).GetAwaiter().GetResult()
   Assert-HawkTest ($actor.Block -eq $amount -and $relic.DisplayAmount -eq $shown) "guard id=$id extra=$extra block=$($actor.Block) expected=$amount progress=$($relic.DisplayAmount)"
  }
  $block.SetValue($actor,0)
  Test-Action 0 $false 0 1
  Test-Action 0 $false 0 1
  Test-Action 0 $true 0 1
  $egg.Rearm($true)
  Test-Action 0 $false 0 1
  $egg.Reserves=2
  Test-Action 1 $true 0 1
  Test-Action 2 $true 5 2
  Assert-HawkTest (!$egg.Used(2)) 'Extra action spent a regular turn'
  Test-Action 2 $false 5 2
  $egg.Reserves=0
  Test-Action 1 $false (5+5+[WhiteHawk.Flight]::Rank(1)) 2
  $egg.NewTurn()
  Assert-HawkTest ($relic.DisplayAmount -eq 0) 'Next turn must reset progress'
  $block.SetValue($actor,0)
  # The first other ally also invokes Guts' oath. That nested chase is the second ally.
  Test-Action 2 $true 5 2
  Assert-HawkTest ($egg.Sorties -eq 2 -and $egg.VanguardActed -and !$egg.Used(0)) 'Nested vow must count once as a real extra action'
  Test-Action 0 $false 5 2
  $egg.NewTurn()
  $egg.Reserves=1
  $block.SetValue($actor,0)
  Test-Action 2 $true 0 1
  Test-Action 2 $false 0 1
  $egg.Reserves=0
  $null=$relics.Remove($relic)
  $egg.ResetBattle()
  $block.SetValue($actor,0)
  Test-Action 0 $true 0 1
  Test-Action 2 $false 5 2
  foreach($route in 0,1){
   $egg.Fate=$route
   $egg.Apostles=256
   $egg.ResetBattle()
   $block.SetValue($actor,0)
   Test-Action 0 $false 0 0
   if($route -eq 0){Test-Action 2 $true 0 0}
   else{
    $refuse.Invoke($egg,$null)
    Assert-HawkTest ($egg.Dark) 'Refusal may not overwrite a sacrifice'
    Test-Action 8 $true 8 0
   }
  }
  'PASS Side by Side actual block, same ally, rearm, extra, reserve, third ally, turn, legacy refusal, Hawk and Femto'
 } finally {
  $target.remove_CurrentHpChanged($observe)
  $tf.SetValue($mgr,$previous)
  $max.SetValue($target,$oldMax)
  $block.SetValue($actor,$beforeBlock)
  $rf.SetValue($pc,$prior)
 }
}
