& {
 $clip=[WhiteHawk.Clips]::Allies[3]
 Assert-HawkTest (($clip.Keys|Sort-Object -Unique).Count -eq 6 -and $clip.At(.5) -eq 166) 'six poses and impact'
 $atlas=[Drawing.Bitmap]::new("$pwd/art/motion/pippin.png")
 try{
  foreach($i in 162..167){
   $r=[WhiteHawk.Frames]::Regions[$i]
   Assert-HawkTest ($r.End.X -lt $atlas.Width -and $r.End.Y -lt $atlas.Height) "bounds $i"
   $toe=[WhiteHawk.Motion]::GuardShift($i)+([WhiteHawk.Motion]::GuardToes[$i-162]-$r.Size.X*.5)*$clip.Height/502
   if($i -ge 164){Assert-HawkTest ([math]::Abs($toe-100) -lt .01) "sliding foot $i"}
   Assert-HawkTest ($atlas.GetPixel([int]($r.Position.X+$r.Size.X*.5),[int]($r.Position.Y+$r.Size.Y*.5)).A -gt 155) "empty pose $i"
  }
 }finally{$atlas.Dispose()}
 Assert-HawkTest ([WhiteHawk.Frames]::Regions[166].Size.Y -lt [WhiteHawk.Frames]::Regions[162].Size.Y) 'guard compresses'
 Write-Host 'PASS Pippin: 6 poses, contact at 320 ms, 4 planted frames'
}
