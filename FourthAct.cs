using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
namespace WhiteHawk;

// Row zero is entered automatically by EnterAct. Only intermediate points belong in Grid.
public sealed class HillMap:ActMap {
 protected override MapPoint[,] Grid {get;}=new MapPoint[7,3];
 public override MapPoint StartingMapPoint {get;}=new(3,0){PointType=MapPointType.RestSite};
 public override MapPoint BossMapPoint {get;}=new(3,3){PointType=MapPointType.Boss};
 public HillMap(){
  var shop=Grid[3,1]=new MapPoint(3,1){PointType=MapPointType.Shop};
  var hill=Grid[3,2]=new MapPoint(3,2){PointType=MapPointType.Unknown};
  startMapPoints.Add(shop);
  StartingMapPoint.AddChildPoint(shop);
  shop.AddChildPoint(hill);
  hill.AddChildPoint(BossMapPoint);
 }
}
public partial class CrimsonEgg {
 public bool CanAppendHill(int act,int count)=>HawkOptions.启用剑风传奇首领&&Defiant&&HillSeen==0&&act==2&&count==3;
 public override ActMap ModifyGeneratedMapLate(IRunState state,ActMap map,int actIndex){
  if(state.Players.Count!=1||state.Players[0].Character is not Griffith)return map;
  // The eclipse can still be pending on the first floor of act III.
  if(actIndex==2&&(Defiant||Route==Road.Hawk)&&HillSeen==0&&state.VisitedMapCoords.Count==0)
   HillTransition.ReserveBoss(state.Act);
  if(!Defiant)return map;
  if(actIndex==3&&state.Acts.Count==4&&state.Act.BossEncounter is AbyssGate)return new HillMap();

  return map;
 }
}
[HarmonyPatch(typeof(RunManager),nameof(RunManager.EnterNextAct))]
public static class HillTransition {
 public static void ReserveBoss(ActModel act){
  if(act.BossEncounter is not AbyssGate&&act.SecondBossEncounter is not AbyssGate)return;
  var other=act.AllBossEncounters.FirstOrDefault(b=>b is not AbyssGate&&b.Id!=act.BossEncounter.Id&&b.Id!=act.SecondBossEncounter?.Id);
  if(other==null)return;
  if(act.BossEncounter is AbyssGate)act.SetBossEncounter(other);
  else act.SetSecondBossEncounter(other);
 }
 public static CrimsonEgg Solo(RunState s)=>s?.Players.Count==1&&s.Players[0].Character is Griffith?s.Players[0].Relics.OfType<CrimsonEgg>().FirstOrDefault():null;
 public static ActModel FinalAct(ActModel third){
  // Keep the game's own map presentation and save codec, with an independent room set.
  var saved=third.ToSave();
  var rooms=saved.SerializableRooms;
  rooms.BossEncountersVisited=rooms.EventsVisited=rooms.NormalEncountersVisited=rooms.EliteEncountersVisited=0;
  var act=ActModel.FromSave(saved);
  act.SetSecondBossEncounter(null);
  act.SetBossEncounter(ModelDb.Encounter<AbyssGate>());
  return act;
 }
 static bool Prefix(RunManager __instance,ref Task __result){
  var s=__instance.DebugOnlyGetState();
  var egg=Solo(s);
  if(egg?.Defiant!=true||s.CurrentMapPoint?.PointType!=MapPointType.Boss)return true;
  if(s.Map.SecondBossMapPoint!=null&&s.CurrentMapPoint!=s.Map.SecondBossMapPoint)return true;
  if(egg.CanAppendHill(s.CurrentActIndex,s.Acts.Count)){
   var acts=s.Acts.Append(FinalAct(s.Act)).ToArray();
   AccessTools.Property(typeof(RunState),nameof(RunState.Acts)).SetValue(s,acts);
  }else if(s.CurrentActIndex==3&&s.Acts.Count==4&&s.Act.BossEncounter is AbyssGate&&s.CurrentMapPoint?.PointType==MapPointType.Boss){
   egg.HillWon=1;
   __result=__instance.EnterRoom(new EventRoom(ModelDb.Event<HillDawn>()));
   return false;
  }
  return true;
 }
}
[HarmonyPatch(typeof(RunManager),"RollRoomTypeFor")]
public static class HillRoom {
 static bool Prefix(RunManager __instance,MapPointType __0,ref RoomType __result){
  if(__0!=MapPointType.Unknown)return true;
  var s=__instance.DebugOnlyGetState();
  if(s?.CurrentActIndex!=3||s.Acts.Count!=4||s.Act.BossEncounter is not AbyssGate||HillTransition.Solo(s)?.Defiant!=true)return true;
  __result=RoomType.Event;
  return false;
 }
}
[HarmonyPatch(typeof(ActModel),nameof(ActModel.Title),MethodType.Getter)]
public static class HillTitle {
 static void Postfix(ActModel __instance,ref MegaCrit.Sts2.Core.Localization.LocString __result){
  var s=RunManager.Instance?.DebugOnlyGetState();
  if(s?.CurrentActIndex==3&&s.Acts.Count==4&&ReferenceEquals(s.Act,__instance)&&HillTransition.Solo(s)?.Defiant==true&&__instance.BossEncounter is AbyssGate)
   __result=ModelDb.Event<SwordHill>().Title;
 }
}
// LoadIntoLatestMapCoord is the resume path, not normal map travel. Keep
// the marker on this one in-memory run. Never add a saved field or change
// the original room creation, card deal, mark, or encounter.
[HarmonyPatch(typeof(RunManager),"LoadIntoLatestMapCoord")]
internal static class HillResume {
 static readonly System.Runtime.CompilerServices.ConditionalWeakTable<RunState,object> resuming=new();
 static void Prefix(RunManager __instance){
  var run=__instance.DebugOnlyGetState();
  if(run?.Map is not HillMap map||run.VisitedMapCoords.Count==0||
     !run.VisitedMapCoords[^1].Equals(map.BossMapPoint.coord)||
     HillTransition.Solo(run)?.Defiant!=true)return;
  resuming.GetValue(run,static _=>new object());
 }
 internal static bool Take(){
  var run=RunManager.Instance?.DebugOnlyGetState();
  return run!=null&&resuming.Remove(run);
 }
}
public sealed class HillDawn:CustomEventModel {
 public override bool IsAllowed(IRunState run)=>false;
 public override string CustomInitialPortraitPath=>Art.Path("tomorrow");
 public override L Localization=>new EventLoc(HawkText.T("没有城堡的山丘"),
  new EventPageLoc("INITIAL",HawkText.T("天亮了。有人正拿树枝拨弄着火堆。另一个人嫌汤太咸。\n你听了很久。\n\n那一天，白鹰失去了他的梦想。\n而鹰之团的每一个人，都还有明天。"),
   new EventOptionLoc("HOME",HawkText.T("回家"),HawkText.T("与鹰之团一同离开高塔。"))));
 protected override IReadOnlyList<EventOption> GenerateInitialOptions()=>[Option(Home)];
 Task Home()=>RunManager.Instance.WinRun();
}

