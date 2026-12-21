using MegaCrit.Sts2.Core.HoverTips;
namespace WhiteHawk;

[Pool(typeof(FalconRelics))]
public sealed class SideBySide:CustomRelicModel {
 internal const int Guard=5;
 internal const string Keep="保留鹰之团，解锁誓约。";
 internal const string Relay="每回合第3张手动打出的牌让全队额外行动一次。";
 internal const string NameKey="并肩而战";
 internal static string GuardRule=>HawkText.F($"每回合第2名不同的上阵同伴行动时，获得{Guard}点格挡。");
 internal static string Compact=>GuardRule+"\n"+HawkText.T(Relay);
 internal static string Result=>HawkText.T(Keep)+"\n"+Compact;
 public override L Localization=>RuleHelp.AddTo(new RelicLoc(
  HawkText.T(NameKey),CardKeywords.Highlight(Result),HawkText.T("你伸出手。这一次，有人握住了。")),Keep+Relay);
 protected override IEnumerable<IHoverTip> ExtraHoverTips=>base.ExtraHoverTips.Concat(RuleHelp.Tips("relics",Id.Entry,Keep+Relay));
 public override string PackedIconPath=>Art.Path("side_by_side");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Event;
 public override bool ShowCounter=>true;
 public override int DisplayAmount=>IsMutable?Owner?.Relics?.OfType<CrimsonEgg>().FirstOrDefault()?.GuardProgress??0:0;
 internal void UpdateProgress()=>InvokeDisplayAmountChanged();
}

public partial class CrimsonEgg {
 // Use the same per-turn set as the cards. Re-arming and repeated extra actions
 // must not manufacture another ally. Saves predating the event relic still work.
 internal int GuardProgress=>Defiant?Math.Min(Active,2):0;
 internal string GuardReadout=>HawkText.T(SideBySide.NameKey)+" "+GuardProgress+"/2";
 SideBySide GuardRelic=>Defiant&&IsMutable?Owner?.Relics?.OfType<SideBySide>().FirstOrDefault():null;
 internal void RefuseSacrifice(){
  if(Route!=Road.Hawk)return;
  Fate=(int)Road.Defiance;
  DawnShield=0;
  UpdateTeam();
 }
 async Task GrantPairGuard(int amount){
  var gained=await CreatureCmd.GainBlock(Owner.Creature,amount,ValueProp.Unpowered,null,false);
  if(gained>0)GuardRelic?.Flash();
 }
}
