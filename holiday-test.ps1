# Offline coverage and resource check. Visual fit is checked separately in game.
$ErrorActionPreference='Stop'
. "$PSScriptRoot/host.ps1"
$t=$m.GetType('WhiteHawk.Noel',$true)
$fits=$t.GetField('fits',[Reflection.BindingFlags]'Static,NonPublic').GetValue($null)
$ids=@(18..68)+@(72..86)+@(90..116)+@(126..167)+@(200..217)+@(220..243)+@(250..265)+@(270,271)+@(280..291)+@(300..309)+@(330..335)+@(340..393)+@(400..444)+@(450..464)+@(470..481)
foreach($i in $ids){
 $p=$fits[$i]
 if($p.Width -le 0 -or $p.Width -gt 100 -or $p.X -le 0 -or $p.X -gt 100 -or $p.Y -lt 0 -or $p.Y -gt 100){throw "Invalid hat at $i"}
}
foreach($i in @(69..71)+@(87..89)+@(117..125)){if($fits[$i].Width){throw "Retired frame $i"}}
$hat=$m.GetManifestResourceStream('yule.png')
try{
 $embedded=Get-FileHash -InputStream $hat
 if($embedded.Hash -ne (Get-FileHash "$PSScriptRoot/art/holiday/yule.png").Hash){throw 'Wrong yule.png'}
}finally{$hat.Dispose()}
if(![WhiteHawk.HawkOptions]::圣诞帽){throw 'Christmas default'}
[WhiteHawk.HawkOptions]::圣诞帽=$false
if([WhiteHawk.HawkOptions]::圣诞帽){throw 'Disable hats'}
$shader=Get-Content "$PSScriptRoot/dream.gdshader" -Raw
if(!$shader.Contains('hero.rgb=casque(hero.rgb,q,a,px);') -or !$shader.Contains('uniform sampler2D rider')){throw 'Review procession anchors'}
"PASS $($ids.Count) holiday placements, excluded retired cels, settings, selection and PNG $($embedded.Hash)"
