$knight=@{scale=@(144..161|ForEach-Object {[WhiteHawk.Motion]::KnightScale($_)});track=@();hit=@()}
$checks=0
foreach($move in 0..3){
 $clip=[WhiteHawk.Clips]::Bosses[1][$move]
 $contact=[WhiteHawk.Motion]::BossContact(4,$move)
 $knight.hit+=$contact
 $track=foreach($sample in 0..200){
  $u=$sample/200.0
  $pt=[WhiteHawk.Motion]::KnightStep($move,$u,[Godot.Vector2]::new(-610,-166))
  if($sample -in 0,200){Assert-HawkTest ($pt.Length() -lt .01) 'knight rest'}
  ,@($clip.At($u),[math]::Round($pt.X,2),[math]::Round($pt.Y,2))
 }
 $knight.track+=,$track
 foreach($dist in 185,610,1500){foreach($height in -108,-180,-260){
  $aim=[Godot.Vector2]::new(-$dist,$height)
  foreach($fps in 30,60,120){
   $u=[math]::Ceiling($contact*$clip.Seconds*$fps)/($fps*$clip.Seconds)
   $pt=[WhiteHawk.Motion]::KnightStep($move,$u,$aim)
   Assert-HawkTest ($clip.At($u) -eq @(148,151,157,161)[$move]) "knight contact pose $move $fps"
   if($move -ne 3){
    $tip=[WhiteHawk.Motion]::KnightTip($move)
    Assert-HawkTest ([math]::Abs($pt.X+$tip.X-$aim.X) -lt .01 -and [math]::Abs($pt.Y+$tip.Y-$aim.Y) -lt .01) 'knight anchor'
   }
   $checks++
  }
 }}
}
Assert-HawkTest ([WhiteHawk.Frames]::Regions.Count -eq 162) 'atlas count'
"PASS $checks knight contacts, 804 timeline samples"
Add-Type -AssemblyName System.Drawing
foreach($row in @(@(148,'thorn'),@(151,'thorn'),@(157,'omen'),@(160,'omen'))){
 $n=$row[0]
 $atlas=[Drawing.Bitmap]::new("$pwd/art/motion/"+$row[1]+".png")
 try{
  $r=[WhiteHawk.Frames]::Regions[$n]
  $tip=[WhiteHawk.Motion]::KnightTip([array]::IndexOf(@(148,151,157,160),$n))
  $ratio=[WhiteHawk.Motion]::KnightScale($n)
  $px=[int]($r.Position.X+$r.Size.X*.5+$tip.X/$ratio)
  $py=[int]($r.Position.Y+$r.Size.Y+$tip.Y/$ratio)
  Assert-HawkTest ($atlas.GetPixel($px,$py).A -gt 160) "missing ink at $n ($px,$py)"
 }finally{$atlas.Dispose()}
}
'PASS knight atlas contact pixels'
