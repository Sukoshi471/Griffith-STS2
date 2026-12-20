#requires -Version 7.2
# Compare actual files with a Git tree, including files untracked on this branch.
# Reads objects without staging anything, creating objects, or updating refs.
param([string]$Base='main',[switch]$Json,
 [string]$InstallDir='C:/Program Files (x86)/Steam/steamapps/common/Slay the Spire 2/mods/Griffith')
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$root=(Get-Item -LiteralPath "$PSScriptRoot/..").FullName
Push-Location -LiteralPath $root
try {
 $gitSettings=@('--no-optional-locks','-c',"safe.directory=$($root.Replace('\','/'))",'-c','core.quotepath=false')
 function Read-HawkGit {
  $r=& git @gitSettings @args
  if($LASTEXITCODE){throw "git failed: $args"}
  $r
 }
 $ref=Read-HawkGit rev-parse --verify --end-of-options "$Base^{commit}"
 $head=Read-HawkGit rev-parse HEAD
 $branch=Read-HawkGit branch --show-current
 $known=@{}
 foreach($line in (Read-HawkGit ls-tree -r $ref)){
  if($line -notmatch '^100[0-7]{3} blob ([0-9a-f]+)\t(.+)$'){throw "Unexpected tree entry: $line"}
  if(!$Matches[2].StartsWith('dist/')){$known[$Matches[2]]=$Matches[1]}
 }
 function Get-HawkPath($file){[IO.Path]::GetRelativePath($root,$file.FullName).Replace('\','/')}
 $missing=@($known.Keys|Where-Object {!(Test-Path -LiteralPath $_ -PathType Leaf)}|Sort-Object)
 $paths=@($known.Keys|Where-Object {$_ -notin $missing}|Sort-Object)
 if(!$paths.Count){throw 'No matching project files'}
 $OutputEncoding=[Text.UTF8Encoding]::new($false)
 # Match tracked line endings on Windows. No -w, so no writes to .git.
 $hashes=@($paths | git @gitSettings -c core.autocrlf=true -c core.safecrlf=false hash-object --stdin-paths)
 if($LASTEXITCODE -or $hashes.Count -ne $paths.Count){throw 'Incomplete comparison'}
 $changed=@(for($i=0;$i -lt $paths.Count;$i++){if($hashes[$i] -ne $known[$paths[$i]]){$paths[$i]}})
 # List new files only in the source and resource areas. Never harvest the
 # entire Studio, installed game, private music, backups or output directories.
 $inputs=@(Get-ChildItem -File | Where-Object Extension -in '.cs','.ps1','.py','.gd','.gdshader','.tscn','.json','.md','.godot')
 foreach($dir in 'tools','art','i18n','Core','tests'){
  if(Test-Path -LiteralPath $dir){$inputs+=@(Get-ChildItem -LiteralPath $dir -Recurse -File)}
 }
 $added=@($inputs|ForEach-Object {Get-HawkPath $_}|Where-Object {!$known.ContainsKey($_)}|Sort-Object)
 $lock=Get-Content -Raw -LiteralPath "$PSScriptRoot/whitehawk.lock.json"|ConvertFrom-Json -AsHashtable
 $release=@($lock.packages.Keys | Where-Object {$lock.packages[$_].channel -eq 'release'} | Sort-Object {[version]$_} -Descending | Select-Object -First 1)
 $installed=$null
 $status='manifest not found'
 $fileHashes=[ordered]@{}
 $manifest=Join-Path $InstallDir 'Griffith.json'
 if(Test-Path -LiteralPath $manifest -PathType Leaf){
  $installed=(Get-Content -LiteralPath $manifest -Raw|ConvertFrom-Json).version
  $seal=$lock.packages[$installed]
  $issues=@()
  $status=if($seal){'matched'}else{'unregistered'}
  foreach($name in 'Griffith.json','Griffith.dll','Griffith.pck'){
   $item=Get-Item -LiteralPath (Join-Path $InstallDir $name) -ErrorAction SilentlyContinue
   if(!$item -or $item.PSIsContainer -or $item.LinkType){$issues+="missing or linked $name";continue}
   $fileHashes[$name]=(Get-FileHash -LiteralPath $item.FullName).Hash
   if($seal -and $fileHashes[$name] -ne $seal.files[$name]){$issues+="mismatch $name"}
  }
  if($issues.Count){$status=$issues -join ', '}
 }
 $result=[ordered]@{
  latestSealedRelease=($release -join ''); installedVersion=$installed
  installDir=$InstallDir; installCheck=$status; installedFiles=$fileHashes
  branch=$branch; head=$head; base=$Base; baseCommit=$ref
  rootCsInHead=@(Read-HawkGit ls-tree --name-only HEAD|Where-Object {$_ -like '*.cs'}).Count
  rootCsInBase=@($known.Keys|Where-Object {$_ -match '^[^/]+\.cs$'}).Count
  rootCsOnDisk=@(Get-ChildItem -File -Filter '*.cs').Count
  rootManifest=(Get-Content -LiteralPath 'Griffith/Griffith.json' -Raw|ConvertFrom-Json).version
  changed=$changed; missing=$missing; added=$added
 }
 if($Json){$result|ConvertTo-Json -Depth 5;return}
 "Branch $branch @ $head / base $Base @ $ref"
 "Sealed release $($result.latestSealedRelease) / installed $installed ($status)"
 "Root C# files: HEAD $($result.rootCsInHead), base $($result.rootCsInBase), disk $($result.rootCsOnDisk). Root manifest $($result.rootManifest)."
 if($head -ne $ref){Write-Warning 'HEAD differs from base. Review the integration base before building.'}
 "Compared with $Base (excluding dist): $($changed.Count) changed, $($missing.Count) missing, $($added.Count) new in scanned paths."
 $changed|ForEach-Object {"M $_"}
 $missing|ForEach-Object {"D $_"}
 $added|Where-Object {$_ -notlike 'art/*'}|ForEach-Object {"+ $_"}
 $added|Where-Object {$_ -like 'art/*'}|Group-Object {($_ -split '/')[1]}|ForEach-Object {"+ art/$($_.Name) ($($_.Count) files, use -Json for paths)"}
} finally {Pop-Location}
