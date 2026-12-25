using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using System.Runtime.CompilerServices;
namespace WhiteHawk;

[HarmonyPatch(typeof(NRestSiteRoom),"OnAfterPlayerSelectedRestSiteOption")]
public static class CampReply {
 static void Postfix(NRestSiteRoom __instance,bool __1){
  if(__1)Camp.Reply(__instance);
 }
}

[HarmonyPatch(typeof(NRestSiteRoom),nameof(NRestSiteRoom._Ready))]
public static partial class Camp {
 public static int[] Roster(Road road,int mask){
  var list=new List<int>{road==Road.Femto?13:road==Road.Defiance?14:12};
  for(int i=road==Road.Femto?7:0;i<(road==Road.Femto?12:7)&&list.Count<4;i++)
   if((mask&(1<<i))!=0)list.Add(i);
  return list.ToArray();
 }
 sealed class Coals {public float time,answer=-30;}
 static readonly ConditionalWeakTable<NRestSiteRoom,Coals> sites=new();
 internal static void Reply(NRestSiteRoom room){
  if(sites.TryGetValue(room,out var coals))coals.answer=coals.time;
 }
 public static float CampPhase(int id,int seat,float seconds)=>(seconds+seat*1.61f+id*.37f)%8;
 public static float CampResponse(int seat,float elapsed){
  float t=(elapsed-seat*.095f)/.82f;
  return t<=0||t>=1?0:MathF.Sin(t*MathF.PI);
 }
 public static Vector2 CampFoot(Vector2 size,int seat){
  float k=Math.Min(size.X/1400f,size.Y/1080f);
  return new(size.X*.5f+(seat<2?236:534)*((seat&1)==1?1:-1)*k,size.Y*.865f-(seat<2?0:102)*k);
 }
 internal static void SeatAct(Node2D ink,int id,float t){
  FireDetail(ink,id,t);
 }
 static void Postfix(NRestSiteRoom __instance){
  var room=__instance;
  if(MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn)return;
  void Install(){
   if(!GodotObject.IsInstanceValid(room)||!room.IsInsideTree()||room.IsQueuedForDeletion()||sites.TryGetValue(room,out _))return;
   try{Populate(room);}catch(Exception e){GD.PushWarning("[Griffith] camp: "+e.Message);}
  }
  Install();
  if(!sites.TryGetValue(room,out _))Callable.From(Install).CallDeferred();
 }
 static void Populate(NRestSiteRoom room){
  var actors=room.Characters;
  if(actors==null||actors.Count!=1)return;
  var host=actors[0];
  var egg=host.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  if(egg==null)return;
  var bg=room.GetNodeOrNull<Control>("BgContainer");
  if(bg==null||bg.HasNode("HawkCamp"))return;
  var cast=Roster(egg.Route,egg.Team);
  int look=Identity.Form(host.Player);
  cast[0]=RestLook(egg.Defiant,look);
  var textures=cast.Select(Seated).ToArray();
  if(textures.Any(t=>t==null))return;
  var layer=new Control{Name="HawkCamp",MouseFilter=Control.MouseFilterEnum.Ignore};
  var coals=new Coals();
  var seats=new Node2D[cast.Length];
  var sprites=new Sprite2D[cast.Length];
  var effects=new Node2D[cast.Length];
  var tick=new Godot.Timer{WaitTime=1.0/30,Autostart=true};
  foreach(int i in new[]{2,3,1,0}){
   if(i>=cast.Length)continue;
   int id=cast[i];
   var seat=seats[i]=new Node2D{Name="Seat"+id};
   var body=sprites[i]=new Sprite2D{Texture=textures[i],Position=new(SeatOffset(id),-148),Scale=Vector2.One*296/textures[i].GetHeight()};
   var fx=effects[i]=new Node2D();
   layer.AddChild(seat);seat.Draw+=()=>Ground(seat);seat.AddChild(body);seat.AddChild(fx);
   Noel.Dress(body,Noel.Rest+id);
   fx.Draw+=()=>{
    float phase=CampPhase(id,i,coals.time);
    SeatAct(fx,id,phase);
    float elapsed=coals.time-coals.answer-i*.095f;
    if(elapsed<0||elapsed>=.82f)return;
    for(int j=0;j<7;j++){
     float t=elapsed/.82f;
     var p=new Vector2(170-111*t+j*5, -15-(100+j*25)*t);
     fx.DrawLine(p,p+new Vector2(2,5+j%3),new Color(1,.74f,.36f,CampResponse(i,coals.time-coals.answer)),2,true);
    }
   };
  }
  void Arrange(){
   var size=bg.Size;
   if(size.X<1||size.Y<1)size=room.GetViewportRect().Size;
   float scale=Math.Min(size.X/1400f,size.Y/1080f);
   for(int i=0;i<cast.Length;i++){
    seats[i].Position=CampFoot(size,i);
    seats[i].Scale=new Vector2((i&1)==1?-1:1,1)*scale*(i<2?1:.86f);
   }
  }
  ulong last=Godot.Time.GetTicksMsec();
  tick.Timeout+=()=>{
   ulong now=Godot.Time.GetTicksMsec();
   coals.time+=Math.Min(.1f,(now-last)*.001f);last=now;
   if(!layer.IsVisibleInTree())return;
   for(int i=0;i<cast.Length;i++){
    int id=cast[i];
    float t=CampPhase(id,i,coals.time);
    float glow=Glow(id,t);
    float spark=CampResponse(i,coals.time-coals.answer);
    float heat=.65f*glow+.35f*spark;
    sprites[i].SelfModulate=new Color(.92f+.18f*heat,.87f+.14f*heat,.85f+.09f*heat);
    effects[i].QueueRedraw();
   }
  };
  layer.AddChild(tick);bg.AddChild(layer);
  Arrange();bg.Resized+=Arrange;
  sites.Add(room,coals);
  foreach(var child in host.GetChildren().OfType<Node2D>())
   if(child.GetClass()=="SpineSprite")child.Visible=false;
 }
}
