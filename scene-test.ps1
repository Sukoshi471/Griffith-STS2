Assert-HawkTest ($x.CustomMerchantAnimPath -eq 'res://Griffith/merchant.tscn' -and $x.CustomIconPath -eq 'res://Griffith/head.tscn') 'scene lookup'
foreach($i in 0..2){
 $form=[WhiteHawk.Identity]::Look(($i -gt 0),$i)
 Assert-HawkTest ($form -eq $i) 'merchant form'
 foreach($t in 0..7){
  $n=[WhiteHawk.Stall]::Pose($form,$t)
  Assert-HawkTest ($n -eq ($i*3+@(0,1,2,1)[$t%4]) -and (Test-Path "art/stall$n.png")) 'merchant animation'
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
