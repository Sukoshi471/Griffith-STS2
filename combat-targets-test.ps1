# Runs after energy-test.ps1. Use real game commands and in-memory targets, no saves or renderer.
$ErrorActionPreference='Stop'
$run=[Reflection.DispatchProxy]::Create($types['IRunState'],[WhiteHawk.XHooksTest])
$run.listeners=[MegaCrit.Sts2.Core.Models.AbstractModel[]]@()
$combat.listeners=$run.listeners
$combat.testTargets=[MegaCrit.Sts2.Core.Entities.Creatures.Creature[]]@(foreach($i in 1..2){
 [Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
})
$types['Player'].GetField('_runState',52).SetValue($pc,$run)
$types['Player'].GetField('<Character>k__BackingField',52).SetValue($pc,$x)
$types['Player'].GetField('<ExtraFields>k__BackingField',52).SetValue($pc,$types['ExtraPlayerFields']::new())
$hp=$types['Creature'].GetField('_currentHp',52)
foreach($unit in @($actor)+$combat.testTargets){
 $hp.SetValue($unit,100)
 $types['Creature'].GetField('_maxHp',52).SetValue($unit,100)
 $types['Creature'].GetField('<CombatState>k__BackingField',52).SetValue($unit,$combat)
 $types['Creature'].GetField('_powers',52).SetValue($unit,[System.Collections.Generic.List[MegaCrit.Sts2.Core.Models.PowerModel]]::new())
}
$target,$other=$combat.testTargets
$ctx=$types['ThrowingPlayerChoiceContext']::new()
