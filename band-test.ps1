$bandPcm=[WhiteHawk.Motion].GetMethod('BandPcm',40)
$voices=@{}
foreach($unit in 1..6){
 foreach($pledged in $true,$false){
  $pcm=$bandPcm.Invoke($null,@($unit,$pledged))
  $voices[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=$unit
 }
 foreach($slot in 0..1){
  $front=[WhiteHawk.Motion]::BandStation($unit,$slot)
  foreach($other in 1..6){
   $behind=[WhiteHawk.Motion]::BandStation($other,($slot+1))
   Assert-HawkTest (($behind-$front) -ge 110) 'three simultaneous support lanes'
  }
 }
}
Assert-HawkTest ($voices.Count -eq 12) 'distinct oath timbres'
foreach($ms in 0..600){
 $fade=[WhiteHawk.Motion]::OathVisibility($ms/1000)
 Assert-HawkTest ($fade -ge 0 -and $fade -le 1 -and ($ms -lt 590 -or $fade -lt .001)) 'oath fade bounds'
}
foreach($unit in 4..6){
 $poses=foreach($frame in 0..120){[WhiteHawk.Motion]::BandFrame($unit,$frame/120)}
 $start=36+3*($unit-4)
 Assert-HawkTest (((($poses|Sort-Object -Unique) -join ',') -eq (($start..($start+2)) -join ','))) "band $unit registered poses"
}
'PASS 12 band voices, 72 lane pairs, 601 oath opacity samples, 9 original band poses'
$wReady=[WhiteHawk.Motion].GetMethod("WoundReady",40)
foreach($gesture in 1..3){
 foreach($sample in 0..91){
  $pose=$wReady.Invoke($null,@($gesture,[float]0.26,$sample))
  Assert-HawkTest ($pose -in 2,3,5) "wounded order $gesture/$sample"
 }
}
Assert-HawkTest ($wReady.Invoke($null,@(1,[float]0.2,1)) -eq 5 -and $wReady.Invoke($null,@(2,[float]0.12,31)) -eq 3) 'guard and aimed claw'
'PASS 276 wounded hand states and aim profiles'

