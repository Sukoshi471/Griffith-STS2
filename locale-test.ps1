& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
 $lang=[WhiteHawk.HawkText].GetField('Preview',40)
 $langs=@('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)
 $models=@($x)+@($x.CardPool.AllCards)+@($x.RelicPool.AllRelics)
 foreach($type in $all){
  if($type.Name -in 'SwordHill','BlackSun','SnowHill','HillDawn','GodHand','Zodd','RoseKnight','AbyssGate','ZoddGate','RoseGate','HillGate','DistantKeep','MidlandRat'){$models+=$types.ModelDb.GetMethod('Get',56,$null,[type[]]@([type]),$null).Invoke($null,@($type))}
 }
 $baseline=@{};$count=0
 try{
 foreach($code in $langs){
  $lang.SetValue($null,$code)
  Assert-HawkTest ([WhiteHawk.HawkText]::Locale -eq $code) "wrong table $code"
  foreach($model in $models){
   foreach($line in $model.Localization){
    $id=$model.GetType().Name+'.'+$line.Item1
    $v=$line.Item2
    if(!$v){continue}
    $parts=([regex]::Matches($v,'\{[^}]+\}|\[/?gold\]').Value|Sort-Object) -join '|'
    if($code -eq 'zhs'){$baseline[$id]=$parts}
    elseif($baseline[$id] -ne $parts){throw "$code token mismatch $id $parts expected $($baseline[$id])"}
    if($code -notin 'zhs','zht','jpn','kor' -and $v -match '[一-龥]'){throw "$code untranslated $id $v"}
    $count++
   }
  }
  Assert-HawkTest ([WhiteHawk.Flight]::Names.Length -eq 12 -and [WhiteHawk.CrimsonEgg]::Vows.Length -eq 7) "$code arrays"
  if($code -eq 'eng'){Assert-HawkTest ([WhiteHawk.Flight]::Names[0] -eq 'Guts') 'cached names'}
 }
 $lang.SetValue($null,'unknown')
 Assert-HawkTest ([WhiteHawk.HawkText]::T('格里菲斯') -eq 'Griffith') 'fallback'
 } finally {$lang.SetValue($null,$null)}
 Assert-HawkTest ($count -gt 5900 -and $models.Count -eq 111 -and $langs.Count -eq 17) 'incomplete locale test'
 Write-Host "PASS $($langs.Length) locales / $($models.Count) models / $count nonempty entries, token parity, language switch and fallback"
}
