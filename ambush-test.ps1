$values=@{1=4,7;3=6,9;6=1,2;13=1,2;29=1,2;36=6,9;46=4,6;66=9,12;71=1,2;73=8,11}
$pool=$x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]}
foreach($item in $pool){
 $id=$item.Key
 if(!$values.ContainsKey($id)){Assert-HawkTest ($item.TrapAmount -eq 0) "extra ambush $id";continue}
 $copy=$item.ToMutable()
 foreach($upgrade in 0,1){
  if($upgrade){$copy.GetType().GetMethod('UpgradeInternal',52).Invoke($copy,@($false))}
  $n=$values[$id][$upgrade]
  $shown=[WhiteHawk.CrimsonEgg]::Trap($id,$copy.TrapAmount)
  Assert-HawkTest ($copy.TrapAmount -eq $n -and $shown.EndsWith("$n") -and ($copy.ResolvedText -split '伏击：')[1].Contains("$n")) "ambush amount $id"
 }
}
foreach($road in 0,1,2){
 $testEgg=$x.StartingRelics[0].ToMutable()
 $testEgg.Fate=$road
 $lead=if($road -eq 1){7}else{0}
 $testEgg.ResetBattle()
 $null=$testEgg.Hire(($lead+1));$null=$testEgg.Hire(($lead+2))
 $testEgg.Learn(76,1)
 foreach($k in $values.Keys){
  $testEgg.NewTurn()
  $null=$testEgg.Advance(0,$true)
  $null=$testEgg.Signals($pool[0],$false,$true)
  $preview=$testEgg.Signals($pool[$k],$true,$false)
  Assert-HawkTest ($testEgg.AttackSignals -eq 1 -and $testEgg.Streak -eq 1) "preview changed state $k"
  $sig=$testEgg.Signals($pool[$k],$true,$true)
  Assert-HawkTest ($sig -eq $preview -and $sig.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Scout)) "Judeau $k"
  Assert-HawkTest ($sig.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Guard) -eq ($k -in 1,36,73)) "guard $k"
  Assert-HawkTest ($sig.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Lance) -eq ($k -in 3,29)) "lance $k"
  Assert-HawkTest ($sig.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Chase) -eq ($k -in 3,6,29,46,66,71)) "chase $k"
  Assert-HawkTest ($testEgg.Previous -eq 0 -and $testEgg.Link(3)) "hand combo $k"
 }
 $testEgg.NewTurn()
 $null=$testEgg.Signals($pool[3],$true,$true)
 $null=$testEgg.Advance(0,$true)
 $second=$testEgg.Signals($pool[0],$false,$true)
 Assert-HawkTest ($second.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Chase) -and $testEgg.Take(0,$false) -and !$testEgg.Take(0,$false)) 'trap to hand, spent'
 $third=$testEgg.Signals($pool[66],$true,$true)
 Assert-HawkTest ($third.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Armor) -and $third.HasFlag([WhiteHawk.CrimsonEgg+Signal]::Banner)) 'armor and banner'
 Assert-HawkTest (!$testEgg.Signals($pool[3],$true,$true).HasFlag([WhiteHawk.CrimsonEgg+Signal]::Armor)) 'armor once'
 $ready=@($testEgg.RallyTargets(2))
 Assert-HawkTest ($ready.Count -eq 2 -and $ready[0] -ne $ready[1]) 'two ready'
 $null=$testEgg.Take($ready[0],$false)
 Assert-HawkTest (@($testEgg.RallyTargets(2)).Count -eq 1) 'only one ready'
 $null=$testEgg.Take($ready[1],$false)
 Assert-HawkTest (@($testEgg.RallyTargets(2)).Count -eq 0) 'no one ready'
}
'PASS 20 ambush descriptions and amounts, 30 companion combinations, armor, preview and rally caps'
