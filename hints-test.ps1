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
foreach($road in 0,1,2){
 $bridge=$x.StartingRelics[0].ToMutable()
 $bridge.Fate=$road
 $bridge.ResetBattle()
 $captain=if($road -eq 1){8}else{1}
 $null=$bridge.Hire($captain)
 foreach($id in 9,62,69){
  Assert-HawkTest ([WhiteHawk.CrimsonEgg]::Conditional($id) -and !$bridge.Enhanced($id,0) -and !$bridge.TeamHint($id,2)) "inactive bridge $id"
 }
 $null=$bridge.Take(0,$true)
 $null=$bridge.Take(0,$true)
 Assert-HawkTest (!$bridge.Enhanced(9,0) -and $bridge.Enhanced(62,0) -and $bridge.Enhanced(69,0)) 'repeat vanguard counts as one'
 Assert-HawkTest ($bridge.TeamHint(69,2).Contains('抽2张') -and $bridge.TeamHint(62,1).Contains('抽1张')) 'draw one distinct'
 $null=$bridge.Take($captain,$false)
 Assert-HawkTest ($bridge.Enhanced(9,0) -and $bridge.TeamHint(9,0).Contains('1能量') -and $bridge.TeamHint(69,2).Contains('抽4张')) 'two distinct teammates'
 $bridge.NewTurn()
 foreach($id in 9,62,69){Assert-HawkTest (!$bridge.Enhanced($id,0)) "turn cleanup $id"}
}
'PASS team draw and energy previews on all routes'
foreach($road in 0,1,2){
 $actor=$x.StartingRelics[0].ToMutable()
 $actor.Fate=$road
 $actor.ResetBattle()
 Assert-HawkTest (!$actor.VanguardActed -and $actor.Enhanced(39,0)) 'before first action'
 $guardId=if($road -eq 1){8}else{1}
 $null=$actor.Hire($guardId)
 $null=$actor.Take($guardId,$false)
 Assert-HawkTest (!$actor.VanguardActed) 'other ally cannot prime vanguard effects'
 Assert-HawkTest ($actor.Take(0,$true) -and $actor.VanguardActed -and $actor.CanAct(0)) 'extra attack primes bonus and does not spend action'
 foreach($id in 25,31,45,61){Assert-HawkTest ($actor.Enhanced($id,0)) "vanguard bonus $id"}
 $null=$actor.Advance(0,$true)
 Assert-HawkTest ($actor.SwordHint(31,0,$false).Contains('攻击3次')) 'extra attack enables third hit'
 Assert-HawkTest ($actor.Take(0,$false) -and !$actor.CanAct(0)) 'normal action still available after extra'
 $actor.Rearm($true)
 Assert-HawkTest ($actor.VanguardActed -and $actor.CanAct(0) -and !$actor.Enhanced(39,0)) 'rearm preserves history'
 $actor.NewTurn()
 Assert-HawkTest (!$actor.VanguardActed -and !$actor.Enhanced(31,0) -and $actor.Enhanced(39,0)) 'turn clears history'
}
'PASS five vanguard conditions, extras, refresh and turn on all routes'
foreach($a in 0,1,2,3){foreach($acted in $true,$false){foreach($wound in $true,$false){
 foreach($id in 31,45,57,64,71,89){
  $want=switch($id){31{2+[int]$acted} 45{1+[int]$acted} 57{2+2*[int]$wound} 64{1+$a} 71{1+2*[int]($a -gt 0)} 89{2+[int]($a -eq 0)}}
  Assert-HawkTest ([WhiteHawk.FalconCard]::AttackBeats($id,$acted,$a,$a,$wound) -eq $want) "motion beat count $id"
 }
}}}
foreach($n in 1..5){
 $prev=0
 foreach($i in 0..($n-1)){
  $u=[WhiteHawk.Motion]::AttackContact($i,$n)
  Assert-HawkTest ($u -gt $prev -and $u -lt 1) 'non-overlapping attack contacts'
  $prev=$u
 }
}
'PASS 96 attack beat cases and 15 contact timestamps'
