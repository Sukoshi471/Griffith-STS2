using HarmonyLib;
namespace WhiteHawk;
[Pool(typeof(FalconRelics))]
public sealed class AwakenedEgg:CrimsonEgg {
 public override L Localization=>new RelicLoc("觉醒的霸王之卵","保留原有队伍、成长与路线。连续两张攻击触发先锋。格斯或佐德每次追击额外攻击1次，可与狂战士铠甲叠加。","贴近耳边，里面竟有心跳。");
 public override RelicRarity Rarity=>RelicRarity.Event;
 public override string PackedIconPath=>Art.Path("awakened");
 public override RelicModel GetUpgradeReplacement()=>null;
}
// Touch of Orobas resolves the preview by ID, then creates a separate mutable relic.
[HarmonyPatch(typeof(RelicCmd),nameof(RelicCmd.Replace))]
public static class EggTransfer {
 public static void Prefix(RelicModel original,RelicModel replace){
  if(original is not CrimsonEgg from||replace is not AwakenedEgg to)return;
  to.Reserves=from.Reserves;to.Fate=from.Fate;to.Vanguard=from.Vanguard;to.Captain=from.Captain;to.Scout=from.Scout;
  to.Recruits=from.Recruits;to.Apostles=from.Apostles;to.DawnShield=from.DawnShield;
 }
}

