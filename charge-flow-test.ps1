$chargeAudio=[WhiteHawk.Motion].GetMethod('ChargePcm',[Reflection.BindingFlags]'Static,NonPublic')
$chargeBytes=0
$chargeAim=[Godot.Vector2]::new(700,-95)
$chargeAll=[System.Collections.Generic.List[Godot.Vector2]]::new()
$chargeAll.Add([Godot.Vector2]::new(1020,-140))
$chargeAll.Add($chargeAim)
foreach($chargeId in 8,24,45,64){
 Assert-HawkTest ([WhiteHawk.Motion]::IsCharge($chargeId)) "charge $chargeId"
 $chargeHits=@{8=1;24=1;45=2;64=4}[$chargeId]
 foreach($chargeBeat in -2..($chargeHits-1)){
  foreach($plateTone in $(if($chargeBeat -lt 0){$false}else{$false;$true})){
   $chargeData=$chargeAudio.Invoke($null,@($chargeId,$chargeBeat,$plateTone))
   Assert-HawkTest ($chargeData.Length -gt 800) "voice $chargeId/$chargeBeat"
   $chargeBytes+=$chargeData.Length
  }
  if($chargeBeat -lt 0){continue}
  if($chargeId -lt 45){
   Assert-HawkTest (([WhiteHawk.Motion]::ChargeSweep($chargeId,-1,1,-1) -lt 1) -and ([WhiteHawk.Motion]::ChargeSweep($chargeId,0,1,0) -eq 1)) 'impact lock'
  }else{
   $contactTip=[WhiteHawk.Motion]::CavalryTip($chargeId,$chargeAim,$chargeAll,$chargeBeat,1,0)
   $expectedTip=if($chargeId -eq 45 -and $chargeBeat -eq 1){1020}else{700}
   Assert-HawkTest ($contactTip.X -eq $expectedTip -and [WhiteHawk.Motion]::CavalryPass($chargeId,$chargeBeat) -eq $chargeBeat) "contact $chargeId/$chargeBeat"
  }
 }
}
"PASS charge formation, reverse sweep, four lanes and $chargeBytes bytes of PCM"
