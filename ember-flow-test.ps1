$emberIds=38,40,41,60,61,70,90
$emberVoices=0
$emberFrames=0
$emberBytes=0
foreach($emberId in 0..91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsEmber($emberId) -eq ($emberId -in $emberIds)) "ember dispatch $emberId"
 if($emberId -notin $emberIds){continue}
 foreach($cue in -2..0){
  $sample=[WhiteHawk.Motion]::EmberPcm($emberId,$cue)
  Assert-HawkTest ($sample.Length -gt 800) "ember sound $emberId/$cue"
  if($cue -eq -1){Assert-HawkTest ($sample.Length -eq [WhiteHawk.Motion]::EmberLeadMs($emberId)*64) "ember sync $emberId"}
  $emberVoices++;$emberBytes+=$sample.Length
 }
 foreach($tick in -50..54){
  $wind=if($tick -lt 0){1+$tick/50}else{1}
  $emberAge=$tick/100
  $position=[WhiteHawk.Motion]::EmberFocus($emberId,$wind,$emberAge)
  $pose=[WhiteHawk.Motion]::EmberPose($emberId,$wind,$emberAge)
  Assert-HawkTest ($pose -in 9..17 -and $position.IsFinite() -and $position.Y -lt 0) "ember shape $emberId"
  Assert-HawkTest ([WhiteHawk.Motion]::EmberHighlight($emberId,$emberAge,$true) -eq ($tick -lt 0 -and $emberId -in 40,61,90)) 'preview only'
  $emberFrames++
 }
 foreach($supplied in $true,$false){
  foreach($acted in $true,$false){
   foreach($others in 0..5){
    $expect=($emberId -eq 40 -and $supplied) -or ($emberId -eq 61 -and $acted) -or ($emberId -eq 90 -and $others -ge 3)
    Assert-HawkTest ([WhiteHawk.Motion]::EmberForecast($emberId,$supplied,$acted,$others) -eq $expect) "conditional preview $emberId"
   }
  }
 }
}
foreach($emberKind in -1,-2,-3,53,56,78){
 $sample=[WhiteHawk.Motion]::EmberPcm($emberKind,1)
 Assert-HawkTest ($sample.Length -gt 800) "offering voice $emberKind"
 $emberVoices++;$emberBytes+=$sample.Length
}
foreach($lane in 0..2){
 $here=[WhiteHawk.Motion]::OfferingCenter($lane)
 $there=[WhiteHawk.Motion]::OfferingCenter(($lane+1)%3)
 Assert-HawkTest ($here.DistanceTo($there) -ge 80) 'separate simultaneous triggers'
}
Assert-HawkTest ([WhiteHawk.Motion]::EmberSpark(0,0.5).DistanceTo([WhiteHawk.Motion]::EmberSpark(1,0.5)) -gt 30) 'dual energy'
Assert-HawkTest ([WhiteHawk.Motion]::OfferingOpacity(0.47) -eq 0 -and [WhiteHawk.Motion]::EmberOpacity(1,0.55) -eq 0) 'no lingering signs'
"PASS ember $emberFrames poses, 168 forecasts, 6 trigger signs and $emberVoices sounds ($emberBytes bytes)"
