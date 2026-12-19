& {
 $m=[WhiteHawk.Motion]
 $originFoot=[Godot.Vector2]::new(182,0)
 $aim=[Godot.Vector2]::new(982,-66)
 $release=$m::BorrowFoot(7,$originFoot,$aim,.6,.225,-.17)+[Godot.Vector2]::new(80,-213)
 $plant=$m::BorrowPlant($aim)
 $pitch=$m::BorrowSwingAngle($aim.Y,.656,-.066)
 $hand=$m::BorrowGuard($plant,.656,$pitch)
 Assert-HawkTest ($m::BorrowFlight($release,$hand,0) -eq $release -and $m::BorrowFlight($release,$hand,1) -eq $hand) 'borrowed blade leaves and enters painted hands'
 Assert-HawkTest ($m::BorrowArc(.225) -lt .001 -and $m::BorrowArc(.656) -gt .999) 'catch precedes swing'
 Assert-HawkTest ($m::BorrowFlight($release,$hand,.5).Y -lt -470) 'borrowed blade clears displayed card'
 $last=$release
 foreach($tick in 1..80){
  $p=$m::BorrowFlight($release,$hand,($tick/80.0))
  Assert-HawkTest ($p.IsFinite() -and $p.X -gt $last.X) 'blade glides from left to right until caught'
  $last=$p
 }
 $contacts=0
 foreach($y in -370..-24){
  $mark=[Godot.Vector2]::new(982,$y)
  $plant=$m::BorrowPlant($mark)
  $swing=$m::BorrowSwingAngle($y,1,0)
  $guard=$m::BorrowGuard($plant,1,$swing)
  $pressure=$guard+([Godot.Vector2]::new(106,2)*[single]1.47).Rotated($swing)
  Assert-HawkTest ($pressure.DistanceTo($mark) -lt .001 -and $m::BorrowContact($mark).DistanceTo($mark) -lt .001) 'borrowed blade cutting edge touches real mark'
  foreach($lead in .656,.72,.80,.855,.928,.999){
   $foot=$m::BorrowFoot(0,$originFoot,$mark,0,$lead,-.04)
   $theta=$m::BorrowSwingAngle($y,$lead,-.04)
   $grip=$m::BorrowGuard($foot,$lead,$theta)
   if($lead -lt .84){$wrist=[Godot.Vector2]::new(91,-250)}
   else{$wrist=[Godot.Vector2]::new(36,-184)}
   $palm=$foot+$wrist*[single](339/370)
   Assert-HawkTest ([math]::Abs($grip.DistanceTo($palm)-13) -lt .001) 'guard stays attached to gripping wrist'
  }
  foreach($armored in $false,$true){
   foreach($beat in 0,1,2,7,16,30){
    $edge=$m::HundredEdge($mark,$beat,$armored)
    Assert-HawkTest ($edge.DistanceTo($mark) -lt .001) 'hundred cuts keeps real mark with armor or normal blade'
    $contacts++
   }
  }
 }
 $waits=@(.161,.132,.108,.108,.083,.083,.083,0,0)
 foreach($i in 0..8){
  Assert-HawkTest ([math]::Abs($m::HundredGap($i)-$waits[$i]) -lt .00001) 'unchanged X command gap'
 }
 Add-Type -AssemblyName System.Drawing
 foreach($sheet in 'guts','bandC','armor'){
  $bitmap=[Drawing.Bitmap]::new((Join-Path $PSScriptRoot "art/motion/$sheet.png"))
  try{
   switch($sheet){
    'guts'  {$pixels=@(@(296,554),@(665,613))}
    'bandC' {$pixels=@(@(703,172),@(809,174))}
    'armor' {$pixels=@(@(656,616),@(820,630))}
   }
   foreach($xy in $pixels){
    Assert-HawkTest ($bitmap.GetPixel($xy[0],$xy[1]).A -gt 200) 'grip and blade anchors painted on atlas'
   }
  }finally{$bitmap.Dispose()}
 }
 "PASS borrowed blade 80 flight intervals, 347 wrists and $contacts armored or unarmored marks"
}
