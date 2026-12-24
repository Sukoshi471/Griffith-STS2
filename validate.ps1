param([switch]$SkipMotionExport)
. ./host.ps1

function Assert-HawkTest($ok,$msg){if(!$ok){throw $msg}}
Assert-HawkTest ($x.StartingDeck.Count -eq 10) 'start size'
$numbered=@($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]}|Sort-Object Key)
Assert-HawkTest ($numbered.Count -eq 92 -and $x.CardPool.AllCards.Count -eq 94) '92 numbered cards plus 2 Ancient cards'
. ./ancient-test.ps1
. ./ancient-view-test.ps1
Assert-HawkTest (@($x.RelicPool.AllRelics).Count -eq 6) 'relic count'
Assert-HawkTest (@($game.GetExportedTypes()|Where-Object {$_.Name -in $all.Name}).Count -eq 0) 'name collision'
$reg=$types['CustomContentDictionary']
foreach($pair in @(@('CustomEncounters',4),@('SharedCustomEvents',4),@('CustomCharacters',1))){Assert-HawkTest ($reg.GetField($pair[0],58).GetValue($null).Count -eq $pair[1]) $pair[0]}
$opts=[System.Text.Json.JsonSerializerOptions]::new();$opts.IncludeFields=$true
$manifest=[System.Text.Json.JsonSerializer]::Deserialize([IO.File]::ReadAllText((Resolve-Path Griffith/Griffith.json)),$types['ModManifest'],$opts)
Assert-HawkTest ($manifest.hasDll -and $manifest.hasPck -and $manifest.dependencies[0].id -eq 'BaseLib') "manifest"
$checks=0
foreach($card in ($numbered |Where-Object Rarity -ne Token)){
 $u=$card.ToMutable()
 $u.GetType().GetMethod('UpgradeInternal',52).Invoke($u,@($false))
 Assert-HawkTest ($u.IsUpgraded -and ($u.ResolvedText -ne $card.ResolvedText -or $u.EnergyCost.GetResolved() -lt $card.EnergyCost.Canonical)) $card.Label
 $checks++
}
$acts=@([MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Overgrowth](),[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Underdocks](),[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Hive](),[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Glory]())
foreach($e in $reg.GetField('CustomEncounters',58).GetValue($null)){
 $a=$e.GetType().GetMethod('GenerateMonsters',52).Invoke($e,@())[0].Item1
 $state=$a.GetType().GetMethod('GenerateMoveStateMachine',52).Invoke($a,@())
 $cursor=$state.States['MOVE_0']
 $seen=@()
 foreach($i in 1..$(if($a -is [WhiteHawk.GodHand]){4}else{$state.States.Count})){$seen+=$cursor.Id;$cursor=$cursor.FollowUpState}
 Assert-HawkTest ($cursor.Id -eq 'MOVE_0' -and ($seen|Sort-Object -Unique).Count -eq $(if($a -is [WhiteHawk.GodHand]){4}else{$state.States.Count})) 'move loop'
 $valid=@($acts|Where-Object {$e.IsValidForAct($_)})
 Assert-HawkTest ($valid.Count -eq 0) 'no shared boss pool'
 "$($a.Id.Entry): $($a.MinInitialHp) HP, $($seen.Count) moves, $($valid.Id.Entry -join ',')"
}
Assert-HawkTest ($checks -eq 90) 'upgrades'
$types['TestMode']::TurnOnInternal()
$e=$x.StartingRelics[0].ToMutable()
$e.ResetBattle()
$e.Vanguard=7
$e.Captain=4
$e.Scout=2
foreach($k in 'Vanguard','Captain','Scout','Fate','DawnShield','Recruits','Apostles'){
 Assert-HawkTest ($e.GetType().GetProperty($k).IsDefined($types['SavedPropertyAttribute'],$true)) "missing saved property $k"
}
$cards=@($numbered|Where-Object {$_.Rarity.ToString() -notin 'Basic','Token'}|ForEach-Object {$_.ToMutable()})
Assert-HawkTest ($cards.Count -eq 84) 'nonbasic'
$e.Fate=0
$e.Recruits=0
$e.ResetBattle()
Assert-HawkTest ($e.TeamCount -eq 1 -and $e.Take(0,$true) -and $e.Take(0,$false) -and (-not $e.Take(0,$false)) -and $e.Take(0,$true)) 'free trigger'
foreach($i in 0..11){foreach($dark in $false,$true){foreach($gold in 64,65,84,85){
 $mask=if($dark){128}else{1}
 $want=if($dark){$i -ge 8 -and $gold -ge 85}else{$i -in (1..6) -and $gold -ge 65}
 Assert-HawkTest ([WhiteHawk.Flight]::CanHire($dark,$mask,$i,$gold) -eq $want) 'hire'
 Assert-HawkTest (-not [WhiteHawk.Flight]::CanHire($dark,($mask -bor (1 -shl $i)),$i,$gold)) 'duplicate'
}}}
Assert-HawkTest ([WhiteHawk.Flight]::CanHire($false,7,4,100)) 'team cap'
foreach($i in 0..8){
 $rank=[WhiteHawk.Flight]::Rank($i)
 $base=[WhiteHawk.Flight]::Strike($rank,$false,0)*[WhiteHawk.Flight]::Hits($rank,$false,0)
 $equip=([WhiteHawk.Flight]::Strike($rank,$false,5)+3)*[WhiteHawk.Flight]::Hits($rank,$false,3)
 $full=([WhiteHawk.Flight]::Strike($rank,$false,8)+5)*[WhiteHawk.Flight]::Hits($rank,$false,5)
 $j=[int]($i -ge 3)+[int]($i -ge 7)
 Assert-HawkTest ($base -eq @(4,5,6)[$j] -and $equip -eq @(24,26,33)[$j] -and $full -eq @(34,36,48)[$j]) 'strike'
 "$i orders: $base / $equip / $full"
}
$e.Recruits=6
foreach($r in 1,2){
 $e.Fate=$r
 $e.ResetBattle()
 Assert-HawkTest ($e.Team -eq @(0,128,7)[$r]) 'route'
 Assert-HawkTest (-not [WhiteHawk.Flight]::Eclipse(2,1,1,60,$e.Route)) 'no second eclipse'
}
Assert-HawkTest ($x.StartingRelics[0].Fate -eq 0) 'canonical unchanged'
foreach($act in 0..2){foreach($floor in 1..16){foreach($hp in 1..74){
 $expected=$act -eq 2 -or ($act -eq 1 -and ($floor -ge 5 -or $hp -le 24))
 Assert-HawkTest ([WhiteHawk.Flight]::Eclipse($act,$floor,$hp,74,0) -eq $expected) 'eclipse threshold'
}}}
"PASS 90 upgrades / 84 nonbasic cards / allies and gear / 3552 thresholds / 2 routes"

$models=$numbered|Sort-Object Key
Assert-HawkTest (($models.Key|Sort-Object -Unique).Count -eq 92) 'duplicate key'
Assert-HawkTest (($models.Label|Sort-Object -Unique).Count -eq 92) 'duplicate title'
$coverage=foreach($i in 0..15){
 $deck=[WhiteHawk.Practice]::Deck($i)
 Assert-HawkTest ($deck.Length -eq 10) 'preset size'
 Assert-HawkTest (@($deck|Where-Object Rarity -eq Token).Count -eq 0) 'token leak'
 $deck.Key
}
Assert-HawkTest (($coverage|Sort-Object -Unique).Count -eq 90) 'practice coverage'
$defs=Get-Content Tactics.cs -Raw
$rows=foreach($card in $models){
 $k=$card.Key
 $low=$card.Amount
 $up=$card.ToMutable()
 if($card.Rarity.ToString() -ne 'Token'){
  $up.GetType().GetMethod('UpgradeInternal',52).Invoke($up,@($false))
  Assert-HawkTest ($card.Text.Contains('{HawkValue}')) $card.Label
 }
 if($k -ge 28 -and !$card.VariableCost){Assert-HawkTest ($defs.Contains("case ${k}: {")) "missing effect $k"}
 if($card.Type.ToString() -eq 'Power'){
  $e.Learn($k,2)
  $buff=$e.GetType().GetMethod('Buff',52)
  Assert-HawkTest ($buff.Invoke($e,@($k)) -eq 2) 'power stack'
  $e.ResetBattle()
  Assert-HawkTest ($buff.Invoke($e,@($k)) -eq 0) 'power leak'
 }
 $row=[ordered]@{id=$k;name=$card.Label;type=$card.Type.ToString();rarity=$card.Rarity.ToString();cost=if($card.EnergyCost.CostsX){'X'}else{$card.EnergyCost.Canonical};costPlus=if($up.EnergyCost.CostsX){'X'}else{$up.EnergyCost.GetResolved()};theme=$card.Theme;effect=$card.Text;trap=$card.TrapAmount;trapPlus=$up.TrapAmount;bonus=$card.Bonus;bonusPlus=$up.Bonus;normal=$low;plus=$up.Amount;presets=@(foreach($i in 0..15){if($k -in [WhiteHawk.Practice]::Deck($i).Key){$i}})}
 if($up.Text -cne $card.Text){$row['effectPlus']=$up.Text}
 $row
}
$rows |Where-Object {$_ -is [System.Collections.IDictionary]}|ConvertTo-Json -Depth 5 |Set-Content deck.json
# Ancient rewards do not occupy numbered practice slots.
$giftRows=foreach($gift in $x.CardPool.AllCards|Where-Object Rarity -eq Ancient){
 $city=$gift -is [WhiteHawk.CityInHand]
 $strong=$gift.ToMutable()
 $strong.GetType().GetMethod('UpgradeInternal',52).Invoke($strong,@($false))
 [ordered]@{
  id=if($city){'ancient_city'}else{'ancient_pledge'}
  name=if($city){'掌中之城'}else{[WhiteHawk.YouAreMine].GetProperty('Caption',56).GetValue($null)}
  type=if($city){'技能'}else{'能力'}
  rarity='先古'
  theme=if($city){'古老牙齿 · 转化《远方的城堡》'}else{'尘封魔典 · 获得升级版'}
  cost=$gift.EnergyCost.Canonical
  costPlus=$strong.EnergyCost.GetResolved()
  effect=$gift.GetType().GetProperty('Plain',56).GetValue($null)+$(if($city){"`n消耗。"})
  normal=if($city){$gift.DynamicVars['HawkValue'].IntValue}else{0}
  plus=if($city){$strong.DynamicVars['HawkValue'].IntValue}else{0}
  presets=@()
 }
}
$giftRows|Where-Object {$_ -is [System.Collections.IDictionary]}|ConvertTo-Json -Depth 5|Set-Content deck-ancient.json
'PASS 16 decks, all 90 regular cards covered, powers reset, 2 Ancient entries exported'


foreach($route in 0,1,2){
 foreach($v in 0,2,3,7){
  $e.Fate=$route
  $e.Vanguard=$v
  foreach($battle in 1..2){
   $e.ResetBattle()
   foreach($turn in 1..4){
    $expected=if($route -ne 1){0}elseif($turn -eq 1 -and $v -ge 3){2}else{1}
    Assert-HawkTest ($e.SacrificeEnergy(($turn -eq 1)) -eq $expected) "energy $route $v $battle $turn"
   }
  }
 }
}
$e.Fate=0
$e.Vanguard=7
Assert-HawkTest ($e.SacrificeEnergy($true) -eq 0) 'before sacrifice'
$e.Fate=1
Assert-HawkTest ($e.SacrificeEnergy($false) -eq 1) 'mid-battle sacrifice'
$e.ResetBattle()
Assert-HawkTest ($e.SacrificeEnergy($true) -eq 2) 'following battle'
'PASS 99 sacrifice energy cases'

$black=[MegaCrit.Sts2.Core.Models.ModelDb]::Event[WhiteHawk.BlackSun]()
Assert-HawkTest ($black.Localization.Count -eq 20 -and $black.CustomInitialPortraitPath -eq 'res://Griffith/eclipse0.ctex') 'event registration'
foreach($k in 'LISTEN','LOOK','TURN','SACRIFICE','REFUSE','REGROUP'){
 Assert-HawkTest (@($black.Localization.Item1|Where-Object {$_ -like "*.options.$k.*"}).Count -eq 2) "choice $k"
 Assert-HawkTest ($null -ne $black.GetType().GetMethod($k,53)) "method $k"
}
Assert-HawkTest ($null -ne $types['RunManager'].GetMethod('CreateRoom',52)) 'room patch'
Assert-HawkTest ($null -ne $types['NRestSiteRoom'].GetMethod('_Ready',54)) 'camp patch'
$cases=0
foreach($road in 0,1,2){
 $e.Fate=$road
 foreach($mask in 0..63){
  if([WhiteHawk.Flight]::Count($mask) -gt 2 -or ($road -eq 1 -and $mask -gt 15)){continue}
  $e.Recruits=$mask -shl 1
  $e.Apostles=($mask -band 15) -shl 8
  $cast=[WhiteHawk.Camp]::Roster($e.Route,$e.Team)
  Assert-HawkTest ($cast[0] -eq @(12,13,14)[$road] -and $cast.Count -eq $e.TeamCount+1) 'camp form'
  foreach($i in 0..11){Assert-HawkTest (($i -in $cast) -eq $e.Has($i)) "seat $i"}
  $cases++
 }
}
Assert-HawkTest ($cases -eq 55) 'roster coverage'
foreach($point in $types['MapPointType'].GetEnumValues()){foreach($room in $types['RoomType'].GetEnumValues()){
 $want=($point.ToString() -in 'Monster','Unknown') -and ($room.ToString() -in 'Monster','Event')
 Assert-HawkTest ([WhiteHawk.EclipseRoomPatch]::Eligible($point,$room) -eq $want) 'protected room'
}}
'PASS 55 camp compositions, 6 pages, 5 event options, map eligibility'

. ./motion-test.ps1 -NoMotionWrite:$SkipMotionExport
$closure=$types['PandorasBox'].GetNestedType('<>c',32)
$test=$closure.GetMethods(62)|Where-Object {$_.Name -like '*AfterObtained*b*' -and $_.ReturnType -eq [bool]}|Select-Object -First 1
$self=$closure.GetField('<>9',56).GetValue($null)
function Test-HawkPandora($card){$test.Invoke($self,@($card.PSObject.BaseObject))}
$start=@($x.StartingDeck|ForEach-Object {$_.ToMutable()})
foreach($card in $x.CardPool.AllCards){
 $mutable=$card.ToMutable()
 Assert-HawkTest ((Test-HawkPandora $mutable) -eq ($mutable.Key -in 0,1)) "Pandora $($card.Label)"
}
foreach($card in $start){$card.GetType().GetMethod('UpgradeInternal',52).Invoke($card,@($false))}
foreach($a in 0..3){foreach($b in 0..3){
 $deck=@($start|Where-Object Key -eq 0|Select-Object -First $a)+@($start|Where-Object Key -eq 1|Select-Object -First $b)+@($start|Where-Object Key -gt 1)
 $got=@($deck|Where-Object {Test-HawkPandora $_})
 Assert-HawkTest ($got.Count -eq ($a+$b) -and @($got|Where-Object {$_.Tags -contains 'Strike'}).Count -eq $a -and @($got|Where-Object {$_.Tags -contains 'Defend'}).Count -eq $b) 'starter transformation'
}}
'PASS PandorasBox native filter, 92 cards, 16 upgraded and trimmed decks'

. ./campaign-test.ps1
. ./scene-test.ps1

. ./keyword-test.ps1
. ./upgrade-test.ps1
. ./hints-test.ps1
. ./pursuit-view-test.ps1
. ./steel-return-test.ps1
. ./ground-test.ps1
. ./brace-test.ps1
. ./screen-test.ps1
. ./wounded-test.ps1
. ./talon-test.ps1
. ./sword-flow-test.ps1
. ./heavy-test.ps1
. ./band-test.ps1
. ./apostle-test.ps1
. ./rift-test.ps1
. ./field-band-test.ps1
. ./spacing-test.ps1
. ./gap-test.ps1
. ./pet-room-test.ps1
. ./charge-flow-test.ps1
. ./skirmish-flow-test.ps1
. ./siege-flow-test.ps1
. ./guard-flow-test.ps1
. ./ember-flow-test.ps1
. ./choice-flow-test.ps1
. ./bond-flow-test.ps1
. ./march-flow-test.ps1
. ./crest-flow-test.ps1
. ./fate-flow-test.ps1
. ./omen-flow-test.ps1
. ./vfx-material-test.ps1
. ./borrowed-steel-test.ps1
. ./hearth-flow-test.ps1
. ./claw-flow-test.ps1
. ./read-flow-test.ps1
. ./step-flow-test.ps1
. ./grip-test.ps1
. ./forecast-test.ps1
. ./renew-test.ps1
. ./sortie-test.ps1
. ./trap-preview-test.ps1
. ./supply-flow-test.ps1
. ./ballroom-test.ps1
. ./escape-test.ps1
. ./tomb-test.ps1
. ./heel-test.ps1
. ./foil-test.ps1
. ./handoff-test.ps1
. ./claw-relay-test.ps1
. ./sword-stamps-test.ps1
. ./ambush-test.ps1
. ./auto-ambush-test.ps1
. ./report-test.ps1
. ./energy-test.ps1
& ./enchant-test.ps1
. ./feedback-test.ps1
. ./warp-test.ps1
& ./ability-counter-test.ps1
& ./choice-text-test.ps1
& ./oath-abyss-test.ps1
& ./ancient-link-test.ps1

. ./vows-test.ps1
. ./fourth-test.ps1
. ./locale-test.ps1
. ./pippin-test.ps1
. ./sonia-test.ps1
. ./joint-motion-test.ps1
& ./CheckSound.ps1 -Assembly ([WhiteHawk.Motion].Assembly)
. ./jukebox-test.ps1
foreach($look in 0..2){
 Assert-HawkTest ([WhiteHawk.Camp]::RestLook($false,$look) -eq (12,13,15)[$look]) 'camp leader route'
 Assert-HawkTest ([WhiteHawk.Camp]::RestLook($true,$look) -eq 14) 'camp defiance'
}
foreach($sheet in 0..6){
 $png=[WhiteHawk.Camp].Assembly.GetManifestResourceStream("hearth$sheet.png")
 Assert-HawkTest ($null -ne $png -and $png.Length -gt 100000) "hearth asset $sheet"
 $png.Dispose()
}
foreach($size in @('1280x720','1920x1080','3840x2160','3440x1440','1024x768','1280x800')){
 $w,$h=[int[]]($size.Split('x'))
 $k=[WhiteHawk.CrimsonEgg]::OrderScale($w,$h)
 $pos=[WhiteHawk.CrimsonEgg]::OrderDock($w,$h,$k,$null)
 foreach($bottom in @(0,($h*.13),($h*.205),($h*.265))){
  $y=[WhiteHawk.CrimsonEgg]::ClearRelics($pos.Y,$bottom,$k)
  Assert-HawkTest ($y -ge $bottom+11*$k -and ($bottom -gt $h*.13 -or $y -eq $pos.Y)) "relic clearance $size $bottom"
  Assert-HawkTest ([WhiteHawk.CrimsonEgg]::ClearRelics(0,$bottom,$k) -ge $bottom) 'drag clearance'
 }
 Assert-HawkTest ($pos.Y -gt $h*.73 -and $pos.Y+82*$k -lt $h*.83 -and $pos.X -gt $w*.1) "HUD default $size"
 $pos=[WhiteHawk.CrimsonEgg]::OrderDock($w,$h,$k,[Godot.Vector2]::new(2,2))
 Assert-HawkTest ($pos.X+424*$k -le $w -and $pos.Y+82*$k -lt $h+1) "HUD bounds $size"
}
Write-Host 'PASS 6 HUD layouts, 24 relic clearances and drag limits'
