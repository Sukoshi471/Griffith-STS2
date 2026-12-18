$handGroups=@{
 Sword=0,3,11,28,29,30,31,32,35,37,68,89
 Heavy=14,58,76
 Guard=1,2,7,10,13,20,34,49
 Siege=19,46,48,57,83,91
 Raid=6,12,33,66,71,74
 Charge=8,24,45,64
 Ember=38,40,41,60,61,70,90
 Choice=4,23,43,44,59,63,73,75,82,84,87
 Bond=5,9,15,17,22,25,42,47,62,67,69
 March=16,18,21,36,39,65,72,85,88
 Crest=50,51,52,53,54,55,56,77,78,79,80,81,86
 Eclipse=26,27
}
$gestureRows=foreach($itemCard in ($x.CardPool.AllCards|Sort-Object Key)){
 $cardKey=$itemCard.Key
 $gestureName=[WhiteHawk.Motion]::HandRoute($cardKey).ToString()
 Assert-HawkTest ($cardKey -in $handGroups[$gestureName]) "route $cardKey"
 Assert-HawkTest ([WhiteHawk.Motion]::IsScene($cardKey) -eq ($gestureName -in 'March','Bond','Crest','Choice','Ember')) "shared play $cardKey"
 Assert-HawkTest (($itemCard.Rarity -eq 'Token') -eq ($gestureName -eq 'Eclipse')) "event-only $cardKey"
 $gestureTarget=if($gestureName -eq 'Eclipse'){'EventOption'}else{$itemCard.TargetType.ToString()}
 [pscustomobject]@{Id=$cardKey;Card=$itemCard.Label;Mode=$gestureTarget;Gesture=$gestureName}
}
Assert-HawkTest (($gestureRows.Id|Sort-Object -Unique).Count -eq 92) '92 unique cards'
foreach($itemType in 'EventOption','Self','AnyEnemy','AllEnemies'){
 $expectedCount=@{EventOption=2;Self=61;AnyEnemy=26;AllEnemies=3}[$itemType]
 Assert-HawkTest (@($gestureRows|Where-Object Mode -eq $itemType).Count -eq $expectedCount) "target $itemType"
}
$clawVoices=[Collections.Generic.HashSet[string]]::new()
foreach($lookId in 0..4){
 foreach($soundId in 0..2){
  $wav=[WhiteHawk.Motion]::ClawPcm($lookId,$soundId)
  Assert-HawkTest ($wav.Length -eq (86,171,78)[$soundId]*64) 'claw interaction sound'
  $null=$clawVoices.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($wav)))
 }
}
Assert-HawkTest ($clawVoices.Count -eq 15) '15 distinct cues'
foreach($lockMs in 0..340){
 $secs=$lockMs/1000
 Assert-HawkTest ([WhiteHawk.Motion]::ClawFade($secs,.14) -eq 0) 'release fades'
 foreach($segments in 2,3){
  $lastX=-999
  foreach($markId in 0..($segments-1)){
   $mark=[WhiteHawk.Motion]::ClawNotch($segments,$markId,$secs)
   Assert-HawkTest ($mark.IsFinite() -and $mark.X-$lastX -gt 16 -and $mark.Y -gt -40) 'hit markers'
   $lastX=$mark.X
   Assert-HawkTest ([WhiteHawk.Motion]::ClawEcho($markId,$segments) -eq ($segments -eq 3 -and $markId -eq 2)) 'real contact three'
  }
 }
 $opacity=[WhiteHawk.Motion]::ClawLinkOpacity($secs)
 Assert-HawkTest ($opacity -ge 0 -and $opacity -le 1 -and ($lockMs -notin 0,340 -or $opacity -eq 0)) 'recollection fade'
}
foreach($sid in 0,7,12){
 Assert-HawkTest ([WhiteHawk.Motion]::ClawVanguard(($sid -eq 7),($sid -eq 12)) -eq $sid) 'vanguard identity'
 Assert-HawkTest ([WhiteHawk.Motion]::ClawLinkFrame($sid,.1) -eq @{0=22;7=46;12=112}[$sid]) 'echo frame'
}
foreach($stageId in 0..3){
 Assert-HawkTest (![WhiteHawk.Motion]::OwnsClaw(37,$stageId) -and [WhiteHawk.Motion]::OwnsClaw(31,$stageId) -eq ($stageId -eq 3)) 'do not consume a new drag'
}
'PASS claw 92 routes, 26 targeted, 3 AoE, 61 self, 2 event, 15 sounds and 1705 notches'
