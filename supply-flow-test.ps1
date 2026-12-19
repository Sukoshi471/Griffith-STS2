& {
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.ResetBattle()
 $c=$x.CardPool.AllCards|Where-Object Key -eq 0
 $pcmSet=@{}
 foreach($source in -1,0,1,2){
  $egg.NewTurn()
  $null=$egg.ObserveMove($c,'Draw','Exhaust')
  if($source -in 0,2){$null=$egg.ObserveMove($c,'Draw','Discard')}
  if($source -gt 0){[WhiteHawk.CrimsonEgg].GetProperty('Drops').SetValue($egg,3)}
  Assert-HawkTest ($egg.SupplySource -eq $source -and $egg.SupplyReady -eq [WhiteHawk.Motion]::SupplyLit($source)) 'supply card qualification'
  Assert-HawkTest ($egg.Enhanced(40,0) -eq ($source -ge 0) -and [bool]$egg.SupplyHint() -eq $egg.SupplyReady) 'hand indicator and tooltip'
  Assert-HawkTest ([WhiteHawk.Motion]::SupplyMarks($source) -eq $source+1) 'source flags'
  $pcm=[WhiteHawk.Motion]::SupplyTonePcm($source+1)
  Assert-HawkTest ($pcm.Length -gt 1200 -and $pcm.Length%2 -eq 0) 'mono supply samples'
  $pcmSet[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=1
 }
 Assert-HawkTest ($pcmSet.Count -eq 4) 'four supply sounds'
 foreach($age in -0.01,0,.08,.17,.4,.41,.69){
  Assert-HawkTest ([WhiteHawk.Motion]::SupplyKindle(40,$age) -gt 0 -eq ($age -gt 0 -and $age -lt .41)) 'near fire follows paid window'
  Assert-HawkTest ([WhiteHawk.Motion]::SupplyKindle(70,$age) -eq 0) 'unrelated energy cannot light camp'
 }
 $last=-1000
 foreach($frame in 0..50){
  $p=[WhiteHawk.Motion]::SupplyCinder($frame/50)
  Assert-HawkTest ($p.IsFinite() -and $p.Y -ge $last-.01 -and $p.Y -lt -180 -and $p.X -lt 150) 'valley to wrist, clear of toolbar'
  $last=$p.Y
 }
 $fire=[WhiteHawk.Motion]::SupplyPoint(0,.31)
 foreach($lane in 0..2){
  $origin=[WhiteHawk.Motion]::OfferingCenter($lane)
  foreach($kind in 0..2){
   foreach($ms in 0..570){
    $t=$ms/1000
    $at=[WhiteHawk.Motion]::SupplyPath($kind,$lane,$t)
    $a=[WhiteHawk.Motion]::SupplyOpacity($t)
    Assert-HawkTest ($at.IsFinite() -and $a -ge 0 -and $a -le 1) 'supply trajectory'
    if($ms -eq 0 -and $kind){Assert-HawkTest ($at.DistanceTo($origin) -lt .01) 'starts in offering lane'}
    if($ms -ge 310){Assert-HawkTest (($at.DistanceTo($fire) -lt .01) -eq ($kind -ne 2)) 'ash never lights the fire'}
   }
  }
 }
 Assert-HawkTest ([WhiteHawk.Motion]::SupplyCluster(2,.01) -eq 3 -and [WhiteHawk.Motion]::SupplyCluster(12,.01) -eq 12 -and [WhiteHawk.Motion]::SupplyCluster(4,.2) -eq 1) 'coalescing'
 'PASS supply 4 states, 4 sounds, 5139 paths including exhaust isolation'
}
