$hintEgg=$x.StartingRelics[0].ToMutable()
$hintEgg.ResetBattle()
$ids=@([WhiteHawk.Duel]::All.Key)
foreach($first in $ids){
 $hintEgg.NewTurn()
 $null=$hintEgg.Advance($first,$true)
 foreach($second in $ids){
  Assert-HawkTest ($hintEgg.ReadyToLink($second) -eq ($first -ne $second)) "link $first $second"
  Assert-HawkTest ([bool]$hintEgg.SwordHint($second,2,$false) -eq ($first -ne $second)) "tip $first $second"
 }
 $null=$hintEgg.Advance(1,$false)
 Assert-HawkTest (!$hintEgg.ReadyToLink(3)) 'break'
}
$hintEgg.NewTurn()
$hintEgg.Learn(55,2)
$null=$hintEgg.Advance(0,$true)
Assert-HawkTest ($hintEgg.SwordHint(3,0,$false).Contains('1能量')) 'refund'
$null=$hintEgg.Advance(3,$true)
Assert-HawkTest (!$hintEgg.ReadyToDance(0) -and !$hintEgg.ReadyToDance(3) -and $hintEgg.ReadyToDance(11)) 'third distinct'
Assert-HawkTest ($hintEgg.SwordHint(11,2,$false).Contains('额外抽2')) 'upgraded dance'
Assert-HawkTest ($hintEgg.Advance(11,$true) -and !$hintEgg.ReadyToDance(28)) 'once'
$hintEgg.NewTurn()
Assert-HawkTest (!$hintEgg.ReadyToLink(28) -and !$hintEgg.Danced) 'turn reset'
Assert-HawkTest ($hintEgg.Enhanced(74,3) -and !$hintEgg.Enhanced(74,4)) 'draw threshold'
Assert-HawkTest (!$hintEgg.Enhanced(71,0) -and $hintEgg.Take(0,$false) -and $hintEgg.Enhanced(71,0) -and $hintEgg.Enhanced(45,0)) 'chase'
foreach($item in $x.CardPool.AllCards){Assert-HawkTest (!$item.ShouldGlowGold) 'catalog glow'}
'PASS 144 sword pairs, dance, turn reset, conditional hints and unlit catalog'
$rift=$x.StartingRelics[0].ToMutable()
$rift.ResetBattle()
Assert-HawkTest ($rift.RiftDraw(2) -eq 0) 'unlinked'
foreach($a in $ids){
 foreach($b in $ids){
  $rift.NewTurn()
  $null=$rift.Advance($a,$true)
  $null=$rift.Advance($b,$true)
  $n=if($b -eq 11){0}elseif($a -eq $b -or $a -eq 11){1}else{2}
  Assert-HawkTest ($rift.RiftDraw(2) -eq $n -and $rift.RiftDraw(1) -eq [Math]::Min(1,$n)) "rift $a $b"
  if($n){Assert-HawkTest ($rift.SwordHint(11,2,$false).Contains("抽${n}张牌")) "rift tip $a $b"}
 }
}
'PASS Rift draw and tooltip for 144 prior sword pairs'
