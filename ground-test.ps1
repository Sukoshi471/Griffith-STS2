& {
 $m=[WhiteHawk.Motion]
 $new=$null -ne $m.GetMethod('PursuitPlant')
 $max=0.0; $err=0.0; $count=0; $diff=0
 foreach($y in @(-269.05,-220,-282)+(-370..-80)){
  foreach($beat in 0,1){
   $p=[Godot.Vector2]::new(520,$y)
   $old=$m::GutsPlant($p,$beat)
   $hz=$m::GutsContactPose($y)
   $joint=if($new){$m::PursuitPlant($p,$beat)}else{$old}
   if($hz -ne 22 -or $y -ge -216){
    if($old.DistanceTo($joint) -gt .001){throw "unrelated plant changed at $y"}
    continue
   }
   $count++
   if($old.DistanceTo($joint) -gt .001){$diff++}
   $grip=if($new){$m::PursuitEdge($y,$beat,0)}else{$m::GutsContactEdge($y,$beat,0)}
   $tip=if($new){$m::PursuitEdge($y,$beat,1)}else{$m::GutsContactEdge($y,$beat,1)}
   $touch=$joint+$grip.Lerp($tip,.89)
   $err=[Math]::Max([double]$err,[double]$touch.DistanceTo($p))
   # Actual lower alpha hull of cell 22 measured about (629,797),
   # alpha >= 128. Contact pitch is constant only during the hold.
   $feet=if($beat -eq 0){1.4}else{-2.7}
   $height=$joint.Y+$feet*339/370
   $max=[Math]::Max([double]$max,[Math]::Abs([double]$height))
   if($y -eq -269.05){
    "pair #70 beat=$beat plant=$joint sole_px={0:F3} contact_err={1:F5}" -f ($height*.8666),$touch.DistanceTo($p)
   }
  }
 }
 "ground envelope n=$count moved=$diff max_abs_ground=$max contact_error=$err"
 if($max -gt 4.05){throw 'Both boots off the floor at the high knight. Check the grip hinge, not the damage target.'}
 if(!$new -or $diff -eq 0 -or $err -gt .001){throw 'no new contact or missing edge'}
 'PASS high knight footing, both swings, legacy path retained'
}
