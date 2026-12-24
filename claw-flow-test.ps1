$handGroups=@{
 Sword=0,3,11,28,29,30,31,32,35,37,68,89
 Heavy=14,58,76
 Guard=1,2,7,10,13,20,34,49
 Siege=19,46,48,57,83,91
 Raid=6,12,33,66,71,74
 Charge=8,24,45,64
 Ember=38,40,41,60,61,70,90
 Choice=4,23,43,44,59,63,73,75,82,84,87
 Bond=5,9,15,17,22,25,42,47,62,67,69
 March=16,18,21,36,39,65,72,85,88
 Crest=50,51,52,53,54,55,56,77,78,79,80,81,86
 Eclipse=26,27
}
$gestureRows=foreach($itemCard in (@($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})|Sort-Object Key)){
 $cardKey=$itemCard.Key
 $gestureName=[WhiteHawk.Motion]::HandRoute($cardKey).ToString()
 Assert-HawkTest ($cardKey -in $handGroups[$gestureName]) "route $cardKey"
 Assert-HawkTest ([WhiteHawk.Motion]::IsScene($cardKey) -eq ($gestureName -in 'March','Bond','Crest','Choice','Ember')) "shared play $cardKey"
 Assert-HawkTest (($itemCard.Rarity -eq 'Token') -eq ($gestureName -eq 'Eclipse')) "event-only $cardKey"
 $gestureTarget=if($gestureName -eq 'Eclipse'){'EventOption'}else{$itemCard.TargetType.ToString()}
 [pscustomobject]@{Id=$cardKey;Card=$itemCard.Label;Mode=$gestureTarget;Gesture=$gestureName}
}
Assert-HawkTest (($gestureRows.Id|Sort-Object -Unique).Count -eq 92) '92 unique cards'
foreach($itemType in 'EventOption','Self','AnyEnemy','AllEnemies'){
 $expectedCount=@{EventOption=2;Self=61;AnyEnemy=26;AllEnemies=3}[$itemType]
 Assert-HawkTest (@($gestureRows|Where-Object Mode -eq $itemType).Count -eq $expectedCount) "target $itemType"
}
$clawVoices=[Collections.Generic.HashSet[string]]::new()
foreach($lookId in 0..4){
 foreach($soundId in 0..2){
  $wav=[WhiteHawk.Motion]::ClawPcm($lookId,$soundId)
  Assert-HawkTest ($wav.Length -eq (86,171,78)[$soundId]*64) 'claw interaction sound'
  $null=$clawVoices.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($wav)))
 }
}
Assert-HawkTest ($clawVoices.Count -eq 15) '15 distinct cues'
Assert-HawkTest ([WhiteHawk.Motion]::ClawLinkOpacity(-.001) -eq 0) 'no third stroke before the result'
$lastClawInk=1
foreach($lockMs in 0..340){
 $secs=$lockMs/1000
 Assert-HawkTest ([WhiteHawk.Motion]::ClawFade($secs,.14) -eq 0) 'release fades'
 foreach($segments in 2,3){
  $lastX=-999
  foreach($markId in 0..($segments-1)){
   $mark=[WhiteHawk.Motion]::ClawNotch($segments,$markId,$secs)
   Assert-HawkTest ($mark.IsFinite() -and $mark.X-$lastX -gt 16 -and $mark.Y -gt -40) 'hit markers'
   $lastX=$mark.X
   Assert-HawkTest ([WhiteHawk.Motion]::ClawEcho($markId,$segments) -eq ($segments -eq 3 -and $markId -eq 2)) 'real contact three'
  }
 }
 $opacity=[WhiteHawk.Motion]::ClawLinkOpacity($secs)
 Assert-HawkTest ($opacity -ge 0 -and $opacity -le $lastClawInk -and ($lockMs -gt 28 -or $opacity -eq 1) -and ($lockMs -lt 220 -or $opacity -eq 0)) 'the third stroke peaks at contact then vanishes'
 $lastClawInk=$opacity
}
# Contact material is a result of damage, never the vanguard's appearance or a prediction.
& {
 $m=[WhiteHawk.Motion]
 foreach($row in @(@(0,0,$false,'Miss'),@(0,5,$false,'Wound'),@(3,0,$false,'Guard'),@(3,0,$true,'Break'),@(3,5,$true,'Break'),@(3,5,$false,'Break'))){
  Assert-HawkTest ($m::ClawResult($row[0],$row[1],$row[2]).ToString() -eq $row[3]) 'actual claw surface'
 }
 foreach($i in 0..2){
  $prior=1
  foreach($ms in 0..200){
   $alpha=$m::ClawWash($ms/1000,$i)
   Assert-HawkTest ($alpha -le $prior -and $alpha -ge 0) 'monotone blade decay'
   $prior=$alpha
  }
  Assert-HawkTest ($prior -eq 0) 'no residual swipe'
  $head=$m::ClawEdgeWeight(0,$i)
  $old=$m::ClawEdgeWeight(1,$i)
  Assert-HawkTest ($head -eq 1 -and $old -lt .35 -and $m::ClawEdgeWeight(100,$i) -lt .09 -and $m::ClawEdgeWeight(148,$i) -eq 0) 'one bright edge on the measured current blade'
 }
 foreach($y in -370..-38){
  $here=[Godot.Vector2]::new(931,$y)
  foreach($raised in 10,13){
   $held=$m::ClawReadyPoint($raised,$y,1)
   $span=$held.DistanceTo($m::RapierRoot($raised))
   Assert-HawkTest ($held.X -le 115 -and $held.Y -lt -400 -and [Math]::Abs($span-209) -lt .01) 'clear the front rank at full sword length'
  }
  foreach($i in 0..2){
   $pose=$m::ClawReachPose($y,$i)
   $feet=$m::ClawReachFoot($here,$i)
   $root=$m::RapierRoot($pose)
   $axis=$m::ClawReachAxis($here,$i)
   $length=($m::RapierTip($pose)-$root).Length()
   $end=$feet+$root+$axis*$length
   $target=$here+[Godot.Vector2]::new(0,(0,-28,23)[$i])
   Assert-HawkTest ($target.DistanceTo($end) -lt .01 -and $axis.X -gt 0) 'cup to real victim'
   if($m::ClawLow($y,$i)){
    Assert-HawkTest ($pose -eq 2+$i -and $feet.Y -eq 0 -and [Math]::Abs($length-209) -lt .01) 'grounded low lunge and fixed length'
   }
  }
 }
 foreach($y in -370,-200,-127,-80){
  $p=[Godot.Vector2]::new(665,$y)
  foreach($pose in 1,2,3,6,7,16){
   $held=$m::ClawSet($pose,$p,$p,19)
   Assert-HawkTest (($held+$m::RapierTip($pose)).X -le 646.001) 'hold short of victim before settlement'
  }
 }
 # Match the real poses in CaptainStrike/GutsCut, not just the old thrust helpers.
 foreach($y in -370..-80){
  $point=[Godot.Vector2]::new(960,$y)
  $height=$m::FieldHeight(1)
  $shoulder=$m::CaptainMark($point)
  Assert-HawkTest ($shoulder.DistanceTo($point) -lt 27) 'captain mark inside the low target'
  $land=$m::CaptainPlant($shoulder,$height)
  $reach=$m::CaptainTip($height,$shoulder.Y)
  Assert-HawkTest ($land.Y -ge -40 -and $land.Y -le .01 -and $reach.X -gt 65) 'forward captain stance'
  foreach($slot in 0..2){
   $origin=$m::FieldPosition($slot)
   $step=[Godot.Vector2]::new(78,0)
   $atHit=$m::SupportStride(1,$origin,($land-$step),$m::SupportImpact(1))
   Assert-HawkTest (($atHit+$step+$reach).DistanceTo($shoulder) -lt .01) 'captain hit from all seats'
  }
  foreach($beat in 0..1){
   $plant=$m::GutsPlant($point,$beat)
   $shaft=$m::GutsContactEdge($y,$beat,0)
   $edge=$m::GutsContactEdge($y,$beat,1)-$shaft
   $tip=$point-($plant+$shaft)
   $weight=$edge.Dot($tip)/$edge.LengthSquared()
   Assert-HawkTest ($plant.Y -gt -110 -and $plant.Y -lt 10 -and $weight -gt .68 -and $weight -lt .95 -and [Math]::Abs($tip.Cross($edge)) -lt .03) 'contact on broad steel, down and up'
  }
 }
 $at=[Godot.Vector2]::new(601,-89)
 $axis=[Godot.Vector2]::Right
 $guard=$m::ClawParryPoint($at,$axis,1,0,.1,$false)
 $split=$m::ClawParryPoint($at,$axis,1,0,.1,$true)
 Assert-HawkTest ($split.DistanceTo($at) -gt $guard.DistanceTo($at)) 'broken guard separates'
 Assert-HawkTest ($m::TalonContact(2,0)-$m::TalonContact(1,0) -gt $m::TalonContact(1,0)) 'last beat held longer'
}
foreach($stageId in 0..3){
 Assert-HawkTest (![WhiteHawk.Motion]::OwnsClaw(37,$stageId) -and [WhiteHawk.Motion]::OwnsClaw(31,$stageId) -eq ($stageId -eq 3)) 'do not consume a new drag'
}
'PASS claw 92 routes, 26 targeted, 3 AoE, 61 self, 2 event, 15 sounds, 1705 notches, 999 rapier, 873 captain and 582 greatsword anchors'
& {
 $m=[WhiteHawk.Motion]
 foreach($delay in 0,.017,.052,.119,.187){
  Assert-HawkTest ($m::ClawInkAge($delay,$true) -eq 0 -and [Math]::Abs($m::ClawInkAge($delay,$false)-$delay) -lt .00001) 'one contact frame when delayed, never a second'
 }
 foreach($delay in -.002,.22,.4){
  Assert-HawkTest ([Math]::Abs($m::ClawInkAge($delay,$true)-$delay) -lt .00001) 'never revive a future or expired stroke'
 }
 $samples=0
 foreach($y in -80,-52,-29,-15){
  $p=[Godot.Vector2]::new(960,$y)
  foreach($angle in -1.42,-.51,0,.57,1.46){
   $axis=[Godot.Vector2]::Right.Rotated($angle)
   foreach($broken in $false,$true){
    foreach($side in -1,1){
     foreach($u in 0,.58,1){
      foreach($t in 0,.035,.106,.16){
       $end=$m::ClawParryPoint($p,$axis,$side,$u,$t,$broken)
       Assert-HawkTest ($end.IsFinite() -and $end.Y -le -7) 'parry and broken guard leave the health strip clear'
       $samples++
      }
     }
    }
   }
  }
 }
 "PASS $samples low guard endpoints and delayed contact poses"
}
& {
 $m=[WhiteHawk.Motion]
 Assert-HawkTest ($m::FoilJoined(9,9,9,0) -and $m::FoilJoined(9,9,9,1)) 'handoff retains the last painted foot'
 Assert-HawkTest (!$m::FoilJoined(9,9,9,2) -and !$m::FoilJoined(9,8,9,0) -and !$m::FoilJoined(9,9,8,0)) 'stale or interrupted handoffs use home'
 $checks=0
 foreach($x in 706,960,1270){
  $mark=[Godot.Vector2]::new($x,-80)
  $plant=$m::ClawReachFoot($mark,0)
  foreach($t in .055,.091,.131,.187){
   $from=$m::FoilWithdraw($plant,$t,.1914)
   Assert-HawkTest ($from.X -ge 0 -and $from.X -le $plant.X) 'withdraw does not jump through the enemy'
   $step=($plant.X-$from.X)*.449
   foreach($front in 0,216,271,450,594){
    $previous=$from.X
    foreach($k in 0..3){
     $foot=$m::FoilAdvance($from,$plant,($k/3.0),$true)
     Assert-HawkTest ($foot.X -ge $previous-.001 -and $foot.X-$previous -le $step+.001) 'three-frame follow-through never goes backwards or holds before jumping'
     if($k -eq 0){Assert-HawkTest ($foot -eq $from) 'follow-up begins at the previous drawing'}
     if($k -eq 3){Assert-HawkTest ($foot -eq $plant) 'follow-up lands on the new planted foot'}
     if($m::FoilCrossing($foot.X,$front)){
      $tip=$m::ClawReadyPoint(13,$mark.Y,1)
      Assert-HawkTest ($tip.Y -lt -400 -and $tip.X -lt 115 -and $front -gt 0) 'keep the raised guard through the occupied rank'
     }else{
      Assert-HawkTest ($front -eq 0 -or $foot.X -ge $front-12) 'never lower behind a front rank'
     }
     $previous=$foot.X
     $checks++
    }
   }
  }
  Assert-HawkTest ($m::FoilWithdraw($plant,.1914,.1914).Length() -lt .005) 'full withdrawal still ends at home'
 }
 Assert-HawkTest ($m::CheckFoil(.07,-1) -eq 0) 'normal result has no anticipation recoil'
 Assert-HawkTest ($m::CheckFoil(.51,-1) -eq 23) 'late receipt keeps the foil short'
 Assert-HawkTest ($m::CheckFoil(.62,.1) -gt 54) 'buffer transfers weight off the forward foot'
 Assert-HawkTest ($m::CheckFoil(.68,.43) -eq 34) 'no repeated jab during status popup'
 "PASS $checks queued sword and claw crossings, last-painted frame only"
}
