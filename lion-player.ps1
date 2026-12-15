. ./host.ps1
function Get-EmbeddedMedia($path){[Convert]::ToBase64String([IO.File]::ReadAllBytes((Resolve-Path $path)))}
$frames=foreach($idx in 108..116){
 $r=[WhiteHawk.Frames]::Regions[$idx]
 ,@($r.Position.X,$r.Position.Y,$r.Size.X,$r.Size.Y)
}
$keys=foreach($pose in [WhiteHawk.LionRig]::Keys){
 $panels=foreach($p in $pose.Art){
  $line=@('#'+$p.Ink.ToHtml($false))
  foreach($v in $p.Points){$line+=[math]::Round($v.X,1);$line+=[math]::Round($v.Y,1)}
  ,$line
 }
 @{panels=$panels;tip=@($pose.Tip.X,$pose.Tip.Y)}
}
$scenes=foreach($dist in 190,660,1480){
 foreach($y in -105,-183,-261){
  foreach($n in 1,2,3,5){
   $aim=[Godot.Vector2]::new($dist,$y)
   $duration=[int](1000*([WhiteHawk.LionRig]::Duration+($n-1)*[WhiteHawk.LionRig]::Beat))
   $track=for($ms=0;$ms -le $duration;$ms+=5){
    $t=[single]($ms/1000)
    $v=[WhiteHawk.LionRig]::Anchor($t,$n,$aim)
    ,@([WhiteHawk.LionRig]::Frame($t,$n),[math]::Round($v.X,2),[math]::Round($v.Y,2))
   }
   $hits=@(0..($n-1)|ForEach-Object {[int](1000*[WhiteHawk.LionRig]::Hit($_))})
   @{x=$dist;y=$y;n=$n;track=$track;hits=$hits;duration=$duration}
  }
 }
}
$waves=@{}
foreach($file in Get-ChildItem art/FoleyMix/Berserker_*.wav){$waves[$file.BaseName.Substring(10)]=Get-EmbeddedMedia $file.FullName}
$data=@{frames=$frames;keys=$keys;scenes=$scenes;atlas=(Get-EmbeddedMedia art/motion/armor.png);waves=$waves}|ConvertTo-Json -Compress -Depth 9
(Get-Content lion-player.html -Raw).Replace('/*timeline*/null',$data)|Set-Content ../狮子斩回放.html -Encoding utf8
