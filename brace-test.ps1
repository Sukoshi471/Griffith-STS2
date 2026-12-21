& {
 $m=[WhiteHawk.Motion];$probe=$m.GetMethod('PursuitReturn')
 $count=0;$errors=0
 foreach($kind in 'stop','riseStop','rise'){
  $up=$kind -ne 'stop';$metal=$kind -ne 'rise'
  foreach($fps in 30,60,120){
   foreach($tempo in .7,.86,1.35){
    foreach($shift in 0..39){
     $got=@();$prev=-1
     for($f=0;$f -lt 70;$f++){
       $a=($f+$shift*.025)*$tempo/$fps
       if($a -ge .382){break}
       $time=$m::GreatswordTime($a,$metal)
       $p=[math]::Clamp(($a-.222)/.16,0.0,1.0)
       $ret=$p*$p*(3-2*$p)
       if($probe){$cel=$m::PursuitReturn(-269.03735,$true,$true,$up,$metal,$time,$ret)}
       else{$cel=$m::RecoveryCel(22,$true,$true,$up,$metal,$time,$ret)}
       if($cel -ge 0 -and $cel -ne $prev){$got+=$cel}
       $prev=$cel
     }
     $expect=if($metal){'1,2,3'}else{'2,3'}
     if(($got -join ',') -ne $expect){
      if($shift -eq 0 -and $fps -eq 60 -and $tempo -eq .86){"FAIL $kind high target $fps fps got [$got] expected $expect"}
      $errors++
     }
     $count++
    }
   }
  }
 }
 if($errors){throw "$errors of $count high target chains pass through low guard or jump to shoulder"}
 $preserved=0
 foreach($y in -350,-300,-283,-282,-269,-246,-245,-220,-194,-135){
  foreach($up in $false,$true){foreach($stopped in $false,$true){foreach($live in $false,$true){foreach($last in $false,$true){
   foreach($t in .044,.096,.11,.18,.198,.23,.28,.32){foreach($back in 0,.44,.8,.91){
    $v=$m::PursuitReturn($y,$live,$last,$up,$stopped,$t,$back)
    $old=$m::RecoveryCel($m::GutsContactPose($y),$live,$last,$up,$stopped,$t,$back)
    if($y -ge -282 -and $y -le -246 -and $live -and $last -and $back -lt .8 -and ($stopped -or $up)){continue}
    if($v -ne $old){throw "unrelated route changed y=$y up=$up stop=$stopped live=$live last=$last"}
    $preserved++
   }}
  }}}}
 }
 "PASS $count terminal samples at 30/60/120, $preserved preserved cases including death/miss, next beat, low guard, height 21, ordinary downward break"
}
