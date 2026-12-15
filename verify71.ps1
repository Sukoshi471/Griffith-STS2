$ErrorActionPreference='Stop'
. ./build.ps1
$tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText((Get-Content Probe.cs.txt -Raw))
$bin=(Resolve-Path ./Griffith/Griffith.dll).Path
$refs+=[Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile($bin)
$c=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('Probe',[Microsoft.CodeAnalysis.SyntaxTree[]]@($tree),[Microsoft.CodeAnalysis.MetadataReference[]]$refs,[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::ConsoleApplication))
$ms=[IO.MemoryStream]::new()
$report=$c.Emit($ms)
if(!$report.Success){$report.Diagnostics|ForEach-Object ToString;throw "probe compile"}
[IO.File]::WriteAllBytes("$pwd/Probe.dll",$ms.ToArray())
dotnet exec --runtimeconfig "$b/sts2.runtimeconfig.json" --depsfile "$b/sts2.deps.json" ./Probe.dll "$b" (Split-Path $lib) (Split-Path $bin)
if($LASTEXITCODE){throw "Host exit $LASTEXITCODE"}

