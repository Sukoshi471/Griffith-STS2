using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Rooms;
namespace WhiteHawk;

[Pool(typeof(FalconRelics))]
public class FifthHand:CustomRelicModel {
 public override L Localization=>new RelicLoc("神之手 · 费蒙特","每回合开始额外获得2点能量。格斯曾追击至少3次时，每战首回合再获得1点。每回合扭曲首次单体攻击，每战首次从牌顶选牌，本回合免费。","第五根手指，终于有了主人。");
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
  if(egg==null||egg.Route!=Road.Hawk)return true;
  if(Practice.Selected!=10&&!Flight.Eclipse(run.CurrentActIndex,run.ActFloor,player.Creature.CurrentHp,player.Creature.MaxHp,egg.Route))return true;
  __result=new EventRoom(ModelDb.Event<BlackSun>());
  return false;
 }
}

public sealed class BlackSun:CustomEventModel {
 public override string CustomInitialPortraitPath=>Art.Path("eclipse0");
 // Scheduled by the map hook only, never drawn from the random event pool.
 public override bool IsAllowed(IRunState run)=>false;
 CrimsonEgg Egg=>Owner.Relics.OfType<CrimsonEgg>().Single();
 public override L Localization=>new EventLoc("蚀",
  new EventPageLoc("INITIAL","手指早已握不住剑。可那枚失落的石头，偏偏又落回了掌心。两道血泪从它紧闭的眼角流下。",
   new EventOptionLoc("LISTEN","听","那哭声，原来不是从你喉咙里发出的。")),
  new EventPageLoc("DUSK","风停了。格斯跪在你身旁，替你撑住沉重的铁盔。远处，鹰旗下一张张熟悉的脸都仰向了天空。",
   new EventOptionLoc("LOOK","抬头","太阳只剩下一圈火。")),
  new EventPageLoc("ABYSS","四道身影俯视着你。最远的那根手指空着。你又看见了童年的城堡，也看清了铺向那座城堡的道路。",
   new EventOptionLoc("TURN","回头","有人在喊你的名字。")),
  new EventPageLoc("CHOICE","格斯的手就要碰到你了。千军万马中，只有这个人，曾让你忘记自己的梦。",
   new EventOptionLoc("SACRIFICE","献祭","本局永久失去旧团。获得神之手，每回合额外2能量，扭曲首次单体攻击，每战选一张牌免费。佐德接替格斯，可招募使徒。"),
   new EventOptionLoc("REFUSE","拒绝","保留全队。下场战斗开局获得20格挡。每回合第3张手打牌让全队额外行动。")),
  new EventPageLoc("BIRTH","你说出了那两个字。第五根手指上，黑色的双翼缓缓展开。再也没有人叫你团长了。"),
  new EventPageLoc("DAWN","你没有说出那两个字。格斯转过身，挡在你和那只巨手之间。断旗下，一面又一面盾牌并拢了。"));
 protected override IReadOnlyList<EventOption> GenerateInitialOptions()=>[Option(Listen)];
 void Portrait(int i){NEventRoom.Instance?.SetPortrait(Art.Tex("eclipse"+i));}
 Task Page(int i,string key,params EventOption[] choices){
  SetEventState(PageDescription(key),choices);Portrait(i);return Task.CompletedTask;
 }
 Task Listen()=>Page(1,"DUSK",Option(Look,"DUSK"));
 Task Look()=>Page(2,"ABYSS",Option(Turn,"ABYSS"));
 Task Turn()=>Page(3,"CHOICE",Option(Sacrifice,"CHOICE"),Option(Refuse,"CHOICE"));
 async Task Sacrifice(){
  var egg=Egg;
  if(egg.Route!=Road.Hawk)return;
  if(!Owner.Relics.Any(x=>x is FifthHand))await RelicCmd.Obtain<FifthHand>(Owner);
  egg.Fate=(int)Road.Femto;egg.UpdateTeam();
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

