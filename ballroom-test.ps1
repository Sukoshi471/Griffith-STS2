& {
 $m=[WhiteHawk.Motion]
 foreach($a in -1..6){foreach($b in -1..6){foreach($paid in $false,$true){
  $pair=$a -ge 0 -and $b -ge 0 -and $a -ne $b -and $paid
  Assert-HawkTest (($m::MaskCue($a,$b,$paid) -eq 2) -eq $pair -and $m::BallroomPair($a,$b,$paid) -eq $pair) 'mask actual reward'
 }}}
 foreach($frame in 0..840){
  $t=$frame/1000
  $left=$m::BallroomPin(-1,$t,$true)
  $right=$m::BallroomPin(1,$t,$true)
  Assert-HawkTest ($left.DistanceTo($right) -gt 39 -and $m::MaskAge($t*60,$true) -lt .27) 'dance clearance and held cue'
 }
 foreach($n in 1..10){
  Assert-HawkTest ($m::LedgerFlight($n,($n-1),.72) -ge 1 -and $m::LedgerFlight($n,$n,.3) -lt 0) 'library page count'
 }
 Assert-HawkTest ($m::LedgerPages(0) -eq 0 -and $m::LedgerCatch(.24) -gt .99 -and $m::LedgerCatch(.72) -lt .001) 'scabbard only'
 $samples=@{}
 foreach($i in 0..3){$samples[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($m::BallroomPcm($i)))]=1}
 Assert-HawkTest ($samples.Count -eq 4) 'dance audio'
 'PASS ballroom 128 pair outcomes, 841 poses, library and scabbard, 4 sounds'
}
