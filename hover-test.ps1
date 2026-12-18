& {
 $ErrorActionPreference='Stop'
 . "$PSScriptRoot/host.ps1"
 function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
 . "$PSScriptRoot/keyword-test.ps1"
 $lang=[WhiteHawk.HawkText].GetField('Preview',40)
 try {
  foreach($code in @('zhs')+@(Get-ChildItem i18n/*.json | ForEach-Object BaseName)){
   $lang.SetValue($null,$code)
   $counts=@{}
   foreach($item in @($x.CardPool.AllCards)+@($x.RelicPool.AllRelics)){
    $loc=@{}
    foreach($entry in $item.Localization){$loc.Add($entry.Item1,$entry.Item2)}
    foreach($key in @($loc.Keys|Where-Object {$_ -like 'rule.*.title'})){
     $id=$key.Split('.')[1]
     Assert-HawkTest ($loc[$key] -and $loc["rule.$id.description"].Length -gt 10) "$code $key"
     $counts[$id]++
    }
    if($item -is [WhiteHawk.FalconCard]){
     Assert-HawkTest ($loc.ContainsKey('reset.title') -eq ($item.Key -in 5,22)) "reset $code $($item.Key)"
     Assert-HawkTest ($loc.ContainsKey('rule.ambush.title') -eq ($item.Key -in 1,3,6,13,29,36,46,66,71,73,86)) "ambush $code $($item.Key)"
    }
   }
   Assert-HawkTest ($counts.Count -eq 6 -and $counts.sword -ge 12) "missing help $code"
  }
  'PASS hover definitions in 17 languages'
 }finally{$lang.SetValue($null,$null)}
}
