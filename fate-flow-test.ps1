$fateAudio=[Collections.Generic.HashSet[string]]::new()
foreach($pageId in 1..5){
 $pcm=[WhiteHawk.FateInk]::FatePcm($pageId)
 $len=(760,910,830,2400,2400)[$pageId-1]
 Assert-HawkTest ($pcm.Length -eq $len*64 -and $pcm[-1] -eq 0 -and $pcm[-2] -eq 0) "fate $pageId length/tail"
 $null=$fateAudio.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm)))
 if($pageId -lt 4){
  $beat=[WhiteHawk.FateInk]::PreludeBeat($pageId)
  $sun=[WhiteHawk.FateInk]::SunCenter($pageId)
  Assert-HawkTest ($beat*1000 -lt $len -and $sun.X -gt 0 -and $sun.X -lt 960 -and $sun.Y -lt 90) 'prelude timing'
 }
}
Assert-HawkTest ($fateAudio.Count -eq 5 -and [WhiteHawk.FateInk]::FatePcm(0).Length -eq 0) '5 event sounds, silent stop'
foreach($frameId in 0..2400){
 $ageSec=$frameId/1000
 $leftA=[WhiteHawk.FateInk]::BirthOpacity($ageSec)
 $rightA=[WhiteHawk.FateInk]::DawnOpacity($ageSec)
 Assert-HawkTest ($leftA -ge 0 -and $leftA -le 1 -and $rightA -ge 0 -and $rightA -le 1) 'branch opacity'
 if($frameId -in 0,2400){Assert-HawkTest ($leftA -lt .001 -and $rightA -lt .001) 'transparent endpoints'}
}
foreach($fpsId in 30,60,120){
 $focusValue=0
 foreach($goalId in 1,-1,0){
  foreach($stepId in 1..($fpsId/2)){
   $oldValue=$focusValue
   $focusValue=[WhiteHawk.FateInk]::Fork($focusValue,$goalId,1/$fpsId)
   Assert-HawkTest ([Math]::Abs($focusValue-$oldValue) -le (6.001/$fpsId)) 'focus slew limit'
  }
  Assert-HawkTest ($focusValue -eq $goalId) 'focus restored'
 }
}
$srcSize=[Godot.Vector2]::new(1024,512)
$boxSize=[Godot.Vector2]::new(960,540)
foreach($modeId in 0..6){
 $fitRect=[WhiteHawk.FateInk]::FitPortrait($boxSize,$srcSize,$modeId)
 Assert-HawkTest ($fitRect.Size.IsFinite() -and $fitRect.Size.X -gt 0) 'nonzero portrait'
 if($modeId -eq 5){Assert-HawkTest ($fitRect.Position.Y -eq 30 -and $fitRect.Size.Y -eq 480) 'letterbox'}
 if($modeId -eq 6){Assert-HawkTest ($fitRect.Position.X -eq -60 -and $fitRect.Size.X -eq 1080) 'crop'}
}
Assert-HawkTest ([MegaCrit.Sts2.Core.Nodes.Events.NEventLayout].GetMethod('AddVfxAnchoredToPortrait').IsPublic) 'event anchor'
'PASS fate 5 PCM, 4802 branch fades, 7 layout modes, 30/60/120 Hz choice focus'
