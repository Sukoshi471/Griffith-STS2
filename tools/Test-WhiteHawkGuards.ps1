#requires -Version 7.2
# Negative controls for the built package checker and isolated build.
# All invalid inputs live in memory or in a fresh, ignored test directory.
param(
 [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+(-[a-zA-Z0-9.-]+)?$')][string]$Version,
 [Parameter(Mandatory)][string]$Package,
 [Parameter(Mandatory)][string]$CompareTo,
 [string]$Steam='C:/Program Files (x86)/Steam/steamapps'
)
$ErrorActionPreference='Stop'
$project=(Get-Item -LiteralPath "$PSScriptRoot/..").FullName
# A real, verified package is the positive control. Use the same PE reader
# and lock file for the deliberately incomplete assembly fixtures below.
. "$PSScriptRoot/Test-WhiteHawkPackage.ps1" -Version $Version -Package $Package -CompareTo $CompareTo -Candidate -Json | Out-Null

Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.dll"
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.CSharp.dll"
$source='namespace WhiteHawk { public static class HawkBuild { public const string Version="'+$Version+'"; } }'
$trees=[Microsoft.CodeAnalysis.SyntaxTree[]]@([Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText($source))
$refs=[Microsoft.CodeAnalysis.MetadataReference[]]@([Microsoft.CodeAnalysis.MetadataReference]::CreateFromFile([object].Assembly.Location))
$options=[Microsoft.CodeAnalysis.CSharp.CSharpCompilationOptions]::new([Microsoft.CodeAnalysis.OutputKind]::DynamicallyLinkedLibrary)
$stub=[Microsoft.CodeAnalysis.CSharp.CSharpCompilation]::Create('PackageFixture',$trees,$refs,$options)
foreach($kind in 'missing','replaced'){
 $resources=[Microsoft.CodeAnalysis.ResourceDescription[]]@()
 if($kind -eq 'replaced'){
  $provider=[Func[IO.Stream]]{[IO.MemoryStream]::new([byte[]]::new(7680))}
  $resources=[Microsoft.CodeAnalysis.ResourceDescription[]]@([Microsoft.CodeAnalysis.ResourceDescription]::new('CombatFoley.bin',$provider,$false))
 }
 $buffer=[IO.MemoryStream]::new()
 try{
  $emit=$stub.Emit($buffer,$null,$null,$null,$resources)
  if(!$emit.Success){throw ($emit.Diagnostics -join ' ')}
  $expected=if($kind -eq 'missing'){'FOLEY: no embedded CombatFoley.bin'}else{'FOLEY: bank differs from approved recordings'}
  try{[void](Test-HawkAssembly $buffer.ToArray());throw "Accepted $kind audio"}
  catch{if(!$_.Exception.Message.StartsWith($expected)){throw}}
  "PASS package checker rejected $kind combat bank"
 }finally{$buffer.Dispose()}
}

if(!$seal){
 # Change one expected digest in memory only, then try the real DLL again.
 $picture=$inventory.images[0].name
 $original=$expectedArt[$picture]
 $expectedArt[$picture]='0'*64
 try{
  $bytes=[IO.File]::ReadAllBytes((Get-Item -LiteralPath (Join-Path $CompareTo 'Griffith.dll')).FullName)
  [void](Test-HawkAssembly $bytes)
  throw 'Accepted changed art'
 }catch{if($_.Exception.Message -cne "ART: changed image $picture"){throw}}
 finally{$expectedArt[$picture]=$original}
 'PASS package checker rejected image digest mismatch'
}

# Mirror the old ../../art fallback. A bad build could silently borrow this
# file, then fail for an unrelated reason. Require the exact first error.
$fixture=Join-Path $project ("dist/guard-fixtures/"+[guid]::NewGuid().ToString('N'))
$inner="$fixture/job/source"
foreach($sub in "$fixture/art/story","$inner/Core","$inner/i18n","$inner/Griffith"){
 [void][IO.Directory]::CreateDirectory($sub)
}
'outside candidate' | Set-Content -LiteralPath "$fixture/art/story/eclipse-choice.png"
Copy-Item -LiteralPath "$project/build.ps1" -Destination $inner
Copy-Item -LiteralPath "$project/Core/ChasePlan.cs","$project/Core/zhs.json" -Destination "$inner/Core"
Copy-Item -LiteralPath "$project/Griffith/Griffith.json" -Destination "$inner/Griffith"
$envForTest=@('-NoProfile','-File',"$inner/build.ps1",'-Steam',$Steam)
# The independent Christmas overlay must come from the same checkout.
[void][IO.Directory]::CreateDirectory("$fixture/art/holiday")
'outside candidate' | Set-Content -LiteralPath "$fixture/art/holiday/yule.png"
$hatFailure=& pwsh @envForTest 2>&1
if(!$LASTEXITCODE -or ($hatFailure -join ' ') -notmatch 'Missing required asset in source tree: art/holiday/yule\.png'){
 throw "Expected missing in-tree yule.png. Actual output: $hatFailure"
}
'PASS isolated build rejected a holiday sheet outside the source tree'
[void][IO.Directory]::CreateDirectory("$inner/art/holiday")
Copy-Item -LiteralPath "$project/art/holiday/yule.png" -Destination "$inner/art/holiday"
# The five new combat sheets precede eclipse-choice in the build order.
# Probe the first sheet, then supply those five to exercise the original fallback test.
[void][IO.Directory]::CreateDirectory("$fixture/art/oath")
'outside candidate' | Set-Content -LiteralPath "$fixture/art/oath/load-step.png"
$probeFailure= & pwsh @envForTest 2>&1
if(!$LASTEXITCODE -or ($probeFailure -join ' ') -notmatch 'Missing required asset in source tree: art/oath/load-step\.png'){
 throw "Expected missing in-tree load-step.png. Actual output: $probeFailure"
}
'PASS isolated build rejected a combat sheet outside the source tree'
[void][IO.Directory]::CreateDirectory("$inner/art/oath")
foreach($sheet in 'load-step.png','load-apex.png','steel-deflect.png','recovery-strip.png','recovery-guard.png'){
 Copy-Item -LiteralPath "$project/art/oath/$sheet" -Destination "$inner/art/oath"
}
$failure= & pwsh @envForTest 2>&1
if(!$LASTEXITCODE -or ($failure -join ' ') -notmatch 'Missing required asset in source tree: art/story/eclipse-choice\.png'){
 throw "Expected a missing in-tree image error. Actual output: $failure"
}
'PASS isolated build rejected an old image outside the source tree'

# Use the sealed release number with different contents. No installed files are touched.
$probe="$fixture/manifest-only"
[void][IO.Directory]::CreateDirectory($probe)
$published=$lock.packages.Keys|Where-Object {$lock.packages[$_].channel -eq 'release'}|Select-Object -First 1
@{id='Griffith';version=$published}|ConvertTo-Json|Set-Content -LiteralPath "$probe/Griffith.json"
'wrong library'|Set-Content -LiteralPath "$probe/Griffith.dll"
$check=& "$project/tools/Show-WhiteHawkState.ps1" -Base HEAD -InstallDir $probe -Json |ConvertFrom-Json
if($check.installedVersion -ne $published -or !$check.installCheck.Contains('mismatch Griffith.dll') -or !$check.installCheck.Contains('missing or linked Griffith.pck')){
 throw "Sealed version with swapped DLL and missing PCK: $($check.installCheck)"
}
'PASS state check caught an incorrect DLL and missing PCK under a sealed version'
