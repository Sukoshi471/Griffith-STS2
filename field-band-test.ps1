$lineups=0
foreach($army in 0,7){
 $limit=if($army){32}else{128}
 foreach($bits in 1..($limit-1)){
  $mask=$bits -shl $army
  if([WhiteHawk.Flight]::Count($mask) -gt 3){continue}
  $lineups++
  $slots=@()
  foreach($unit in 0..11){
   $slot=[WhiteHawk.Motion]::FieldSlot($mask,$unit)
   if($mask -band (1 -shl $unit)){
    Assert-HawkTest ($slot -eq $slots.Count -and $slot -lt 3) 'one field slot per active ally'
    $slots+=$slot
   }else{Assert-HawkTest ($slot -eq -1) 'reserve hidden'}
  }
 }
}
foreach($slot in 0..2){
 $p=[WhiteHawk.Motion]::FieldPosition($slot)
 Assert-HawkTest ([Math]::Abs($p.X) -ge 140) 'clear player silhouette'
}
foreach($pose in 1..8){
 $tip=[WhiteHawk.Motion]::RapierTip($pose)
 $guard=[WhiteHawk.Motion]::RapierRoot($pose)
 Assert-HawkTest ($tip.DistanceTo($guard) -ge 155 -and $tip.X -gt $guard.X) 'long steel beyond cup'
}
Assert-HawkTest ([WhiteHawk.Motion]::BandWindup(0) -gt 0.3 -and [WhiteHawk.Motion]::BandWindup(0) -gt [WhiteHawk.Motion]::BandWindup(7)) 'heavy lead'
Assert-HawkTest ([Math]::Abs([WhiteHawk.Motion]::SupportSeconds(1,$false)/[WhiteHawk.Motion]::SupportSeconds(1,$true)-1.6) -lt 0.001) 'fast companions'
$merchantType=$game.GetType('MegaCrit.Sts2.Core.Nodes.Rooms.NMerchantRoom')
Assert-HawkTest ($merchantType.GetMethods(54).Name -contains 'AfterRoomIsLoaded') 'recruit room hook'
$readout=[WhiteHawk.CrimsonEgg].GetMethod('RosterReadout',52)
$rosterEgg=$x.StartingRelics[0].ToMutable()
foreach($eggVariant in $rosterEgg,$rosterEgg.GetUpgradeReplacement().ToMutable()){
 $eggVariant.Recruits=14
 $eggVariant.Reserves=8
 $snapshot=$readout.Invoke($eggVariant,$null)
 Assert-HawkTest ($snapshot.Contains('3/3') -and $snapshot.Contains([WhiteHawk.Flight]::Names[3])) 'reserve visible'
 $eggVariant.Reserves=1
 Assert-HawkTest ($readout.Invoke($eggVariant,$null) -ne $snapshot) 'same size lineup refresh'
}
"PASS $lineups lineups, long rapier, heavy timing, shop hook and both relics"
# Test depth-separated formations without forcing the wings, horns or
# weapons into small bounding boxes. Check painted occlusion separately.
$variants=0
$minGap=999
foreach($mask in 1..31){
 $ids=@(0..4 | Where-Object { $mask -band (1 -shl $_) })
 if($ids.Count -gt 3){continue}
 foreach($forms in 0..31){
  if(($forms -band $mask) -ne $forms){continue}
  $variants++
  $prevX=-999
  foreach($slot in 1,0,2){
   if($slot -ge $ids.Count){continue}
   $id=7+$ids[$slot]
   $beast=[bool]($forms -band (1 -shl $ids[$slot]))
   $pose=[WhiteHawk.Motion]::WaitingPose($id,$beast,$false)
   $h=[WhiteHawk.Motion]::ParkHeight($id,$pose,$slot)
   Assert-HawkTest ($h -eq [WhiteHawk.Motion]::ParkHeight($id,$pose,($slot+1)%3) -and $h -ge 300) 'no slot compression'
   $station=[WhiteHawk.Motion]::FieldPosition($slot)+[WhiteHawk.Motion]::RankOffset($slot,($mask -shl 7),($forms -shl 7))
   $minGap=[Math]::Min([double]$minGap,[double]($station.X-$prevX))
   $prevX=$station.X
   Assert-HawkTest ($station.Y -ge -10 -and $station.Y -le 0 -and $station.Y -eq [WhiteHawk.Motion]::FieldPosition($slot).Y) 'common ground before and after transformation'
  }
 }
}
Assert-HawkTest ($variants -eq 130 -and $minGap -ge 260) 'apostle rank centers'
Assert-HawkTest ([WhiteHawk.Motion]::FieldHeight(0) -gt 310 -and [WhiteHawk.Motion]::FieldHeight(3) -gt 339) 'standing heights'
Assert-HawkTest ([WhiteHawk.Motion]::WaitingPose(0,$false,$true) -eq 113) 'grounded Dragonslayer'
foreach($pose in 108,109,116){
 Assert-HawkTest ([WhiteHawk.Motion]::ArmorCel($pose) -in 113,114) 'helm remains clear'
}
"PASS $variants apostle team and form combinations, minimum center separation $minGap"

