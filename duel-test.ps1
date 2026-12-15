if(!("WhiteHawk.Duel" -as [type])){. ./host.ps1}
function Assert-Duel($ok,$msg){if(!$ok){throw $msg}}
$cards=Get-Content deck.json -Raw|ConvertFrom-Json
$seen=@{}
foreach($card in $cards){
 $style=[WhiteHawk.Duel]::Find($card.id)
 Assert-Duel (($null -ne $style) -eq [WhiteHawk.CrimsonEgg]::Sword($card.id)) "mapping $($card.name)"
 if(!$style){continue}
 Assert-Duel ($card.name -eq $style.Name -and !$seen.ContainsKey(($style.Poses -join ','))) 'name or poses'
 $seen[($style.Poses -join ',')]=$true
 foreach($n in 1,2,3){
  $prev=0
  for($i=0;$i -lt $n;$i++){
   $at=$style.Contact($i,$n)
   Assert-Duel ($at -gt $prev -and $at -lt 1) 'contact'
   $prev=$at
  }
 }
}
Assert-Duel ($seen.Count -eq 12) 'twelve skills'
foreach($n in 1..5){foreach($i in 0..($n-1)){
 $seconds=[WhiteHawk.Duel]::Lion($i,$n)*(.56+.115*($n-1))
 Assert-Duel ([math]::Abs($seconds-(.35+.115*$i)) -lt .0001) 'lion contact'
}}
"PASS 12 sword timelines and 15 lion contacts"
$loss=0;$total=0
foreach($extra in 0..2){foreach($sword in 0,2,3){foreach($strength in 0..5){
 $a=([WhiteHawk.Flight]::Strike(1,$false,$sword)+$strength)*(1+$extra)
 $b=([WhiteHawk.Flight]::ChaseDamage(2,$false,$sword,(2+$extra),$strength)+$strength)*(2+$extra)
 $total++
 if($b -lt $a){$loss++;"drop $extra extra, sword $sword, str $strength, $a -> $b"}
}}}
"rank regressions $loss / $total"
Assert-Duel ($loss -eq 0) "rank regression"
foreach($extra in 0..2){foreach($sword in 0,2,3){foreach($strength in 0..20){
 $hits=2+$extra
 $base=[WhiteHawk.Flight]::Strike(2,$false,$sword)
 $now=[WhiteHawk.Flight]::ChaseDamage(2,$false,$sword,$hits,$strength)
 if(($base+$strength)*$hits -ge (5+$sword+$strength)*($hits-1)){Assert-Duel ($now -eq $base) 'unneeded boost'}
 Assert-Duel ([WhiteHawk.Flight]::ChaseDamage(2,$true,$sword,$hits,$strength) -eq (4+$sword)) 'Zodd'
}}}
'PASS 189 bonus and Zodd comparisons'
$frames=[WhiteHawk.LionRig]::Keys
Assert-Duel ($frames.Count -eq 19 -and $frames[0].Head.Y -lt 0 -and $frames[9].Head.Y -gt 0 -and $frames[18].Head.Y -lt 0) 'flip inversion'
foreach($mesh in [WhiteHawk.LionRig]::Meshes){
 Assert-Duel ($mesh.Indices.Length%3 -eq 0 -and $mesh.Colors.Length -eq $mesh.Points.Length -and ($mesh.Indices|Measure-Object -Maximum).Maximum -lt $mesh.Points.Length) 'air mesh'
}
foreach($distance in 190,660,1480){
 foreach($height in -105,-183,-261){
  $aim=[Godot.Vector2]::new($distance,$height)
  foreach($hits in 1..5){
   foreach($i in 0..($hits-1)){
    $sec=[WhiteHawk.LionRig]::Hit($i)
    $foot=[WhiteHawk.LionRig]::LandingFoot($sec,$hits,$aim)
    Assert-Duel ($foot.X+142 -eq $distance -and $foot.Y-141 -eq $height) 'strike point'
    foreach($fps in 30,60,120){
     $t=[math]::Ceiling([double]$sec*$fps)/$fps
     Assert-Duel ([WhiteHawk.LionRig]::LandingPose($t,$hits) -eq 112) "frame at $fps fps $i"
    }
   }
  }
 }
}
'PASS 19 articulated poses, 135 contact anchors and 405 sampled hit frames'
Add-Type -AssemblyName System.Drawing
$atlas=[Drawing.Bitmap]::new((Resolve-Path art/motion/armor.png).Path)
try{
 $r=[WhiteHawk.Frames]::Regions[112]
 $ratio=323/370
 $cross=[int]($r.Position.X+$r.Size.X*.5+142/$ratio)
 $start=[int]$r.Position.Y
 $end=[int]($start+$r.Size.Y-1)
 $solid=@($start..$end|Where-Object {$atlas.GetPixel($cross,$_).A -gt 128})
 $mid=($end+1-($solid|Measure-Object -Average).Average)*$ratio
 Assert-Duel ($solid.Count -gt 15 -and [math]::Abs($mid-141) -le 2) "atlas contact $mid"
 "PASS armor 112 painted centerline $([math]::Round($mid,1))"
}finally{$atlas.Dispose()}
$tip=[WhiteHawk.LionRig]::Keys[18].Tip
Assert-Duel ([math]::Abs($tip.X-178) -lt 3 -and [math]::Abs($tip.Y+8) -lt 3) 'tip continuity at atlas transition'
Assert-Duel ([WhiteHawk.LionRig]::Frame(.349,3) -eq -19 -and [WhiteHawk.LionRig]::Frame(.350,3) -eq 112) 'air to contact'
"PASS tip offset $tip"
