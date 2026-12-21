#requires -Version 7.2
# Inspect the actual deliverable. Never extract it, load its assembly or launch Steam.
[CmdletBinding()]
param(
 [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+(-[a-zA-Z0-9.-]+)?$')][string]$Version,
 [string]$Package,
 [string]$CompareTo,
 [switch]$Public,
 [switch]$Candidate,
 [switch]$Json
)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$root=(Get-Item -LiteralPath "$PSScriptRoot/..").FullName
$lock=Get-Content -LiteralPath "$PSScriptRoot/whitehawk.lock.json" -Raw|ConvertFrom-Json -AsHashtable
$seal=$lock.packages[$Version]
if(!$Package){$Package=Join-Path $root "dist/Griffith-v$Version.zip"}
if($Public -and ($Candidate -or !$seal -or $seal.channel -ne 'release' -or $Version.Contains('-'))){
 throw 'PUBLIC: expected a sealed stable release. Local builds and candidates cannot be published.'
}
if(!$Candidate -and !$seal){throw 'UNKNOWN: use -Candidate for an unsealed build.'}
if(($Public -or $Candidate) -and !$CompareTo){throw 'Specify -CompareTo with the staging directory.'}

# A sealed historical ZIP already pins every byte. Compare unsealed builds
# against the current inventory so old packages survive future art updates.
$expectedArt=[System.Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
if(!$seal){
 $inventory=Get-Content -LiteralPath "$PSScriptRoot/whitehawk.art.json" -Raw|ConvertFrom-Json
 foreach($img in $inventory.images){
  if($img.name -cnotlike '*.png' -or $img.sha256 -notmatch '^[0-9a-f]{64}$'){throw "Invalid art record: $($img.name)"}
  $expectedArt.Add($img.name,$img.sha256)
 }
 if(!$expectedArt.Count){throw 'Empty art inventory'}
}

function Read-HawkEntry($entry,[long]$limit) {
 if($entry.Length -lt 1 -or $entry.Length -gt $limit){throw "Unexpected entry size: $($entry.FullName)"}
 $buf=[byte[]]::new([int]$entry.Length)
 $s=$entry.Open()
 try{
  $n=0
  while($n -lt $buf.Length){
   $count=$s.Read($buf,$n,$buf.Length-$n)
   if(!$count){throw "Truncated $($entry.FullName)"}
   $n+=$count
  }
  if($s.ReadByte() -ne -1){throw 'Entry size differs from header'}
 }finally{$s.Dispose()}
 return ,$buf
}
function Get-HawkDigest($data){[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($data))}

function Test-HawkAssembly([byte[]]$data){
 $stream=[IO.MemoryStream]::new($data,$false)
 $pe=[Reflection.PortableExecutable.PEReader]::new($stream)
 try{
  $meta=[Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
  $build=$null
  foreach($handle in $meta.TypeDefinitions){
   $type=$meta.GetTypeDefinition($handle)
   if($meta.GetString($type.Name) -cne 'HawkBuild' -or $meta.GetString($type.Namespace) -cne 'WhiteHawk'){continue}
   foreach($field in $type.GetFields()){
    $f=$meta.GetFieldDefinition($field)
    if($meta.GetString($f.Name) -ceq 'Version'){
     $constant=$meta.GetConstant($f.GetDefaultValue())
     $build=[Text.Encoding]::Unicode.GetString($meta.GetBlobBytes($constant.Value))
    }
   }
  }
  if($build -cne $Version){throw "DLL VERSION: expected $Version, found '$build'"}
  $bank=$null
  $seen=[System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
  foreach($handle in $meta.ManifestResources){
   $r=$meta.GetManifestResource($handle)
   $name=$meta.GetString($r.Name)
   if($name -cne 'CombatFoley.bin'){
    if($name -notlike '*.png'){continue}
    if(!$seen.Add($name) -or !$r.Implementation.IsNil){throw "ART: duplicate or external image $name"}
    if($seal){continue}
    if(!$expectedArt.ContainsKey($name)){throw "ART: unregistered image $name"}
    $section=$pe.GetSectionData([int]($pe.PEHeaders.CorHeader.ResourcesDirectory.RelativeVirtualAddress+$r.Offset))
    $reader=$section.GetReader()
    $length=$reader.ReadInt32()
    if($length -lt 1 -or $length -gt $reader.RemainingBytes){throw "ART: invalid length for $name"}
    if((Get-HawkDigest $reader.ReadBytes($length)) -ne $expectedArt[$name]){throw "ART: changed image $name"}
    continue
   }
   if($null -ne $bank -or !$r.Implementation.IsNil){throw 'FOLEY: duplicate or external sound bank'}
   $section=$pe.GetSectionData([int]($pe.PEHeaders.CorHeader.ResourcesDirectory.RelativeVirtualAddress+$r.Offset))
   $reader=$section.GetReader()
   $length=$reader.ReadInt32()
   if($length -lt 1 -or $length -gt $lock.combatFoley.cues*48004){throw 'FOLEY: invalid resource size'}
   $bank=$reader.ReadBytes($length)
  }
  if(!$bank){throw 'FOLEY: no embedded CombatFoley.bin. External files cannot satisfy this check.'}
  $digest=Get-HawkDigest $bank
  if($digest -ne $lock.combatFoley.sha256){throw "FOLEY: bank differs from approved recordings: $digest"}
  $offset=0
  for($i=0;$i -lt $lock.combatFoley.cues;$i++){
   if($offset+4 -gt $bank.Length){throw "FOLEY: missing cue $i"}
   $n=[BitConverter]::ToInt32($bank,$offset)
   if($n -lt 3000 -or $n -gt 48000 -or $n%2 -or ($i -le 2 -and $n -lt 7680)){throw "FOLEY: damaged cue $i"}
   $offset+=4+$n
  }
  if($offset -ne $bank.Length){throw 'FOLEY: unexpected data after final cue or truncated bank'}
  if(!$seal){
   foreach($name in $expectedArt.Keys){if(!$seen.Contains($name)){throw "ART: missing image $name"}}
  }
  return @{bank=$digest;images=$seen.Count}
 }finally{$pe.Dispose();$stream.Dispose()}
}

$parts=@('Griffith.json','Griffith.dll','Griffith.pck')
$file=(Get-Item -LiteralPath $Package).FullName
$stream=[IO.File]::OpenRead($file)
try{
 $zipHash=Get-HawkDigest $stream
 $stream.Position=0
 $zip=[IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Read,$true)
 try{
  if($zip.Entries.Count -ne 3){throw 'CONTENTS: zip must contain exactly three files'}
  $hashes=[ordered]@{}
  foreach($part in $parts){
   $entry=$zip.GetEntry("Griffith/$part")
   if(!$entry){throw "CONTENTS: missing Griffith/$part"}
   if($part -eq 'Griffith.pck'){
    if($entry.Length -lt 112 -or $entry.Length -gt 1GB){throw 'PCK: invalid size'}
    $s=$entry.Open()
    try{$hashes[$part]=Get-HawkDigest $s}finally{$s.Dispose()}
    $expectedPck=$lock.candidatePck.sha256
    if($Candidate -and $lock.Contains('reviewedCandidatePcks') -and $lock.reviewedCandidatePcks.Contains($Version)){
     $expectedPck=$lock.reviewedCandidatePcks[$Version].sha256
    }
    if(!$seal -and $hashes[$part] -ne $expectedPck){throw 'PCK: changed assets or music. Review the source changes and candidate inventory.'}
    $s=$entry.Open()
    try{
     $reader=[IO.BinaryReader]::new($s)
     if([Text.Encoding]::ASCII.GetString($reader.ReadBytes(4)) -cne 'GDPC'){throw 'PCK: invalid header'}
    }finally{$s.Dispose()}
   }else{
    $limit=if($part -eq 'Griffith.json'){64KB}else{512MB}
    $bytes=Read-HawkEntry $entry $limit
    $hashes[$part]=Get-HawkDigest $bytes
    if($part -eq 'Griffith.json'){
     $manifest=[Text.Encoding]::UTF8.GetString($bytes).TrimStart([char]0xfeff)|ConvertFrom-Json
     if($manifest.id -cne 'Griffith' -or $manifest.version -cne $Version -or !$manifest.has_dll -or !$manifest.has_pck -or 'BaseLib' -notin $manifest.dependencies.id){
      throw "MANIFEST: required Griffith + BaseLib, DLL, PCK and $Version, found $($manifest.version)"
     }
    }else{$proof=Test-HawkAssembly $bytes}
   }
  }
 }finally{$zip.Dispose()}
}finally{$stream.Dispose()}
if($seal -and $zipHash -ne $seal.sha256){throw "SEAL: a different ZIP already owns $Version. Assign a new version."}
if($seal){
 foreach($part in $parts){
  if($hashes[$part] -ne $seal.files[$part]){throw "SEAL: $part does not match the file inventory"}
 }
}
if($CompareTo){
 $dir=(Get-Item -LiteralPath $CompareTo).FullName
 if($Public -and @(Get-ChildItem -LiteralPath $dir -Force|Where-Object {$_.PSIsContainer -or $_.Name -cnotin $parts}).Count){
  throw 'STAGING: unexpected files or folders in public staging directory'
 }
 foreach($part in $parts){
  $dest=Get-Item -LiteralPath (Join-Path $dir $part)
  if($dest.LinkType -or $dest.Name -cne $part -or (Get-FileHash -LiteralPath $dest.FullName).Hash -ne $hashes[$part]){
   throw "MISMATCH: $part differs from the ZIP, has a different name or is linked"
  }
 }
}
$channel=if($Candidate){'candidate'}else{$seal.channel}
$result=[ordered]@{
 version=$Version; channel=$channel; zipSHA256=$zipHash; files=$hashes
 combatFoleySHA256=$proof.bank; cues=$lock.combatFoley.cues; embeddedPngs=$proof.images
 comparedTo=$CompareTo; publicStaging=[bool]$Public
}
if($Json){$result|ConvertTo-Json -Depth 4;return}
"PASS $Version ($channel) / manifest = DLL / $($result.cues) embedded cues / $($result.embeddedPngs) PNGs / SHA256 $zipHash"
if($CompareTo){"MATCH DLL, JSON, PCK: $CompareTo"}
if($Candidate){'Candidate inspection only. Not a release seal.'}
