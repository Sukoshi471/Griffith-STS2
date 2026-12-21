& {
 $m=[WhiteHawk.Motion]
 $poses=[Collections.Generic.HashSet[int]]::new()
 Assert-HawkTest ($null -ne $m.GetMethod('RankGuard')) 'ranked sword preparation must preserve the move family'
 foreach($key in [WhiteHawk.Duel]::All.Key){
  $p=$m::RankGuard($key)
  $null=$poses.Add($p)
  foreach($y in -390,-209,-80,-35){
   $base=$m::RapierRoot($p)
   $edge=$m::ClawReadyPoint($p,$y,1)
   Assert-HawkTest ($edge.X -le 134 -and $edge.Y -lt $base.Y -and [Math]::Abs($edge.DistanceTo($base)-209) -lt .002) "rank clearance $key $y"
  }
 }
 Assert-HawkTest ($poses.Count -ge 4) 'identical high guards on all 12 moves'
 $n=0
 foreach($i in 0,1){
  foreach($height in -175,-145,-105,-80,-55){
   $goal=[Godot.Vector2]::new(850,$height)
   foreach($fps in 30,45,60,120){
    $duration=@(.120,.188)[$i]
    $frames=[Math]::Max(2,[Math]::Ceiling($fps*$duration))
    $prev=$null
    foreach($k in 0..$frames){
     $u=$k/$frames
     $a=$m::SilverPass($goal,$i,$u)
     $tip=$a.Item3
     $hand=$a.Item2+$m::RapierRoot($a.Item1)
     Assert-HawkTest ($tip.IsFinite() -and $tip.X -le $goal.X-11.99 -and $tip.Y -le -2 -and [Math]::Abs($tip.DistanceTo($hand)-209) -lt .01) "unconfirmed sword $height $k $i"
     Assert-HawkTest ($a.Item2.Y -eq 0) 'no floating between contacts'
     if($null -ne $prev){ Assert-HawkTest ($prev.DistanceTo($tip) -le 120) "interbeat teleport $fps $height $i $k" }
     if($k -eq $frames){
      $end=$goal+[Godot.Vector2]::new(0,@(-28,23)[$i])
      Assert-HawkTest ($end.DistanceTo($tip) -le 13) "approach line $height $i"
     }
     $prev=$tip;$n++
    }
   }
  }
 }
 Assert-HawkTest ($m::GlintFrame(-.01,$false) -eq -1 -and $m::GlintFrame(.22,$true) -eq -1) 'contact tail must vanish'
 "PASS 12 sword guards, $($poses.Count) silhouettes, $n fixed-length samples, 30/45/60/120 fps"
}
