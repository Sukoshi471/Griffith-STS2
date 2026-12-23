using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Rooms;
namespace WhiteHawk;

[Pool(typeof(FalconRelics))]
public class FifthHand:CustomRelicModel {
 const string HelpRules="每回合开始额外获得1点能量。格斯曾追击至少3次时，每战首回合再获得1点。每回合调兵1，每战获得1次扭曲，反弹下一次只以你为目标的攻击（含全部连击）。次数可叠加，本战有效。第三幕使徒达标自动变身，每战首回合从牌堆顶选1张牌，本回合首次打出免费（X费除外）。";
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
  new EventPageLoc("INITIAL",HawkText.T("格斯费了好大劲，才掰开你攥紧的手。\n\n「这东西……你还留着？」\n\n可你记得，早就把它弄丢了。"),
   new EventOptionLoc("LISTEN",HawkText.T("听"),HawkText.T("铁盔里回荡着婴儿的哭声。"))),
  new EventPageLoc("DUSK",HawkText.T("那颗红石头在哭。\n\n格斯把你往怀里一带。你贴着他的胸甲，听见他的心跳一下快过一下。"),
   new EventOptionLoc("LOOK",HawkText.T("抬头"),HawkText.T("太阳只剩下一圈火。"))),
  new EventPageLoc("ABYSS",HawkText.T("只差一级台阶，你就能摸到城门了。\n\n脚底下硌着一把木剑。那孩子削了整整一个下午，还拿来给你看过。\n\n「最后这一级，用谁来垫？」"),
   new EventOptionLoc("TURN",HawkText.T("回头"),HawkText.T("「格里菲斯！」"))),
  new EventPageLoc("CHOICE",HawkText.T("「格里菲斯！把手给我！」\n\n格斯还在往上爬。那只手离你越来越近。\n\n那天他要走的时候，我怎么就没说出这句话呢。"),
   new EventOptionLoc("SACRIFICE",HawkText.T("献祭"),HawkText.T("永别旧团，佐德接替格斯。")),
   new EventOptionLoc("REFUSE",HawkText.T("拒绝"),HawkText.T(SideBySide.Keep))),
  new EventPageLoc("BIRTH",HawkText.T("「我献祭。」\n\n格斯的手还伸在半空。\n他颈后的皮肉上，慢慢烙出一道血印。")),
  new EventPageLoc("DAWN",HawkText.T("你连一个字也说不出来。\n\n格斯低头看去。你的手指正死死钩着他的手套。\n\n「……知道了。我拉你上来。」"),
   new EventOptionLoc("REGROUP",HawkText.T("继续"),"")),
  new EventPageLoc("BREAKOUT",HawkText.T("还有比宾。\n我没能喊出声。\n捷度却像听见了似的，回过身去。")));
 protected override IReadOnlyList<EventOption> GenerateInitialOptions()=>[Option(Listen)];
 void Portrait(int i,EventOption[] options=null){
  var room=NEventRoom.Instance;
  if(room==null)return;
  // The boss still uses eclipse4 for its wing silhouettes.
  var art=i switch{3=>FateInk.ChoiceArt(),4=>Art.Tex("oath_memory"),
   5=>Art.Tex("oath_grip"),6=>Art.Tex("oath_return"),_=>Art.Tex("eclipse"+i)};
  room.SetPortrait(art);
  FateInk.Show(room,i,art,options);
 }
 Task Page(int i,string key,params EventOption[] choices){
  SetEventState(PageDescription(key),choices);Portrait(i,choices);return Task.CompletedTask;
 }
 Task Listen()=>Page(1,"DUSK",Option(Look,"DUSK"));
 Task Look()=>Page(2,"ABYSS",Option(Turn,"ABYSS"));
 // BaseLib derives option keys from the named callbacks. Keep them intact.
 // WithRelic only decorates the native button. Obtain is reserved for confirmation.
 EventOption Decision<T>(Func<Task> choose,string detail) where T:RelicModel {
  var model=ModelDb.Relic<T>();
  var tip=new HoverTip(model.Title,CardKeywords.Highlight(detail),model.Icon);
  return Option(choose,"CHOICE",tip).WithRelic<T>(Owner);
 }
 internal static string SacrificeDetail=>HawkText.T("里基特幸存。其余旧团成员与后备永久离队。佐德接替格斯，可招募使徒。\n每回合多1能量、调兵1。每战开局获得1次扭曲，反弹下次只针对你的攻击（含全部连击）。\n首回合从牌堆顶选1张牌加入手牌，本回合首次打出免费（X费除外）。\n格斯曾追击至少3次时，首回合再多1能量。第三幕可解放使徒真身。");
 Task Turn()=>Page(3,"CHOICE",
  Decision<FifthHand>(Sacrifice,SacrificeDetail),
  Decision<SideBySide>(Refuse,SideBySide.Result));
 async Task Sacrifice(){
  var egg=Egg;
  if(egg.Route!=Road.Hawk)return;
  if(!Owner.Relics.Any(x=>x is FifthHand))await RelicCmd.Obtain<FifthHand>(Owner);
  egg.SacrificeBand();egg.InviteRickert(Owner.RunState.Rng.Seed);egg.UpdateTeam();
  SetEventFinished(PageDescription("BIRTH"));Portrait(4);
 }
 async Task Refuse(){
  var egg=Egg;
  if(egg.Route!=Road.Hawk)return;
  if(!Owner.Relics.Any(x=>x is SideBySide))await RelicCmd.Obtain<SideBySide>(Owner);
  egg.RefuseSacrifice();
  await Page(5,"DAWN",Option(Regroup,"DAWN"));
 }
 // The second page only finishes the story. No second decision or reward.
 Task Regroup(){
  SetEventFinished(PageDescription("BREAKOUT"));Portrait(6);
  return Task.CompletedTask;
 }
}



