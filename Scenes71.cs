using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.sts2.Core.Nodes.TopBar;
namespace WhiteHawk;

public static class Identity {
 public static int Look(bool dark,int act)=>dark?(act>=2?2:1):0;
 public static int Form(Player p)=>Look(p?.Relics.OfType<CrimsonEgg>().FirstOrDefault()?.Dark==true,
  Practice.Selected is 14 or 15?2:p?.RunState?.CurrentActIndex??0);
 public static string Head(int form)=>form==0?"icon":"icon"+form;
 public static TextureRect Portrait()=>new(){Name="HawkFace",Texture=Art.Tex("icon"),
  CustomMinimumSize=new(46,46),MouseFilter=Control.MouseFilterEnum.Ignore,
  ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered};
}
[HarmonyPatch(typeof(NTopBarPortrait),nameof(NTopBarPortrait.Initialize))]
public static class PortraitRefresh {
 static void Postfix(NTopBarPortrait __instance,Player __0){
  if(__0?.Character is not Griffith)return;
  var face=__instance.GetChildren().OfType<TextureRect>().LastOrDefault(x=>x.Name=="HawkFace");
  if(face==null||face.HasNode("HawkRoute"))return;
  Noel.Portrait(face);
  int current=-1;
  void Update(){
   if(!GodotObject.IsInstanceValid(face))return;
   int form=__0?.Relics.OfType<CrimsonEgg>().Any(e=>e.Defiant)==true?3:Identity.Form(__0);if(form==current)return;
   face.Texture=Motion.RebirthFace(form)??(form==3?VowArt.Tile("vows",7):Art.Tex(Identity.Head(form)));current=form;
  }
  var timer=new Godot.Timer{Name="HawkRoute",WaitTime=.55,Autostart=true};
  timer.Timeout+=Update;face.AddChild(timer);Update();
 }
}
// The standard shop invokes Spine methods on child 0. Only the custom scene uses Sprite2D.
[HarmonyPatch(typeof(NMerchantCharacter),"_Ready")]
public static class Stall {
 public static int Pose(int form,int step)=>form*3+(step%4==3?1:step%4);
 static bool Prefix(NMerchantCharacter __instance){
  var sprite=__instance.GetNodeOrNull<Sprite2D>("HawkStall");if(sprite==null)return true;
  try{
   var run=RunManager.Instance.DebugOnlyGetState();
   var player=run==null?null:LocalContext.GetMe(run.Players);
   if(player?.Relics.OfType<CrimsonEgg>().Any(e=>e.Defiant)==true){
    bool mounted=player.RunState.CurrentActIndex>=2;
    sprite.Texture=Motion.RebirthIdle(mounted?3:2)??Art.Tex(mounted?"rider":"camp14");
    Noel.Dress(sprite,Noel.Reborn+(mounted?18:12));
    sprite.Scale=Vector2.One*(mounted?448f:320f)/sprite.Texture.GetHeight();
    sprite.Offset=new(0,-sprite.Texture.GetHeight()/2f);
    return false;
   }
   int form=Identity.Form(player),step=0;
   var poses=Enumerable.Range(0,3).Select(i=>form==0?Motion.HawkPortrait(i switch{1=>9,2=>10,_=>0}):Motion.RebirthIdle(form-1,i==1?1:0)??Art.Tex("stall"+(form*3+i))).ToArray();
   sprite.Scale=Vector2.One*(form==0?.91f:form==1?.87f:.77f);
   if(form==0){sprite.Scale=Vector2.One*1.14f;sprite.Offset=new(0,-poses[0].GetHeight()*.5f);}
   sprite.Position=new(0,form==1?-16:0);
   sprite.Texture=poses[0];
   void Dress(int i)=>Noel.Dress(sprite,form==0?Noel.Hawk+(i==1?9:i==2?10:0):Noel.Reborn+(form-1)*6+(i==1?1:0));
   Dress(0);
   var timer=new Godot.Timer{Name="HawkShopClock",WaitTime=1.4,Autostart=true};
   timer.Timeout+=()=>{
    step=(step+1)%4;sprite.Texture=poses[Pose(0,step)];
    Dress(Pose(0,step));
    if(form==0)sprite.Offset=new(0,-sprite.Texture.GetHeight()*.5f);
    timer.WaitTime=step switch{0=>1.8,1=>.85,2=>1.12,_=>.36};
    if(form==1)sprite.Position=new(0,step==2?-22:-16);
   };
   sprite.AddChild(timer);
  }catch(Exception ex){GD.PushWarning(ex.Message);}
  return false;
 }
}
[HarmonyPatch(typeof(NMerchantCharacter),nameof(NMerchantCharacter.PlayAnimation))]
public static class StallInteraction {
 static bool Prefix(NMerchantCharacter __instance){
  var sprite=__instance.GetNodeOrNull<Sprite2D>("HawkStall");if(sprite==null)return true;
  var timer=sprite.GetNodeOrNull<Godot.Timer>("HawkShopClock");
  if(timer!=null&&!timer.IsQueuedForDeletion()&&!sprite.HasNode("HawkWoundedClock"))timer.Start(.12);
  return false;
 }
}
[HarmonyPatch(typeof(TheArchitect),"AnimArchitectAttackIfNecessary")]
public static class Curtain {
 static void Postfix(TheArchitect __instance,ref Task __result){
  var p=__instance.Owner;
  if(p?.Character is Griffith&&p.RunState.Players.Count==1)__result=After(__result,p);
 }
 static async Task After(Task original,Player player){
  await original;
  try{
   if(Motion.Finale(player.Creature,Identity.Form(player)))await Cmd.Wait(1.32f/Motion.PlaybackRate(HawkOptions.动画速度),false);
  }catch(Exception ex){GD.PushWarning(ex.Message);}
 }
}
public sealed partial class Motion {
 bool ending;
 public static bool Finale(Creature actor,int look){
  bool played=false;
  Try(actor,m=>{
   if(m.ending||m.form>=3)return;
   m.form=look;m.ending=true;m.dead=m.clock;m.hurt=m.clock;m.blocked=false;
   m.main.Clip=m.left.Clip=m.right.Clip=m.chase.Clip=null;
   m.canvas.QueueRedraw();played=true;
  });
  return played;
 }
 void LastPose(Vector2 origin,float elapsed){
  int frame=99+form*3+(elapsed<.18f?0:elapsed<.5f?1:2);
  Draw(frame,origin,310,form==1?1-Math.Clamp((elapsed-.68f)/.61f,0,1):1);
  if(form==0)return;
  for(int i=0;i<24;i++){
   float u=Math.Clamp((elapsed-.16f-(i%7)*.055f)/.88f,0,1);
   if(u==0||u==1)continue;
   float dx=MathF.Sin(i*13.1f);
   var p=origin+V(dx*(50+110*u)+MathF.Sin(u*6+i)*17,-95-i%6*21+(form==1?-158:151)*u);
   var axis=Vector2.Right.Rotated(i+u*5)*(5+i%5);
   var normal=axis.Orthogonal()*.32f;
   canvas.DrawColoredPolygon([p-axis,p+normal,p+axis,p-normal],Alpha(new Color(form==1?"965687":"fff4ce"),Pulse(u)));
  }
 }
}
