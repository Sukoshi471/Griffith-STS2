$guardIds=1,2,7,10,13,20,34,49
$guardWaves=0
$guardBytes=0
$guardChecks=0
$trapChecks=0
foreach($guardId in 0..91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsGuard($guardId) -eq ($guardId -in $guardIds)) "guard card $guardId"
 $focus=[WhiteHawk.Motion]::TrapFocus($guardId)
 Assert-HawkTest (($focus -ge 0) -eq ($null -ne [WhiteHawk.CrimsonEgg]::Trap($guardId,1))) "trap target $guardId"
 if($focus -ge 0){
  $trapChecks++
  $sample=[WhiteHawk.Motion]::GuardPcm($guardId,4)
  Assert-HawkTest ($sample.Length -gt 800) 'trap voice'
  $guardBytes+=$sample.Length;$guardWaves++
  $mark=[Godot.Vector2]::new(700,-146)
  $pt=[WhiteHawk.Motion]::TrapCenter($guardId,$mark,0)
  Assert-HawkTest ($pt.IsFinite() -and ($focus -eq 0 -or $pt.DistanceTo($mark) -lt 0.1)) "trap origin $guardId"
 }
 if($guardId -notin $guardIds){continue}
 foreach($cue in -2..1){
  $sample=[WhiteHawk.Motion]::GuardPcm($guardId,$cue)
  Assert-HawkTest ($sample.Length -gt 800) "guard voice $guardId/$cue"
  if($cue -eq -1){Assert-HawkTest ($sample.Length -eq [WhiteHawk.Motion]::GuardLeadMs($guardId)*64) "guard lead $guardId"}
  $guardBytes+=$sample.Length;$guardWaves++
 }
 foreach($tick in -50..46){
  $wind=if($tick -lt 0){1+$tick/50}else{1}
  $guardTime=$tick/100
  $guardFrame=[WhiteHawk.Motion]::GuardPose($guardId,$wind,$guardTime)
  $shieldPin=[WhiteHawk.Motion]::GuardPin($guardId,[Math]::Min(0,[int]$tick),$wind,$guardTime,$false)
  Assert-HawkTest ($guardFrame -in 9..17 -and $shieldPin.IsFinite() -and $shieldPin.Y -lt 0) "guard frame $guardId/$tick"
  $guardChecks++
 }
}
foreach($cue in 2,3){
 $sample=[WhiteHawk.Motion]::GuardPcm(-1,$cue)
 Assert-HawkTest ($sample.Length -gt 800) 'muster voice'
 $guardBytes+=$sample.Length;$guardWaves++
}
foreach($times in 0..25){
 Assert-HawkTest ([WhiteHawk.Motion]::GuardSlot($times,$true) -eq 3 -and [WhiteHawk.Motion]::GuardSlot($times,$false) -eq ($times%3)) 'ally block isolated'
}
foreach($moves in 0..3){foreach($found in -1..5){
 Assert-HawkTest ([WhiteHawk.Motion]::MusterMarks($moves,$found) -eq [Math]::Clamp([int]$found,0,[int]$moves)) 'muster count'
}}
Assert-HawkTest ([WhiteHawk.Motion]::TrapOpacity(-1) -eq 0 -and [WhiteHawk.Motion]::TrapOpacity(0.1) -gt 0.99 -and [WhiteHawk.Motion]::TrapOpacity(0.46) -eq 0) 'trap lifetime'
"PASS guard $guardChecks poses, $trapChecks traps, $guardWaves voices ($guardBytes bytes)"
