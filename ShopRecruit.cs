using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

// The room populates PlayerVisuals in local-player-first order AFTER the
// individual scene's _Ready. Use the actual inventory owner at this boundary.
[HarmonyPatch(typeof(NMerchantRoom),"AfterRoomIsLoaded")]
public static class ShopRecruit {
 static void Postfix(NMerchantRoom __instance){
  if(TestMode.IsOn)return;
  var room=__instance;
  Callable.From(()=>{
   if(!GodotObject.IsInstanceValid(room)||!room.IsInsideTree()||room.IsQueuedForDeletion())return;
   try{
    var ui=room.Inventory;
    var player=ui?.Inventory?.Player;
    var egg=player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
    if(egg==null)return;
    RefreshPortrait(room,player,egg);
    if(room is not NStandardMerchantRoom||player.RunState.Players.Count!=1||
       !player.Creature.IsAlive||room.HasNode("FalconRecruit"))return;
    var entry=Entry("FalconRecruit",egg);
    room.AddChild(entry);
    entry.Visible=!ui.IsOpen;
    entry.Pressed+=()=>{
     if(ui.IsOpen||!player.Creature.IsAlive||room.MerchantButton?.IsEnabled!=true)return;
     // Open via the game to keep the normal back button, focus and exit events.
     room.OpenInventory();
     if(ui.IsOpen)ui.GetNodeOrNull<Button>("FalconHire")?.EmitSignal(BaseButton.SignalName.Pressed);
    };
    ui.InventoryClosed+=()=>{
     if(!GodotObject.IsInstanceValid(entry))return;
     entry.Text=Caption(egg);
     entry.Visible=player.Creature.IsAlive;
    };
   }catch(Exception ex){GD.PushWarning("[Griffith] merchant room: "+ex.Message);}
  }).CallDeferred();
 }
 internal static void RefreshPortrait(NMerchantRoom room,Player player,CrimsonEgg egg){
  if(!egg.Defiant||player.Character is not Griffith||room?.PlayerVisuals.FirstOrDefault() is not {} actor)return;
  if(!GodotObject.IsInstanceValid(actor))return;
  try{Motion.ShopWounded(actor,player.RunState.CurrentActIndex>=2);}
  catch(Exception ex){GD.PushWarning("[Griffith] merchant portrait: "+ex.Message);}
 }
 public static string RecruitTitle(string locale)=>locale switch{
  "zhs"=>"招募 · 编队","zht"=>"招募 · 編隊","jpn"=>"勧誘・編成","kor"=>"영입 · 편성",
  "fra"=>"Recruter","deu"=>"Rekrutieren","ita"=>"Recluta","spa" or "esp"=>"Reclutar",
  "ptb"=>"Recrutar","pol"=>"Werbunek","rus"=>"Набор в отряд","ind"=>"Rekrut",
  "tha"=>"รับสมัคร","tur"=>"Birliğe al","ara"=>"تجنيد الرفاق",_=>"Recruit · Squad"
 };
 internal static string Caption(CrimsonEgg egg)=>RecruitTitle(HawkText.Locale)+"\n"+egg.TeamCount+" / 3";
 internal static Button Entry(string name,CrimsonEgg egg){
  var b=new Button{Name=name,Text=Caption(egg),Position=new(24,134),
   CustomMinimumSize=new(260,88),Icon=Art.Tex("flag"),ExpandIcon=true,
   TooltipText=HawkText.T("鹰之团 · 编队")+"\n"+HawkText.T("可在商店招募同伴，最多上阵3人。上阵同伴按各自条件协同，每回合各1次。")};
  b.AddThemeConstantOverride("icon_max_width",54);
  b.AddThemeFontSizeOverride("font_size",24);
  foreach(string state in new[]{"normal","hover","pressed"}){
   var style=new StyleBoxFlat{BgColor=new Color(state=="normal"?"76262b":state=="hover"?"a9352c":"4e1820"),
    BorderColor=new Color(state=="hover"?"fff6c2":"e3ac59"),ShadowColor=new Color("130c11a0"),
    ShadowSize=5,ShadowOffset=new(0,4),ContentMarginLeft=14,ContentMarginRight=14};
   style.SetBorderWidthAll(3);style.SetCornerRadiusAll(9);
   b.AddThemeStyleboxOverride(state,style);
  }
  b.AddThemeColorOverride("font_color",new Color("fff1bc"));
  b.AddThemeColorOverride("font_hover_color",Colors.White);
  var gleam=new Node2D{Name="HawkGleam"};
  b.AddChild(gleam);
  var timer=new Godot.Timer{WaitTime=1.0/30,Autostart=true};
  float phase=0;
  bool canHire=false;
  void Highlight(){
   phase=0;
   canHire=Enumerable.Range(egg.Dark?7:0,egg.Dark?5:7)
    .Any(id=>Flight.CanHire(egg.Dark,egg.Owned,id,egg.Owner.Gold));
   if(canHire)timer.Start();else timer.Stop();
   gleam.QueueRedraw();
  }
  timer.Timeout+=()=>{
   if(!b.IsVisibleInTree()){timer.Stop();return;}
   phase+=1f/30;
   gleam.QueueRedraw();
   if(phase>=2.4f)timer.Stop();
  };
  gleam.Draw+=()=>{
   if(!canHire||phase>=2.4f)return;
   float t=phase/1.2f%1;
   float u=t*t*(3-2*t);
   var tip=new Vector2(10+(b.Size.X-20)*u,1);
   var flash=MathF.Sin(MathF.PI*t);
   var gold=new Color(1,.94f,.69f,flash);
   gleam.DrawLine(tip-new Vector2(46*flash,0),tip,gold,3,true);
   gleam.DrawLine(tip-new Vector2(0,9*flash),tip+new Vector2(0,9*flash),gold,2,true);
  };
  gleam.AddChild(timer);
  b.Ready+=Highlight;
  b.VisibilityChanged+=()=>{if(timer.IsInsideTree()&&b.IsVisibleInTree())Highlight();};
  return b;
 }
}

public sealed partial class Motion {
 internal static void ShopWounded(NMerchantCharacter actor,bool mounted){
  var sprite=actor.GetNodeOrNull<Sprite2D>("HawkStall");
  if(sprite?.HasNode("HawkWoundedClock")==true)return;
  var atlas=RebirthSheet(mounted?3:2);
  var texture=atlas??Art.Tex(mounted?"rider":"camp14");
  if(texture==null)return;
  // A converted merchant scene can supply a Spine child instead of HawkStall.
  // Only replace the body of the local Griffith, leaving the room intact.
  if(sprite==null){
   sprite=new Sprite2D{Name="HawkStall"};
   foreach(var child in actor.GetChildren().OfType<CanvasItem>())child.Hide();
   actor.AddChild(sprite);
  }
  if(sprite.GetNodeOrNull<Godot.Timer>("HawkShopClock") is {} old){
   old.Stop();old.QueueFree();
  }
  sprite.Texture=texture;
  sprite.Centered=false;sprite.Offset=Vector2.Zero;
  sprite.RegionEnabled=atlas!=null;
  sprite.RegionFilterClipEnabled=true;
  float height=mounted?448:320;
  if(atlas==null){
   sprite.Scale=Vector2.One*height/texture.GetHeight();
   sprite.Position=new(-texture.GetWidth()*sprite.Scale.X/2,-height);
   return;
  }
  float k=height/(mounted?410:400);
  sprite.Scale=Vector2.One*k;
  int previous=-1;
  void Idle(){
   int frame=WoundPose(Godot.Time.GetTicksMsec()*.001,-1,0,0,1,false,0);
   if(previous==frame)return;
   var r=WoundRect(mounted,frame);
   sprite.RegionRect=new Rect2(r[0],r[1],r[2],r[3]);
   sprite.Position=new Vector2(r[0]-r[4],r[1]-r[5])*k;
   previous=frame;
   Noel.Dress(sprite,Noel.Reborn+(mounted?18:12)+woundCels[frame]);
  }
  Idle();
  var clock=new Godot.Timer{Name="HawkWoundedClock",WaitTime=.1,Autostart=true};
  clock.Timeout+=Idle;sprite.AddChild(clock);
 }
}
