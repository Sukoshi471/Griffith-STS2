& {
 $motion=[WhiteHawk.Motion]
 foreach($distance in 430,710,1050,1467){
   foreach($height in -137,-208,-212,-242,-298){
    $plant=$motion::FoilPlant(0,[Godot.Vector2]::new($distance,$height),0)
    $last=-1
    for($msec=91;$msec -le 170;$msec++){
     $clock=$msec*.001
     $foot=$motion::FoilWithdraw($plant,$clock,.1914)
     if($foot.X -le 42){continue}
     $original=if($foot.X -lt 255){13}elseif($msec -lt 120){11}else{12}
     $pose=if($motion.GetMethod('WingLift')){$motion::WingLift($original,$clock,$foot.X,267)}else{$original}
     $tip=if($pose -in 10,13){$motion::WingReturnPoint($pose,$height,$clock)}else{$motion::RapierTip($pose)}
     Assert-HawkTest ($tip.Y -le $last+1) "premature drop x=$distance y=$height ms=$msec pose=$pose last=$last now=$($tip.Y)"
     Assert-HawkTest ($tip.X+$foot.X -lt $distance) "second apparent thrust $distance $height $msec"
     $last=$tip.Y
    }
   }
 }
 'PASS return line for 20 target positions, no second thrust while retreating'
 Assert-HawkTest ($motion.GetMethod('LoadedStep') -ne $null) 'shoulder drop 26 to 18, missing bridge from 20 to 21'
 foreach($fps in 30,60,120){
  foreach($speed in .7,.86,1.35){
   $step=$speed/($fps*$motion::BandWindup(0))
   foreach($offset in 0..99){
    $seen=0
    for($e=$step*$offset/100.0;$e -lt 1;$e+=$step){
     $n=$motion::LoadedStep($e,-.001,0)
     if($n -eq 0){$seen=$seen -bor 1}
     if($n -eq 1){$seen=$seen -bor 2}
    }
    Assert-HawkTest ($seen -eq 3) "missing step or apex $fps / $speed / $offset"
   }
  }
 }
 foreach($e in .18,.78){
   Assert-HawkTest ($motion::LoadedStep($e,0,0) -eq -1 -and $motion::LoadedStep($e,-.06,1) -eq -1) 'real contact and second swing keep their own pictures'
 }
 Assert-HawkTest ($motion::LoadedStep(.999,-.001,0) -eq -1) 'do not hide the held pose'
 'PASS 900 shoulder and apex exposure sequences'
 foreach($a in .107,.113,.124,.137,.154){
  $r=$motion::GreatswordLean(1,$a,0,$false,$true)
  if($motion.GetMethod('LowFinishTilt')){$r=$motion::LowFinishTilt(23,$r)}
  $y=(187.5*[Math]::Sin($r)-8*[Math]::Cos($r))*339/370
  Assert-HawkTest ($y -le 0) "low steel penetrates the floor $y at $a"
 }
 Assert-HawkTest ($motion::LowFinishTilt(22,.092) -eq [single]0.092) 'unchanged impact drawing'
 foreach($t in .056,.073,.085,.109,.137){
  foreach($pose in 10,13){
   $pt=$motion::WingReturnPoint($pose,-168,$t)
   $cup=$motion::RapierRoot($pose)
   Assert-HawkTest ([Math]::Abs($pt.DistanceTo($cup)-209) -lt .02) "constant foil length $pose"
   if($t -lt .137){Assert-HawkTest ($pt.Y -gt $motion::ClawReadyPoint($pose,-168,1).Y) 'no premature high lift'}
  }
 }
 Assert-HawkTest ($null -ne $motion.GetMethod('RecoveryCel')) '23 -> 19 has no intermediate lifting poses'
 foreach($blocked in $false,$true){
  $first=if($blocked){.097}else{.153}
  foreach($fps in 30,60,120,144){
   foreach($tempo in .70,.86,1.35){
    $phases=if($fps -eq 30 -and $tempo -eq 1.35){0..99|ForEach-Object {$_/100.0}}else{0,.2,.4,.6,.8,.29}
    foreach($offset in $phases){
     $prior=-1;$seen=@()
     for($i=0;$i -lt 128;$i++){
      $age=($i+$offset)*$tempo/$fps
      if($age -ge .382){break}
      $x=[Math]::Clamp(($age-.222)/.16,0.0,1.0)
      $back=$x*$x*(3-2*$x)
      $t=$motion::GreatswordTime($age,$blocked)
      $cel=$motion::RecoveryCel(22,$true,$true,$false,$blocked,$t,$back)
      if($t -lt $first-.0001 -or $back -ge .8001){Assert-HawkTest ($cel -eq -1) "early/late $age"}
      if($cel -ge 0){
       Assert-HawkTest ($cel -ge $prior -and $cel -lt 4) "pose order $prior -> $cel"
       if($cel -ne $prior){$seen+=$cel}
       $prior=$cel
      }
     }
     Assert-HawkTest (($seen -join ',') -eq '0,1,2,3') "missing recovery $fps $tempo $offset [$seen]"
    }
   }
  }
 }
 foreach($v in @(@(21,$true,$true,$false),@(22,$false,$true,$false),@(22,$true,$false,$false),@(22,$true,$true,$true))){
  Assert-HawkTest ($motion::RecoveryCel($v[0],$v[1],$v[2],$v[3],$false,.21,0) -eq -1) 'never intercept high strikes, misses, intermediate strokes, rising cuts'
 }
 Assert-HawkTest ($motion::RecoveryCel(22,$true,$true,$false,$false,.128,0) -eq -1) 'low hold on flesh'
 Assert-HawkTest ($motion::RecoveryCel(22,$true,$true,$false,$true,.128,0) -eq 0) 'rigid guard rebounds before floor'
 $fly=$motion.Assembly.GetType('WhiteHawk.WindStage').GetMethod('ThinDiscard',40)
 Assert-HawkTest ($null -ne $fly) 'no independent discard control'
 foreach($key in 0,18,31){
   Assert-HawkTest ($fly.Invoke($null,@($key,1,$true,$false))) 'fast Guts chase'
   foreach($bad in @(@(128,$true,$false),@(0,$true,$false),@(1,$false,$false),@(1,$true,$true))){
    Assert-HawkTest (!$fly.Invoke($null,(@($key)+$bad))) 'do not change Zodd, regular speed, missing Guts or council'
   }
 }
 Assert-HawkTest (!$fly.Invoke($null,@(32,49,$true,$false))) 'leave Sword Wind alone'
 foreach($wind in .313,.359,.405,.451){
  Assert-HawkTest ($motion::SweepReturnCel($wind,$true,$true) -eq -1) 'armor keeps its own drawing'
  Assert-HawkTest ($motion::SweepReturnCel($wind,$false,$false) -eq -1) 'no cut in the absence of real targets'
  $actual=$motion::SweepReturnCel($wind,$false,$true)
  Assert-HawkTest ($actual -eq [Math]::Round(($wind-.313)/.046)) 'wind recovery order'
 }
 foreach($age in -.10,.124,.15,.7){Assert-HawkTest ($motion::DeflectionCell($age) -eq -1) 'no guard outside contact window'}
 foreach($i in 0..5){Assert-HawkTest ($motion::DeflectionCell(($i+.5)*.124/6) -eq 3+$i) 'no white disc or duplicate flash'}
 Assert-HawkTest ($motion::DeflectionCredit.Contains('CodeManu')) 'preserve credit'
 $flyMethod=$types.NCardFlyVfx.GetMethod('Create',[type[]]@($types.NCard,$types.PileType,[bool],[string]))
 Assert-HawkTest ($null -ne $flyMethod -and $types.NCardFlyVfx.GetField('_vfx',36).FieldType -eq $types.NCardTrailVfx) 'game discard contract'
 'PASS 332 timed replays, 100 fast phases, guard, release, pose ownership, fast discard scope'
}
