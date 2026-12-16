param([string]$GamePck='C:/Program Files (x86)/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.pck')
$ErrorActionPreference='Stop'
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.dll"
Add-Type -Path "$PSHOME/Microsoft.CodeAnalysis.CSharp.dll"
$out=Join-Path $PSScriptRoot 'dist/locale-audit'
[void][IO.Directory]::CreateDirectory($out)
$reader=[IO.BinaryReader]::new([IO.File]::OpenRead($GamePck))
try{
 if([Text.Encoding]::ASCII.GetString($reader.ReadBytes(4)) -ne 'GDPC'){throw 'Unknown PCK'}
 $reader.BaseStream.Position=32
 $reader.BaseStream.Position=$reader.ReadInt64()
 $n=$reader.ReadInt32()
 $languages=for($i=0;$i -lt $n;$i++){
  $len=$reader.ReadInt32()
  if($len -lt 1 -or $len -gt 4096){throw 'Invalid PCK index'}
  $key=[Text.Encoding]::UTF8.GetString($reader.ReadBytes($len)).TrimEnd([char]0)
  $reader.BaseStream.Position+=36
  if($key -match '^localization/([^/]+)/cards.json$'){$Matches[1]}
 }
}finally{$reader.Dispose()}
$languages|Set-Content (Join-Path $out 'locales.txt')
$rows=foreach($file in Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs'){
 $tree=[Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText($file.FullName))
 foreach($node in $tree.GetRoot().DescendantNodes()){
  if($node -isnot [Microsoft.CodeAnalysis.CSharp.Syntax.LiteralExpressionSyntax] -and $node -isnot [Microsoft.CodeAnalysis.CSharp.Syntax.InterpolatedStringExpressionSyntax]){continue}
  $value=$node.ToString()
  if($value -notmatch '[\u4e00-\u9fff]'){continue}
  [pscustomobject]@{Source=$file.Name;Line=1+$node.GetLocation().GetLineSpan().StartLinePosition.Line;Chinese=$value;Review=''}
 }
}
$rows|Export-Csv (Join-Path $out 'current-strings.csv') -Encoding utf8BOM
$cards=Get-Content -Raw (Join-Path $PSScriptRoot 'deck.json')|ConvertFrom-Json
$items=foreach($card in $cards){
 foreach($field in 'name','effect'){
  $row=[ordered]@{Key="card.$($card.id).$field";zhs=$card.$field}
  foreach($lang in $languages){if($lang -ne 'zhs'){$row[$lang]=''}}
  [pscustomobject]$row
 }
}
if(($items.Key|Sort-Object -Unique).Count -ne $items.Count){throw 'Duplicate card keys'}
$items|Export-Csv (Join-Path $out 'cards.csv') -Encoding utf8BOM
Write-Host "$($languages.Count) locales, $($rows.Count) literal candidates, $($items.Count) card entries"
