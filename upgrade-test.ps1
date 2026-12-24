$discount=14,34,54,56,64,65,76,80
$bonusOne=6,7,11,13,29,30,32,35,36,43,46,62,69,71
$bonusTwo=24,28,42,48,60,72,74,85
$trapKeys=1,3,6,13,29,36,46,66,71,73
$egg=$x.StartingRelics[0].ToMutable()
$egg.ResetBattle()
foreach($original in @($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})){
 $k=$original.Key
 $copy=$original.ToMutable()
 if($original.Rarity -ne 'Token'){$copy.GetType().GetMethod('UpgradeInternal',52).Invoke($copy,@($false))}
 $expected=if($k -in $bonusOne){1}elseif($k -in $bonusTwo){2}else{0}
 Assert-HawkTest ($copy.EnergyCost.GetResolved() -eq ($original.EnergyCost.Canonical-[int]($k -in $discount))) "cost $k"
 Assert-HawkTest ($original.Bonus -eq $expected -and $copy.Bonus -eq ($expected+[int]($expected -gt 0)) -and !$copy.ResolvedText.Contains('{Hawk')) "bonus $k"
 if($k -in 6,29,71){Assert-HawkTest ([WhiteHawk.CrimsonEgg]::Trap($k,$copy.Bonus).EndsWith('2')) "trap upgrade $k"}
 foreach($pile in 'Hand','Play','Exhaust','None','Deck','Discard'){
  Assert-HawkTest (!$egg.ObserveMove($copy,$pile,'Discard')) "false ambush $k"
 }
 Assert-HawkTest (!$egg.ObserveMove($copy,'Draw','Hand')) "draw $k"
 Assert-HawkTest ($egg.ObserveMove($copy,'Draw','Discard') -eq ($k -in $trapKeys)) "direct mill $k"
 Assert-HawkTest (!$egg.ObserveMove($copy,'Draw','Discard')) "duplicate $k"
}
Assert-HawkTest ($egg.Pending -eq 10) '10 traps after mill'
$egg.NewTurn()
Assert-HawkTest ($egg.Pending -eq 0) 'clear tray'
'PASS 8 cost upgrades, 22 effect upgrades, 92 direct and 644 other pile paths, deduplication and expiry'
