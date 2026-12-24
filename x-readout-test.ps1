$ErrorActionPreference='Stop'
if($env:WH_X_READOUT_BASELINE){. "$env:WH_X_READOUT_BASELINE/host.ps1"}else{. ./host.ps1}
if(!$types['TestMode']::IsOn){$types['TestMode']::TurnOnInternal()}
function Assert-HawkTest($ok,$message){if(!$ok){throw $message}}
. ./energy-test.ps1
. ./combat-targets-test.ps1
$egg=$x.StartingRelics[0].ToMutable()
$egg.Owner=$pc
$relics=[Collections.Generic.List[MegaCrit.Sts2.Core.Models.RelicModel]]::new()
$relics.Add($egg)
$types.Player.GetField('_relics',52).SetValue($pc,$relics)
$hand=$types.CardPile::new('Hand')
$types.PlayerCombatState.GetField('_piles',52).SetValue($pcs,[MegaCrit.Sts2.Core.Entities.Cards.CardPile[]]@($hand,$playPile))
$types.PlayerCombatState.GetField('_phase',52).SetValue($pcs,[MegaCrit.Sts2.Core.Combat.PlayerTurnPhase]::Play)
[WhiteHawk.CrimsonEgg].GetField('started',52).SetValue($egg,$true)
$energyField=$types.PlayerCombatState.GetField('_energy',52)
$energyField.SetValue($pcs,3)
$cards=$types.CardPile.GetField('_cards',52).GetValue($hand)
$c=$baseDeck[83].ToMutable()
$c.Owner=$pc
$cards.Add($c)
$testValue=$null
$fmt=[SmartFormat.Smart]::CreateDefaultSmartFormat($null)
$add=$c.GetType().GetMethod('AddExtraArgsToDescription',52)
function Read-XBody($card){
 $loc=$types.LocString::new('cards','test')
 $null=$add.Invoke($card,@($loc))
 $vars=[Collections.Generic.Dictionary[string,object]]::new()
 foreach($kv in $loc.Variables.GetEnumerator()){$vars[$kv.Key]=$kv.Value}
 $vars[$card.ValueKey]=if($null -ne $testValue){$testValue}else{$card.Amount}
 $raw=($card.Localization|Where-Object Item1 -eq 'description').Item2
 $fmt.Format($raw,[object[]]@($vars))
}
$loc=[WhiteHawk.HawkText].GetField('Preview',40)
$loc.SetValue($null,'zhs')
Assert-HawkTest ($egg.HandHints -and $c.Pile.Type -eq 'Hand') 'missing live hand fixture'
$allX=@($baseDeck|Where-Object {$_.EnergyCost.CostsX})
Assert-HawkTest (($allX.Key -join ',') -eq '10,58,83') 'X-card coverage changed'
$miss=@()
foreach($model in $allX){
 $test=$model.ToMutable()
 $test.Owner=$pc
 $cards.Add($test)
 $body=Read-XBody $test
 "$($test.Label) $body"
 $wanted=if($test.Key -eq 58){6}else{3}
 if(!$body.Contains("[gold]$wanted[/gold]次")){$miss+=$model.Label}
 $null=$cards.Remove($test)
}
Assert-HawkTest ($miss.Count -eq 0) "Missing dynamic count at 3 energy for $($miss -join ', ')"
$txt=Read-XBody $c
$txt
Assert-HawkTest ($txt.Contains('本次攻击[gold]3[/gold]次')) 'Hand has no current total at energy 3, exhausted 0'
$forecastType=[WhiteHawk.Motion].GetNestedType('Forecast',42)
$forecast=[Activator]::CreateInstance($forecastType,$true)
$cases=0
foreach($level in 0,1){
 if($level){$types.CardModel.GetMethod('UpgradeInternal',52).Invoke($c,@($false))}
 $egg.ResetBattle()
 [WhiteHawk.CrimsonEgg].GetField('started',52).SetValue($egg,$true)
 foreach($n in 0,2,8,9,12,50,100){
  for($i=$egg.Burned;$i -lt $n;$i++){$null=$egg.AfterCardExhausted($ctx,$c,$false).GetAwaiter().GetResult()}
  foreach($hasChem in 0,1){
   if($hasChem){$relics.Add($chem)}
   $forecast.Bind($c,0)
   foreach($e in 3,0,1,5){
    $energyField.SetValue($pcs,$e)
    $want=$e+2*$hasChem+$n
    $forecast.Refresh()
    Assert-HawkTest ($forecast.Total -eq $want -and $forecast.Bonus -eq $n -and $forecast.Energy -eq $e+2*$hasChem) "reticle $e / $hasChem / $n"
    $body=Read-XBody $c
    Assert-HawkTest ($body.Contains("本次攻击[gold]$want[/gold]次") -and $body.Contains("造成$($level*2+5)点伤害") -and $c.EnergyCost.CostsX -and $egg.Burned -eq $n) "counts $e / $hasChem / $n / $body"
    if($level -and $n -eq 2 -and $e -eq 3 -and !$hasChem){"Hand + example";$body}
    $cases++
   }
   $forecast.Freeze()
   $energyField.SetValue($pcs,0)
   $forecast.Refresh()
   Assert-HawkTest ($forecast.Total -eq $want) 'payment changed locked reticle'
   if($hasChem){$null=$relics.Remove($chem)}
  }
 }
}
$energyField.SetValue($pcs,3)
foreach($lang in @('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)){
 $loc.SetValue($null,$lang)
 $body=Read-XBody $c
 Assert-HawkTest ($body.Contains('103') -and !$body.Contains('{')) "hand $lang $body"
 $cards.Clear()
 $body=(Read-XBody $c) -creplace '\[/?gold\]',''
 Assert-HawkTest ($body -ceq $c.ResolvedText -and !$body.Contains('103')) "outside hand $lang $body"
 $cards.Add($c)
}
$loc.SetValue($null,'zhs')
$types.PlayerCombatState.GetField('_phase',52).SetValue($pcs,[MegaCrit.Sts2.Core.Combat.PlayerTurnPhase]::End)
Assert-HawkTest ((Read-XBody $c) -ceq $c.ResolvedText) 'stale preview after turn end'
"PASS $cases hand descriptions and reticle totals with 0/3/1/5 energy, Chemical X on/off, 0/2/8/9/12/50/100 exhausted, base/upgraded, and 17 locales on/off hand"

$types.PlayerCombatState.GetField('_phase',52).SetValue($pcs,[MegaCrit.Sts2.Core.Combat.PlayerTurnPhase]::Play)
$tf.SetValue($mgr,$turn)
$block=$types.Creature.GetField('_block',52)
$onPlay=[WhiteHawk.FalconCard].GetMethod('OnPlay',52)
$upgrade=$types.CardModel.GetMethod('UpgradeInternal',52)
$playCards=$types.CardPile.GetField('_cards',52).GetValue($playPile)
$observed=[Collections.Generic.List[int]]::new()
$observe=[System.Action[int,int]]{param($a,$b)$observed.Add($a-$b)}
$target.add_CurrentHpChanged($observe)
$types.Creature.GetField('_maxHp',52).SetValue($target,2000)
$hp.SetValue($target,2000)
$originalListeners=$combat.listeners
  $state=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['CombatState'])
  $enemies=[Collections.Generic.List[MegaCrit.Sts2.Core.Entities.Creatures.Creature]]::new()
  $types['Creature'].GetField('<Side>k__BackingField',52).SetValue($target,$types['CombatSide']::Enemy)
  $enemies.Add($target)
  $types['CombatState'].GetField('_enemies',52).SetValue($state,$enemies)
  $liveTurn=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($tf.FieldType)
  $tf.FieldType.GetField('<State>k__BackingField',52).SetValue($liveTurn,$state)
  $tf.FieldType.GetField('<IsInProgress>k__BackingField',52).SetValue($liveTurn,$true)
  $tf.SetValue($mgr,$liveTurn)
  Assert-HawkTest (!$mgr.IsOverOrEnding) 'Missing in-progress test battle'

$more=0
try{
 foreach($route in 0,1,2){
  $egg.Fate=$route
  $egg.Recruits=6
  $egg.Apostles=768
  $egg.ResetBattle()
  $ally=if($egg.Dark){8}else{1}
  [WhiteHawk.CrimsonEgg].GetField('started',52).SetValue($egg,$true)
  foreach($action in 'none','extra','same','two','rearm','turn'){
   switch($action){
    'extra'{Assert-HawkTest ($egg.Take(0,$true) -and !$egg.Used(0)) 'extra'}
    'same'{Assert-HawkTest ($egg.Take(0,$false) -and $egg.Used(0)) 'regular'}
    'two'{Assert-HawkTest ($egg.Take($ally,$true)) 'second ally'}
    'rearm'{$egg.Rearm($true)}
    'turn'{$egg.NewTurn()}
   }
   $distinct=switch($action){'extra'{1}'same'{1}'two'{2}'rearm'{2}default{0}}
   $extra=3*$distinct
   Assert-HawkTest ($egg.Active -eq $distinct -and $egg.HandHints) "team fixture $action $route"
   foreach($key in 10,58){foreach($level in 0,1){
    $c=$baseDeck[$key].ToMutable()
    $c.Owner=$pc
    if($level){$upgrade.Invoke($c,@($false))}
    $cards.Clear()
    $cards.Add($c)
    $play=$types.CardPlay::new()
    $play.Card=$c
    $play.Target=if($key -eq 10){$actor}else{$target}
    foreach($hasChem in 0,1){
     $combat.listeners=[MegaCrit.Sts2.Core.Models.AbstractModel[]]@()
     if($hasChem){
      $relics.Add($chem)
      $combat.listeners=[MegaCrit.Sts2.Core.Models.AbstractModel[]]@($chem)
     }
     $forecast.Bind($c,0)
     foreach($e in 3,0,6){
      $xValue=$e+2*$hasChem
      $energyField.SetValue($pcs,$e)
      $forecast.Refresh()
      $want=if($key -eq 10){$xValue}else{2*$xValue+[int]($distinct -gt 0)}
      $body=Read-XBody $c
      $prefix=if($key -eq 10){"获得[gold]$want[/gold]次$($level*2+7)点格挡"}else{"本次攻击[gold]$want[/gold]次，每次造成$($level+4)点伤害"}
      Assert-HawkTest ($body.Contains($prefix) -and $c.EnergyCost.CostsX -and $forecast.Total -eq $want -and $forecast.Energy -eq $xValue) "$route $key $action $hasChem $e $prefix $body"
      if($key -eq 10){
       Assert-HawkTest ($forecast.Bonus -eq $distinct -and (!$extra -or $body.Contains("[gold]$extra[/gold]点基础格挡"))) "ally bonus $action $body"
      }
      $testValue=19
      Assert-HawkTest ((Read-XBody $c).Contains('19点')) 'native Block/Damage substitution lost'
      $testValue=$null
      $null=$cards.Remove($c)
      $playCards.Add($c)
      $c.EnergyCost.CapturedXValue=$e
      $block.SetValue($actor,0)
      $hp.SetValue($target,2000)
      $observed.Clear()
      $null=$onPlay.Invoke($c,@($ctx.PSObject.BaseObject,$play.PSObject.BaseObject)).GetAwaiter().GetResult()
      if($key -eq 10){
       Assert-HawkTest ($actor.Block -eq $want*(7+$level*2)+$extra) "Wall $route $level $action $hasChem $e got $($actor.Block) $body"
      }else{
       Assert-HawkTest ($observed.Count -eq $want -and $target.CurrentHp -eq 2000-$want*(4+$level)) "Hundred $route $level $action $hasChem $e $($observed.Count) $body"
      }
      if(!$level -and !$hasChem -and $e -eq 3 -and !$route){"$action $($c.Label) block=$($actor.Block) hits=$($observed.Count)";$body}
      $null=$playCards.Remove($c)
      $cards.Add($c)
      $more++
     }
     if($hasChem){$null=$relics.Remove($chem)}
    }
    if(!$route -and $action -eq 'two'){
     $energyField.SetValue($pcs,3)
     foreach($lang in @('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)){
      $loc.SetValue($null,$lang)
      $body=Read-XBody $c
      $expected=if($key -eq 10){'6'}else{'7'}
      Assert-HawkTest ($body.Contains($expected) -and !$body.Contains('{')) "localized hand $lang $body"
      $cards.Clear()
      $plain=(Read-XBody $c) -creplace '\[/?gold\]',''
      Assert-HawkTest ($plain -ceq $c.ResolvedText) "catalog $lang $plain $($c.ResolvedText)"
      $cards.Add($c)
     }
     $loc.SetValue($null,'zhs')
    }
   }}
  }
 }
}finally{
 $target.remove_CurrentHpChanged($observe)
 $tf.SetValue($mgr,$previous)
 $combat.listeners=$originalListeners
}
"PASS $more Wall / Hundred hand, reticle and OnPlay comparisons. 3 routes, normal & extra, repeated and distinct allies, reset & turn change, 0/3/6 energy, Chemical X, upgrades and 17 locales."
