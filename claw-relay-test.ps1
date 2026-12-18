& {
 $m=[WhiteHawk.Motion]
 $voices=@{}
 foreach($i in 0..2){
  foreach($mounted in $true,$false){
   $pcm=$m::WoundClawPcm($i,$mounted)
   Assert-HawkTest ($pcm.Length -gt 3000 -and $pcm.Length -lt 8960) 'wounded audio before next contact'
   $voices[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=1
  }
  foreach($y in -370..-80){
   $p=[Godot.Vector2]::new(514,$y)
   $mark=$m::DawnMark($p,$i)
   $start=$m::RelayStart(2,$p,$i)
   if($i -eq 0){
    Assert-HawkTest ($mark.DistanceTo(($m::DawnStep($p)+$m::SwordAnchor(2))) -lt .001) 'light sword anchor'
   }else{
    Assert-HawkTest ($m::DawnRelayPoint($start,$mark,$i,.042,1) -eq $mark -and $m::DawnRelayPoint($start,$mark,$i,.042,0) -eq $start) 'light relay'
   }
   $palm=$m::RelayStart(1,$p,$i)
   $dir=($p-$palm).Normalized()
   foreach($j in 0,1){
    $a=$m::FoldRelayPoint($palm,$p,$i,$j,1)
    $b=$m::FoldRelayPoint($palm,$p,$i,($j+1),0)
    Assert-HawkTest (($b-$a).Dot($dir) -gt 0) 'dark relay gap'
   }
   Assert-HawkTest ($m::WoundBolt($p,$i,$true,1).DistanceTo($p) -lt .001 -and $m::WoundBolt($p,$i,$false,.94).X -lt $p.X) 'wound contact'
  }
 }
 Assert-HawkTest ($voices.Count -eq 6) 'wound six contact sounds'
 'PASS claw relay 873 marks, 1746 fold gaps, 6 wound sounds'
}
