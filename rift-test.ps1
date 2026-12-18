$darks=@{}
$dawns=@{}
foreach($duelEntry in [WhiteHawk.Duel]::All){
 $id=$duelEntry.Key
 if($id -eq 31){continue}
 $night=foreach($step in 0..6){
  $f=[WhiteHawk.Motion]::DarkSwordFrame($id,$step,0)
  Assert-HawkTest ($f -in 9,10,11,93,94,95) "dark form $id/$step"
  $f
 }
 $sun=foreach($step in 0..6){
  $f=[WhiteHawk.Motion]::DawnSwordFrame($id,$step,0)
  Assert-HawkTest ($f -in 12..17) "light form $id/$step"
  $f
 }
 $darks[$night -join ',']=$id
 $dawns[$sun -join ',']=$id
 $hitCounts=if($id -eq 89){2,3}else{1}
 foreach($n in $hitCounts){
  for($j=0;$j -lt $n;$j++){
   $pos=$duelEntry.Contact($j,$n)
   $v=0
   Assert-HawkTest ([WhiteHawk.Motion]::DawnSwordPhase($duelEntry,$pos,$n,$j,[ref]$v) -ne 4) 'defer contact'
   Assert-HawkTest ([WhiteHawk.Motion]::DawnSwordPhase($duelEntry,$pos,$n,($j+1),[ref]$v) -eq 4 -and $v -eq $j) 'released contact'
  }
 }
}
Assert-HawkTest ($darks.Count -eq 11 -and $dawns.Count -eq 11) 'unique eclipse phrases'
$rf=[WhiteHawk.Motion].GetMethod('RiftPcm',40)
$mix=@{}
foreach($cue in 0..3){
 $buf=$rf.Invoke($null,@($cue))
 $mix[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($buf))]=$cue
}
Assert-HawkTest ($mix.Count -eq 4) 'four distinct rift audio tracks'
$from=[Godot.Vector2]::new(72,-130)
$to=[Godot.Vector2]::new(970,-271)
foreach($height in -36,58,74,98){
 Assert-HawkTest ([WhiteHawk.Motion]::FoldPoint($from,$to,0,$height).Equals($from)) 'rift entrance'
 Assert-HawkTest ([WhiteHawk.Motion]::FoldPoint($from,$to,1,$height).Equals($to)) 'directed rift exit'
}
'PASS 22 eclipse sword sequences, contact gates, warp trajectories and four sounds'
