using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;

public sealed partial class Motion {
 // The event and the next combat are separate rooms. Hold only the
 // upcoming combat's textures, on the current run, across that gap.
 sealed class RidgeArrival {
  public readonly List<Texture2D> pending=new(15);
  public Texture2D badges;
 }
 static readonly ConditionalWeakTable<RunState,RidgeArrival> inbound=new();
 static IEnumerable<int> ApproachingSheets(int mask){
  // Most campaigns have already used the hero, but not the Hand.
  yield return 8;yield return 9;
  if((mask&6)!=0)yield return 3;
  if((mask&8)!=0)yield return 18;
  if((mask&112)!=0)yield return 4;
  if((mask&1)!=0)yield return 20;
  foreach(var i in heroSheets)yield return i;
 }
 static readonly int[] heroSheets=[1,2,5,6,10,11,12,19,21];
 internal static void ApproachHill(int mask){
  if(TestMode.IsOn||Engine.GetMainLoop() is not SceneTree scene)return;
  var run=RunManager.Instance?.DebugOnlyGetState();
  if(run?.Map is not HillMap||inbound.TryGetValue(run,out _))return;
  var entry=new RidgeArrival();
  inbound.Add(run,entry);
  _=ReadRidge(scene,run,entry,mask);
  if(!TalonLoaded||talonEye==null)_=ReadRidgeFoil(scene,run,entry);
 }
 // In a normal campaign these are already live. Cold entry can also
 // come from the Act IV map. Decode one private image off the main thread,
 // then upload on the scene thread only if the ordinary path still needs it.
 static async Task ReadRidgeFoil(SceneTree scene,RunState run,RidgeArrival entry){
  try{
   foreach(string name in new[]{"talon.png","talon-guard.png","talon-eye.png"}){
    if(!inbound.TryGetValue(run,out var active)||active!=entry||
       !ReferenceEquals(RunManager.Instance?.DebugOnlyGetState(),run))return;
    var job=Task.Run(()=>DecodeTalon(name));
    do{await scene.ToSignal(scene,SceneTree.SignalName.ProcessFrame);}while(!job.IsCompleted);
    using var image=await job;
    if(image==null||!inbound.TryGetValue(run,out active)||active!=entry||
       !ReferenceEquals(RunManager.Instance?.DebugOnlyGetState(),run))return;
    switch(name){
     case "talon.png":talonArt??=ImageTexture.CreateFromImage(image);break;
     case "talon-guard.png":guardArt??=ImageTexture.CreateFromImage(image);break;
     default:talonEye??=ImageTexture.CreateFromImage(image);break;
    }
   }
   HillTrace("preload foil ready");
  }catch(Exception ex){GD.PushWarning("[WhiteHawk] SwordHill foil "+ex.Message);}
 }
 // The first playable hand shows the oath badges. They use a separate
 // atlas, not a pose sheet, and loading it in the HUD competes with input.
 static IEnumerable<(string file,bool badge)> ApproachFiles(int mask){
  foreach(int id in ApproachingSheets(mask))
   if(cache[id]==null)yield return (Art.Path("anim_"+Frames.Sheets[id]),false);
  if((mask&127)!=0)yield return (Art.Path("vows"),true);
 }
 static async Task ReadRidge(SceneTree scene,RunState run,RidgeArrival entry,int mask){
  try{
   foreach(var (file,badge) in ApproachFiles(mask)){
    if(!ReferenceEquals(RunManager.Instance?.DebugOnlyGetState(),run)||!inbound.TryGetValue(run,out _))break;
    if(ResourceLoader.LoadThreadedRequest(file)!=Error.Ok)continue;
    // Drain precisely the request we made, even if combat starts immediately.
    // Never join a worker on the frame that queued the request.
    ResourceLoader.ThreadLoadStatus state;
    do{
     await scene.ToSignal(scene,SceneTree.SignalName.ProcessFrame);
     state=ResourceLoader.LoadThreadedGetStatus(file);
    }while(state==ResourceLoader.ThreadLoadStatus.InProgress);
    if(state==ResourceLoader.ThreadLoadStatus.InvalidResource)continue;
    var tex=ResourceLoader.LoadThreadedGet(file) as Texture2D;
    if(tex==null)continue;
    if(badge)entry.badges=tex;
    else entry.pending.Add(tex);
   }
   HillTrace($"preload finished n={entry.pending.Count} badges={entry.badges!=null}");
  }catch(Exception ex){
   // Optional work only: an interrupted load leaves the usual Sheet path intact.
   GD.PushWarning("[WhiteHawk] SwordHill preload "+ex.Message);
  }
 }
 // Only the encounter instance holds this atlas until the first hand.
 // A fast map transition can skip prefetch. VowArt.Tile still owns its
 // synchronous fallback. Never block to finish an optional job here.
 Texture2D firstBadges;
 static Texture2D ArrivedAtRidge(){
  var run=RunManager.Instance?.DebugOnlyGetState();
  if(run==null||!inbound.TryGetValue(run,out var entry))return null;
  inbound.Remove(run);
  HillTrace("preload released");
  return entry.badges;
 }
}

