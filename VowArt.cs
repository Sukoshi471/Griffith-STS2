using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;
public static class VowArt {
 public static AtlasTexture Tile(string sheet,int i){
  var t=Art.Tex(sheet);
  int cols=sheet=="slap"?2:4;
  int w=t.GetWidth()/cols,h=t.GetHeight()/2;
  return new AtlasTexture{Atlas=t,Region=new Rect2(i%cols*w+4,i/cols*h+4,w-8,h-8),FilterClip=true};
 }
 public static string Help(int id)=>CrimsonEgg.VowNames[id]+"\n"+CrimsonEgg.Vows[id];
}
public partial class CrimsonEgg {
 HBoxContainer oathBar;
 void VowBar(){
  if((!Defiant&&!RickertSurvived)||TestMode.IsOn||!GodotObject.IsInstanceValid(layer))return;
  if(!GodotObject.IsInstanceValid(oathBar)){
   oathBar=new HBoxContainer{Name="Oaths",MouseFilter=Control.MouseFilterEnum.Ignore};
   layer.AddChild(oathBar);
   if(RickertSurvived){
    oathBar.AddChild(new TextureRect{Name="Survivor",Texture=VowArt.Tile("slap",3),CustomMinimumSize=new(54,54),
     ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,
     MouseFilter=Control.MouseFilterEnum.Pass,TooltipText="里基特大帝 · 蚀外的幸存者\n他不会加入新生鹰之团。每回合开始，赏你一巴掌。\n不占上阵位置，不造成伤害，不触发受伤效果。"});
    return;
   }
   oathBar.AnchorLeft=oathBar.AnchorRight=.025f;oathBar.AnchorTop=oathBar.AnchorBottom=.41f;
   for(int i=0;i<7;i++)if(Sworn(i)){
    var icon=new TextureRect{Name="Oath"+i,Texture=VowArt.Tile("vows",i),CustomMinimumSize=new(54,54),
     ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,
     MouseFilter=Control.MouseFilterEnum.Pass,TooltipText=Flight.Names[i]+" · "+VowArt.Help(i)};
    oathBar.AddChild(icon);
   }
  }
  if(!Defiant)return;
  for(int i=0;i<7;i++)if(oathBar.GetNodeOrNull<TextureRect>("Oath"+i) is {} icon)
   icon.Modulate=VowSpent(i)?new Color("a6a2a0"):Colors.White;
 }
}
public sealed partial class Motion {
 Texture2D wounded;
 float woundHeight;
 double slapStart=-20;
 AtlasTexture preparePalm,impactPalm;
 bool slapped;
 public static void Wounded(Sprite2D body,bool mounted){
  var t=Art.Tex(mounted?"rider":"camp14");
  float height=mounted?319:214;
  body.Texture=t;body.Scale=Vector2.One*height/t.GetHeight();body.Position=new(0,-height/2);
  Form(body,0);
  if(actors.TryGetValue(body,out var m)){m.wounded=t;m.woundHeight=height;}
 }
 void DrawWounded(Vector2 origin,float fall){
  var size=wounded.GetSize()*(woundHeight/wounded.GetHeight());
  canvas.DrawTextureRect(wounded,new Rect2(origin-V(size.X*.5f,size.Y),size),false,Alpha(Colors.White,1-fall));
  if(main.Clip==null||dead>=0)return;
  // The seated body never lunges.
  if(main.Id==0&&main.HasAim){
   for(int i=0;i<main.Hits;i++){
    float age=(U(main)-Contact(main,i,false))*main.Duration;
    if(age>=0&&age<.19f)Burst(main.Aim+V(0,i%2==0?-8:8),new Color("d0e4ff"),age/.19f,Clips.Thrust);
   }
  }else Burst(origin+V(0,-125),new Color("e7d7ac"),U(main),Clips.Ward);
 }
 public static void Rebuke(Creature actor,bool light)=>Try(actor,m=>{
  m.preparePalm??=VowArt.Tile("slap",0);
  m.impactPalm=VowArt.Tile("slap",light?2:1);
  m.slapStart=m.clock;m.slapped=false;
  m.canvas.QueueRedraw();
 });
 void DrawSlap(){
  float t=(float)(clock-slapStart);
  if(t<0||t>=.78f||dead>=0||impactPalm==null)return;
  float a=Math.Min(1,t/.06f)*Math.Min(1,(.78f-t)/.18f);
  if(t>=.16f&&!slapped){slapped=true;PlayWave("Rapier_Body_1",.115f,-13);}
  var point=V(-90+180*Math.Clamp((.08f-t)/.08f,0,1),-462);
  canvas.DrawRect(new Rect2(point-V(3,3),V(174,174)),Alpha(new Color("deb577"),a));
  canvas.DrawTextureRect(t<.16f?preparePalm:impactPalm,new Rect2(point,V(168,168)),false,Alpha(Colors.White,a));
 }
}
