$bondIds=5,9,15,17,22,25,42,47,62,67,69
$bondFrames=0
$bondBytes=0
$bondWaves=0
foreach($bondId in 0..91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsBond($bondId) -eq ($bondId -in $bondIds)) "bond dispatch $bondId"
 if($bondId -notin $bondIds){continue}
 Assert-HawkTest ([WhiteHawk.Motion]::IsScene($bondId) -and ![WhiteHawk.Motion]::IsChoice($bondId) -and ![WhiteHawk.Motion]::IsEmber($bondId)) 'one preparation clock'
 foreach($cue in -2,-1){
  $sound=[WhiteHawk.Motion]::BondPcm($bondId,$cue)
  Assert-HawkTest ($sound.Length -gt 800) "bond voice $bondId/$cue"
  if($cue -eq -1){Assert-HawkTest ($sound.Length -eq [WhiteHawk.Motion]::BondLeadMs($bondId)*64) 'bond lead'}
  $bondBytes+=$sound.Length;$bondWaves++
 }
 foreach($tick in -50..58){
  $wind=if($tick -lt 0){1+$tick/50}else{1}
  $t=$tick/100
  $frame=[WhiteHawk.Motion]::BondPose($bondId,$wind,$t)
  Assert-HawkTest ($frame -in 0..17) 'valid guard atlas pose'
  if($bondId -in 9,47,62,69){
   $a=[WhiteHawk.Motion]::BondOpacity($wind,$t)
  }else{
   $a=[WhiteHawk.Motion]::BannerOpacity($wind,$t)
   $pin=[WhiteHawk.Motion]::BannerFocus($bondId,$wind,$t)
   Assert-HawkTest ($pin.IsFinite()) "banner position $bondId"
  }
  Assert-HawkTest ($a -ge 0 -and $a -le 1 -and ($tick -ne 58 -or $a -lt 0.001)) 'bond fade'
  $bondFrames++
 }
}
foreach($cue in 0..4){
 $sound=[WhiteHawk.Motion]::BondPcm(-1,$cue)
 Assert-HawkTest ($sound.Length -gt 800) 'bond receipt'
 $bondBytes+=$sound.Length;$bondWaves++
}
foreach($route in 0,1,2){
 $bondEgg=$x.StartingRelics[0].ToMutable()
 $bondEgg.Fate=$route
 $bondEgg.ResetBattle()
 $front=if($route -eq 1){7}else{0}
 $side=$front+1
 $bit=1 -shl $front
 $other=1 -shl $side
 $null=$bondEgg.Hire($side)
 Assert-HawkTest ($bondEgg.BondMask(25) -eq 0 -and $bondEgg.BondMask(42) -eq $bit) 'before any action'
 $null=$bondEgg.Take(0,$true)
 Assert-HawkTest ($bondEgg.BondMask(5) -eq 0 -and $bondEgg.BondMask(25) -eq $bit -and $bondEgg.BondMask(42) -eq 0) 'extra action preserves ordinary synergy'
 $null=$bondEgg.Take(0,$false)
 Assert-HawkTest (![WhiteHawk.Motion]::BondReady(9,$bondEgg.BondMask(9)) -and [WhiteHawk.Motion]::BondReady(47,$bondEgg.BondMask(47))) 'one person twice'
 $null=$bondEgg.Take($side,$false)
 Assert-HawkTest ($bondEgg.BondMask(5) -eq $bit -and $bondEgg.BondMask(22) -eq ($bit -bor $other)) 'reset targets'
 $bondEgg.Rearm()
 Assert-HawkTest ($bondEgg.BondMask(22) -eq $other -and $bondEgg.BondMask(5) -eq 0) 'only front restored'
 $bondEgg.Rearm($true)
 Assert-HawkTest ($bondEgg.BondMask(22) -eq 0 -and [WhiteHawk.Motion]::BondReady(9,$bondEgg.BondMask(9)) -and $bondEgg.Sorties -eq 3) 'history retained'
 $bondEgg.Reserves=$bit
 Assert-HawkTest (!$bondEgg.Enhanced(25,0) -and $bondEgg.Enhanced(31,0)) 'no false partnership glow, keep attack history'
 foreach($order in 15,17,25,67){Assert-HawkTest ($bondEgg.BondMask($order) -eq 0) 'no reserve chase'}
}
foreach($seat in 0..2){
 $end=[WhiteHawk.Motion]::BondPoint($seat,1)
 Assert-HawkTest ($end.IsFinite() -and $end.X -eq [WhiteHawk.Motion]::FieldPosition($seat).X) 'restored diamond directly above ally'
}
"PASS bond $bondFrames poses, 3 routes, reserve/extra/ordinary/reset and $bondWaves sounds ($bondBytes bytes)"
