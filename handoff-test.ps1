& {
 $m=[WhiteHawk.Motion]
 Assert-HawkTest (!$m::FoilExpired(2,90,$true) -and $m::FoilExpired(2,90,$false) -and $m::FoilExpired(3,1.7,$true)) 'drag ownership'
 $start=[Godot.Vector2]::new(740,-56)
 foreach($delay in 0,.05,.15,.35,1){
  $prev=$m::FoilRecovery($delay,-1)
  Assert-HawkTest ($prev -eq $m::FoilRecovery($delay,0)) 'continuous command return'
  foreach($i in 0..280){
   $t=$i/1000
   $u=$m::FoilRecovery(($delay+$t),$t)
   Assert-HawkTest ($u -ge $prev -and $u -le 1) 'monotone retreat'
   $prev=$u
  }
  Assert-HawkTest ($m::FoilHome($start,$prev).Length() -lt .01) 'retreat reaches origin'
 }
 foreach($locked in $true,$false){
  $prev=1000
  foreach($i in 0..100){
   $p=$m::FoilCancelPoint([Godot.Vector2]::Zero,[Godot.Vector2]::new(209,0),($i/100),$locked)
   Assert-HawkTest ($p.X -le $prev -and $p.X -ge 0) 'reverse glint'
   $prev=$p.X
  }
 }
 foreach($first in .1,.2,.29,.4,.52){
  Assert-HawkTest ($m::FoilTransfer($first,$first) -eq 1 -and $m::FoilTransfer(0,$first) -eq 0) 'follow up'
 }
 'PASS handoff 1405 return samples, locked and loose cancellation, drag and next attack'
}
