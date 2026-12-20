using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Rooms;
namespace WhiteHawk;

[Pool(typeof(FalconRelics))]
public class FifthHand:CustomRelicModel {
 const string HelpRules="每回合开始额外获得1点能量。格斯曾追击至少3次时，每战首回合再获得1点。每回合调兵1，每战获得1次扭曲，反弹下一次只以你为目标的攻击（含全部连击）。次数可叠加，本战有效。第三幕使徒达标自动变身，每战首次从牌顶选牌，本回合免费。";
 protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> ExtraHoverTips=>base.ExtraHoverTips.Concat(RuleHelp.Tips("relics",Id.Entry,HelpRules));
 public override L Localization=>RuleHelp.AddTo(new RelicLoc(HawkText.T("神之手 · 费蒙特"),CardKeywords.Highlight(HawkText.T(HelpRules)),HawkText.T("第五根手指，终于有了主人。")),HelpRules);
 public override string PackedIconPath=>Art.Path("hand");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Event;
 public async Task Grant(int amount){
  Flash();
  await PlayerCmd.GainEnergy(amount,Owner);
 }
}

[HarmonyPatch(typeof(RunManager),"CreateRoom")]
public static class EclipseRoomPatch {
 public static bool Eligible(MapPointType point,RoomType room)=>
  (point==MapPointType.Monster||point==MapPointType.Unknown) &&
  (room==RoomType.Monster||room==RoomType.Event);
 static bool Prefix(RunManager __instance,RoomType roomType,MapPointType mapPointType,AbstractModel model,ref AbstractRoom __result){
  if(model!=null||!Eligible(mapPointType,roomType))return true;
  var run=__instance.DebugOnlyGetState();
  if(run==null||run.Players.Count!=1)return true;
  var player=run.Players[0];
  var egg=player.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  if(egg?.OfferHill(run.CurrentActIndex,run.ActFloor)==true){
   __result=new EventRoom(ModelDb.Event<SwordHill>());return false;
  }
  if(egg==null||egg.Route!=Road.Hawk)return true;
  if(Practice.Selected!=10&&!Flight.Eclipse(run.CurrentActIndex,run.ActFloor,player.Creature.CurrentHp,player.Creature.MaxHp,egg.Route))return true;
  __result=new EventRoom(ModelDb.Event<BlackSun>());
  return false;
 }
}

public sealed class HillGate:EclipseBoss<GodHand>{
 public HillGate():base(RoomType.Monster){}
 protected override string Caption=>HawkText.T("剑之丘");
 protected override string Badge=>"boss5";
 public override bool IsValidForAct(ActModel a)=>false;
}
public sealed class SwordHill:CustomEventModel {
 public override string CustomInitialPortraitPath=>Art.Path("gate");
 public override bool IsAllowed(IRunState run)=>false;
 CrimsonEgg Egg=>Owner.Relics.OfType<CrimsonEgg>().Single();
 public override L Localization=>new EventLoc(HawkText.T("剑之丘"),
  new EventPageLoc("INITIAL",HawkText.T("风吹过山丘，成千上万柄剑在响。第五根手指依然空着。\n\n「团长，这回往哪儿走？」\n你握紧缰绳。身后，马蹄声停了。"),
   new EventOptionLoc("FIGHT",HawkText.T("并肩上山"),HawkText.T("下一站迎战神之手。"))),
  new EventPageLoc("MARCH",HawkText.T("你拨转马头，与他们站在同一排。\n\n「这次，我们一起走。」")),
  new EventPageLoc("TOMORROW",HawkText.T("天亮了。鹰之团的每一个人，都还有明天。")));
 protected override IReadOnlyList<EventOption> GenerateInitialOptions()=>[Option(Fight)];
 Task Fight(){
  Egg.HillSeen=1;
  Motion.ApproachHill(Egg.Team);
  SetEventFinished(PageDescription("MARCH"));
  return Task.CompletedTask;
 }
 // Keep resume support for saves already inside the legacy event combat.
 public override Task Resume(AbstractRoom exitedRoom){
  Egg.HillSeen=Egg.HillWon=1;SetEventFinished(PageDescription("TOMORROW"));
  NEventRoom.Instance?.SetPortrait(Art.Tex("tomorrow"));return Task.CompletedTask;
 }
}

public sealed class BlackSun:CustomEventModel {
 public override string CustomInitialPortraitPath=>Art.Path("eclipse0");
 // Scheduled by the map hook only, never drawn from the random event pool.
 public override bool IsAllowed(IRunState run)=>false;
 CrimsonEgg Egg=>Owner.Relics.OfType<CrimsonEgg>().Single();
 public override L Localization=>new EventLoc(HawkText.T("蚀"),
  new EventPageLoc("INITIAL",HawkText.T("掌心里硌着个东西。\n那颗早就丢了的红石头，怎么又回来了？\n一滴血从它的眼角淌下来。"),
   new EventOptionLoc("LISTEN",HawkText.T("听"),HawkText.T("铁盔里回荡着婴儿的哭声。"))),
  new EventPageLoc("DUSK",HawkText.T("「格里菲斯，听得见吗？」\n格斯托起你的头。你想答他，喉咙里却只发出一点漏风的声音。\n忽然，他也不说话了。"),
   new EventOptionLoc("LOOK",HawkText.T("抬头"),HawkText.T("太阳只剩下一圈火。"))),
  new EventPageLoc("ABYSS",HawkText.T("「还记得那座城堡吗？」\n白色的尖塔就在前面。你又往上走了一级。\n脚下那个孩子，你认得。他说过，长大了也要当骑士。"),
   new EventOptionLoc("TURN",HawkText.T("回头"),HawkText.T("「格里菲斯！」"))),
  new EventPageLoc("CHOICE",HawkText.T("格斯正拼命往上爬。血从他攀住岩壁的指缝里渗出来。\n\n怎么偏偏是你啊，格斯。\n只有跟你在一起的时候，我才忘了那座城堡。"),
   new EventOptionLoc("SACRIFICE",HawkText.T("献祭"),HawkText.T("里基特留在蚀外。其余旧团成员与后备永久离去。佐德接替格斯，可招募使徒。每回合额外1能量、调兵1，每战获得1次扭曲，反弹下一次只以你为目标的攻击（含全部连击）。次数可叠加，本战有效。每战开局从牌顶选1张免费。第三幕解锁使徒真身。")),
   new EventOptionLoc("REFUSE",HawkText.T("拒绝"),HawkText.T("保留鹰之团，解锁全员誓约。下场战斗开始时获得20点格挡。此后每回合手动打出第3张牌时，全队再行动一次。"))),
  new EventPageLoc("BIRTH",HawkText.T("「我献祭。」\n\n第五根手指上，黑翼缓缓张开。\n底下还有人在喊团长。声音越来越远了。")),
  new EventPageLoc("DAWN",HawkText.T("你用尽力气，把手朝格斯挪了一寸。\n他一把握住了。\n\n「这回可抓住你了。」\n\n格斯拔剑转身。断旗下，盾牌一面接一面地靠拢。")));
 protected override IReadOnlyList<EventOption> GenerateInitialOptions()=>[Option(Listen)];
 void Portrait(int i,EventOption[] options=null){
  var room=NEventRoom.Instance;
  if(room==null)return;
  var art=i==3?FateInk.ChoiceArt():Art.Tex("eclipse"+i);
  room.SetPortrait(art);
  FateInk.Show(room,i,art,options);
 }
 Task Page(int i,string key,params EventOption[] choices){
  SetEventState(PageDescription(key),choices);Portrait(i,choices);return Task.CompletedTask;
 }
 Task Listen()=>Page(1,"DUSK",Option(Look,"DUSK"));
 Task Look()=>Page(2,"ABYSS",Option(Turn,"ABYSS"));
 Task Turn()=>Page(3,"CHOICE",Option(Sacrifice,"CHOICE"),Option(Refuse,"CHOICE"));
 async Task Sacrifice(){
  var egg=Egg;
  if(egg.Route!=Road.Hawk)return;
  if(!Owner.Relics.Any(x=>x is FifthHand))await RelicCmd.Obtain<FifthHand>(Owner);
  egg.SacrificeBand();egg.InviteRickert(Owner.RunState.Rng.Seed);egg.UpdateTeam();
  SetEventFinished(PageDescription("BIRTH"));Portrait(4);
 }
 Task Refuse(){
  var egg=Egg;
  if(egg.Route==Road.Hawk){
   egg.Fate=(int)Road.Defiance;egg.DawnShield=20;egg.UpdateTeam();
   SetEventFinished(PageDescription("DAWN"));Portrait(5);
  }
  return Task.CompletedTask;
 }
}



