# Run from validate or as a fresh process with a compiled mod directory.
& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 if(!$types['TestMode']::IsOn){$types['TestMode']::TurnOnInternal()}
 function Assert-Ability($ok,$msg){if(!$ok){throw $msg}}
 $player=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Player'])
 $me=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
 $types['Creature'].GetField('_currentHp',52).SetValue($me,50)
 $types['Creature'].GetField('_powers',52).SetValue($me,[Collections.Generic.List[MegaCrit.Sts2.Core.Models.PowerModel]]::new())
 $types['Player'].GetField('<Creature>k__BackingField',52).SetValue($player,$me)
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Owner=$player
 $egg.ResetBattle()
 $cards=@(@($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})|Where-Object Type -eq Power|Sort-Object Key)
 Assert-Ability ($cards.Count -eq 14) 'Review ability card coverage'
 $egg.Learn(52,2)
 Assert-Ability ($me.Powers.Count -eq 1) "Dragon Slayer applied once, expected one native icon, found $($me.Powers.Count)"
 $sword=$me.Powers[0]
 Assert-Ability ($sword.DisplayAmount -eq 1 -and $sword.DynamicVars['HawkTotal'].IntValue -eq 2) 'Sword 1 stack and +2'
 $egg.Learn(52,4)
 Assert-Ability ($me.Powers.Count -eq 1 -and $sword.DisplayAmount -eq 2 -and $sword.DynamicVars['HawkTotal'].IntValue -eq 6) 'Sword and Sword+ must show 2 stacks, +6 per hit'
 $next=[WhiteHawk.CrimsonEgg].GetMethod('NextChase',52)
 $buff=[WhiteHawk.CrimsonEgg].GetMethod('Buff',52)
 foreach($route in 0,2,1){
  $egg.Fate=$route
  $plan=$next.Invoke($egg,$null)
  Assert-Ability ($plan.SwordBonus -eq 6 -and $plan.LeaderId -eq $(if($route -eq 1){7}else{0})) 'Leader or sword drift'
 }
 $egg.Fate=0
 $egg.ResetBattle()
 Assert-Ability (!$me.Powers.Count) 'Cleared battle left a power'
 $icons=@{}
 foreach($c in $cards){
  $up=$c.ToMutable()
  $up.GetType().GetMethod('UpgradeInternal',52).Invoke($up,@($false))
  $egg.Learn($c.Key,$c.Amount)
  $icon=$me.Powers[-1]
  Assert-Ability ($icon.IsVisible -and !$icon.ShouldReceiveCombatHooks -and !$icon.ShouldPlayVfx -and $icon.StackType.ToString() -eq 'Counter' -and $icon.DisplayAmount -eq 1) "passive counter $($c.Label)"
  $icons[$c.Key]=$icon
  $egg.Learn($c.Key,$up.Amount)
  $total=$c.Amount+$up.Amount
  Assert-Ability ($icon.DisplayAmount -eq 2 -and $icon.DynamicVars['HawkTotal'].IntValue -eq $total -and $buff.Invoke($egg,@($c.Key)) -eq $total) "stack total $($c.Key)"
  Assert-Ability ($icon.CustomPackedIconPath -ceq "res://Griffith/power_$($c.Key).ctex" -and $icon.CustomBigIconPath -eq $icon.CustomPackedIconPath) "icon path $($c.Key)"
 }
 Assert-Ability ($me.Powers.Count -eq $cards.Count -and @($me.Powers.CustomPackedIconPath|Sort-Object -Unique).Count -eq 14) 'duplicate or missing icons'
 $egg.NewTurn()
 Assert-Ability ($me.Powers.Count -eq 14 -and $icons[52].DisplayAmount -eq 2 -and $next.Invoke($egg,$null).Hits -eq 2) 'turn or armor stacked twice'
 $lang=[WhiteHawk.HawkText].GetField('Preview',40)
 try {
  foreach($code in @('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)){
   $lang.SetValue($null,$code)
   foreach($c in $cards){
    $loc=@{};foreach($line in $icons[$c.Key].Localization){$loc[$line.Item1]=$line.Item2}
    $s=$loc.smartDescription
    Assert-Ability ($loc.title -ceq $c.Label -and $s.Contains('{Amount}') -and !$s.Contains('{HawkValue}') -and $s.Contains('{HawkTotal}') -eq ($c.Key -ne 76)) "locale $code $($c.Key) $s"
    if($code -eq 'zhs' -and $c.Key -eq 52){Assert-Ability ($s -notmatch '立刻' -and $s -match '每段') 'one-off effect on ongoing counter'}
   }
  }
 }finally{$lang.SetValue($null,$null)}
 $egg.Fate=1
 $sync=[WhiteHawk.CrimsonEgg].GetMethod('SyncWarpCounter',52)
 $sync.Invoke($egg,@($false))
 Assert-Ability ($me.Powers.Count -eq 15 -and $egg.WarpCharges -eq 1) 'warp hidden'
 $icons[52].RemoveInternal()
 $egg.NewTurn()
 Assert-Ability ($me.Powers.Count -eq 15 -and $me.Powers[-1].DisplayAmount -eq 2 -and $next.Invoke($egg,$null).SwordBonus -eq 6 -and $next.Invoke($egg,$null).Hits -eq 3) 'restoration replayed stacks or lost Zodd'
 $egg.ResetBattle()
 Assert-Ability ($me.Powers.Count -eq 1 -and $me.Powers[0] -is [WhiteHawk.HawkWarpCounter] -and $buff.Invoke($egg,@(52)) -eq 0) 'cleanup removed another power or left a stale stack'
 $sync.Invoke($egg,@($true))
 Assert-Ability (!$me.Powers.Count) 'end'
 'PASS 14 native ability icons, 17 locales, stacks vs totals, Guts / refusal / Zodd, armor cap, turn, restore, Warp and reset'
}
