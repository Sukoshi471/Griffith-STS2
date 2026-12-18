$crestIds=50,51,52,53,54,55,56,77,78,79,80,81,86
$crestFrames=0
$crestAudio=[Collections.Generic.HashSet[string]]::new()
foreach($crestId in 0..91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsCrest($crestId) -eq ($crestId -in $crestIds)) "crest dispatch $crestId"
 if($crestId -notin $crestIds){continue}
 Assert-HawkTest ([WhiteHawk.Motion]::IsScene($crestId) -and ![WhiteHawk.Motion]::IsMarch($crestId) -and ![WhiteHawk.Motion]::IsBond($crestId)) "crest $crestId hand/commit"
 foreach($cue in -2,-1,0){
  $wave=[WhiteHawk.Motion]::CrestPcm($crestId,$cue)
  $ms=if($cue -eq 0){78}elseif($cue -eq -2){79}elseif($crestId -eq 52){505}else{[WhiteHawk.Motion]::CrestLeadMs($crestId)}
  Assert-HawkTest ($wave.Length -eq $ms*64 -and $wave[-1] -eq 0 -and $wave[-2] -eq 0) "crest voice $crestId/$cue"
  $null=$crestAudio.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($wave)))
 }
 foreach($tick in -50..58){
  $wind=if($tick -lt 0){1+$tick/50}else{1}
  $t=$tick/100
  $frame=[WhiteHawk.Motion]::CrestPose($crestId,$wind,$t)
  Assert-HawkTest ($frame -in 0..17) 'crest atlas pose'
  $a=if($crestId -le 56){[WhiteHawk.Motion]::CommandOpacity($wind,$t)}else{[WhiteHawk.Motion]::LegendOpacity($wind,$t)}
  Assert-HawkTest ($a -ge 0 -and $a -le 1 -and ($tick -notin -50,58 -or $a -lt .001)) 'crest fade'
  $crestFrames++
 }
}
Assert-HawkTest ($crestAudio.Count -eq 39) 'distinct crest PCM'
$loadAngle=[WhiteHawk.Motion]::CommandSwordAngle(1,.10)
$landAngle=[WhiteHawk.Motion]::CommandSwordAngle(1,.21)
Assert-HawkTest ($landAngle-$loadAngle -gt 2.8 -and $landAngle -eq [WhiteHawk.Motion]::CommandSwordAngle(1,.285)) 'sword acceleration and hold'
$crestKeys=[int[]](50,51,52,77)
$crestTimes=[double[]](1,1.1,1.2,1.3)
Assert-HawkTest ([WhiteHawk.Motion]::CrestLane(77,$crestKeys,$crestTimes,1.31) -eq -1) 'coalesce duplicate'
Assert-HawkTest ([WhiteHawk.Motion]::CrestLane(51,$crestKeys,$crestTimes,1.4) -eq 1) 'refresh same power'
Assert-HawkTest ([WhiteHawk.Motion]::CrestLane(80,$crestKeys,$crestTimes,1.4) -eq 0) 'replace oldest'
foreach($lane in 1..3){
 $here=[WhiteHawk.Motion]::CrestPoint($lane,.45)
 $prev=[WhiteHawk.Motion]::CrestPoint(($lane-1),.45)
 Assert-HawkTest ($here.X-$prev.X -gt 52) 'crest spacing'
}
"PASS crest $crestFrames poses, $($crestAudio.Count) PCM, sword and 4 simultaneous powers"
