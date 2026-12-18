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
