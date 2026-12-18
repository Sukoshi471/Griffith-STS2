Assert-HawkTest ($x.CustomMerchantAnimPath -eq 'res://Griffith/merchant.tscn' -and $x.CustomIconPath -eq 'res://Griffith/head.tscn') 'scene lookup'
foreach($i in 0..2){
 $form=[WhiteHawk.Identity]::Look(($i -gt 0),$i)
 Assert-HawkTest ($form -eq $i) 'merchant form'
 foreach($t in 0..7){
  $n=[WhiteHawk.Stall]::Pose($form,$t)
  Assert-HawkTest ($n -eq ($i*3+@(0,1,2,1)[$t%4]) -and ($(if($i -eq 0){Test-Path "art/motion/talon.png"}else{Test-Path "art/stall$n.png"}))) 'merchant animation'
 }
}
$tags=foreach($i in 7..11){
 [WhiteHawk.Motion]::ApostleTag($i,$false,$false)
 [WhiteHawk.Motion]::ApostleTag($i,$true,$false)
 [WhiteHawk.Motion]::ApostleTag($i,$true,$true)
}
Assert-HawkTest (($tags|Sort-Object -Unique).Count -eq 15) 'voice map'
Assert-HawkTest (@($tags|ForEach-Object {(Get-FileHash "art/FoleyMix/$_.wav").Hash}|Sort-Object -Unique).Count -eq 15) 'voice uniqueness'
$n=0
foreach($s in @(@(1280,960),@(1920,1080),@(2560,1080),@(3658,1978))){
 foreach($pic in @(@(412,229),@(1024,508),@(1774,887),@(1774,887),@(1024,508),@(1024,508),@(1780,883))){
  foreach($f in .33,.41,.46){
   $limit=$s[0]*$f
   $r=[WhiteHawk.EventArt]::FitLeft([Godot.Vector2]::new($s[0],$s[1]),[Godot.Vector2]::new($pic[0],$pic[1]),$limit)
   Assert-HawkTest ($r.Position.X -ge 0 -and $r.End.X -lt $limit -and $r.Position.Y -gt $s[1]*.17 -and $r.End.Y -lt $s[1]*.81 -and [Math]::Abs($r.Size.X/$r.Size.Y-$pic[0]/$pic[1]) -lt .001) 'fit'
   $n++
  }
 }
}
"PASS $n layout checks, 15 distinct cues and three character variants"
foreach($frame in (0..8+90..92+99..101)){
 $pose=[WhiteHawk.Motion]::HawkPose($frame)
 Assert-HawkTest ($pose -ge 0 -and $pose -lt 18) "white mantle pose $frame"
}
foreach($frame in (9..89+93..98+102..107)){
 Assert-HawkTest ([WhiteHawk.Motion]::HawkPose($frame) -eq -1) "other actors unaffected $frame"
}
foreach($name in 'talon.png','talon-guard.png'){
 $resource=[WhiteHawk.Motion].Assembly.GetManifestResourceStream($name)
 $path=if($name -eq 'talon.png'){'art/motion/talon.png'}else{'Studio/guard.png'}
 try{Assert-HawkTest ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($resource)) -eq (Get-FileHash $path).Hash) "white mantle resource $name"}finally{$resource.Dispose()}
}
'PASS white mantle idle, action, guard, hit and fall routing and both embedded sheets'
