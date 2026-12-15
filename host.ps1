Set-Location $PSScriptRoot
$g='C:/Program Files (x86)/Steam/steamapps/common/Slay the Spire 2';
$b="$g/data_sts2_windows_x86_64";
$lib='C:/Program Files (x86)/Steam/steamapps/workshop/content/2868840/3737335127/BaseLib';
$h=[Reflection.Assembly]::LoadFrom("$b/0Harmony.dll");$god=[Reflection.Assembly]::LoadFrom("$b/GodotSharp.dll");$game=[Reflection.Assembly]::LoadFrom("$b/sts2.dll");$l=[Reflection.Assembly]::LoadFrom("$lib/BaseLib.dll");
Get-ChildItem "$b/*.dll" |Where-Object Name -notmatch '^(System|Microsoft|api-|core|clr|host)'|ForEach-Object {try{[void][Reflection.Assembly]::LoadFrom($_.FullName)}catch{}};
$types=@{};foreach($asm in @($l,$game)){try{$tt=$asm.GetExportedTypes()}catch{$tt=$asm.GetTypes()};foreach($t in $tt){$types[$t.Name]=$t}};
$l.GetTypes()|ForEach-Object {$types[$_.Name]=$_};
$m=[Reflection.Assembly]::LoadFrom((Resolve-Path 'Griffith/Griffith.dll').Path);$ErrorActionPreference='Stop';$all=[type[]]($m.GetTypes() |Where-Object {!$_.IsAbstract -and $_.IsSubclassOf($types['AbstractModel'])});[MegaCrit.Sts2.Core.Models.ModelDb]::Init([type[]]($all+@($types['Ironclad'],$types['IroncladPotionPool'],$types['CeremonialBeast'],$types['IroncladCardPool'],$types['IroncladRelicPool'],$types['Overgrowth'],$types['Hive'],$types['Glory'],$types['Underdocks'])));$x=[MegaCrit.Sts2.Core.Models.ModelDb]::Character[WhiteHawk.Griffith]();
