$exhaustKeys=@(4,5,9,14,15,16,17,18,20,22,24,40,41,57,62,63,65,67,72,75,82,84,85,87,88,90,91)
$musterKeys=@(2,5,7,12,20,34,49,66)
foreach($item in @($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})){
 $k=$item.Key
 $loc=@{}
 foreach($pair in $item.Localization){$loc[$pair.Item1]=$pair.Item2}
 Assert-HawkTest (!$loc.description.EndsWith('消耗。')) "manual exhaust $k"
 Assert-HawkTest ((@($item.CanonicalKeywords|Where-Object {$_ -eq 'Exhaust'}).Count) -eq [int]($k -in $exhaustKeys)) "exhaust $k"
 Assert-HawkTest ($loc.ContainsKey('muster.title') -eq ($k -in $musterKeys)) "muster tip $k"
 if($k -in $musterKeys){
  Assert-HawkTest ($loc['muster.title'] -eq '调兵' -and $loc['muster.description'].Contains('伏击区') -and $loc.description.Contains('[gold]调兵[/gold]') -and !$loc.description.Contains('进弃牌堆')) "muster text $k"
 }
}
'PASS 92 card descriptions, 27 native Exhaust and 8 Muster tips'
