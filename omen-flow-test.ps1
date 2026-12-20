$omenAudio=[Collections.Generic.HashSet[string]]::new()
foreach($cueId in 0..9){
 $samples=[WhiteHawk.Motion]::OmenPcm($cueId)
 $msLen=(1120,1060,1060,358,248,566,566,147,147,311)[$cueId]
 Assert-HawkTest ($samples.Length -eq 64*$msLen -and $samples[-1] -eq 0 -and $samples[-2] -eq 0) "omen audio $cueId"
 $null=$omenAudio.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($samples)))
}
Assert-HawkTest ($omenAudio.Count -eq 10) 'distinct opening cues'
foreach($routeId in 0..2){
 $openingEgg=$x.StartingRelics[0].ToMutable()
 $openingEgg.Fate=$routeId
 foreach($rankValue in 0,2,3,8){
  $openingEgg.Vanguard=$rankValue
  foreach($isStart in $false,$true){
   $grant=$openingEgg.SacrificeEnergy($isStart)
   $expectCue=if($routeId -ne 1){-1}elseif(!$isStart){3}elseif($rankValue -ge 3){2}else{1}
   Assert-HawkTest ([WhiteHawk.Motion]::WingCue($grant,$isStart) -eq $expectCue) 'opening energy and history'
  }
 }
}
Assert-HawkTest ([WhiteHawk.Motion]::WingCue(0,$true) -eq -1) 'blocked energy silent'
$omenFrames=0
foreach($tickId in 0..224){
 $timePoint=$tickId/200
 $aGuard=[WhiteHawk.Motion]::DawnGuardOpacity($timePoint)
 Assert-HawkTest ($aGuard -ge 0 -and $aGuard -le 1 -and ($tickId -notin 0,224 -or $aGuard -eq 0)) 'shield fade'
 foreach($modeFlag in $false,$true){
  $aWing=[WhiteHawk.Motion]::FifthOpacity($timePoint,$modeFlag)
  $endTick=if($modeFlag){210}else{90}
  Assert-HawkTest ($aWing -ge 0 -and $aWing -le 1 -and ($tickId -lt $endTick -or $aWing -eq 0)) 'wing fade'
  foreach($allySlot in -1..2){
   $pin=[WhiteHawk.Motion]::DawnGuardAnchor($timePoint,$allySlot,$modeFlag)
   Assert-HawkTest ($pin.IsFinite() -and $pin.Y -lt 0) 'shield position'
   $omenFrames++
  }
 }
}
foreach($fanSize in 1..5){
 $prevX=-9999
 for($laneId=0;$laneId -lt $fanSize;$laneId++){
  $pin=[WhiteHawk.Motion]::OmenCard($fanSize,$laneId,1,0)
  $dest=[WhiteHawk.Motion]::OmenCard($fanSize,$laneId,1,.42)
  Assert-HawkTest ($pin.X-$prevX -gt 40 -and $dest.X -eq -69 -and [math]::Abs($dest.Y+86) -lt .01) 'fan ordering and chosen card landing'
  $prevX=$pin.X
 }
}
foreach($allySlot in 0..2){
 $homeX=[WhiteHawk.Motion]::FieldPosition($allySlot).X
 Assert-HawkTest ([WhiteHawk.Motion]::RelayPoint($allySlot,1).X -eq $homeX) 'dispatch ends above actual field slot'
}
& {
 $motion=[WhiteHawk.Motion]
 # Real field slots first, wounded recipient last. A new motion must not
 # move the shield below the ground plane or across a neighbouring actor.
 $last=0
 foreach($slot in 0,1,2,-1){
  $latch=$motion::DawnGuardLatch($slot)
  Assert-HawkTest ($latch -gt $last -and $motion::DawnGuardWeight($latch,$slot) -gt .99) "dawn shield arrives $slot"
  $last=$latch
  Assert-HawkTest ($motion::DawnGuardWeight(0,$slot) -eq 0 -and $motion::DawnGuardWeight(1.12,$slot) -eq 0) "dawn shield endpoints $slot"
  Assert-HawkTest (($motion::DawnGuardWeight(.95,$slot) -gt 0) -eq ($slot -eq -1)) "only recipient holds at .95 $slot"
 }
 foreach($mounted in $false,$true){
  foreach($tick in 0..224){
   $time=$tick/200
   $left=-1000
   foreach($slot in 1,-1,0,2){
    $pos=$motion::DawnGuardAnchor($time,$slot,$mounted)
    $height=if($slot -ge 0){54}elseif($mounted){71}else{63}
    Assert-HawkTest ($pos.X-$left -gt 100 -and $pos.Y+$height -lt -12) "dawn flank and health bar $slot $tick"
    if($slot -eq 0){
     # At 1080p the old first shield covered the shin near x=770.
     $nearRim=$pos.X-37
     Assert-HawkTest ($nearRim-$motion::FieldPosition(0).X -gt 100) "dawn front shield clear of leg $tick"
    }
    $left=$pos.X
   }
   $top=$motion::DawnPoleTip($time,$mounted,$true)
   Assert-HawkTest ($top.IsFinite() -and $top.Y -lt -500 -and $top.Y -gt -550) "standard clears rear rank $tick"
  }
 }
 # Inspect the actual source UV topology without creating a Godot renderer.
 $standard=$motion.GetNestedType('DawnStandard',[Reflection.BindingFlags]'NonPublic')
 $flags=[Reflection.BindingFlags]'Static,NonPublic'
 foreach($mesh in @(@('Cloth','Weave',117),@('Profile','Facets',14))){
  $points=$standard.GetField($mesh[0],$flags).GetValue($null)
  $indices=$standard.GetField($mesh[1],$flags).GetValue($null)
  Assert-HawkTest ($indices.Length -eq $mesh[2]*3) "dawn triangle count $($mesh[0])"
  $area=0
  for($j=0;$j -lt $indices.Length;$j+=3){
   $a=$points[$indices[$j]]
   $b=$points[$indices[$j+1]]
   $c=$points[$indices[$j+2]]
   $cross=($b.X-$a.X)*($c.Y-$a.Y)-($b.Y-$a.Y)*($c.X-$a.X)
   Assert-HawkTest ($cross -gt 0) "dawn mesh winding $($mesh[0]) $j"
   $area+=$cross*.5
  }
  if($mesh[0] -eq 'Cloth'){Assert-HawkTest ($area -eq 55736) 'dawn flag coverage'}
 }
 # The old atlas mapping pinched the print and followed the two cut
 # edges of the page. Keep the scallops inboard and at print scale.
 $wings=$motion.GetField('fifthPinions',$flags).GetValue($null)
 Assert-HawkTest ($wings.Length -eq 2) 'paired eclipse wings'
 foreach($wing in $wings){
  $verts=$wing.GetType().GetField('vertices').GetValue($wing)
  $uv=$wing.GetType().GetField('uv').GetValue($wing)
  Assert-HawkTest ($verts.Length -ge 3 -and $verts.Length -eq $uv.Length) 'wing UV count'
  for($j=0;$j -lt $verts.Length;$j++){
   $p=$verts[$j]
   $q=$verts[($j+1)%$verts.Length]
   $z=$uv[$j]
   $dx=[math]::Abs($q.X-$p.X)
   $dy=[math]::Abs($q.Y-$p.Y)
   Assert-HawkTest ($z.X -gt 0 -and $z.X -lt 1 -and $z.Y -gt 0 -and $z.Y -lt 1) "wing in print $j"
   Assert-HawkTest (($dx -gt .01 -or $dy -lt 65) -and ($dy -gt .01 -or $dx -lt 25) -and $dx+$dy -gt 0) "no rectangular cut $j"
   $ex=[math]::Abs(($z.X-$uv[0].X)*1024-($p.X-$verts[0].X))
   $ey=[math]::Abs(($z.Y-$uv[0].Y)*508-($p.Y-$verts[0].Y))
   Assert-HawkTest ($ex -lt .01 -and $ey -lt .01) "undistorted wing $j"
  }
 }
}
"PASS omen $omenFrames shield anchors, 4 arrivals, 131 cloth and shield triangles, 2 wing outlines, 24 route/turn cases, 15 fan positions, 3 relays, 10 sounds"
# First combat after the choice. Check both idle sheets throughout a full bob.
foreach($palmForm in 1,2){
 foreach($tickPalm in 0..128){
  $cheek=[WhiteHawk.Motion]::PalmCheek($palmForm,([Math]::PI*$tickPalm/128))
  $tip=[WhiteHawk.Motion]::PalmLand($cheek)
  Assert-HawkTest ($tip.DistanceTo($cheek) -lt .01) "palm placement $palmForm/$tickPalm"
  $turnPalm=[WhiteHawk.Motion]::PalmAngle($cheek)
  $seamPalm=196-48*[Math]::Cos($turnPalm)
  Assert-HawkTest ($seamPalm+41*[Math]::Sin($turnPalm) -lt 189 -and $seamPalm-61*[Math]::Sin($turnPalm) -lt 189) "sleeve stays convex $palmForm/$tickPalm"
 }
}
foreach($phasePalm in @(@(.1,0),@(.2,1),@(.37,2),@(.475,6),@(.54,3),@(.66,8),@(.75,9),@(.85,10),@(1.04,11),@(1.4,-1))){
 Assert-HawkTest ([WhiteHawk.Motion]::PalmPose($phasePalm[0]) -eq $phasePalm[1]) "rebuke phase $($phasePalm[0])"
}
foreach($gripTest in @(@(0,26,19),@(0,113,113),@(1,27,28),@(3,162,34),@(4,36,37))){
 Assert-HawkTest ([WhiteHawk.Motion]::DawnGrip($gripTest[0],$gripTest[1],1) -eq $gripTest[2] -and [WhiteHawk.Motion]::DawnGrip($gripTest[0],$gripTest[1],0) -eq $gripTest[1]) "brace and reset $($gripTest[0])"
}
foreach($slotTest in 0..2){
 Assert-HawkTest ([WhiteHawk.Motion]::DawnBrace(0,$slotTest) -eq 0 -and [WhiteHawk.Motion]::DawnBrace(.46,$slotTest) -gt .99 -and [WhiteHawk.Motion]::DawnBrace(1.15,$slotTest) -eq 0) "guard arc $slotTest"
}
$palmBand=Get-Content -LiteralPath "$PSScriptRoot/Band.cs" -Raw
$palmClose=$palmBand.IndexOf('Motion.FanClose(me)')
Assert-HawkTest ($palmClose -gt 0 -and $palmBand.IndexOf('if(visit&&Live)Motion.Rebuke') -gt $palmClose -and $palmBand.Contains('firstRound&&TakeRickertVisit()') -and ([regex]::Matches($palmBand,'Motion\.Rebuke\(').Count -eq 1) -and $palmBand.Contains('if(Dark)await Mill(1,ctx)')) 'one secret visit after grid, muster independent of visit'
$palmInk=Get-Content -LiteralPath "$PSScriptRoot/VowArt.cs" -Raw
Assert-HawkTest ([regex]::Matches($palmInk,'PlayWave\("Palm"').Count -eq 1 -and $palmInk -notmatch 'DamageCmd|CreatureCmd|CardPileCmd|Task.Delay') 'single palm cue and no command in paint'
"PASS opening 258 palm and sleeve positions, 10 action samples, 5 grips, 3 guard arcs, rebuke sequencing"
