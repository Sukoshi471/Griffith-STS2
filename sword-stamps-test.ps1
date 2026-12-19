& {
 $m=[WhiteHawk.Motion]
 $n=0
 foreach($s in [WhiteHawk.Duel]::All){
  foreach($actual in 1..3){
   $dur=$m::SwordDuration($s,$actual)
   for($i=0;$i -lt $actual;$i++){
    $delta=$s.Contact($i,$actual)*$dur-$s.Contact($i,3)*$m::SwordDuration($s,3)
    Assert-HawkTest ([Math]::Abs($delta) -lt .00001) 'interrupted sword must preserve released times'
    $n++
   }
  }
 }
 Assert-HawkTest ($m::SwordAge(3.5,3,1,0,.11) -eq .5 -and $m::SwordAge(3.5,0,1,1,-.01) -lt 0) 'stalled next strike'
 foreach($key in 30,35){
  $drag=[Godot.Vector2]::new(85,30)
  foreach($j in 0..3){
   $last=1000
   foreach($t in 0..24){
    $p=$m::DawnMantlePoint([Godot.Vector2]::Zero,$drag,$key,$j,($t/24))
    Assert-HawkTest ($p.Dot($drag) -lt $last) 'dawn silk'
    $last=$p.Dot($drag)
   }
  }
  for($j=0;$j -lt $m::DarkMantleRibs($key);$j++){
   $q=$m::DarkMantleEdge($key,$j,1,1)
   Assert-HawkTest ($q.X -lt -160 -and $q.IsFinite()) 'dark wing'
  }
 }
 "PASS sword stamps $n retained contacts, delayed followup, silk and wing"
}
& {
 $m=[WhiteHawk.Motion]
 # The same fan can strike a shield and an exposed enemy. Exercise each
 # instance separately, including an unresolved slot and a missing anchor.
 $type=$m.GetNestedType('SteelSample',[System.Reflection.BindingFlags]::NonPublic)
 $flags=[System.Reflection.BindingFlags]'Instance,NonPublic'
 $visible=$type.GetProperty('Visible',$flags)
 $metal=$type.GetProperty('Metal',$flags)
 $placed=$type.GetField('placed',$flags)
 $resolved=$type.GetField('resolved',$flags)
 $surface=$type.GetField('surface',$flags)
 $first=[Activator]::CreateInstance($type,$true)
 $next=[Activator]::CreateInstance($type,$true)
 $surface.SetValue($first,$m::ClawResult(5,0,$false))
 $surface.SetValue($next,$m::ClawResult(0,4,$false))
 $placed.SetValue($first,$true)
 $resolved.SetValue($next,$true)
 Assert-HawkTest (!$visible.GetValue($first) -and !$visible.GetValue($next)) 'suppress predictions and missing anchors'
 $resolved.SetValue($first,$true)
 $placed.SetValue($next,$true)
 Assert-HawkTest ($visible.GetValue($first) -and $metal.GetValue($first) -and $visible.GetValue($next) -and !$metal.GetValue($next)) 'shield and wound in the same fan'
 $surface.SetValue($first,$m::ClawResult(0,0,$false))
 Assert-HawkTest (!$visible.GetValue($first) -and !$metal.GetValue($first) -and $visible.GetValue($next)) 'miss leaves no mark'
 $n=0
 foreach($key in 0,3,11,28,29,30,35,68,89){
  $count=if($key -eq 89){3}else{1}
  foreach($i in 0..($count-1)){
   foreach($y in -370..-38){
    $target=[Godot.Vector2]::new(960,$y)
    $mark=$target+[Godot.Vector2]::new(0,(0,-28,23)[$i])
    $pose=$m::FoilPose($key,$y,$i)
    $feet=$m::FoilPlant($key,$target,$i)
    $wrist=$m::RapierRoot($pose)
    $blade=$m::RapierTip($pose)-$wrist
    $tip=$feet+$wrist+$m::FoilAxis($key,$target,$i)*$blade.Length()
    Assert-HawkTest ($tip.DistanceTo($mark) -lt .01 -and $feet.Y -ge -106 -and $feet.Y -le 8) 'silver rank and contact'
    if($m::ClawLow($y,$i)){
     Assert-HawkTest ($feet.Y -eq 0 -and $pose -in 2,3,4 -and [Math]::Abs($blade.Length()-209) -lt .01) 'grounded drive with a single rapier'
    }
    foreach($mounted in $true,$false){
     $prior=$m::WoundBolt($mark,$i,$mounted,.94)
     $land=$m::WoundBolt($mark,$i,$mounted,1)
     Assert-HawkTest ($prior.X -lt ($mark.X-20) -and $land.DistanceTo($mark) -lt .01) 'wounded sword order waits short, then hits'
    }
    $n++
   }
  }
 }
 $single=$m::ClawNotch(1,0,.2)
 Assert-HawkTest ($single.X -eq -81 -and $single.Y -eq -21) 'single sword lock does not imply a second hit'
 "PASS sword receipts $n melee poses, seated and mounted release, independent fan marks"
}
& {
 $m=[WhiteHawk.Motion]
 $count=0
 foreach($w in 1,7,15,28,49){
  $prior=-1000
  foreach($y in -400..190){
   $q=$m::BladeEnvelope([Godot.Vector2]::new(960,$y),$w)
   Assert-HawkTest ($q.X -eq 960 -and $q.Y -ge $prior -and $q.Y+$w -le -4 -and ($y -gt -100 -or $q.Y -eq $y)) 'keep the falling edge above the floor without reversing it'
   $prior=$q.Y
  }
 }
 foreach($angle in -.09,.24,-1.21,.96,.55,.03,-.54,-.85,.68,-.68,1.52){
  foreach($y in -370,-204,-132,-80,-52,-29,-15){
   $root=[Godot.Vector2]::new(960,$y)
   foreach($j in -16..16){
    $p=$m::DawnCutPoint($root,$angle,174,38,($j/16),29)
    Assert-HawkTest ($p.IsFinite() -and $p.Y+29 -lt 0) 'light slash leaves room for the health bar'
    $count++
   }
  }
 }
 "PASS reborn edge floor $count samples and five monotone width envelopes"
}
& {
 $m=[WhiteHawk.Motion]
 foreach($pose in 10,13){
  $grip=$m::RapierRoot($pose)
  foreach($tick in -12..16){
   $tip=$m::FoilFanTip($pose,($tick/100.0))
   Assert-HawkTest ([math]::Abs($grip.DistanceTo($tip)-209) -lt .01) 'fan keeps one measured blade'
   $cut=$grip.Lerp($tip,(-330-$grip.Y)/($tip.Y-$grip.Y))
   Assert-HawkTest ($cut.X-24 -lt 100) 'fan clears the vanguard at shoulder height'
  }
 }
 $launch=$m::FoilFanTip(13,0)+[Godot.Vector2]::new(-24,0)
 foreach($x in 705,926,1162,1374){
  $p=[Godot.Vector2]::new($x,-38)
  Assert-HawkTest ($m::FoilFanPoint($launch,$p,480,0) -eq $launch -and $m::FoilFanPoint($launch,$p,480,1) -eq $p) 'fan anchored at cup and recipient'
  $prior=$launch.X
  foreach($tick in 1..100){
   $q=$m::FoilFanPoint($launch,$p,480,($tick/100.0))
   Assert-HawkTest ($q.X -gt $prior -and $q.Y -le -38) 'fan fans out toward the enemy'
   if($q.X -ge 342 -and $q.X -le 618){
    Assert-HawkTest ($q.Y -lt -462) 'fan passes above played card'
   }
   $prior=$q.X
  }
 }
 'PASS sword fan four recipients under one stroke'
}
