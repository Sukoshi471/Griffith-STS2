$hundred=[MegaCrit.Sts2.Core.Models.ModelDb]::Card[WhiteHawk.MiuraOrder58]()
foreach($energy in 0..15){
 foreach($actions in 0,1,4){
  Assert-HawkTest ($hundred.Repetitions($energy,$actions,0) -eq (2*$energy+[int]($actions -gt 0))) 'uncapped Hundred X'
 }
}
foreach($lead in .12,.166,.22,.265){
 foreach($fps in 30,60,120){
  $previous=-1
  foreach($tick in 0..$fps){
   $v=[WhiteHawk.Motion]::HeavyPhase($tick/$fps,$lead,-1,-1)
   Assert-HawkTest ($v -ge $previous -and $v -lt .4) 'hold for real contact'
   $previous=$v
  }
  foreach($hitIndex in 0,1,2,5,6,30){
   $previous=0
   foreach($tick in 0..$fps){
    $v=[WhiteHawk.Motion]::HeavyPhase(1,$lead,$tick/$fps,$hitIndex)
    Assert-HawkTest ($v -ge $previous -and $v -ge [single].4 -and $v -le 1) 'heavy recovery'
    $previous=$v
   }
  }
 }
}
$heavySamples=[WhiteHawk.Motion].GetMethod('HeavyPcm',40)
$heavyChecks=@{}
foreach($id in 14,58,76){
 $lastVariant=@{14=0;58=2;76=1}[$id]
 foreach($variant in -1..$lastVariant){
  foreach($hard in $true,$false){
   if($hard -and ($variant -lt 0 -or ($id -eq 76 -and $variant -eq 0))){continue}
   $buffer=$heavySamples.Invoke($null,@($id,$variant,$hard))
   $heavyChecks[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($buffer))]=$id
  }
 }
}
Assert-HawkTest ($heavyChecks.Count -eq 14) '14 unique heavy samples'
'PASS heavy order 48 X states, 30/60/120 fps, 14 heavy sound samples'

