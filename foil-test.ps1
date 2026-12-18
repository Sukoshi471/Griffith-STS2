& {
 $m=[WhiteHawk.Motion]
 $n=0
 foreach($i in 0..2){
  $offset=@(0,-28,23)[$i]
  foreach($y in -370..-80){
   $p=[Godot.Vector2]::new(555,$y)
   $pose=$m::ClawPose($y,$i)
   $foot=$m::ClawFoot($p,$i)
   $tip=$foot+$m::RapierTip($pose)
   $root=$foot+$m::RapierRoot($pose)
   Assert-HawkTest ($tip.DistanceTo([Godot.Vector2]::new(555,($y+$offset))) -lt .002 -and $foot.Y -ge -106 -and $foot.Y -le 8) "claw tip $i $y"
   $q=$m::FoilBindPoint($root,$tip,.033,1.5707963)
   Assert-HawkTest ([Math]::Abs(($q-$tip).Dot(($tip-$root).Normalized())) -lt .001) 'perpendicular compression'
   $n++
  }
 }
 foreach($i in 0..17){
  $a=$m::RapierRoot($i)
  $b=$m::RapierTip($i)
  foreach($t in 0..20){
   $q=$m::FoilRidge($a,$b,($t*.05))
   Assert-HawkTest ([Math]::Abs($q.DistanceTo($b)+$q.DistanceTo($a)-$a.DistanceTo($b)) -lt .001) 'blade ridge'
  }
 }
 "PASS foil $n claw contacts, compression and 378 ridge samples"
}
