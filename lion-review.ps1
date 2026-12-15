if(!('WhiteHawk.LionRig' -as [type])){. ./host.ps1}
Add-Type -AssemblyName System.Drawing
$bitmap=[Drawing.Bitmap]::new(1000,600)
$g=[Drawing.Graphics]::FromImage($bitmap)
$g.SmoothingMode='AntiAlias'
$g.Clear([Drawing.Color]::FromArgb(168,153,141))
for($i=0;$i -lt 15;$i++){
 $idx=[int]($i*18/14)
 $x=100+200*($i%5)
 $y=100+200*[math]::Floor($i/5)
 $pose=[WhiteHawk.LionRig]::Keys[$idx]
 foreach($q in $pose.Art){
  $pts=[Drawing.PointF[]]@($q.Points|ForEach-Object {[Drawing.PointF]::new($x+$_.X*.32,$y+$_.Y*.32)})
  $brush=[Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#'+$q.Ink.ToHtml($false)))
  $g.FillPolygon($brush,$pts)
  $brush.Dispose()
 }
}
$g.Dispose()
$bitmap.Save("$pwd/lion-review.png",[Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()
