$attackIds=@((Get-Content deck.json -Raw|ConvertFrom-Json)|Where-Object type -eq Attack|ForEach-Object {[int]$_.id})
Assert-HawkTest ($attackIds.Count -eq 29) 'attack card inventory'
foreach($attackId in $attackIds){
 $routes=[int][WhiteHawk.CrimsonEgg]::Sword($attackId)+[int][WhiteHawk.Motion]::CommandPose($attackId)
 Assert-HawkTest ($routes -eq 1) "one attack route $attackId"
}
$siegeAudioBytes=0
$siegeWaves=0
$siegePoint=[Godot.Vector2]::new(644,-136)
foreach($siegeId in 19,46,48,57,83,91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsSiege($siegeId)) "siege route $siegeId"
 $waveCount=if($siegeId -in 57,83){4}else{1}
 foreach($segment in -2..($waveCount-1)){
  foreach($material in $(if($segment -lt 0){$false}else{$false;$true})){
   $wave=[WhiteHawk.Motion]::SiegePcm($siegeId,$segment,$material)
   Assert-HawkTest ($wave.Length -gt 800) "siege pcm $siegeId/$segment"
   if($segment -eq -1){Assert-HawkTest ($wave.Length -eq [WhiteHawk.Motion]::SiegeLeadMs($siegeId)*64) 'synchronized opening'}
   $siegeWaves++;$siegeAudioBytes+=$wave.Length
  }
 }
 if($siegeId -in 19,83,91){
  Assert-HawkTest ([WhiteHawk.Motion]::DescentPoint($siegeId,$siegePoint,-1,1,-1).DistanceTo($siegePoint) -gt 45) 'no phantom contact'
  Assert-HawkTest ([WhiteHawk.Motion]::DescentPoint($siegeId,$siegePoint,0,1,0).DistanceTo($siegePoint) -lt 0.01) 'impact center'
  Assert-HawkTest ([WhiteHawk.Motion]::DescentImpact($siegeId,0,1,0) -eq 1 -and [WhiteHawk.Motion]::DescentImpact($siegeId,1,1,0) -eq 0) 'no extra impact'
 }
 if($siegeId -in 46,48){
  $land=[WhiteHawk.Motion]::SiegeStep($siegeId,$siegePoint,1,0)
  $point=[WhiteHawk.Motion]::RapierTip([WhiteHawk.Motion]::RaidImpactPose($siegeId,$siegePoint.Y))
  Assert-HawkTest (($land+$point).DistanceTo($siegePoint) -lt 0.01 -and [WhiteHawk.Motion]::SiegeStep($siegeId,$siegePoint,1,0.43).Length() -lt 0.01) 'lunge and return'
 }
}
foreach($lowHp in $false,$true){
 $strikes=[WhiteHawk.Motion]::SignCount(57,0,$lowHp)
 Assert-HawkTest ($strikes -eq [WhiteHawk.FalconCard]::AttackBeats(57,$false,0,0,$lowHp)) 'Zodd forecast'
 foreach($morph in $false,$true){
  foreach($beatIdx in 0..($strikes-1)){
   $station=[WhiteHawk.Motion]::FieldPosition(1)
   $back=[WhiteHawk.Motion]::SiegeFoot($station,$siegePoint,$morph,$beatIdx,$strikes,1,0.43)
   Assert-HawkTest ($back.DistanceTo($station) -lt 0.01) 'Zodd return after kill'
  }
 }
}
Assert-HawkTest ([WhiteHawk.Motion]::SignCount(83,99,$false) -eq 99 -and [WhiteHawk.Motion]::SignCount(83,0,$false) -eq 0) 'all exhausted cards contribute'
Assert-HawkTest ([WhiteHawk.Motion]::SiegeGap(83,100) -gt 0.059 -and [WhiteHawk.Motion]::SiegeGap(83,100) -lt [WhiteHawk.Motion]::SiegeGap(83,0)) 'accelerated X'
"PASS siege 29 attack routes, Zodd return, $siegeWaves voices ($siegeAudioBytes bytes)"
