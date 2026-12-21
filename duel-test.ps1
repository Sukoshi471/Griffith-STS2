param([string]$LegacyHawkSheet="$PSScriptRoot/../SteadyGap/art/motion/hawk.png")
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
foreach($extra in 0..2){foreach($sword in 0,2,3,4){foreach($strength in 0..5){
 $a=([WhiteHawk.Flight]::Strike(1,$false,$sword)+$strength)*(1+$extra)
 $b=([WhiteHawk.Flight]::ChaseDamage(2,$false,$sword,(2+$extra),$strength)+$strength)*(2+$extra)
 $total++
 if($b -lt $a){$loss++;"drop $extra extra, sword $sword, str $strength, $a -> $b"}
}}}
"rank regressions $loss / $total"
Assert-Duel ($loss -eq 0) "rank regression"
foreach($extra in 0..2){foreach($sword in 0,2,3,4){foreach($strength in 0..20){
 $hits=2+$extra
 $base=[WhiteHawk.Flight]::Strike(2,$false,0)
 $now=[WhiteHawk.Flight]::ChaseDamage(2,$false,$sword,$hits,$strength)
 if(($base+$strength)*$hits -ge (5+$strength)*($hits-1)){Assert-Duel ($now -eq $base+$sword) 'unneeded boost'}
 Assert-Duel ($now -eq [WhiteHawk.Flight]::ChaseDamage(2,$false,0,$hits,$strength)+$sword) 'full Dragon Slayer stack after rounding'
 Assert-Duel ([WhiteHawk.Flight]::ChaseDamage(2,$true,$sword,$hits,$strength) -eq (4+$sword)) 'Zodd'
}}}
'PASS 252 bonus and Zodd comparisons'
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
 $ratio=[WhiteHawk.Motion]::ArmorScale(.344,0)/370
 $cross=[int]($r.Position.X+$r.Size.X*.5+163)
 $start=[int]$r.Position.Y
 $end=[int]($start+$r.Size.Y-1)
 $solid=@($start..$end|Where-Object {$atlas.GetPixel($cross,$_).A -gt 128})
 $mid=($end+1-($solid|Measure-Object -Average).Average)*$ratio
 Assert-Duel ($solid.Count -gt 15 -and [math]::Abs($mid-162.5*$ratio) -le 2) "atlas contact $mid"
 "PASS armor 112 painted centerline $([math]::Round($mid,1))"
}finally{$atlas.Dispose()}
$tip=[WhiteHawk.LionRig]::Keys[18].Tip
Assert-Duel ([math]::Abs($tip.X-178) -lt 3 -and [math]::Abs($tip.Y+8) -lt 3) 'tip continuity at atlas transition'
Assert-Duel ([WhiteHawk.LionRig]::Frame(.349,3) -eq -19 -and [WhiteHawk.LionRig]::Frame(.350,3) -eq 112) 'air to contact'
"PASS tip offset $tip"
foreach($hits in 1..5){
 $previous=0
 foreach($ms in -10..600){
  $offset=[WhiteHawk.Duel]::Recovery($ms/1000,$hits)
  Assert-Duel ([math]::Abs($previous-$offset) -lt 1.45) 'recoil jump'
  if($ms -le 0 -or $ms -ge 115*($hits-1) -or $ms%115 -eq 0){Assert-Duel ($offset -lt .001) 'recoil outside interval'}
  $previous=$offset
 }
}
'PASS 3055 recoil samples'
# SwordStep also tests the original form-0 registration. Keep this fixture outside the live atlases.
$checked=0
foreach($form in 0,2){
 $idx=if($form){13}else{1}
 $file=if($form){"$pwd/art/motion/forms.png"}else{$LegacyHawkSheet}
 $atlas=[Drawing.Bitmap]::new($file)
 $anchor=[WhiteHawk.Motion]::SwordAnchor($form)
 try{
  $r=[WhiteHawk.Frames]::Regions[$idx]
  $px=[int]($r.Position.X+$r.Size.X*.5+$anchor.X*355/310)
  $py=[int]($r.Position.Y+$r.Size.Y+$anchor.Y*355/310)
  Assert-Duel ($atlas.GetPixel($px,$py).A -gt 150) "blade pixel $form $px $py"
 }finally{$atlas.Dispose()}
 foreach($style in [WhiteHawk.Duel]::All){
  if($style.Key -in 32,37){continue}
  $counts=if($style.Key -in 31,89){2,3}else{1}
  foreach($hits in $counts){
   foreach($distance in 190,650,1520){foreach($height in -114,-172,-267){
    $aim=[Godot.Vector2]::new($distance,$height)
    $len=$style.Seconds+.115*($hits-1)
    foreach($i in 0..($hits-1)){
     $target=[WhiteHawk.Motion]::SwordTarget($form,$aim,$i)
     foreach($fps in 30,60,120){
      $at=$style.Contact($i,$hits)
      $u=[math]::Ceiling($at*$len*$fps)/($len*$fps)
      $frame=0;[single]$phase=0
      $foot=[WhiteHawk.Motion]::SwordStep($style,$form,$u,$hits,$aim,[ref]$frame,[ref]$phase)
      Assert-Duel ($frame -eq $idx -and [math]::Abs($foot.X+$anchor.X-$target.X) -lt .02 -and [math]::Abs($foot.Y+$anchor.Y-$target.Y) -lt .02) "blade $form $($style.Name) $i/$hits $fps $u $frame $foot $target"
      $checked++
     }
    }
   }}
  }
 }
}
"PASS $checked melee contacts at 30/60/120 fps"

