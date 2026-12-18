$choiceIds=4,23,43,44,59,63,73,75,82,84,87
$choiceFrames=0
$choiceVoices=0
$choiceBytes=0
foreach($choiceId in 0..91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsChoice($choiceId) -eq ($choiceId -in $choiceIds)) "choice dispatch $choiceId"
 if($choiceId -notin $choiceIds){continue}
 Assert-HawkTest ([WhiteHawk.Motion]::IsScene($choiceId) -and ![WhiteHawk.Motion]::IsEmber($choiceId) -and ![WhiteHawk.Motion]::IsGuard($choiceId)) 'one scene clock'
 foreach($cue in -2,-1){
  $tone=[WhiteHawk.Motion]::ChoicePcm($choiceId,$cue)
  Assert-HawkTest ($tone.Length -gt 800) "choice audio $choiceId/$cue"
  if($cue -eq -1){Assert-HawkTest ($tone.Length -eq 64*[WhiteHawk.Motion]::ChoiceLeadMs($choiceId)) "choice lead $choiceId"}
  $choiceBytes+=$tone.Length;$choiceVoices++
 }
 foreach($tick in -50..58){
  $wind=if($tick -lt 0){1+$tick/50}else{1}
  $age=$tick/100
  $frame=[WhiteHawk.Motion]::ChoicePose($choiceId,$wind,$age)
  Assert-HawkTest ($frame -in 0..17) "choice frame $choiceId"
  if($choiceId -le 63){
   $pos=[WhiteHawk.Motion]::RelicFocus($choiceId,$wind,$age)
   $a=[WhiteHawk.Motion]::RelicOpacity($wind,$age)
   Assert-HawkTest ($pos.IsFinite()) "relic scene $choiceId"
  }else{
   $a=[WhiteHawk.Motion]::CrownOpacity($wind,$age)
   Assert-HawkTest ([WhiteHawk.Motion]::CrownKnightFrame($wind,$age) -in 156..158) 'rider atlas'
  }
  Assert-HawkTest ($a -ge 0 -and $a -le 1 -and ($tick -ne 58 -or $a -lt 0.001)) 'choice fade'
  $choiceFrames++
 }
}
foreach($cue in 0..5){
 $tone=[WhiteHawk.Motion]::ChoicePcm(-1,$cue)
 Assert-HawkTest ($tone.Length -gt 800) "choice response $cue"
 $choiceBytes+=$tone.Length;$choiceVoices++
 foreach($lane in 0..2){
  $p0=[WhiteHawk.Motion]::ChoicePoint($cue,$lane,0)
  $p1=[WhiteHawk.Motion]::ChoicePoint($cue,$lane,0.35)
  Assert-HawkTest ($p0.IsFinite() -and $p1.IsFinite() -and $p1.Y -lt 0) 'choice path'
  if($cue -eq 0){Assert-HawkTest ($p1.Y -lt $p0.Y) 'to top'}
  if($cue -ge 3){Assert-HawkTest ($p1.Y -gt $p0.Y) 'to hand'}
 }
}
Assert-HawkTest ([WhiteHawk.Motion]::ChoiceTransfer($false,$false) -eq 3 -and [WhiteHawk.Motion]::ChoiceTransfer($true,$false) -eq 4 -and [WhiteHawk.Motion]::ChoiceTransfer($false,$true) -eq 5) 'ordinary, waived and retained'
"PASS choice $choiceFrames frames, 6 result paths and $choiceVoices voices ($choiceBytes bytes)"
