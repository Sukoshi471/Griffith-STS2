& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
 $lang=[WhiteHawk.HawkText].GetField('Preview',40)
 $langs=@('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)
 $models=@($x)+@($x.CardPool.AllCards)+@($x.RelicPool.AllRelics)
 foreach($type in $all){
  if($type.Name -in 'SwordHill','BlackSun','SnowHill','HillDawn','GodHand','Zodd','RoseKnight','AbyssGate','ZoddGate','RoseGate','HillGate','DistantKeep','MidlandRat','HawkWarpCounter','PledgePower'){$models+=$types.ModelDb.GetMethod('Get',56,$null,[type[]]@([type]),$null).Invoke($null,@($type))}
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
    # Localized descriptions may repeat a keyword or express it with a pronoun.
    # Validate generated spans against each language's text before comparing format tokens.
    if($line.Item1 -eq 'description' -and ($model -is [WhiteHawk.FalconCard] -or $model -is [WhiteHawk.HawkAncient] -or $model -is [WhiteHawk.MidlandRat] -or $model -is [MegaCrit.Sts2.Core.Models.RelicModel])){
     $plain=$v -creplace '\[gold\]([^\[\]{}]+)\[/gold\]','$1'
     Assert-HawkTest ($plain -notmatch '\[/?gold\]') "invalid keyword markup $code $id"
     if($model -is [WhiteHawk.FalconCard]){
      $body=[WhiteHawk.FalconCard].GetProperty('BodyText',52).GetValue($model)
      Assert-HawkTest ($plain -ceq $body) "rules changed $code $id"
      foreach($term in '剑技','调兵','伏击'){
       $needed=switch($term){
        '剑技' {[WhiteHawk.CrimsonEgg]::Sword($model.Key)}
        '调兵' {$model.Key -in 2,5,7,12,20,34,49,66}
        '伏击' {$model.Key -in 1,3,6,13,29,36,46,66,71,73}
       }
       if($needed){Assert-HawkTest ($v.Contains('[gold]'+[WhiteHawk.HawkText]::T($term)+'[/gold]')) "unmarked $term $code $id"}
      }
     }
     if($model -is [WhiteHawk.HawkAncient]){
      Assert-HawkTest ($plain -ceq $model.GetType().GetProperty('Plain',56).GetValue($null)) "Ancient markup changed text $code $id"
      if($code -eq 'zhs'){Assert-HawkTest ($v -match '\[gold\](剑技|伏击)\[/gold\]') "Ancient missing keyword $id"}
     }
     $v=$plain
    }
    $tokens=$v.Replace('{IfUpgraded:show:','{IfUpgraded}')
    $parts=([regex]::Matches($tokens,'\{[^}]+\}|\[/?gold\]').Value|Sort-Object) -join '|'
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
 Assert-HawkTest ($count -gt 5900 -and $models.Count -eq 116 -and $langs.Count -eq 17) 'incomplete locale test'
 Write-Host "PASS $($langs.Length) locales / $($models.Count) models / $count nonempty entries, token parity, language switch and fallback"
}
