& {
 $m=[WhiteHawk.Motion]
 $card=[WhiteHawk.FalconCard]
 $pcm=@{}
 foreach($key in 41,61,90){
  foreach($paid in $false,$true){
   $bytes=$m::EscapePcm($key,$paid)
   Assert-HawkTest ($bytes.Length -gt 2400 -and $bytes.Length%2 -eq 0) 'escape PCM'
   $pcm[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))]=1
  }
 }
 Assert-HawkTest ($pcm.Count -eq 6) 'escape audio distinction'
 foreach($c in $x.CardPool.AllCards){
  Assert-HawkTest ($card::EscapeOpen(41,$c.Type,$true,4) -eq ($c.Type -eq 'Skill')) 'forest skill'
 }
 foreach($flag in $false,$true){
  Assert-HawkTest ($card::EscapeOpen(61,$null,$flag,4) -eq $flag) 'bridge signal'
  foreach($n in 0..10){
   $ok=$n -ge 3
   Assert-HawkTest ($card::EscapeOpen(90,$null,$flag,$n) -eq $ok -and ($m::WagerMarks(($n+1),$true) -eq 3) -eq $ok) 'three other cards'
   Assert-HawkTest (($m::WagerGlow($n,$flag,.55) -gt .99) -eq ($flag -and $ok)) 'wager only glow on payment'
   for($i=0;$i -lt $n;$i++){
    foreach($f in 0..46){
     $p=$m::WagerPin($n,$i,$flag,($f*.02))
     Assert-HawkTest ([Math]::Abs($p.X+95) -le 75 -and [Math]::Abs($p.Y+452) -le 29) 'wager envelope'
     Assert-HawkTest ($p.Y -lt -400) 'keep wager marks above heads'
    }
   }
  }
 }
 foreach($key in 41,61){
  Assert-HawkTest ($m::EscapePoint($key,$true,.65).DistanceTo($m::EscapePoint($key,$false,.65)) -gt 55 -and $m::EscapeOpacity($m::EscapeSpan($key)) -eq 0) 'route opens and fades'
 }
 'PASS escape forest, bridge, wager 5170 samples and 6 sounds'
}
