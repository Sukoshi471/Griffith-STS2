$hashes=[Collections.Generic.HashSet[string]]::new()
foreach($form in 3..5){
 $moves=[WhiteHawk.Clips]::Bosses[$form-3]
 for($i=0;$i -lt $moves.Length;$i++){
  $impact=[WhiteHawk.Motion]::BossContact($form,$i)*$moves[$i].Seconds
  Assert-HawkTest ($impact -gt .18 -and $impact -lt $moves[$i].Seconds) 'boss timing'
  foreach($k in 0..2){
   $name=[WhiteHawk.Motion]::BossCue($form,$i,$k)
   Assert-HawkTest ($hashes.Add((Get-FileHash "art/FoleyMix/$name.wav").Hash)) $name
  }
 }
}
Assert-HawkTest ($hashes.Count -eq 33) 'boss audio'
$teams=0
foreach($bits in 1..31){
 if([WhiteHawk.Flight]::Count($bits) -gt 3){continue}
 $mask=$bits -shl 7
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Fate=1
 $egg.ResetBattle()
 foreach($id in 7..11){
  $limit=@(6,20,3,2,2)[$id-7]
  Assert-HawkTest (!$egg.War.Record($id,$limit-1,$mask,$true)) 'early reveal'
 }
 $egg.NewTurn()
 foreach($id in 7..11){
  $shown=$egg.War.Record($id,1,$mask,$true)
  Assert-HawkTest ((!!$shown) -eq (!!($mask -band (1 -shl $id)))) 'field reveal'
  if($shown){
   $clip=[WhiteHawk.Clips]::Ascended[$shown-7]
   Assert-HawkTest ($clip.Name.StartsWith([WhiteHawk.Flight]::Names[$id]) -and $clip.Keys.Length -ge 3) 'reveal clip'
  }
 }
 Assert-HawkTest ($egg.War.Forms -eq $mask) 'simultaneous forms'
 $egg.ResetBattle()
 Assert-HawkTest (!$egg.War.Forms) 'reset'
 $teams++
}
Assert-HawkTest ($teams -eq 25) 'all teams'
'PASS 25 apostle teams across turns, reveal clip lookup, 11 boss timings and 33 distinct sounds'
