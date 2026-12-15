param([string]$Steam='C:/Program Files (x86)/Steam/steamapps')
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$b="$Steam/common/Slay the Spire 2/data_sts2_windows_x86_64"
$lib="$Steam/workshop/content/2868840/3737335127/BaseLib/BaseLib.dll"
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.dll"
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.CSharp.dll"
$paths=@(Get-ChildItem "$b/*.dll" |Where-Object { $_.Name -notlike "*Native.dll" -and $_.Name -match '^(System\.|netstandard|mscorlib|sts2\.|GodotSharp\.|0Harmony|SmartFormat|MegaCrit)' } |ForEach-Object FullName)+@($lib)
$refs=[Microsoft.CodeAnalysis.MetadataReference[]]($paths|ForEach-Object {[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($_)})
$src=[Microsoft.CodeAnalysis.SyntaxTree[]](Get-ChildItem *.cs|ForEach-Object {[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText($_.FullName),$null,$_.Name)})
$opt=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary)
$c=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('Griffith',$src,$refs,$opt)
$stream=[IO.MemoryStream]::new()
$r=$c.Emit($stream)
$r.Diagnostics|Where-Object Severity -ne Hidden|ForEach-Object ToString
if(!$r.Success){throw "Compile failed"}
[IO.File]::WriteAllBytes("$PSScriptRoot/Griffith/Griffith.dll",$stream.ToArray())
"Compiled $($stream.Length)"

