$ErrorActionPreference='Stop'
. "$PSScriptRoot/host.ps1"
. ./screen-test.ps1
function Assert-Quote($ok,$label){if(!$ok){throw $label}}
$testCount=0
foreach($apostle in $false,$true){
 $id=if($apostle){8}else{1};$price=if($apostle){85}else{65}
 $mask=if($apostle){128+512+1024}else{1+16+32}
 foreach($cash in 64,65,66,84,85,86,99,130,170){
  $q=[WhiteHawk.HireQuote]::new($id,$mask,$mask,$cash,$apostle)
  Assert-Quote ($q.Price -eq $price -and $q.Left -eq ($cash-$price) -and $q.Reserve -and $q.Eligible -eq ($cash -ge $price)) "cash $cash"
  $stale=[WhiteHawk.HireQuote]::new($id,$mask,$mask,$cash+1,$apostle)
  Assert-Quote (!$q.Payable($q,$true,$false) -and !$q.Payable($q,$false,$true) -and !$q.Payable($stale,$false,$false)) 'lock or stale'
  $egg=$x.StartingRelics[0].ToMutable()
  if($apostle){$egg.Fate=1;$egg.Apostles=$mask-128}else{$egg.Recruits=$mask-1}
  $paid=0;$calls=0
  foreach($press in 1,2){
   $now=[WhiteHawk.HireQuote]::new($id,$egg.Owned,$egg.Team,$cash-$paid,$apostle)
   if($now.Payable($q,$false,$false)){
    $paid+=$now.Price;$calls++;Assert-Quote $egg.Hire($id) 'hire'
   }
  }
  Assert-Quote ($egg.Team -eq $mask -and $calls -eq [int]$q.Eligible -and $paid -eq $price*$calls) "double $id/$cash"
  if($calls){
   $leader=if($apostle){7}else{0}
   Assert-Quote (!$egg.Change($id) -and $egg.Change($id,$leader) -and !$egg.VanguardOnField) 'swap needed'
   Assert-Quote ($egg.Change($leader,$id) -and $egg.Team -eq $mask) 'swap back'
  }
  $testCount++
 }
}
$single=$x.StartingRelics[0].ToMutable()
Assert-Quote (!$single.Change(0) -and $single.Hire(1) -and $single.Has(1)) 'single'
"PASS $testCount quotes, both routes, stale/duplicate, deploy, swap"
