# Exercise actual rendering helpers with the same assembly loaded by validate.ps1.
foreach($bend in -32,0,19){
 foreach($phase in 0,.25,.5,.75,1){
  $broadest=0
  foreach($i in 0..100){
   $span=[WhiteHawk.Motion]::EdgeBand(($i/100.0),$bend,10,$phase)
   Assert-HawkTest ($span.X -lt 0 -and $span.Y -gt 0) "etched edge winding $bend/$i"
   $broadest=[Math]::Max([double]$broadest,($span.Y-$span.X))
   if($i -in 0,100){Assert-HawkTest ($span.Y-$span.X -lt .12) "nib taper $i"}
  }
  Assert-HawkTest ($broadest -gt 11 -and $broadest -lt 22) "metal width $bend/$phase"
 }
}
foreach($beast in $true,$false){
 $prev=[WhiteHawk.Motion]::SignalTravel($beast,0)
 foreach($i in 1..50){
  $point=[WhiteHawk.Motion]::SignalTravel($beast,($i/50.0))
  Assert-HawkTest ($point.X -gt $prev.X -and $point.Y -lt $prev.Y) "signal departs upwards $i"
  $prev=$point
 }
 Assert-HawkTest ($point -eq [WhiteHawk.Motion]::SignalTravel($beast,2)) 'signal endpoint'
}
foreach($moved in -1..5){
 foreach($armed in -1..5){
  $marks=[WhiteHawk.Motion]::MusterMarks($moved,$armed)
  Assert-HawkTest ($marks -eq [Math]::Max(0,[Math]::Min(3,[Math]::Min($armed,$moved)))) 'markers cannot predict unarmed cards'
 }
}
Assert-HawkTest ([WhiteHawk.Motion]::TrapOpacity(-.1) -eq 0 -and [WhiteHawk.Motion]::TrapOpacity(.1) -eq 1 -and [WhiteHawk.Motion]::TrapOpacity(.451) -eq 0) 'ambush transient'
$omenCode=Get-Content -LiteralPath ./OmenFlow.cs -Raw
Assert-HawkTest ($omenCode.Contains('coveredWing<0&&clock-fifthAt') -and $omenCode.Contains('m.clock-m.coveredWing') -and $omenCode -notmatch '(PlayerCmd|CardPileCmd|CreatureCmd|Task.Delay|GainEnergy)') 'modal freeze has no gameplay commands'
Write-Output "PASS metal taper, signal path, ambush marks, modal wing guard"
foreach($joined in -.01,0,.05,.14,.20,.27,.28,.8){
 $limit=[WhiteHawk.Motion]::QueuedReturnEnd($joined)
 Assert-HawkTest ($limit -ge .2 -and $limit -lt .281) "foil end $joined"
 $prevPhase=-1
 foreach($tick in 0..70){
  $age=$tick*.004
  $phase=[WhiteHawk.Motion]::QueuedReturn($age,$joined)
  Assert-HawkTest ($phase -ge $prevPhase -and $phase-$prevPhase -le $(if($tick -eq 0){1.01}else{.0057})) 'queued handoff cannot jump'
  if($joined -lt 0 -or $age -le $joined){Assert-HawkTest ([Math]::Abs($phase-$age) -lt .00001) 'uninterrupted hold'}
  $prevPhase=$phase
 }
 $final=[WhiteHawk.Motion]::QueuedReturn($limit,$joined)
 Assert-HawkTest ([Math]::Abs($final-.28) -lt .00001) 'no missing return frame'
}
foreach($id in 17,21,50,54){
 $center=[WhiteHawk.Motion]::ProofCenter($id)
 foreach($i in 0..32){
  foreach($age in -.01,0,.13,.29,.45,.53){
   $edge=[WhiteHawk.Motion]::ProofRange($id,($i/32.0),1,$age)
   Assert-HawkTest ($edge.Y -ge $edge.X-.0001 -and $center.Y+$edge.Y -lt -348) "ink space $id"
   if($age -eq .53){Assert-HawkTest ($edge.Y-$edge.X -lt .001) "close cut $id"}
  }
 }
}
Write-Output 'PASS 568 queued handoff times, 792 cutaway boundaries'
& {
 $m=[WhiteHawk.Motion]
 $pin=[Godot.Vector2]::new(800,-120)
 foreach($side in -1,1){
  $hold=[Godot.Vector2]::new(800+50*$side,-399)
  foreach($j in 0,1,2){
   foreach($k in 0..16){
    $f=$k/16.0
    $airEnd=$m::WireEnd($pin,$side,$j,$f,0,$false,$false)
    foreach($slice in 0..16){
     $air=$m::Filament($hold,$airEnd,$side,$j,$slice/16.0,$f,0)
     Assert-HawkTest (($air.X-$pin.X)*$side -ge 49 -and $air.Y -lt $pin.Y-50) "wire clears target until hit $j/$k/$slice"
    }
    $tip=$m::WireEnd($pin,$side,0,1,0,$true,$false)
    $kick=$m::WireEnd($pin,$side,$j,1,.1,$true,$true)
    Assert-HawkTest ($tip -eq $pin -and $kick.Y -lt $pin.Y-70) "contact versus ricochet $j/$k"
    $origin=$m::Filament($hold,$pin,$side,$j,0,$f,0)
    $impact=$m::Filament($hold,$pin,$side,$j,1,$f,0)
    $apex=$m::Filament($hold,$pin,$side,$j,.5,$f,.4)
    Assert-HawkTest ($origin -eq $hold -and $impact -eq $pin -and ($apex.X-800)*$side -gt 68) "night ambush grip and catch $j/$k"
   }
  }
 }
 foreach($id in 18,36,38,39){
  $box=$m::HillFrame($id)
  Assert-HawkTest ($box.Y+120 -lt -330 -and $box.W -gt .24 -and $box.W -lt .60) "skyline clears the company $id"
 }
 'PASS night ambush grip, blade travel and canopy framing'
}
# Numeric check of the actual printed silhouettes. Server-side
# triangulation is only available in the game and is rechecked by recording.
function Measure-EdgeTurn($p,$q,$r) {
 return ($q.X-$p.X)*($r.Y-$p.Y)-($q.Y-$p.Y)*($r.X-$p.X)
}
$piecesChecked=0
foreach($member in [WhiteHawk.Motion].GetFields([Reflection.BindingFlags]'NonPublic,Static')){
 if($member.FieldType.Name -notin 'RelicPiece','RelicPiece[]'){continue}
 foreach($piece in $member.GetValue($null)){
  $line=$piece.shape
  Assert-HawkTest ($line.Length -ge 3) "outline $($member.Name)"
  $piecesChecked++
  for($i=0;$i -lt $line.Length;$i++){
   $a=$line[$i];$b=$line[($i+1)%$line.Length]
   for($j=$i+2;$j -lt $line.Length;$j++){
    if(($j+1)%$line.Length -eq $i){continue}
    $c=$line[$j];$d=$line[($j+1)%$line.Length]
    if((Measure-EdgeTurn $a $b $c)*(Measure-EdgeTurn $a $b $d) -lt 0){
     Assert-HawkTest ((Measure-EdgeTurn $c $d $a)*(Measure-EdgeTurn $c $d $b) -ge 0) "crossed outline $($member.Name) $($piece.key) edges $i and $j"
    }
   }
  }
 }
}
Assert-HawkTest ($piecesChecked -gt 10) 'discover all proof silhouettes'
"PASS $piecesChecked registered cuts without crossed edges"
foreach($direction in -1,1){
 foreach($phase in 0,.5,.7,.8,.95,1){
  $aim=[Godot.Vector2]::new(886,-63)
  $pre=[WhiteHawk.Motion]::SkirmishPin($aim,$direction,$phase,-1)
  Assert-HawkTest ($pre.X -lt $aim.X-90) "no flank contact before damage $phase"
 }
}
'PASS lancer trail respects the front edge before confirmation'
foreach($i in 8,24){
 foreach($tick in 1..13){
  $v=[WhiteHawk.Motion]::LanceTravel($i,0,1,$tick/100.0,$true)
  Assert-HawkTest ($v -lt 1 -and $v -gt .90) "deflected charge $i/$tick"
 }
 Assert-HawkTest ([WhiteHawk.Motion]::LanceTravel($i,0,1,0,$true) -eq 1) 'contact position'
}
Assert-HawkTest ([WhiteHawk.Motion]::EnemySpan(5,2) -lt [WhiteHawk.Motion]::EnemySpan(3,2)) 'lash shorter than roar'
'PASS shield rebound and enemy receipt envelope'
foreach($turn in 0..5){
 $count=[WhiteHawk.Motion]::Stitches($turn)
 Assert-HawkTest ($count -eq @(3,3,2,1,0,0)[$turn]) "Council clock $turn"
}
'PASS three stitches follow the actual Council turn, not wall time'
Assert-HawkTest ([WhiteHawk.Motion]::HeavyBounce(0,7,0) -eq 0) 'preserve contact'
Assert-HawkTest ([WhiteHawk.Motion]::HeavyBounce(.14,7,0) -eq 1) 'full deflection'
Assert-HawkTest ([WhiteHawk.Motion]::HeavyBounce(.14,4,3) -eq 0) 'partial block follows through'
'PASS heavy swing recoil only on zero health loss and real block'
foreach($move in 1,2){
 $at=[WhiteHawk.Motion]::SupplyPoint(0,.31)
 $mark=[WhiteHawk.Motion]::BeastPin($at,$move,$false)
 $stop=[WhiteHawk.Motion]::BeastPin($at,$move,$true)
 Assert-HawkTest ($stop.X -ge $at.X+50 -and $stop.X -gt $mark.X) 'stopped at rim'
 Assert-HawkTest (($move -eq 1) -eq ($mark.Y -eq -21)) 'heel or shoulder'
}
'PASS Zodd ground and air receivers'
$from=[WhiteHawk.Motion]::SupplyPoint(0,.31)
$to=[WhiteHawk.Motion]::SupplyPoint(1,0)
foreach($stroke in 0..5){
 foreach($i in 0..100){
  $age=$i/100
  $last=[WhiteHawk.Motion]::LashLength($age)
  $u=[WhiteHawk.Motion]::LashPoint($from,$to,$stroke,$last,$age)
  Assert-HawkTest ($u.IsFinite() -and $last -ge 0 -and $last -le 1) 'continuous withdrawal'
  if($i -eq 0){Assert-HawkTest ($u.DistanceTo($to) -lt .01) 'start on recipient'}
  if($i -eq 100){Assert-HawkTest ($u.DistanceTo($from) -lt .01) 'return to hand'}
 }
}
'PASS 606 lash endpoints and recovery fractions'
$center=[WhiteHawk.Motion]::SupplyPoint(1,0)
$rim=[WhiteHawk.Motion]::HeavySurface($center,6,0)
Assert-HawkTest ($rim.X -lt $center.X-70 -and $rim.X -gt $center.X-102) 'blade stops on leading side of full block'
Assert-HawkTest ([WhiteHawk.Motion]::HeavySurface($center,2,2).DistanceTo($center) -lt .001) 'no deflection on health loss'
'PASS heavy shield surface distinct from actual wound'
foreach($mask in 0,1,2,3,7,128,896){
 Assert-HawkTest ([WhiteHawk.Motion]::ReturningCaptain($mask,$false) -eq (($mask -band 1) -gt 0)) 'return only actual recipient'
 Assert-HawkTest (![WhiteHawk.Motion]::ReturningCaptain($mask,$true)) 'no human portrait in armor'
}
'PASS no Guts portrait for reserves, Zodd or armor'
