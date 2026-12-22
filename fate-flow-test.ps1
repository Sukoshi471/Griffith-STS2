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
& {
 $ink=[WhiteHawk.FateInk]
 foreach($p in 0..5){
  $stop=$ink::Duration($p)
  Assert-HawkTest ($stop -gt 0 -and $ink::Exposure($p,0) -eq 0) "page $p starts ungraded"
  $settled=if($p -eq 3){1}else{0}
  foreach($q in @($stop,($stop+0.02),10,90)){
   Assert-HawkTest ([Math]::Abs($ink::Exposure($p,$q)-$settled) -lt .0001) "page $p still at $q"
  }
  $sun=$ink::SunCenter($p)
  Assert-HawkTest ($sun.X -gt 0 -and $sun.X -lt 960 -and $sun.Y -gt 0 -and $sun.Y -lt 540) "sun in source print $p"
  Assert-HawkTest ($ink::Exposure($p,$ink::PreludeBeat($p)) -gt .99) "page $p active on accent"
  foreach($fps in 30,60,120){
   $prev=0.0
   for($i=0;$i -le [Math]::Ceiling($fps*$stop);$i++){
    $a=$ink::Exposure($p,$i/$fps)
    Assert-HawkTest ($a -ge 0 -and $a -le 1 -and [Math]::Abs($a-$prev) -le (11.0/$fps)) "bounded grade $p @ $fps"
    $prev=$a
   }
  }
 }
 foreach($i in 0..11){
  $k=$ink::ShieldBeat($i)
  Assert-HawkTest ([Math]::Abs($k-(.55+.093*$i)) -lt .0001 -and $ink::Exposure(5,$k) -gt .99) "shield lock $i"
 }
 $shader=$ink.GetField('FilmSource',[Reflection.BindingFlags]'NonPublic,Static').GetRawConstantValue()
 # Godot's TIME is case sensitive. "time of first accent" is a comment.
 $code=$shader -replace '(?s)/\*.*?\*/|//[^\r\n]*',''
 Assert-HawkTest ($code -cmatch 'shader_type canvas_item' -and $code -cmatch 'texture\(TEXTURE,UV' -and $code -cnotmatch 'hint_screen_texture|SCREEN_UV|\bTIME\b') 'portrait sampling, own clock, no screen copy'
 # Compare the actual shield calls in the GPU program to the public timing.
 $ticks=[regex]::Matches($code,'shield_facet\(p,time_offset(?:-([0-9.]+))?,vec2\(')
 Assert-HawkTest ($ticks.Count -eq 12 -and $code -cmatch 'time_offset=t-sun_cue\.z;') '12 rendered shield arrivals'
 for($i=0;$i -lt $ticks.Count;$i++){
  $offset=[double]$ticks[$i].Groups[1].Value
  $visible=$ink::PreludeBeat(5)+$offset
  Assert-HawkTest ([Math]::Abs($visible-$ink::ShieldBeat($i)) -lt .0001) "rendered shield $i cue"
 }
 foreach($p in 0..5){
  Assert-HawkTest ($shader.Contains("panel_id==$p")) "actual rendered shader covers $p"
 }
 # Native portrait positioning is tested separately in scene-test.ps1.
 Assert-HawkTest ([MegaCrit.Sts2.Core.Nodes.Events.NEventLayout].GetMethod('SetPortrait').IsPublic) 'event plate hook'
}
'PASS fate 6 page envelopes, 12 shield cues, 5 PCM, 4802 branch fades, 7 layout modes, 30/60/120 Hz choice focus'
& {
 $ink=[WhiteHawk.FateInk]
 Assert-HawkTest ($ink::ChoiceSide('S','S','R') -eq 1 -and $ink::ChoiceSide('R','S','R') -eq -1 -and $ink::ChoiceSide('x','S','R') -eq 0 -and $ink::ChoiceSide('S','S','S') -eq 0) 'option keys and neutral focus'
 $art=$ink.Assembly.GetManifestResourceStream('eclipse-choice.png')
 try{
  $png=[byte[]]::new(24)
  $art.ReadExactly($png,0,24)
  $w=[Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($png,16))
  $h=[Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($png,20))
  Assert-HawkTest ($w -eq 2*$h -and $w -ge 1500) 'wide full plate'
  $art.Position=0
  $hash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($art))
  Assert-HawkTest ($hash -eq (Get-FileHash -LiteralPath "$PSScriptRoot/art/story/eclipse-choice.png").Hash) 'memory plate matches embedded copy'
 }finally{$art.Dispose()}
 "PASS Eclipse branch keys and full embedded memory plate ${w}x$h"
}
& {
 $ink=[WhiteHawk.FateInk]
 foreach($cue in @(@(0,885,261),@(4,926,264))){
  $sun=$ink::SunCenter($cue[0])
  Assert-HawkTest ([Math]::Abs($sun.X*1774/960-$cue[1]) -lt 1.5 -and [Math]::Abs($sun.Y*887/540-$cue[2]) -lt 1.5) "sun registration page $($cue[0])"
 }
 $shader=$ink.GetField('FilmSource',[Reflection.BindingFlags]'NonPublic,Static').GetRawConstantValue()
 Assert-HawkTest ($shader.Contains('result=last_sunset(') -and $shader.Contains('vec2(959.0,614.0)') -and !$shader.Contains('black_wings(') -and !$shader.Contains('left_drop')) 'no legacy accents on the two new event images'
 "PASS eclipse sun and sunset cues"
}
