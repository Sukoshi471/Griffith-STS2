$tones=@{}
$revealSample=[WhiteHawk.Motion].GetMethod("RevealPcm",40)
foreach($apostle in 7..11){
 $sound=$revealSample.Invoke($null,@($apostle))
 Assert-HawkTest ($sound.Length -eq 55040) "860 ms reveal $apostle"
 $tones[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($sound))]=$apostle
 $humanStart=45+($apostle-7)*3
 $beastStart=126+($apostle-8)*3
 $ordinary=if($apostle -eq 7){@(45,46,47,60,61,62)}else{$humanStart..($humanStart+2)}
 $changed=if($apostle -eq 7){63..68}elseif($apostle -eq 11){135..143}else{$beastStart..($beastStart+2)}
 $passed=$false
 foreach($tick in 0..120){
  $norm=$tick/120
  $art=[WhiteHawk.Motion]::ApostleFrame($apostle,$norm)
  if($art -in $changed){$passed=$true}
  Assert-HawkTest (($passed -and $art -in $changed) -or (!$passed -and $art -in $ordinary)) "reveal $apostle at $tick"
  if($apostle -gt 7){
   Assert-HawkTest ([WhiteHawk.Motion]::ApostleSupportFrame($apostle,$false,$norm) -in $ordinary) "base $apostle"
   Assert-HawkTest ([WhiteHawk.Motion]::ApostleSupportFrame($apostle,$true,$norm) -in $changed) "changed $apostle"
  }
 }
 Assert-HawkTest ($passed -and [WhiteHawk.Motion]::ApostleFrame($apostle,0) -in $ordinary) 'form transition'
 Assert-HawkTest (([WhiteHawk.Motion]::EchoLife($apostle) -gt 0) -eq ($apostle -ne 7)) 'independent passive tracks'
}
Assert-HawkTest ($tones.Count -eq 5) 'five distinct tones'
'PASS 605 reveal frames, 968 support samples, four echo tracks, five audio layers'

foreach($id in 7..11){
 Assert-HawkTest ([WhiteHawk.Motion]::ApostleFrame($id,1) -eq [WhiteHawk.Motion]::WaitingPose($id,$true,$false)) 'reveal ends on actual resting frame'
}
foreach($id in 8,9){
 foreach($seat in 0..2){
  $start=[WhiteHawk.Motion]::FieldPosition($seat)
  foreach($dest in @([Godot.Vector2]::new(425,-93),[Godot.Vector2]::new(895,-151),[Godot.Vector2]::new(1590,-260))){
   $hit=[WhiteHawk.Motion]::EchoTravel($id,$start,$dest,1)
   Assert-HawkTest ($hit.DistanceTo($dest) -lt .01) 'uncapped echo contact'
   Assert-HawkTest ([WhiteHawk.Motion]::EchoTravel($id,$start,$dest,0).DistanceTo($start) -lt .01) 'echo launches from current seat'
  }
 }
}
foreach($id in 10,11){Assert-HawkTest ([WhiteHawk.Motion]::EchoLead($id) -eq 0) 'non-damaging echo does not delay a card'}
foreach($beast in $false,$true){
 foreach($k in 0..100){
  Assert-HawkTest ([WhiteHawk.Motion]::ApostleSupportFrame(9,$beast,$k/100) -notin 53,131) 'no attacking lance on strength'
 }
}
'PASS five seated reveals, 18 ranged echoes and 202 strength frames'
foreach($beast in $false,$true){
 $last=[WhiteHawk.Motion]::SignalTravel($beast,0)
 for($n=1;$n -le 60;$n++){
  $at=[WhiteHawk.Motion]::SignalTravel($beast,$n/60)
  Assert-HawkTest ($at.X -gt $last.X -and $at.Y -lt $last.Y) 'Irvine arrow moves forward above the floor'
  $last=$at
 }
 foreach($phase in .2,.45,.46,.68,.9){
  $expected=if($phase -lt .46){1}elseif($phase -lt .79){2}else{0}
  $base=if($beast){132}else{54}
  Assert-HawkTest ([WhiteHawk.Motion]::ApostleSupportFrame(10,$beast,$phase) -eq ($base+$expected)) 'Irvine draw, loose and recover'
 }
}
'PASS Irvine 120 trajectory samples and 10 pose checks'
