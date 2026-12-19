& {
 $m=[WhiteHawk.Motion]
 foreach($pose in 12..17){
  $lift=$m::DawnReadyPose($pose,$true)
  Assert-HawkTest ($m::DawnReadyPose($pose,$false) -eq $pose -and $lift -notin 12,13 -and ($lift -eq 15 -or $m::DawnTip($lift).X -lt 100)) 'lift light steel behind the vanguard'
 }
 $voices=@{}
 foreach($i in 0..2){
  foreach($mounted in $true,$false){
   $pcm=$m::WoundClawPcm($i,$mounted)
   Assert-HawkTest ($pcm.Length -gt 3000 -and $pcm.Length -lt 8960) 'wounded audio before next contact'
   $voices[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=1
  }
  foreach($y in -370..-38){
   $p=[Godot.Vector2]::new(514,$y)
   $mark=$m::DawnMark($p,$i)
   $start=$m::RelayStart(2,$p,$i)
   if($i -eq 0){
    $toe=$m::DawnStep($p)
    $tip=$toe+$m::DawnTip($m::DawnTouchPose($y))
    if($y -gt $m::DawnTip(12).Y){
     Assert-HawkTest ($toe.Y -eq 0 -and $mark -eq $p -and $tip.X -lt $p.X -and $tip.Y -lt $p.Y -and $tip.DistanceTo($p) -lt 90) 'low light reach leaves the sword point toward the creature'
    }else{
     Assert-HawkTest ($mark.DistanceTo($tip) -lt .001) 'light sword anchor'
    }
    Assert-HawkTest ($mark.DistanceTo($p) -lt .001) 'light sword contact near actual target'
   }else{
    Assert-HawkTest ($m::DawnRelayPoint($start,$mark,$i,.042,1) -eq $mark -and $m::DawnRelayPoint($start,$mark,$i,.042,0) -eq $start) 'light relay'
   }
   $palm=$m::RelayStart(1,$p,$i)
   Assert-HawkTest ($m::FoldRelayPoint($palm,$p,$i,480,0) -eq $palm -and $m::FoldRelayPoint($palm,$p,$i,480,1) -eq $p) 'dark relay connects real hand and mark immediately'
   Assert-HawkTest ($m::WoundBolt($p,$i,$true,1).DistanceTo($p) -lt .001 -and $m::WoundBolt($p,$i,$false,.94).X -lt $p.X) 'wound contact'
  }
 }
 Assert-HawkTest ($voices.Count -eq 6) 'wound six contact sounds'
 Assert-HawkTest ($m::FoldRelayOpacity(-.001) -eq 0 -and $m::FoldRelayOpacity(0) -eq 1 -and $m::FoldRelayOpacity(.14) -eq 0) 'dark seam begins on the actual result only'
 Assert-HawkTest ($m::WoundWake(.121) -eq 0) 'shaft wake fades before next flight'
 Assert-HawkTest ($m::WoundSalvo(-.165,-.36) -and $m::WoundSalvo(.09,-.025) -and $m::WoundSalvo(.23,.072) -and !$m::WoundSalvo(.31,.076)) 'one grounded order anticipates all flights'
 Assert-HawkTest ($m::WoundApproach(0,-.10,0) -gt 0 -and $m::WoundApproach(1,-.10,0) -eq 0 -and $m::WoundApproach(1,-.045,.07) -gt .50 -and $m::WoundApproach(2,.001,.2) -eq 0) 'second arrow waits for the first result'
 $from=[Godot.Vector2]::new(120,-240)
 $to=[Godot.Vector2]::new(960,-120)
 foreach($i in 0..2){
  $left=$m::FoldRelayPoint($from,$to,$i,480,.28)
  $right=$m::FoldRelayPoint($from,$to,$i,480,.57)
  Assert-HawkTest ([math]::Abs($left.Y-$right.Y) -gt 16) 'shadow crossing has no flat shelf under the card'
 }
 $checks=0
 foreach($i in 0..2){
  foreach($h in -370,-110,-80,-38){
   $p=[Godot.Vector2]::new(960,$h)
   $palm=$m::RelayStart(1,$p,$i)
   $motion=$m::DawnStep($p)
   if($i -eq 2){
    $foot=$m::RelayStart(2,$p,$i)-$m::DawnTip(17)
    Assert-HawkTest ($foot.X -gt 690 -and $foot.X -lt $motion.X) 'reborn head clears the native card on the final stroke'
   }
   $prior=$palm.X
   foreach($j in 1..100){
    $t=$j/100.0
    $point=$m::FoldRelayPoint($palm,$p,$i,480,$t)
    Assert-HawkTest ($point.IsFinite() -and $point.Y -le -30 -and $point.X -gt $prior) 'dark pressure never doubles back or touches health bars'
    if($point.X -ge 342 -and $point.X -le 618){
     Assert-HawkTest ($point.Y -ge -78) 'dark pressure clears the card below'
    }
    $prior=$point.X
    foreach($mounted in $true,$false){
     $bolt=$m::WoundBolt($p,$i,$mounted,$t)
     if($bolt.X -ge 342 -and $bolt.X -le 618){
      Assert-HawkTest ($bolt.Y -lt -462) 'wounded order clears the card above'
     }
    }
    $checks++
   }
  }
 }
 "PASS claw relay 999 marks, $checks handoff samples, wounded flight and 6 wound sounds"
}
& {
 $m=[WhiteHawk.Motion]
 Add-Type -AssemblyName System.Drawing
 $silver=[Drawing.Bitmap]::new((Join-Path $PSScriptRoot 'art/motion/talon.png'))
 $light=[Drawing.Bitmap]::new((Join-Path $PSScriptRoot 'art/rebirth/light.png'))
 try{
  foreach($grip in @(@(2,982,379),@(3,165,750),@(4,563,749))){
   $r=$m::RapierRoot($grip[0])
   $x=[int]($grip[1]+$r.X/.795)
   $y=[int]($grip[2]+$r.Y/.795)
   Assert-HawkTest ($silver.GetPixel($x,$y).A -gt 180) 'silver steel begins in the painted grip'
  }
  foreach($frame in @(@(13,338,962,432),@(14,780,486,475),@(15,302,486,475),@(16,797,984,475),@(17,780,486,475))){
   $p=$m::DawnTip($frame[0])
   $x=[int]($frame[1]+$p.X*$frame[3]/310)
   $y=[int]($frame[2]+$p.Y*$frame[3]/310)
   Assert-HawkTest ($light.GetPixel($x,$y).A -gt 150) 'reborn glint is attached to steel'
  }
  $cup=[Godot.Vector2]::new((-30*310.0/475),(-207*310.0/475))
  $joint=$cup.Lerp($m::DawnTip(12),.51)
  $x=[int](1228+$joint.X*475/310)
  $y=[int](480+$joint.Y*475/310)
  Assert-HawkTest ($light.GetPixel($x,$y).A -gt 180) 'light advance overlaps the painted blade within the knee'
 }finally{
  $silver.Dispose()
  $light.Dispose()
 }
 'PASS painted atlas, three grips, five tips and extended knee blade'
}
