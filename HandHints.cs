using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Combat;
namespace WhiteHawk;

[HarmonyPatch(typeof(NCharacterSelectScreenBg))]
public static class DreamBackdrop {
 [HarmonyPostfix,HarmonyPatch("OnWindowChange")]
 static void FitWindow(NCharacterSelectScreenBg __instance){
  if(__instance.Name!="WhiteHawk"||!__instance.HasNode("Castle"))return;
  __instance.Scale=Vector2.One;
  __instance.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
 }
 [HarmonyPostfix,HarmonyPatch("_Ready")]
 static void Ready(NCharacterSelectScreenBg __instance){
  if(__instance.Name!="WhiteHawk"||!__instance.HasNode("Castle"))return;
  FitWindow(__instance);
  Noel.Procession(__instance.GetNodeOrNull<TextureRect>("Castle"));
  var host=__instance;
  Callable.From(()=>CrimsonEgg.HawkPlayer.Mount(host,null)).CallDeferred();
 }
}

public partial class CrimsonEgg {
 public static bool Conditional(int key)=>key is 5 or 22 or 6 or 9 or 13 or 25 or 31 or 36 or 39 or 40 or 45 or 47 or 61 or 62 or 69 or 71 or 74;
 public bool Enhanced(int key,int drawCount)=>key switch{
  5 or 22=>ResetTargets(key==22)!=0,6=>Skills>0,9=>Active>=2,13 or 47 or 62 or 71=>Sorties>0,69=>Active>0,25=>VanguardOnField&&VanguardActed,31=>LeadBefore(31),45 or 61=>VanguardActed,39=>!VanguardActed,36=>Attacks>0,
  40=>SupplyReady,74=>drawCount<=3,_=>false
 };
 public string TeamHint(int key,int bonus)=>key switch{
  9 when Active>=2=>HawkText.F($"已有{Active}名同伴行动，获得1能量。"),
  62 when Sorties>0=>HawkText.F($"同伴已行动，抽{bonus}张牌。"),
  69 when Active>0=>HawkText.F($"已有{Active}名同伴行动，抽{Active*bonus}张牌。"),
  _=>null
 };
 public bool ReadyToLink(int key)=>Sword(key)&&Link(key);
 public int RiftDraw(int amount)=>!ReadyToLink(11)?0:chain.Count>=2&&chain[^2]!=11?amount:1;
 public bool ReadyToDance(int key)=>Buff(55)>0&&!Danced&&chain.Count==2&&ReadyToLink(key)&&!chain.Contains(key);
 public bool HandHints=>started&&Owner.PlayerCombatState?.Phase==PlayerTurnPhase.Play&&Live;
 // Keep the native title. The hint separates the card's own hits from a sortie.
 internal int ClawHits=>PreviewHits(31);
 string ClawCondition(bool copy=false)=>(copy?null:BeforeText(31))??(VanguardActed
  ?HawkText.F($"先锋已出手，攻击{ClawHits}次。")
  :HawkText.F($"先锋尚未出手，攻击{FalconCard.AttackBeats(31,false,0,0,false)}次。"));
 public string ClawReadout(FalconCard card){
  bool copy=card.IsMutable&&card.IsClone;
  var text=SwordDetail(31,0,false,copy)??ClawCondition(copy);
  int leader=Lead(0);
  var plan=SortiePlan(card,false);
  int prior=copy?-1:PreviewPledge(31);
  bool later=((plan.regular&(1<<leader))!=0)||Buff(76)>0&&AttackSignals==2||Defiant&&manual==2;
  if((later&&VanguardOnField)||(prior<0&&(plan.extra&(1<<leader))!=0))
   text+="\n"+HawkText.F($"若目标存活，{Flight.Names[leader]}追击。");
  return text;
 }
 public string SwordHint(int key,int amount,bool canRetrieve)=>SwordDetail(key,amount,canRetrieve,false);
 internal string SwordDetail(int key,int amount,bool canRetrieve,bool copy){
  if(!ReadyToLink(key))return null;
  string effect=key switch{
   3=>HawkText.T("获得1能量"),11=>HawkText.F($"抽{RiftDraw(amount)}张牌"),28=>HawkText.F($"抽{amount}张牌"),35=>HawkText.F($"施加{amount}层易伤"),
   68=>canRetrieve?HawkText.T("拿回最近弃入弃牌堆的另一种剑技"):HawkText.T("弃牌堆中没有可拿回的剑技"),
   32 when Skills>0=>HawkText.F($"抽{amount}张牌"),
   89 when (copy?Sorties==0:PreviewHits(89)==3)=>HawkText.T("攻击3次"),_=>HawkText.T("延续剑技连段")
  };
  if(ReadyToDance(key))effect+=HawkText.F($"。剑尖上的舞蹈额外抽{Buff(55)}张牌并获得1能量");
  var link=HawkText.F($"接「{Duel.Find(Previous).Name}」后，{effect}。");
  return key==31?ClawCondition(copy)+"\n"+link:link;
 }
}
public abstract partial class FalconCard {
 CrimsonEgg HandEgg {
  get{
   if(!IsMutable||Owner?.PlayerCombatState==null||Pile?.Type!=PileType.Hand)return null;
   foreach(var relic in Owner.Relics)if(relic is CrimsonEgg egg&&egg.HandHints)return egg;
   return null;
  }
 }
 bool HintCard=>CrimsonEgg.Sword(Key)||CrimsonEgg.Conditional(Key);
 bool Lit(CrimsonEgg egg)=>egg.ReadyToLink(Key)||(CrimsonEgg.Conditional(Key)&&(Key==31&&IsClone?egg.VanguardActed:egg.Enhanced(Key,Owner.PlayerCombatState.DrawPile.Cards.Count)));
 protected override bool ShouldGlowGoldInternal=>HintCard&&HandEgg is CrimsonEgg egg&&Lit(egg);
 string HandHint(){
  var egg=HandEgg;
  if(egg==null)return null;
  if(Key==31)return egg.ClawReadout(this);
  if(!IsClone&&egg.BeforeText(Key) is string before){
   if(Key==89||!egg.ReadyToLink(Key))return before;
   bool canTake=Key==68&&Owner.PlayerCombatState.DiscardPile.Cards.Any(c=>c is FalconCard f&&f.Key!=Key&&CrimsonEgg.Sword(f.Key));
   return before+"\n"+egg.SwordHint(Key,Bonus,canTake);
  }
  if(!Lit(egg))return null;
  if(CrimsonEgg.Conditional(Key))return Key switch{
   39=>HawkText.T("先锋尚未出手，获得1层荆棘。"),
   9 or 62 or 69=>egg.TeamHint(Key,Bonus),
   6=>HawkText.F($"已打出技能，施加{Bonus}层易伤。"),13=>HawkText.F($"同伴已行动，抽{Bonus}张牌。"),
   25=>HawkText.T("先锋已出手，额外追击一次。"),36=>HawkText.F($"已打出攻击牌，抽{Bonus}张牌。"),
   40=>egg.SupplyHint(),45=>HawkText.T("先锋已出手，攻击全体两次。"),
   47=>HawkText.T("同伴已行动，获得1能量。"),61=>HawkText.T("先锋已出手，获得1能量。"),
   71=>HawkText.T("同伴已行动，攻击3次。"),74=>HawkText.F($"抽牌堆剩余{Owner.PlayerCombatState.DrawPile.Cards.Count}张，抽{Bonus}张牌。"),_=>null
  };
  bool retrieve=Key==68&&Owner.PlayerCombatState.DiscardPile.Cards.Any(c=>c is FalconCard f&&f.Key!=Key&&CrimsonEgg.Sword(f.Key));
  return egg.SwordDetail(Key,Bonus,retrieve,IsClone);
 }
}
