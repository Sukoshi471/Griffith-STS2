& {
 $unique=@{}
 foreach($id in 0..11){
  $mask=1 -shl $id
  foreach($key in 5,22){foreach($fast in $false,$true){
   $pcm=[WhiteHawk.Motion]::RenewPcm($key,$mask,$fast)
   $onset=if($fast){9200}else{14720}
   $first=0
   while($first -lt $pcm.Length -and $pcm[$first] -eq 0){$first++}
   Assert-HawkTest ($first -ge $onset -and $first -lt $onset+64) 'chime at diamond'
   $unique[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=1
  }}
  foreach($seen in 0,$mask){foreach($ready in 0,$mask){foreach($used in $false,$true){
   $expected=if($used){[int]($seen -gt 0)}elseif($ready){2}else{0}
   Assert-HawkTest ([WhiteHawk.CrimsonEgg]::RenewState($id,$seen,$ready,$used) -eq $expected) 'HUD ownership'
  }}}
  foreach($transformed in $false,$true){
   $beast=$id -ge 7 -and $transformed
   $armor=!$id -and $transformed
   $idle=[WhiteHawk.Motion]::WaitingPose($id,$beast,$armor)
   foreach($ms in 0..46){
    $pose=[WhiteHawk.Motion]::RenewPose($id,$beast,$armor,$ms/100)
    Assert-HawkTest ($pose.Item1 -eq $idle -and $pose.Item3.Length() -lt 5 -and [Math]::Abs($pose.Item2) -lt .06) 'ready is not an attack'
   }
  }
 }
 Assert-HawkTest ($unique.Count -eq 48) "chime variants $($unique.Count)"
 foreach($slot in 0..2){
  $dst=[WhiteHawk.Motion]::BondPoint($slot,1)
  Assert-HawkTest ([WhiteHawk.Motion]::RenewPin($slot,$true,.22).DistanceTo($dst) -lt .001) 'pin arrival'
  Assert-HawkTest ([Math]::Abs([WhiteHawk.Motion]::RenewArrival($true,$slot)*1000-230-61*$slot) -lt .01) 'team stagger'
 }
 Assert-HawkTest ([WhiteHawk.Motion]::RenewPcm(22,0,$false).Length -eq 0) 'no restoration no chime'
 'PASS renew 48 chimes, 96 HUD states, 1128 ready poses, 3 pins'
}
