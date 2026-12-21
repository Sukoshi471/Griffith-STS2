# Read the compiled frame and registration data for the offline atlas viewer.
param([Parameter(Mandatory)][string]$OutputFile)
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
. ./host.ps1
$motion=[WhiteHawk.Motion]
$cuts=$motion.GetField('cuts','NonPublic,Static').GetValue($null)
$hawk=@{}
foreach($id in 0..101){
 $pose=$motion::HawkPose($id)
 if($pose -lt 0){continue}
 $root=$motion::RapierRoot($pose)
 $tip=$motion::RapierTip($pose)
 $hawk["$id"]=@($pose)+@($cuts[$pose])+@($root.X,$root.Y,$tip.X,$tip.Y)
}
$scale=$motion.GetMethod('MountedScale',[Reflection.BindingFlags]'NonPublic,Static')
$ease=$motion.GetMethod('Ease',[Reflection.BindingFlags]'NonPublic,Static')
$lead=$motion::CrestLeadMs(79)
$track=foreach($ms in (-$lead)..580){
 $age=[single]($ms/1000)
 $wind=[single][math]::Min(1,1+$ms/$lead)
 $rate=$ease.Invoke($null,@($wind))
 $frame=$motion::LegendRider($age)
 $p=$motion::EscapeFoot($rate,$age)
 $k=$scale.Invoke($null,@($frame))
 ,@($frame,$p.X,$p.Y,$k,$motion::LegendOpacity($wind,$age))
}
@{hawk=$hawk;lead=$lead;escape=$track;version=[WhiteHawk.HawkBuild]::Version}|ConvertTo-Json -Depth 6 -Compress|Set-Content -LiteralPath $OutputFile -Encoding utf8
