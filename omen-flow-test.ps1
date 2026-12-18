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
"PASS omen $omenFrames shield anchors, 24 route/turn cases, 15 fan positions, 3 relays, 10 sounds"
