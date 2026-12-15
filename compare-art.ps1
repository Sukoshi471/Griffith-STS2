param([string]$Previous="$PSScriptRoot/../Griffith-0.7/Griffith/Griffith.pck")
$ErrorActionPreference='Stop'
function Read-HawkPack([string]$path){
 $r=[IO.BinaryReader]::new([IO.File]::OpenRead($path))
 try{
  $r.BaseStream.Position=32
  $offset=$r.ReadUInt64()
  $r.BaseStream.Position=$offset
  $n=$r.ReadUInt32()
  $entries=@{}
  for($i=0;$i -lt $n;$i++){
   $key=[Text.Encoding]::UTF8.GetString($r.ReadBytes($r.ReadUInt32())).TrimEnd([char]0)
   $position=$r.ReadUInt64()+112
   $length=$r.ReadUInt64()
   $r.BaseStream.Position+=20
   $cursor=$r.BaseStream.Position
   $r.BaseStream.Position=$position
   $entries[$key]=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($r.ReadBytes($length)))
   $r.BaseStream.Position=$cursor
  }
  return $entries
 }finally{$r.Dispose()}
}
$old=Read-HawkPack $Previous
$new=Read-HawkPack "$PSScriptRoot/Griffith/Griffith.pck"
$changes=@($new.Keys|Where-Object {$old[$_] -ne $new[$_]}|Sort-Object)
if($old.Count -ne 201 -or $new.Count -ne 229 -or $changes.Count -ne 30 -or @($old.Keys|Where-Object {$_ -notin "Griffith/icon.ctex","Griffith/selection.tscn" -and $new[$_] -ne $old[$_]}).Count){throw "Unexpected changes $changes"}
"PASS 199 identical resources, updated icon and selection scene, 28 additions"



