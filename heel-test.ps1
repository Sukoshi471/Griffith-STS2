& {
 $m=[WhiteHawk.Motion]
 $pcm=@{}
 foreach($variant in 0,12,7,17){
  $id=if($variant -eq 17){7}else{$variant}
  $bytes=$m::HeelPcm($id,($variant -eq 17))
  Assert-HawkTest ($bytes.Length -gt 3000 -and $bytes.Length/64000 -lt $m::BandWindup($id)) 'precontact Foley'
  $pcm[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))]=1
 }
 Assert-HawkTest ($pcm.Count -eq 4) 'weapon-specific approaches'
 foreach($id in 0,7,12){
  Assert-HawkTest ($m::BandBeatGap($id,1) -gt $m::BandBeatGap($id,2) -and $m::BandBeatGap($id,2) -gt .132) 'no collapsed contact'
 }
 foreach($metal in $true,$false){
  $previous=0
  foreach($frame in 0..160){
   $age=$frame*.001
   $time=$m::GreatswordTime($age,$metal)
   Assert-HawkTest ($time -ge $previous -and $time -le ($age+.0001)) 'heavy clock monotone'
   $previous=$time
   foreach($beast in $true,$false){
    foreach($index in 0,1){
     $d=$m::BeastRecoil($beast,$index,$age,$true,$metal).Length()
     $lean=$m::BeastTilt($beast,$index,$age,$true,$metal)
     Assert-HawkTest ($d -lt 10 -and [Math]::Abs($lean) -lt .05 -and ($age -lt .133 -or ($d -eq 0 -and $lean -eq 0))) 'recoil reset'
    }
   }
  }
 }
 Assert-HawkTest ($m::GreatswordLean(.78,-.07,0,$false,$false) -lt -.08 -and $m::GreatswordLean(1,0,0,$false,$false) -gt .03) 'load then release'
 Assert-HawkTest ($m::GreatswordTime(.031,$true) -eq 0 -and $m::GreatswordTime(.031,$false) -gt 0) 'steel binds'
 'PASS heel 4 distinct starts, 322 clock and 1288 recoil samples'
}
Assert-HawkTest ([WhiteHawk.Motion]::HeelOpacity(0,.67,-.1,0) -gt .8 -and [WhiteHawk.Motion]::HeelOpacity(7,.67,-.1,0) -eq 0) 'only boots brake early'
Assert-HawkTest ([WhiteHawk.Motion]::HeelOpacity(7,1,.16,0) -gt 0 -and [WhiteHawk.Motion]::HeelOpacity(7,1,.22,0) -eq 0) 'landing survives second hit'
