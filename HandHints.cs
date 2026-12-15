using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Combat;
namespace WhiteHawk;

[HarmonyPatch(typeof(NCharacterSelectScreenBg),"OnWindowChange")]
public static class DreamBackdrop {
 static void Postfix(NCharacterSelectScreenBg __instance){
  if(__instance.Name!="WhiteHawk"||!__instance.HasNode("Castle"))return;
  __instance.Scale=Vector2.One;
  __instance.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
 }
}

public partial class CrimsonEgg {
 public static bool Conditional(int key)=>key is 6 or 13 or 25 or 36 or 40 or 45 or 47 or 61 or 71 or 74;
 public bool Enhanced(int key,int drawCount)=>key switch{
  6=>Skills>0,13 or 47 or 71=>Sorties>0,25 or 45 or 61=>Used(0),36=>Attacks>0,
  40=>Drops>0,74=>drawCount<=3,_=>false
 };
 public bool ReadyToLink(int key)=>Sword(key)&&Link(key);
 public int RiftDraw(int amount)=>!ReadyToLink(11)?0:chain.Count>=2&&chain[^2]!=11?amount:1;
 public bool ReadyToDance(int key)=>Buff(55)>0&&!Danced&&chain.Count==2&&ReadyToLink(key)&&!chain.Contains(key);
 public bool HandHints=>started&&Owner.PlayerCombatState?.Phase==PlayerTurnPhase.Play&&Live;
 public string SwordHint(int key,int amount,bool canRetrieve){
  if(!ReadyToLink(key))return null;
  string effect=key switch{
   3=>"获得1能量",11=>$"抽{RiftDraw(amount)}张牌",28=>$"抽{amount}张牌",35=>$"施加{amount}层易伤",
   68=>canRetrieve?"拿回最近弃入弃牌堆的另一种剑技":"弃牌堆中没有可拿回的剑技",
   31 when Used(0)=>"攻击3次",32 when Skills>0=>$"抽{amount}张牌",
   89 when Sorties==0=>"攻击3次",_=>"延续剑技连段"
  };
  if(ReadyToDance(key))effect+=$"。剑尖上的舞蹈额外抽{Buff(55)}张牌并获得1能量";
  return $"接「{Duel.Find(Previous).Name}」后，{effect}。";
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
 bool Lit(CrimsonEgg egg)=>egg.ReadyToLink(Key)||(CrimsonEgg.Conditional(Key)&&egg.Enhanced(Key,Owner.PlayerCombatState.DrawPile.Cards.Count));
 protected override bool ShouldGlowGoldInternal=>HintCard&&HandEgg is CrimsonEgg egg&&Lit(egg);
 string HandHint(){
  var egg=HandEgg;
  if(egg==null||!Lit(egg))return null;
  if(CrimsonEgg.Conditional(Key))return Key switch{
   6=>$"已打出技能，施加{Bonus}层易伤。",13=>$"同伴已行动，抽{Bonus}张牌。",
   25=>"先锋已出手，额外追击一次。",36=>$"已打出攻击牌，抽{Bonus}张牌。",
   40=>"本回合弃过牌，获得1能量。",45=>"先锋已出手，攻击全体两次。",
   47=>"同伴已行动，获得1能量。",61=>"先锋已出手，获得1能量。",
   71=>"同伴已行动，攻击3次。",74=>$"抽牌堆剩余{Owner.PlayerCombatState.DrawPile.Cards.Count}张，抽{Bonus}张牌。",_=>null
  };
  bool retrieve=Key==68&&Owner.PlayerCombatState.DiscardPile.Cards.Any(c=>c is FalconCard f&&f.Key!=Key&&CrimsonEgg.Sword(f.Key));
  return egg.SwordHint(Key,Bonus,retrieve);
 }
}
