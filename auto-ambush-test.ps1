$autoEgg=$x.StartingRelics[0].ToMutable()
$autoEgg.ResetBattle()
Assert-HawkTest ($autoEgg.ManualAmbush -eq 0) 'auto by default'
$dupA=$x.CardPool.AllCards[1].ToMutable()
$dupB=$x.CardPool.AllCards[1].ToMutable()
Assert-HawkTest ($autoEgg.Register($dupA) -and !$autoEgg.Register($dupA) -and $autoEgg.Register($dupB) -and $autoEgg.Pending -eq 2) 'per-copy trap dedup'
$autoEgg.ManualAmbush=1
$autoEgg.NewTurn()
Assert-HawkTest ($autoEgg.Pending -eq 0 -and $autoEgg.ManualAmbush -eq 1 -and $autoEgg.Register($dupA)) 'turn reset keeps mode'
$autoEgg.ResetBattle()
Assert-HawkTest ($autoEgg.Pending -eq 0 -and $autoEgg.ManualAmbush -eq 1) 'battle reset keeps mode'
$upEgg=$autoEgg.GetUpgradeReplacement().ToMutable()
[WhiteHawk.EggTransfer]::Prefix($autoEgg,$upEgg)
Assert-HawkTest ($upEgg.ManualAmbush -eq 1) 'relic upgrade keeps mode'
'PASS default, dedup, turn, battle, upgrade'
$autoEgg.ManualAmbush=0
$serialField=[WhiteHawk.CrimsonEgg].GetField('turnId',52)
$pendingField=[WhiteHawk.CrimsonEgg].GetField('queued',52)
$canDrain=[WhiteHawk.CrimsonEgg].GetMethod('CanDrain',52)
$serial=$serialField.GetValue($autoEgg)
Assert-HawkTest (!$canDrain.Invoke($autoEgg,@($serial))) 'empty tray ignored'
$null=$autoEgg.Register($dupA)
$null=$autoEgg.Register($dupB)
Assert-HawkTest ($canDrain.Invoke($autoEgg,@($serial))) 'can drain external trigger'
$autoEgg.ManualAmbush=1
Assert-HawkTest (!$canDrain.Invoke($autoEgg,@($serial)) -and $autoEgg.Pending -eq 2) 'manual cancels automatic fallback'
$null=$pendingField.GetValue($autoEgg).Add($dupA)
$autoEgg.ManualAmbush=0
Assert-HawkTest (!$canDrain.Invoke($autoEgg,@($serial))) 'await explicit action before auto'
$null=$pendingField.GetValue($autoEgg).Remove($dupA)
Assert-HawkTest ($canDrain.Invoke($autoEgg,@($serial))) 'resume automatic drain'
$autoEgg.NewTurn()
$null=$autoEgg.Register($dupA)
Assert-HawkTest (!$canDrain.Invoke($autoEgg,@($serial)) -and $canDrain.Invoke($autoEgg,@($serialField.GetValue($autoEgg)))) 'stale callback ignored'
'PASS external fallback, manual mode, explicit ordering, stale callback'
$record=[WhiteHawk.CrimsonEgg].GetMethod('RecordTrap',52)
$logField=[WhiteHawk.CrimsonEgg].GetField('recentTraps',52)
foreach($k in 1,3,29,36,46,66){
 $c=$x.CardPool.AllCards[$k].ToMutable()
 if($k -eq 66){$c.GetType().GetMethod('UpgradeInternal',52).Invoke($c,@($false))}
 $record.Invoke($autoEgg,@($c.PSObject.BaseObject))
}
$events=$logField.GetValue($autoEgg).ToArray()
Assert-HawkTest ($events.Length -eq 5 -and $events[0].StartsWith("出击") -and $events[4].EndsWith("夜袭的软剑+ · 伤害 12")) 'history keeps 5 latest upgraded effects'
$autoEgg.NewTurn()
Assert-HawkTest ($logField.GetValue($autoEgg).Count -eq 0) 'history cleared at turn boundary'
'PASS bounded ambush log, upgraded effect and cleanup'
$autoEgg.NewTurn()
$autoEgg.ManualAmbush=1
$reserveBatch=[WhiteHawk.CrimsonEgg].GetMethod('ReserveBatch',52)
$one=$x.CardPool.AllCards[1].ToMutable()
$two=$x.CardPool.AllCards[3].ToMutable()
$three=$x.CardPool.AllCards[46].ToMutable()
$late=$x.CardPool.AllCards[66].ToMutable()
foreach($item in @($one,$two,$three)){Assert-HawkTest ($autoEgg.Register($item)) 'manual batch setup'}
$null=$pendingField.GetValue($autoEgg).Add($two)
$batch=$reserveBatch.Invoke($autoEgg,@())
Assert-HawkTest ($batch.Count -eq 2 -and $batch[0].Key -eq 1 -and $batch[1].Key -eq 46) 'registration order and individual priority'
Assert-HawkTest ($reserveBatch.Invoke($autoEgg,@()).Length -eq 0) 'second click cannot reserve twice'
$null=$autoEgg.Register($late)
Assert-HawkTest ($batch.Count -eq 2 -and !$pendingField.GetValue($autoEgg).Contains($late) -and $autoEgg.Pending -eq 4) 'new trap is outside snapshot'
$autoEgg.NewTurn()
Assert-HawkTest ($pendingField.GetValue($autoEgg).Count -eq 0 -and $autoEgg.Pending -eq 0) 'no reservations survive next turn'
'PASS manual batch ordering, duplicate clicks, late registration and cleanup'
