& {
 $m=[WhiteHawk.Motion];$p=[Godot.Vector2]::new(615,0)
 foreach($from in 140,410,710){
  $start=[Godot.Vector2]::new($from,0)
  foreach($entry in .67,.72,.82,.90,.99,1){
   $v=$m::VanguardFoot(0,$false,$start,$start,$p,$entry,0)
   Assert-HawkTest ([Math]::Abs($v.X-$p.X) -lt .02) "boot must settle before high guard at $entry (X=$($v.X))"
  }
 }
 $lane=$m.Assembly.GetType('WhiteHawk.WindStage').GetMethod('Overhead',40)
 foreach($k in 0,18,31){
  foreach($team in 49,3200,1,128,3){
   Assert-HawkTest ($lane.Invoke($null,@($k,$team,$false,$false,$false))) "duo enemy pursuit lane $k $team"
  }
  foreach($case in @(@(0,$false,$false,$false),@(1,$false,$true,$false),@(49,$true,$false,$false),@(49,$false,$false,$true))){
   Assert-HawkTest (!$lane.Invoke($null,(@($k)+$case))) "do not take queue, council, solo or old lane $k"
  }
 }
 Assert-HawkTest (!$lane.Invoke($null,@(32,49,$false,$false,$false))) 'dedicated sword wind stage'
 foreach($age in .09,.11,.14){
  Assert-HawkTest ($m::VanguardStepPose(0,$false,0,$age,1,0,$true) -eq 23) 'low finish before return'
 }
 foreach($rising in $true,$false){
  $sign=if($rising){-1}else{1}
  foreach($time in .00,.01,.025,.052,.089,.097){
   $free=$m::PursuitRelease($time,$false,$rising)*$sign
   $stopped=$m::PursuitRelease($time,$true,$rising)*$sign
   Assert-HawkTest ($free -ge 0 -and $free -le 1 -and $stopped -le 0 -and $stopped -ge -.2) 'shield pushes back'
   if($time -lt .012){Assert-HawkTest ($free -eq 0 -and $stopped -eq 0) 'no movement on contact'}
  }
 }
 foreach($pose in 19,20,21,22,23,25,26){
  Assert-HawkTest ($m::PursuitBrace($pose,1,1) -eq 0) 'station restored'
 }
 'PASS pursuit display scope, early plant and weighted low finish'
}
