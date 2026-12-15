Set-Location $PSScriptRoot
$g='C:/Program Files (x86)/Steam/steamapps/common/Slay the Spire 2';
$b="$g/data_sts2_windows_x86_64";
$lib='C:/Program Files (x86)/Steam/steamapps/workshop/content/2868840/3737335127/BaseLib';
$h=[Reflection.Assembly]::LoadFrom("$b/0Harmony.dll");$god=[Reflection.Assembly]::LoadFrom("$b/GodotSharp.dll");$game=[Reflection.Assembly]::LoadFrom("$b/sts2.dll");$l=[Reflection.Assembly]::LoadFrom("$lib/BaseLib.dll");
Get-ChildItem "$b/*.dll" |Where-Object Name -notmatch '^(System|Microsoft|api-|core|clr|host)'|ForEach-Object {try{[void][Reflection.Assembly]::LoadFrom($_.FullName)}catch{}};
$types=@{};foreach($asm in @($l,$game)){try{$tt=$asm.GetExportedTypes()}catch{$tt=$asm.GetTypes()};foreach($t in $tt){$types[$t.Name]=$t}};
$l.GetTypes()|ForEach-Object {$types[$_.Name]=$_};
$m=[Reflection.Assembly]::LoadFrom((Resolve-Path 'Griffith/Griffith.dll').Path);$ErrorActionPreference='Stop';$all=[type[]]($m.GetTypes() |Where-Object {!$_.IsAbstract -and $_.IsSubclassOf($types['AbstractModel'])});[MegaCrit.Sts2.Core.Models.ModelDb]::Init([type[]]($all+@($types['Ironclad'],$types['IroncladPotionPool'],$types['CeremonialBeast'],$types['IroncladCardPool'],$types['IroncladRelicPool'],$types['Overgrowth'],$types['Hive'],$types['Glory'],$types['Underdocks'])));$x=[MegaCrit.Sts2.Core.Models.ModelDb]::Character[WhiteHawk.Griffith]();

function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
Assert-HawkTest ($x.StartingDeck.Count -eq 10) 'start size'
Assert-HawkTest ($x.CardPool.AllCards.Count -eq 20) 'pool size'
Assert-HawkTest (@($x.RelicPool.AllRelics).Count -eq 3) 'relic count'
Assert-HawkTest (@($game.GetExportedTypes()|Where-Object {$_.Name -in $all.Name}).Count -eq 0) 'name collision'
$reg=$types['CustomContentDictionary']
foreach($pair in @(@('CustomEncounters',3),@('SharedCustomEvents',1),@('CustomCharacters',1))){Assert-HawkTest ($reg.GetField($pair[0],58).GetValue($null).Count -eq $pair[1]) $pair[0]}
$opts=[System.Text.Json.JsonSerializerOptions]::new();$opts.IncludeFields=$true
$manifest=[System.Text.Json.JsonSerializer]::Deserialize([IO.File]::ReadAllText((Resolve-Path Griffith/Griffith.json)),$types['ModManifest'],$opts)
Assert-HawkTest ($manifest.hasDll -and $manifest.hasPck -and $manifest.dependencies[0].id -eq 'BaseLib') "manifest"
$checks=0
foreach($card in $x.CardPool.AllCards){
 $id=[int]($card.CustomPortraitPath -replace '.*card(\d+).ctex','$1')
 $u=$card.ToMutable()
 $u.GetType().GetMethod('UpgradeInternal',52).Invoke($u,@($false))
 Assert-HawkTest ($u.IsUpgraded -and $u.DynamicVars['HawkValue'].IntValue -gt $card.DynamicVars['HawkValue'].IntValue) $card.Label
 foreach($form in 0..2){foreach($bond in 0..9){foreach($level in 0..1){
  $result=[WhiteHawk.Flight]::Resolve($id,$level,$form,$bond)
  Assert-HawkTest ($result.Bond -in (0..9) -and $result.Form -in (0..2) -and $result.Block -ge 0 -and $result.Damage -ge 0) $card.Label
  Assert-HawkTest (($result.Damage -gt 0) -eq ($card.Type.ToString() -eq 'Attack')) $card.Label
  $checks++
 }}}
}
"Cards: $checks valid decisions; 20 upgrades; 10 starting cards; 3 relics; 1 event"
$s=[WhiteHawk.Flight]::Resolve(2,0,0,2)
Assert-HawkTest ($s.Bond -eq 5) 'muster'
$s=[WhiteHawk.Flight]::Resolve(3,0,$s.Form,$s.Bond)
Assert-HawkTest ($s.Bond -eq 4 -and $s.Form -eq 1 -and $s.Damage -eq 13) 'eclipse'
$s=[WhiteHawk.Flight]::Resolve(4,0,$s.Form,$s.Bond)
Assert-HawkTest ($s.Bond -eq 4 -and $s.Form -eq 2 -and $s.Block -eq 8) 'dawn'
$s=[WhiteHawk.Flight]::Resolve(5,0,$s.Form,$s.Bond)
Assert-HawkTest ($s.Bond -eq 5 -and $s.Form -eq 0 -and $s.Draw -eq 1) 'return'
$acts=@([MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Overgrowth](),[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Underdocks](),[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Hive](),[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Glory]())
foreach($e in $reg.GetField('CustomEncounters',58).GetValue($null)){
 $a=$e.GetType().GetMethod('GenerateMonsters',52).Invoke($e,@())[0].Item1
 $state=$a.GetType().GetMethod('GenerateMoveStateMachine',52).Invoke($a,@())
 $cursor=$state.States['MOVE_0']
 $seen=@()
 foreach($i in 1..$state.States.Count){$seen+=$cursor.Id;$cursor=$cursor.FollowUpState}
 Assert-HawkTest ($cursor.Id -eq 'MOVE_0' -and ($seen|Sort-Object -Unique).Count -eq $state.States.Count) 'move loop'
 $valid=@($acts|Where-Object {$e.IsValidForAct($_)})
 Assert-HawkTest ($valid.Count -ge 1) 'act match'
 "$($a.Id.Entry): $($a.MinInitialHp) HP, $($seen.Count) moves, $($valid.Id.Entry -join ',')"
}
'PASS'
$deckData=foreach($card in $x.CardPool.AllCards){
 $id=[int]($card.CustomPortraitPath -replace '.*card(\d+).ctex','$1')
 $copy=$card.ToMutable()
 $copy.GetType().GetMethod('UpgradeInternal',52).Invoke($copy,@($false))
 $effects=foreach($level in 0..1){foreach($form in 0..2){foreach($b in 0..9){
  $r=[WhiteHawk.Flight]::Resolve($id,$level,$form,$b)
  ,@($r.Form,$r.Bond,$r.Damage,$r.Block,$r.Draw,$r.Energy)
 }}}
 [ordered]@{id=$id;title=$card.Label;des=$card.Text;val=@($card.DynamicVars['HawkValue'].IntValue,$copy.DynamicVars['HawkValue'].IntValue);effects=$effects}
}
$deckData|Sort-Object id|ConvertTo-Json -Depth 6 -Compress|Set-Content deck.json

