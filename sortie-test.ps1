& {
 $cards=@{}
 foreach($c in @($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})){$cards[$c.Key]=$c}
 $count=0
 foreach($route in 0,1,2){
  $egg=$x.StartingRelics[0].ToMutable()
  $egg.Fate=$route
  $egg.ResetBattle()
  $lead=if($route -eq 1){7}else{0}
  $front=1 -shl $lead
  $null=$egg.Hire($lead+1)
  $null=$egg.Hire($lead+2)
  $team=$egg.Team
  $null=$egg.Advance(0,$true)
  foreach($c in $cards.Values){
   if($c.Key -in 26,27){continue}
   foreach($amb in $false,$true){
    if($amb -and $c.Key -notin 1,3,6,13,29,36,46,66,71,73){continue}
    $plan=$egg.SortiePlan($c,$amb)
    Assert-HawkTest ((($plan.Item1 -bor $plan.Item2) -band (-bnot $team)) -eq 0) 'bench excluded'
    $count++
   }
  }
  Assert-HawkTest ($egg.Streak -eq 1 -and !$egg.VanguardActed -and $egg.Sorties -eq 0 -and $egg.AttackSignals -eq 0) 'preview side effects'
  Assert-HawkTest (($egg.SortiePlan($cards[31],$false).Item1 -band $front) -eq $front) 'second attack'
  Assert-HawkTest (($egg.SortiePlan($cards[37],$false).Item1 -band $front) -eq 0) 'defensive blade'
  Assert-HawkTest (($egg.SortiePlan($cards[37],$false).Item1 -band ($front*2)) -ne 0) 'defense partner'
  Assert-HawkTest (($egg.SortiePlan($cards[8],$false).Item2 -band $team) -eq $team) 'all extra'
  if($route -eq 0){
   Assert-HawkTest (($egg.SortiePlan($cards[71],$true).Item1 -band 5) -eq 5) 'ambush attack plus scout'
   Assert-HawkTest (($egg.SortiePlan($cards[13],$true).Item1 -band 1) -eq 1) 'ambush partner'
  }
  $egg.Learn(76,1)
  $null=$egg.Signals($cards[31],$false,$true)
  $null=$egg.Signals($cards[31],$false,$true)
  $double=$egg.SortiePlan($cards[31],$false)
  Assert-HawkTest (($double.Item1 -band $double.Item2 -band $front) -eq $front) 'third signal and normal chase'
  $null=$egg.Take(0,$false)
  $double=$egg.SortiePlan($cards[31],$false)
  Assert-HawkTest (($double.Item1 -band $front) -eq 0 -and ($double.Item2 -band $front) -ne 0) 'spent extra'
 }
 foreach($ms in 0..640){
  $a=[WhiteHawk.Motion]::SortieOpacity($ms/1000)
  $b=[WhiteHawk.CrimsonEgg]::SortieBadgeAlpha($false,$ms/1000)
  Assert-HawkTest ($a -ge 0 -and $a -le 1 -and $b -ge 0 -and $b -le 1 -and ($ms -lt 380 -or !$a) -and ($ms -lt 640 -or !$b)) 'stamp and HUD lifetime'
 }
 "PASS sortie $count predictions across 3 routes, 641 HUD frames, ordinary and extra triggers"
}
