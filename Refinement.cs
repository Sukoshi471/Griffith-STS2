using HarmonyLib;
namespace WhiteHawk;
[Pool(typeof(FalconRelics))]
public sealed class AwakenedEgg:CrimsonEgg {
 const string AwakeRules="可在商店招募同伴，最多上阵3人。格斯或佐德上阵时，每次追击多打1段。";
 protected override string TipRules=>AwakeRules;
 public override L Localization=>EggHelp(new RelicLoc(HawkText.T("觉醒的霸王之卵"),CardKeywords.Highlight(HawkText.T(AwakeRules)),HawkText.T("贴近耳边，里面竟有心跳。")));
 public override RelicRarity Rarity=>RelicRarity.Event;
 public override string PackedIconPath=>Art.Path("awakened");
 public override RelicModel GetUpgradeReplacement()=>null;
}
// Touch of Orobas resolves the preview by ID, then creates a separate mutable relic.
[HarmonyPatch(typeof(RelicCmd),nameof(RelicCmd.Replace))]
public static class EggTransfer {
 public static void Prefix(RelicModel original,RelicModel replace){
  if(original is not CrimsonEgg from||replace is not AwakenedEgg to)return;
  to.HillSeen=from.HillSeen;to.HillWon=from.HillWon;to.ManualAmbush=from.ManualAmbush;to.Reserves=from.Reserves;to.Fate=from.Fate;to.Vanguard=from.Vanguard;to.Captain=from.Captain;to.Scout=from.Scout;
  to.Recruits=from.Recruits;to.Apostles=from.Apostles;to.DawnShield=from.DawnShield;to.RickertVisit=from.RickertVisit;
 }
}

