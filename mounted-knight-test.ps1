# Invoked inside motion-test.ps1 with the loaded candidate assembly.
& {
 $obsolete=@(69..71)+@(87..89)+@(117..125)
 $sheets=[WhiteHawk.Frames]::Sheets
 $areas=[WhiteHawk.Frames]::Regions
 Assert-HawkTest ($sheets[13] -eq '' -and $sheets[17] -eq 'omen') 'retired ride and current mounted sheet'
 Assert-HawkTest (!(Test-Path art/motion/ride.png) -and !(Test-Path art/bosses.png)) 'old source sheets in build'
 for($id=0;$id -lt $areas.Count;$id++){
  $gone=$id -in $obsolete
  Assert-HawkTest ([WhiteHawk.Frames]::Retired($id) -eq $gone -and ($areas[$id].Size.X -eq 0) -eq $gone) "retired frame $id"
 }
 foreach($seq in @($data.clips)+@($data.ascended)){
  foreach($id in $seq.Keys){Assert-HawkTest ($id -notin $obsolete) "retired clip $id"}
 }
 foreach($seq in @($data.chase.Values)+@($data.idle)){
  foreach($id in $seq){Assert-HawkTest ($id -notin $obsolete) "retired chase or idle $id"}
 }
 foreach($name in 'boss','abyss','omen'){
  $sheet=[array]::IndexOf($sheets,$name)
  $pic=[Drawing.Bitmap]::new("$pwd/art/motion/$name.png")
  try{
   $height=@{boss=804;abyss=826;omen=1254}[$name]
   Assert-HawkTest ($pic.Height -eq $height -and $pic.Width -eq 1254) "sheet size $name"
   foreach($id in ($sheet*9)..($sheet*9+8)){
    if($id -in $obsolete){continue}
    Assert-HawkTest ($areas[$id].End.X -le $pic.Width -and $areas[$id].End.Y -le $height) "clipped $name $id"
   }
   if($name -eq 'omen'){
    $delta=[WhiteHawk.Motion]::EscapePoint([Godot.Vector2]::Zero)
    $cell=$areas[157]
    $x=[int]($cell.Position.X+$cell.Size.X*.5-$delta.X/.879)
    $y=[int]($cell.End.Y+$delta.Y/.879)
    Assert-HawkTest ($x -eq 420 -and $y -eq 503 -and $pic.GetPixel($x,$y).A -gt 160) 'escape flash at mirrored sword point'
   }
  }finally{$pic.Dispose()}
 }
 foreach($fps in 24,30,60,120){
  $last=-1;$order=@()
  for($step=-2*$fps;$step -le .58*$fps;$step++){
   $age=$step/$fps
   $id=[WhiteHawk.Motion]::LegendRider($age)
   if($id -ne $last){$order+=$id;$last=$id}
   if($age -lt 0){Assert-HawkTest ($id -eq 156) 'escape prepared on pickup'}
   $foot=[WhiteHawk.Motion]::EscapeFoot(1,$age)
   $dx=@{156=0;157=45;158=48}[$id]
   $dy=@{156=235;157=217;158=216}[$id]
   $head=[Godot.Vector2]::new($foot.X+$dx,$foot.Y-$dy)
   if($step -gt -2*$fps){
    Assert-HawkTest ($head.X -ge $prev.X-.01 -and $head.DistanceTo($prev) -lt 1550/$fps) "rider teleport at $fps fps $step"
   }
   $prev=$head
  }
  Assert-HawkTest (($order -join ',') -eq '156,157,158') "escape timeline $fps"
 }
 'PASS card 79 pickup, single release, landing at 24/30/60/120 fps, sword tip, 15 retired frames, three atlas bounds'
}
