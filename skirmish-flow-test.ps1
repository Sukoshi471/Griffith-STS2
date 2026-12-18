$raidSounds=0
$raidSamples=0
$raidBytes=0
foreach($raidPose in 9..17){
 $guardRoot=[WhiteHawk.Motion]::RapierRoot($raidPose)
 $guardEnd=[WhiteHawk.Motion]::RapierTip($raidPose)
 Assert-HawkTest ($guardEnd.X -gt $guardRoot.X -and $guardEnd.DistanceTo($guardRoot) -gt 205) "guard $raidPose"
}
foreach($raidId in 6,12,33,66,71,74){
 Assert-HawkTest ([WhiteHawk.Motion]::IsRaid($raidId)) "raid dispatch $raidId"
 $raidN=if($raidId -eq 71){3}else{1}
 for($j=-2;$j -lt $raidN;$j++){
  foreach($raidMetal in $(if($j -lt 0){$false}else{$false;$true})){
   $voiceClip=[WhiteHawk.Motion]::SkirmishPcm($raidId,$j,$raidMetal)
   Assert-HawkTest ($voiceClip.Length -gt 2000) "raid voice $raidId/$j"
   if($j -eq -1){Assert-HawkTest ($voiceClip.Length -eq [WhiteHawk.Motion]::SkirmishLeadMs($raidId)*64) "lead $raidId"}
   $raidSounds++;$raidBytes+=$voiceClip.Length
  }
 }
 foreach($raidX in 270,630,1640){
  foreach($raidY in -60,-95,-118,-135,-180,-220,-295,-340){
   $raidTarget=[Godot.Vector2]::new($raidX,$raidY)
   if($raidId -ne 71){
    $raidOrigin=[WhiteHawk.Motion]::RaidFoot($raidId,$raidTarget,1,0)
    $raidBlade=[WhiteHawk.Motion]::RapierTip([WhiteHawk.Motion]::RaidImpactPose($raidId,$raidY))
    Assert-HawkTest (($raidOrigin+$raidBlade).DistanceTo($raidTarget) -lt 0.01) "rapier contact $raidId/$raidY"
   }
   Assert-HawkTest ([WhiteHawk.Motion]::RaidFoot($raidId,$raidTarget,1,0.42).Length() -lt 0.01) 'return to station'
   for($j=0;$j -lt $raidN;$j++){
    if($raidId -in 12,66,71){
     $pin=[WhiteHawk.Motion]::AmbuscadeTip($raidId,$raidTarget,$j,1,0)
     Assert-HawkTest ($pin.X -eq $raidX -and $pin.Y -eq ($raidY+@(0,-27,23)[$j])) 'knife arc'
    }else{
     $pin=[WhiteHawk.Motion]::SkirmishPin($raidTarget,1,1,0)
     Assert-HawkTest ($pin.DistanceTo($raidTarget) -lt 0.01) 'cross point'
    }
    $raidSamples++
   }
  }
 }
}
Assert-HawkTest ([WhiteHawk.Motion]::ScoutMarks(71,0,0) -eq 1 -and [WhiteHawk.Motion]::ScoutMarks(71,1,0) -eq 3) 'knife preview'
foreach($fighter in 0,7){
 Assert-HawkTest ([WhiteHawk.Motion]::SkirmishPartner((1 -shl $fighter),$false) -eq $fighter -and [WhiteHawk.Motion]::SkirmishPartner((1 -shl $fighter),$true) -eq -1) 'partner busy'
}
"PASS skirmish $raidSamples contacts, 9 guard poses, $raidSounds voices ($raidBytes bytes)"
