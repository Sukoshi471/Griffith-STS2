$count=0
foreach($road in 0,1,2){
 $band=$x.StartingRelics[0].ToMutable()
 $band.Fate=$road
 $lead=if($road -eq 1){7}else{0}
 $end=if($lead){11}else{6}
 $band.ResetBattle()
 foreach($i in ($lead+1)..$end){
  Assert-HawkTest ($band.Hire($i) -and !$band.Hire($i) -and $band.TeamCount -le 3) "purchase $i"
 }
 Assert-HawkTest ($band.TeamCount -eq 3 -and $band.Owns($end) -and !$band.Has($end)) 'full team'
 Assert-HawkTest ($band.Change($end,$lead) -and !$band.Has($lead) -and !$band.CanAct(0) -and !$band.Take(0,$true)) 'benched leader'
 Assert-HawkTest (!$band.VanguardOnField -and $band.ReserveNotice.Contains([WhiteHawk.Flight]::Names[$lead])) 'reserve warning follows correct vanguard'
 $band.Learn(76,1)
 $panelText=$band.BandReadout()
 Assert-HawkTest ($panelText.Contains('无法追击') -and !$panelText.Contains('铠甲 ·')) 'no armor promise when benched'
 Assert-HawkTest ($band.Change($lead,$end) -and $band.VanguardOnField -and !$band.ReserveNotice -and $band.BandReadout().Contains('铠甲 ·')) 'return vanguard restores armor prompt'
 Assert-HawkTest ($band.Change($end,$lead)) 'restore bench fixture'
 $up=$band.GetUpgradeReplacement().ToMutable()
 [WhiteHawk.EggTransfer]::Prefix($band,$up)
 Assert-HawkTest ($up.Team -eq $band.Team -and $up.Reserves -eq $band.Reserves) 'bench transfer'
 for($m=1;$m -lt (1 -shl ($end-$lead+1));$m++){
  if([WhiteHawk.Flight]::Count($m) -gt 3){continue}
  $mask=$m -shl $lead
  $band.Reserves=$band.Owned -bxor $mask
  $band.ResetBattle()
  Assert-HawkTest ($band.Team -eq $mask -and [WhiteHawk.Camp]::Roster($band.Route,$mask).Length -eq $band.TeamCount+1) 'camp'
  foreach($i in $lead..$end){
   $orig=$band.Reserves
   Assert-HawkTest ($band.Take($i,$true) -eq $band.Has($i)) 'reserve cannot act'
   if($band.Has($i)){Assert-HawkTest ($band.Change($i) -eq ([WhiteHawk.Flight]::Count($mask) -gt 1)) 'last seat'}
   elseif($band.TeamCount -lt 3){Assert-HawkTest ($band.Change($i) -and $band.Has($i)) 'deploy'}
   else{
    Assert-HawkTest (!$band.Change($i)) 'no fourth seat'
    foreach($j in $lead..$end){if($band.Has($j)){
     Assert-HawkTest ($band.Change($i,$j) -and $band.TeamCount -eq 3 -and $band.Has($i) -and !$band.Has($j)) 'direct swap'
     $band.Reserves=$orig
    }}
   }
   $band.Reserves=$orig
  }
  $count++
 }
 if(!$lead){$band.SacrificeBand();Assert-HawkTest ($band.Team -eq 128 -and !$band.Recruits -and !$band.Reserves) 'sacrifice reserves'}
}
foreach($i in 7..11){
 $war=[WhiteHawk.Campaign]::new()
 $mask=1 -shl $i
 $n=[WhiteHawk.Campaign]::Limits[$i-7]
 Assert-HawkTest (!$war.Record($i,100,$mask,$false) -and !$war.Record($i,100,0,$true)) 'locked'
 Assert-HawkTest (!$war.Record($i,$n-1,$mask,$true) -and $war.Record($i,1,$mask,$true) -eq $i -and !$war.Record($i,1,$mask,$true)) 'threshold'
}
$band.ResetBattle()
$traps=@($models|Where-Object {[WhiteHawk.CrimsonEgg]::Trap($_.Key)})
Assert-HawkTest ($traps.Length -eq 10) 'trap count'
foreach($c in $models){
 $ok=$c -in $traps
 $m=$c.ToMutable()
 Assert-HawkTest (($band.Register($m) -eq $ok) -and !$band.Register($m) -and ($band.Register($c.ToMutable()) -eq $ok)) 'one trap per copy'
}
Assert-HawkTest ($band.Pending -eq 20) 'independent'
$band.NewTurn()
Assert-HawkTest ($band.Pending -eq 0 -and $band.Register($traps[0])) 'expire'
Assert-HawkTest (!$band.Advance(0,$true) -and !$band.Link(0) -and $band.Link(3) -and !$band.Advance(3,$true) -and $band.Streak -eq 2) 'link'
Assert-HawkTest (!$band.Advance(0,$true) -and $band.Advance(11,$true) -and !$band.Advance(3,$true)) 'sliding chain'
$null=$band.Advance(1,$false)
Assert-HawkTest (!$band.Streak -and !$band.Link(0)) 'break chain'
$null=$band.War.Record(7,6,128,$true)
$band.NewTurn()
Assert-HawkTest ($band.War.Changed(7) -and !$band.Danced) 'form lasts'
$band.ResetBattle()
Assert-HawkTest (!$band.War.Forms -and !$band.Pending) 'no carry'
"PASS $count field teams, full and reserve swaps, five transformations, 10 ambush types and sword chains"
