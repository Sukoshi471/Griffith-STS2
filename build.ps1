param([string]$Steam='C:/Program Files (x86)/Steam/steamapps')
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$b="$Steam/common/Slay the Spire 2/data_sts2_windows_x86_64"
$lib="$Steam/workshop/content/2868840/3737335127/BaseLib/BaseLib.dll"
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.dll"
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.CSharp.dll"
$paths=@(Get-ChildItem "$b/*.dll" |Where-Object { $_.Name -notlike "*Native.dll" -and $_.Name -match '^(System\.|netstandard|mscorlib|sts2\.|GodotSharp\.|0Harmony|SmartFormat|MegaCrit)' } |ForEach-Object FullName)+@($lib)
$refs=[Microsoft.CodeAnalysis.MetadataReference[]]($paths|ForEach-Object {[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($_)})
# Allow only the runtime sources. Never search exports, tests or other worktrees.
$runtime=@(Get-ChildItem -LiteralPath $PSScriptRoot -File -Filter '*.cs')+@(Get-Item -LiteralPath "$PSScriptRoot/Core/ChasePlan.cs")
$src=[Microsoft.CodeAnalysis.SyntaxTree[]]($runtime|Sort-Object FullName|ForEach-Object {
 $name=[IO.Path]::GetRelativePath($PSScriptRoot,$_.FullName).Replace('\','/')
 [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText($_.FullName),$null,$name)
})
# The Simplified Chinese editing table keeps the original lookup strings stable for all other languages.
$locales=@(Get-ChildItem "$PSScriptRoot/i18n/*.json")+@(Get-Item -LiteralPath "$PSScriptRoot/Core/zhs.json")
$tables=$locales | Sort-Object Name | ForEach-Object {
 $raw=[IO.File]::ReadAllBytes($_.FullName)
 $buf=[IO.MemoryStream]::new()
 $zip=[IO.Compression.GZipStream]::new($buf,[IO.Compression.CompressionLevel]::Optimal,$true)
 $zip.Write($raw,0,$raw.Length);$zip.Dispose()
 '["'+$_.BaseName+'"]="'+[Convert]::ToBase64String($buf.ToArray())+'"'
}
$src+=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText(('namespace WhiteHawk; public static partial class HawkText { static readonly Dictionary<string,string> Packed=new(){'+($tables -join ',')+'}; }'))
$version=(Get-Content Griffith/Griffith.json -Raw |ConvertFrom-Json).version
if($version -notmatch '^[0-9A-Za-z.-]+$'){throw 'Invalid manifest version'}
$src+=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText(('namespace WhiteHawk; public static class HawkBuild { public const string Version="'+$version+'"; }'))
$opt=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary)
$c=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('Griffith',[Microsoft.CodeAnalysis.SyntaxTree[]]$src,$refs,$opt)
$stream=[IO.MemoryStream]::new()
$resources=[Microsoft.CodeAnalysis.ResourceDescription[]]@(foreach($file in 'yule.png','load-step.png','load-apex.png','steel-deflect.png','recovery-strip.png','recovery-guard.png','eclipse-choice.png','femto.png','light.png','seated.png','mounted.png','rider-motion.png','sword-ridge.png','grips.png','fifth-stone.png','sword-dawn.png','captain.png','banner-grip.png','iron-call.png','sweep.png','iron-sweep.png','low-sweep.png','sweep-turn.png','decree.png','three-hilts.png','burrow.png','watch.png','witness.png','skybrace.png','toll.png','air.png','standard.png','portcullis.png','pas.png','reply-a.png','reply-b.png','reply-c.png','reply-d.png','reply-e.png','give-way.png','give-way-rear.png','talon.png','talon-guard.png','talon-eye.png','hearth0.png','hearth1.png','hearth2.png','hearth3.png','hearth4.png','hearth5.png','hearth6.png'){
 $relative=switch($file){
  {$_ -in "femto.png","light.png","seated.png","mounted.png"} {"art/rebirth/$file"}
  'eclipse-choice.png' {'art/story/eclipse-choice.png'}
  'yule.png' {'art/holiday/yule.png'}
  'talon.png' {'art/motion/talon.png'}
  'talon-guard.png' {'Studio/guard.png'}
  'talon-eye.png' {'Studio/cinema.png'}
  {$_ -like "hearth*.png"} {"art/hearth/$file"}
  default {"art/oath/$file"}
 }
 $path=Join-Path $PSScriptRoot $relative
 if(!(Test-Path -LiteralPath $path -PathType Leaf)){throw "Missing required asset in source tree: $relative"}
 $provider=[Func[IO.Stream]]({[IO.File]::OpenRead($path)}.GetNewClosure())
 [Microsoft.CodeAnalysis.ResourceDescription]::new($file,$provider,$false)
})
foreach($name in (0..5|ForEach-Object {"puncture-$_.png";"puncture-gold-$_.png"})){
 $filePath=Join-Path $PSScriptRoot "art/silver/$name"
 if(!(Test-Path -LiteralPath $filePath -PathType Leaf)){throw "Missing sword effect: $name"}
 $readPng=[Func[IO.Stream]]({[IO.File]::OpenRead($filePath)}.GetNewClosure())
 $resources+=[Microsoft.CodeAnalysis.ResourceDescription]::new($name,$readPng,$false)
}
$bankPath=Join-Path $PSScriptRoot 'art/sound/CombatFoley.bin'
if(!(Test-Path -LiteralPath $bankPath)){throw "Missing battle recordings"}
# Validate the exact bytes being embedded, including builds from a clean checkout.
$bankBytes=[IO.File]::ReadAllBytes($bankPath)
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bankBytes)) -ne 'D41C51DA651D308B2955E2E4C5800E81772073C31CB3D0AE57C71F1AE6289609'){
 throw 'CombatFoley.bin does not match the approved 64-cue bank'
}
$bankReader=[Func[IO.Stream]]({[IO.MemoryStream]::new($bankBytes,$false)}.GetNewClosure())
$resources=[Microsoft.CodeAnalysis.ResourceDescription[]]($resources+[Microsoft.CodeAnalysis.ResourceDescription]::new("CombatFoley.bin",$bankReader,$false))
$r=$c.Emit($stream,$null,$null,$null,$resources)
$r.Diagnostics|Where-Object Severity -ne Hidden|ForEach-Object ToString
if(!$r.Success){throw "Compile failed"}
[IO.File]::WriteAllBytes("$PSScriptRoot/Griffith/Griffith.dll",$stream.ToArray())
"Compiled $($stream.Length)"
