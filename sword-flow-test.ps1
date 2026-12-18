$moves=@{}
$voices=@{}
$pcm=[WhiteHawk.Motion].GetMethod('SteelPcm',40)
foreach($bladeKey in 0..91){
 if(![WhiteHawk.CrimsonEgg]::Sword($bladeKey)){continue}
 $steps=foreach($phase in 0..6){
  $frame=[WhiteHawk.Motion]::BladeFrame($bladeKey,$phase,0)
  Assert-HawkTest ($frame -in 0..17) "sword frame $bladeKey/$phase"
  $frame
 }
 $moves[$steps -join ',']=$bladeKey
 if($bladeKey -eq 31){continue}
 foreach($plate in $true,$false){
  $samples=$pcm.Invoke($null,@($bladeKey,$plate))
  $voices[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($samples))]=$bladeKey
 }
}
Assert-HawkTest ($moves.Count -eq 12 -and $voices.Count -eq 22) 'sword sequences and sound variants'
$contacts=foreach($beat in 0..2){[WhiteHawk.Motion]::BladeFrame(89,4,$beat)}
Assert-HawkTest (($contacts -join ',') -eq '4,5,7') 'sword three contacts'
Write-Host "PASS sword flow 12 phrases / 22 sounds"
