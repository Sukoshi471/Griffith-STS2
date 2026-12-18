foreach($name in 'seated.png','mounted.png','light.png','femto.png'){
 $rs=[WhiteHawk.Motion].Assembly.GetManifestResourceStream($name)
 try{
  $hash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($rs))
  Assert-HawkTest ($hash -eq (Get-FileHash "art/rebirth/$name").Hash) "wounded sheet $name"
 }finally{$rs.Dispose()}
}
foreach($mounted in $false,$true){
 foreach($frame in 0..8){
  $r=[WhiteHawk.Motion]::WoundRect($mounted,$frame)
  Assert-HawkTest ($r[0]+$r[2] -le 1536 -and $r[1]+$r[3] -le 1024 -and $r[5] -ge $r[1] -and $r[5] -lt $r[1]+$r[3]) "pose $frame bounds"
 }
}
foreach($contact in .22,.45,.65,.8){
 Assert-HawkTest ([WhiteHawk.Motion]::WoundPose(1,0,$contact,$contact,1,$false,0) -eq 4) 'command at contact'
}
Assert-HawkTest ([WhiteHawk.Motion]::WoundPose(1,0,.5,.5,0,$false,0) -eq 6) 'hurt interrupts'
Assert-HawkTest ([WhiteHawk.Motion]::WoundPose(1,0,.5,.5,0,$true,0) -eq 2) 'blocked hit'
Assert-HawkTest ([WhiteHawk.Motion]::WoundPose(1,0,.5,.5,0,$true,.7) -eq 8) 'fall overrides'
'PASS 18 wounded states, 4 embedded sheets, strike timing and reaction priority'

