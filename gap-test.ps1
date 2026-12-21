# Geometry in stage units. No Godot scene or game process required.
if(!('WhiteHawk.Motion' -as [type])){. ./host.ps1}
& {
 $m=[WhiteHawk.Motion]
 function Confirm-Gap($ok,$why){if(!$ok){throw $why}}
 $exists=$null -ne $m.GetMethod('EnemyShift')
 # Screenshot at half scale, player centre at 480, HP extents include the block badge.
 $before=$m::FitField(3200,1024,$false,2,480,344)
 $shift=if($exists){$m::EnemyShift(3200,1024,$false,2,480,344,716,1120)}else{0}
 $final=$m::FitField(3200,1024,$false,2,480,344+$shift)
 Confirm-Gap ($final.Zoom -ge .78) "unused enemy gap: original 404, moved $shift, zoom $($final.Zoom) below 78%"
 Confirm-Gap ($shift -le 348 -and $shift -gt 0 -and $final.Lead.X -gt $final.Wing.X) 'reserve 56 before second enemy and keep Zodd in front'
 Confirm-Gap ($final.Offset+($final.Lead.X+183.844)*$final.Zoom -le (344+$shift-33.99)) 'vanguard clear of the first enemy'
 foreach($bad in 610,716,731,772,[float]::PositiveInfinity,[float]::NaN){
  Confirm-Gap ($m::EnemyShift(3200,1024,$false,2,480,344,716,$bad) -eq 0) 'no space, missing neighbour or invalid frame'
 }
 Confirm-Gap ($m::EnemyShift(3200,1024,$false,2,480,960,1332,1690) -eq 0) 'open field'
 Confirm-Gap ($m::EnemyShift(8,0,$false,0,480,344,716,1120) -eq 0) 'single companion'
 $n=0
 foreach($roster in 3,7,49,65,224,896,1408,3200,3584){
  foreach($look in 0,2,4){
   foreach($left in 400,480,620){
    foreach($edge in 280,344,450,600,800){
     foreach($gap in 12,76,140,220,320,404,800){
      $end=$edge+372
      $a=$m::FitField($roster,1024,$false,$look,$left,$edge)
      $d=$m::EnemyShift($roster,1024,$false,$look,$left,$edge,$end,($end+$gap))
      $b=$m::FitField($roster,1024,$false,$look,$left,$edge+$d)
      if($d -lt 0 -or $d -gt [math]::Max(0,$gap-56) -or $d -gt 380 -or $b.Zoom -lt $a.Zoom -or ($d -gt 0 -and ($a.Zoom -ge .82 -or $b.Zoom -lt $a.Zoom+.024))){throw "unsafe shift $roster $look $edge $gap $d"}
      $n++
     }
    }
   }
  }
 }
 "PASS $n layouts, original $($before.Zoom), shifted $shift, new $($final.Zoom), remaining gap $(404-$shift)"
 # Recorded in the Knights room at 1920 x 1080. A hit shakes the camera
 # by a few local pixels before the last frame of the animation settles.
 foreach($x in 547,562,552,541,552){
  Confirm-Gap ($m::StableLeft(552,$x,1920,1920) -eq 552) 'camera shake moved the knight'
 }
 Confirm-Gap ($m::StableLeft(552,562,1920,1952) -eq 562) 'viewport resize ignored'
 Confirm-Gap ($m::StableLeft(552,620,1920,1920) -eq 620) 'new pivot ignored'
 Confirm-Gap ($m::RoomForms(3200,0,2) -eq 1152) 'reserve beast Zodd, beast Irvine, standing Rakshas'
 $wide=$m::StagedField(3200,0,$false,2,552,746,$true)
 foreach($f in 0,128,1024,1152,2048,2176,3072,3200){
  $p=$m::StagedField(3200,$f,$false,2,552,746,$true)
  Confirm-Gap ($wide.Equals($p) -and $p.Zoom -ge .78) "apostle jump $f"
  $plain=$m::FitField(3200,$f,$false,2,552,405)
  Confirm-Gap ($plain.Equals($m::StagedField(3200,$f,$false,2,552,405,$false))) 'unmoved room changed'
  Confirm-Gap ($plain.Equals($m::StagedField(3200,$f,$false,2,552,405,$true))) 'narrow field over-reserved'
 }
 "PASS camera and eight form combinations"
}
