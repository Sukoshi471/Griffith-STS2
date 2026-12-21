# This test is run by hints-test with the initialized game models.
& {
 Assert-HawkTest ($null -eq [WhiteHawk.Motion].Assembly.GetType('WhiteHawk.ClawHand')) 'native name and upgrade suffix belong to the game'
 Assert-HawkTest ($null -eq [WhiteHawk.CrimsonEgg].GetMethod('ClawTitle',60)) 'never attach a hit count to the name'
}
$claw=$x.CardPool.AllCards |Where-Object {$_ -is [WhiteHawk.MiuraOrder31]} |Select-Object -First 1
foreach($route in 0,1,2){
 $a=$x.StartingRelics[0].ToMutable()
 $a.Fate=$route
 $a.ResetBattle()
 $leader=if($route -eq 1){7}else{0}
 $other=if($route -eq 1){8}else{1}
 $null=$a.Hire($other)
 $null=$a.Advance(0,$true)
 $s=$a.SwordHint(31,0,$false)
 Assert-HawkTest ($s.Contains('攻击2次') -and $s.Contains('鹰击') -and !$s.Contains('攻击3次')) "link with no prior action $route"
 Assert-HawkTest ($a.ClawReadout($claw).Contains('攻击2次')) 'two initial hits in the hint'
 Assert-HawkTest ($a.ClawReadout($claw).Contains([WhiteHawk.Flight]::Names[$leader])) 'actual leader preview'
 Assert-HawkTest ($a.CanAct(0) -and !$a.VanguardActed -and $a.Sorties -eq 0) 'readout must be pure'
 $null=$a.Take(0,$false)
 Assert-HawkTest (!$a.ClawReadout($claw).Contains('追击') -and $a.ClawReadout($claw).Contains('攻击3次')) 'spent cannot preview regular follow-up'
 $a.Rearm()
 $null=$a.Advance(5,$false)
 Assert-HawkTest ($a.ClawReadout($claw).Contains('攻击3次') -and !$a.ReadyToLink(31) -and $a.CanAct(0)) 'return restores regular only'
 Assert-HawkTest ($a.AllyStatus($leader).Contains('常规可用') -and $a.AllyStatus($leader).Contains('本回合已行动')) 'spent vs history'
 $a.NewTurn()
 $null=$a.Take(0,$true)
 Assert-HawkTest ($a.ClawReadout($claw).Contains('攻击3次') -and $a.CanAct(0) -and !$a.ReadyToLink(31)) 'extra without link'
 $null=$a.Advance(0,$true)
 $tip=$a.SwordHint(31,0,$false)
 Assert-HawkTest ($tip.Contains('先锋已出手') -and $tip.Contains('攻击3次') -and !$tip.Contains('后，攻击3次')) 'explain third hit'
 $a.NewTurn()
 $null=$a.Change($leader)
 $null=$a.Advance(0,$true)
 Assert-HawkTest (!$a.VanguardOnField -and !$a.ClawReadout($claw).Contains('追击') -and $a.ClawReadout($claw).Contains('攻击2次')) 'reserve'
}
'PASS native title, claw hint, link, forecast, extra, regular, rearm, reserve and 3 routes'
& {
 $lane=[WhiteHawk.Motion].Assembly.GetType('WhiteHawk.WindStage').GetMethod('LeftLane',40)
 foreach($key in 0,18,31){
  Assert-HawkTest ($lane.Invoke($null,@($key,1,$false,$true,$false))) 'single Guts handoff'
  foreach($team in 0,3,5,7,128,384){
   Assert-HawkTest (!$lane.Invoke($null,@($key,$team,$false,$true,$false))) "do not cover rear actor $team"
  }
  foreach($args3 in @(@($true,$true,$false),@($false,$false,$false),@($false,$true,$true))){
   Assert-HawkTest (!$lane.Invoke($null,(@($key,1)+$args3))) 'keep queue, multi and council positions'
  }
 }
 Assert-HawkTest (!$lane.Invoke($null,@(32,1,$false,$true,$false))) 'other moves'
 'PASS handoff clearance scope'
}
