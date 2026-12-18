& {
 $m=[WhiteHawk.Motion]
 foreach($burned in $true,$false){
  foreach($energy in $true,$false){
   foreach($chase in $true,$false){
    $branch=if(!$burned){-1}elseif($chase){2}elseif($energy){1}else{0}
    Assert-HawkTest ($m::TombBranch($burned,$energy,$chase) -eq $branch) 'tomb feedback'
   }
  }
  foreach($n in 0..10){
   $expected=if($burned){if($n){4}else{3}}elseif($n){5}else{-1}
   Assert-HawkTest ($m::DungeonBranch($burned,$n) -eq $expected) 'dungeon blocked and real draw'
  }
 }
 $hashes=@{}
 foreach($k in 0..5){
  $bytes=$m::TombPcm($k)
  Assert-HawkTest ($bytes.Length -gt 5000 -and $bytes.Length%2 -eq 0) 'tomb mono'
  $hashes[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))]=1
 }
 Assert-HawkTest ($hashes.Count -eq 6) 'six distinct outcomes'
}
& {
 $m=[WhiteHawk.Motion]
 Assert-HawkTest ($m::DungeonBroken($true,($m::TombDelay(4)+.0441)) -and !$m::DungeonBroken($true,.121)) 'chain audio sync'
 Assert-HawkTest ($m::TombSplit(2,($m::TombDelay(2)+.030)) -gt 0) 'crack audio sync'
 foreach($f in 0..82){
  $t=$f*.01
  Assert-HawkTest ($m::DungeonLift($false,$t) -eq 0 -and $m::TombSplit(1,$t) -eq 0 -and $m::TombSplit(0,$t) -eq 0) 'no false gate or split'
 }
 foreach($n in 1..10){
  Assert-HawkTest ($m::DungeonPageTime($n,($n-1),.82) -gt 1 -and $m::DungeonPageTime($n,$n,.5) -eq -1) 'dungeon hand limit'
 }
 'PASS tomb and dungeon 30 branches, 6 sounds, 83 frames, hand limits'
}
