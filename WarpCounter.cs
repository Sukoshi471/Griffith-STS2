using MegaCrit.Sts2.Core.Entities.Powers;
namespace WhiteHawk;

// The relic owns targeting and spending. This counter only mirrors its
// charges into the native power row and must never redirect a second time.
public sealed class HawkWarpCounter:CustomPowerModel {
 public override PowerType Type=>PowerType.Buff;
 public override PowerStackType StackType=>PowerStackType.Counter;
 public override bool ShouldReceiveCombatHooks=>false;
 public override bool ShouldScaleInMultiplayer=>false;
 public override string CustomPackedIconPath=>Art.Path("hand");
 public override string CustomBigIconPath=>CustomPackedIconPath;
 public override L Localization{
  get{
   string title=HawkText.T("扭曲 ×0").Split('×')[0].Trim();
   string rule=HawkText.T("消耗一次扭曲，反弹下一次只以你为目标的攻击，包括全部连击。");
   return new PowerLoc(title,rule,rule,[]);
  }
 }
}
public partial class CrimsonEgg {
 internal void SyncWarpCounter(bool ending=false){
  if(!IsMutable||Owner?.Creature is not {Powers:not null} me)return;
  var icon=me.Powers.OfType<HawkWarpCounter>().FirstOrDefault();
  int amount=ending?0:WarpCharges;
  // This is an exact display of a relic resource. No second application
  // through PowerCmd, which could be modified by effects that react to buffs.
  if(amount<=0){icon?.RemoveInternal();return;}
  if(icon==null)ModelDb.Power<HawkWarpCounter>().ToMutable(0).ApplyInternal(me,amount,true);
  else if(icon.Amount!=amount)icon.SetAmount(amount,true);
 }
}
