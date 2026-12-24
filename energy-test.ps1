if(!('WhiteHawk.XHooksTest' -as [type])){
 Add-Type -TypeDefinition @"
namespace WhiteHawk {
 public class XHooksTest:System.Reflection.DispatchProxy {
  public object listeners, testTargets;
  protected override object Invoke(System.Reflection.MethodInfo method,object[] args){
   if(method.Name=="IterateHookListeners")return listeners;
   if(method.Name=="ContainsCreature")return args[0]!=null&&ReferenceEquals(args[0].GetType().GetProperty("CombatState").GetValue(args[0]),this);
   if(method.Name=="IsLiveCombat")return false;
   if(method.Name=="get_HittableEnemies"||method.Name=="GetOpponentsOf")return testTargets;
   if(method.Name=="get_RoundNumber")return 1;
   if(method.Name=="get_CurrentSide")return System.Activator.CreateInstance(method.ReturnType);
   if(method.Name=="get_Players")return System.Array.CreateInstance(method.ReturnType.GetGenericArguments()[0],0);
   throw new System.NotSupportedException(method.Name);
  }
 }
}
"@
}
$types['ModelDb']::Init([type[]]@($types['StrikeDummy'],$types['ChemicalX'],$types['StrikeIronclad'],$types['DefendIronclad'],$types['PerfectedStrike']))
$pc=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Player'])
$actor=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
$types['Player'].GetField('<Creature>k__BackingField',52).SetValue($pc,$actor)
$types['Creature'].GetField('<Player>k__BackingField',52).SetValue($actor,$pc)
$combat=[Reflection.DispatchProxy]::Create($types['ICombatState'],[WhiteHawk.XHooksTest])
$types['Creature'].GetField('<CombatState>k__BackingField',52).SetValue($actor,$combat)
$dummy=[MegaCrit.Sts2.Core.Models.ModelDb]::Relic[MegaCrit.Sts2.Core.Models.Relics.StrikeDummy]().ToMutable()
$chem=[MegaCrit.Sts2.Core.Models.ModelDb]::Relic[MegaCrit.Sts2.Core.Models.Relics.ChemicalX]().ToMutable()
$dummy.Owner=$pc
$chem.Owner=$pc
$types['Player'].GetField('<Deck>k__BackingField',52).SetValue($pc,$types['CardPile']::new('Deck'))
$pcs=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['PlayerCombatState'])
$playPile=$types['CardPile']::new('Play')
$types['PlayerCombatState'].GetField('_piles',52).SetValue($pcs,[MegaCrit.Sts2.Core.Entities.Cards.CardPile[]]@($playPile))
$types['Player'].GetField('<PlayerCombatState>k__BackingField',52).SetValue($pc,$pcs)
$baseDeck=$x.CardPool.AllCards

$tf=$types['CombatManager'].GetField('_turnState',52)
$turn=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($tf.FieldType)
$tf.FieldType.GetField('<IsStarting>k__BackingField',52).SetValue($turn,$true)
$mgr=$types['CombatManager']::Instance
$previous=$tf.GetValue($mgr)
$tf.SetValue($mgr,$turn)
try{
 foreach($key in 10,58,83){
  foreach($upgrade in 0,1){
   $xc=$baseDeck[$key].ToMutable()
   $xc.Owner=$pc
   $types['CardPile'].GetField('_cards',52).GetValue($playPile).Add($xc)
   if($upgrade){$xc.GetType().GetMethod('UpgradeInternal',52).Invoke($xc,@($false))}
   Assert-HawkTest ($xc.EnergyCost.CostsX -and [WhiteHawk.CrimsonEgg]::CanRetrieve($xc) -and ![WhiteHawk.CrimsonEgg]::CanWaive($xc)) "native X $key"
   foreach($hasChem in 0,1){
    $combat.listeners=[MegaCrit.Sts2.Core.Models.AbstractModel[]]@()
    if($hasChem){$combat.listeners=[MegaCrit.Sts2.Core.Models.AbstractModel[]]@($chem)}
    foreach($energy in 0..6){
     $xc.EnergyCost.CapturedXValue=$energy
     $resolved=$xc.ResolveEnergyXValue()
     Assert-HawkTest ($resolved -eq ($energy+2*$hasChem)) "chemical $key $energy"
     foreach($count in 0,1,8,9,12,100){
      $wanted=switch($key){10{$resolved}58{2*$resolved+[int]($count -gt 0)}83{$resolved+$count}}
      Assert-HawkTest ($xc.Repetitions($resolved,$count,$count) -eq $wanted) "repeats $key"
     }
    }
   }
  }
 }
}finally{$tf.SetValue($mgr,$previous)}
$predicateType=$types['PerfectedStrike'].GetNestedType('<>c',32)
$instance=$predicateType.GetField('<>9',56).GetValue($null)
$predicate=$predicateType.GetMethods(54)|Where-Object {$_.ReturnType -eq [bool] -and $_.Name -like '*CanonicalVars*'}
foreach($origin in $baseDeck){
 $k=$origin.Key
 Assert-HawkTest ($origin.EnergyCost.CostsX -eq ($k -in 10,58,83)) "X subset $k"
 $sample=$origin.ToMutable()
 $sample.Owner=$pc
 foreach($level in 0,1){
  if($level -and $sample.Rarity.ToString() -ne 'Token'){$sample.GetType().GetMethod('UpgradeInternal',52).Invoke($sample,@($false))}
  Assert-HawkTest ($sample.IsBasicStrikeOrDefend -eq ($k -in 0,1)) "basic $k"
  $add=$dummy.ModifyDamageAdditive($null,6,'Move',$actor,$sample,$null)
  Assert-HawkTest ($add -eq (3*[int]($k -eq 0))) "strike dummy $k"
  Assert-HawkTest ($predicate.Invoke($instance,@($sample.PSObject.BaseObject)) -eq ($k -eq 0)) "perfected strike $k"
  if($k -eq 0){Assert-HawkTest ($sample.DynamicVars.Damage.IntValue -eq (6+3*$level)) 'native Damage'}
  if($k -eq 1){Assert-HawkTest ($sample.DynamicVars.Block.IntValue -eq (5+3*$level)) 'native Block'}
 }
}
'PASS 84 native X resolutions, 504 effect counts and 184 basic / Strike Dummy / Perfected Strike checks'
$dropEgg=$x.StartingRelics[0].ToMutable()
$dropEgg.Owner=$pc
$dropEgg.ResetBattle()
$dropCard=$baseDeck[1].ToMutable()
$dropCard.Owner=$pc
$dropEgg.AfterCardDiscarded($null,$dropCard).GetAwaiter().GetResult()
Assert-HawkTest ($dropEgg.Drops -eq 1 -and $dropEgg.Enhanced(40,0)) 'actual native discard callback'
$dropEgg.NewTurn()
$null=$dropEgg.Hire(4)
$dropEgg.Learn(53,2)
$null=$dropEgg.ObserveMove($dropCard,'Draw','Discard')
$pendingBook=[WhiteHawk.CrimsonEgg].GetField('pendingLibrary',52)
$pendingAlly=[WhiteHawk.CrimsonEgg].GetField('pendingCorkus',52)
Assert-HawkTest ($pendingBook.GetValue($dropEgg) -eq 2 -and $pendingAlly.GetValue($dropEgg) -and !$dropEgg.Drops) 'mill activates Library and Corkus only'
$dropEgg.AfterCardDiscarded($null,$dropCard).GetAwaiter().GetResult()
$null=$dropEgg.ObserveMove($dropCard,'Draw','Discard')
Assert-HawkTest ($pendingBook.GetValue($dropEgg) -eq 0 -and $dropEgg.Drops -eq 1) 'no repeated library on mixed discard'
$dropEgg.NewTurn()
Assert-HawkTest (!$pendingAlly.GetValue($dropEgg) -and !$dropEgg.SupplyReady) 'new turn clears pending effects'
'PASS native discard hook, Library, Corkus, mixed triggers and reset'
