# Tests the actual rest poses. Enemy bounds and camera projection are simulated.
if(!('WhiteHawk.Motion' -as [type])){. ./host.ps1}
& {
 $m=[WhiteHawk.Motion]
 function Confirm-FieldRoom($ok,$msg){if(!$ok){throw $msg}}
 $installed=$null -ne $m.GetMethod('FitField')
 $roster=3200 # 7 Zodd, 10 Irvine and 11 Rakshas
 $old=$m::FieldPosition(2)+$m::RankOffset(2,$roster,1024)
 $half=[WhiteHawk.Frames]::Regions[57].Size.X*.5*300/254
 $right=if($installed){
  $shot=$m::FitField($roster,1024,$false,2,480,344)
  $shot.Offset+($shot.Wing.X+$half)*$shot.Zoom
 }else{$old.X+$half}
 Confirm-FieldRoom ($right -le 310) "Mask crosses enemy at +344, right edge $right, required <=310"
 Confirm-FieldRoom ($shot.Wing.X -lt $shot.Rear.X -and $shot.Lead.X -gt 0) 'keep all four bodies visible and vanguard forward'
 foreach($scale in .75,1,1.33333,2){
  $camera=[Godot.Transform2D]::new([Godot.Vector2]::new($scale,0),[Godot.Vector2]::new(0,$scale),[Godot.Vector2]::new(480*$scale,760*$scale))
  $fit=[Godot.Transform2D]::new([Godot.Vector2]::new($shot.Zoom,0),[Godot.Vector2]::new(0,$shot.Zoom),[Godot.Vector2]::new($shot.Offset,0))
  $screen=$camera*$fit
  $restored=$m::FieldCamera($screen,$shot)
  Confirm-FieldRoom ($restored.IsEqualApprox($camera)) 'no camera feedback on the next measurement'
  $far=[Godot.Vector2]::new(1400,-150)
  $aim=$screen.AffineInverse()*($camera*$far)
  Confirm-FieldRoom (($fit*$aim).DistanceTo($far) -lt .002) 'world-space strike projects back to the same target'
 }
 $open=$m::FitField(1,0,$false,0,480,960)
 Confirm-FieldRoom ($open.Zoom -eq 1 -and $open.Lead.X -ge 253 -and $open.Lead.X -lt 268) 'keep Guts full size and allow sword clearance'
 $safe=$m::FitField(8,0,$false,0,480,960)
 Confirm-FieldRoom ($safe.Zoom -eq 1 -and $safe.Offset -eq 0 -and $safe.Lead.X -eq 216) 'do not shift an already clear slot'
 Confirm-FieldRoom ($m::EnemyBoundary(530,366,350) -eq 344 -and $m::EnemyBoundary(530,304,366) -eq 304 -and $m::EnemyBoundary(530,368,275) -eq 275) 'reserve HP rail, hitbox and larger painted bounds'
 Confirm-FieldRoom (!$m::FitField(0,0,$false,0,480,344).Fitted -and !$m::FitField(1,0,$false,0,480,[float]::NaN).Fitted) 'empty party / invalid camera'
 $cases=0
 foreach($army in 0,7){
  $stop=if($army){32}else{128}
  foreach($bits in 1..($stop-1)){
   $mask=$bits -shl $army
   $count=[WhiteHawk.Flight]::Count($mask)
   if($count -gt 3){continue}
   $variants=if($army){0..31|Where-Object {($_ -band $bits) -eq $_}}else{0}
   foreach($v in $variants){
    $forms=$v -shl $army
    foreach($style in $(if($army){1,2}else{0,3,4,5})){
     $armor=$style -eq 5
     $look=if($armor){0}else{$style}
     $hero=$m::LeaderRoom($look)
     $radii=@()
     foreach($id in 0..11){
      $slot=$m::FieldSlot($mask,$id)
      if($slot -lt 0){continue}
      $pose=$m::WaitingPose($id,($forms -band (1 -shl $id)) -ne 0,$armor)
      $art=[WhiteHawk.Frames]::Regions[$pose].Size
      $unit=if($pose -in 18..26 -or $pose -in 108..116){370}elseif($pose -in 45..50){352}elseif($pose -in 63..68){365}else{$art.Y}
      $radii+=($art.X*.5*$m::ParkHeight($id,$pose,$slot)/$unit)
     }
     foreach($left in 400,480,620){
      foreach($edge in 285,344,368,515,652,960){
       $p=$m::FitField($mask,$forms,$armor,$look,$left,$edge)
       if(!$p.Fitted -or $p.Zoom -gt 1 -or [Math]::Abs($p.Offset) -gt 54.01){throw "bad zoom or pan $mask $edge"}
       $starts=@(-$hero.X)
       $ends=@($hero.Y)
       for($i=0;$i -lt $count;$i++){
        $foot=$p.Foot($i)
        $a=$foot.X-$radii[$i];$b=$foot.X+$radii[$i]
        if(!$foot.IsFinite() -or $foot.Y -ne $m::FieldPosition($i).Y){throw "invalid feet $mask #$i"}
        if($p.Offset+$b*$p.Zoom -gt $edge-33.99 -or $p.Offset+$a*$p.Zoom -lt -$left+9.99){throw "bounds $mask/$forms $style #$i at $left/$edge -> $a..$b x $($p.Zoom)"}
        for($j=0;$j -lt $starts.Count;$j++){
         if($a -lt $ends[$j]+15.99 -and $b -gt $starts[$j]-15.99){throw "body overlap $mask/$forms $style #$i with $j at $left/$edge"}
        }
        $starts+=$a; $ends+=$b
       }
       $cases++
      }
     }
    }
   }
  }
 }
 "PASS $cases simulated layouts, no resting body overlaps, 3 camera widths, 6 enemy distances, armor, mount and both apostle forms"
}
