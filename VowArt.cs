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
public sealed partial class Motion {
 Texture2D wounded;
 float woundHeight;
 double slapStart=-20;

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
  m.slapStart=m.clock;m.slapped=false;
  m.canvas.QueueRedraw();
 });
 void SlapReceiver(Vector2 origin){
  float t=(float)(clock-slapStart);
  float recoil=Pulse((t-.46f)/.24f);
  canvas.DrawSetTransform(origin,-.122f*recoil);
  Draw(form==1?93:96,Vector2.Zero,310,1,false);
  canvas.DrawSetTransform(Vector2.Zero);
 }
 void DrawSlap(){
  float t=(float)(clock-slapStart);
  if(t<0||t>=1.17f||dead>=0)return;
  // Keep the original approach and windup. The second sheet follows the near arm through contact.
  bool swing=t>=.405f;
  int pose=swing?(t<.46f?0:t<.535f?1:t<.6f?2:t<.7f?3:t<.82f?4:5):(t<.19f?0:t<.32f?1:2);
  var cheek=form==1?V(54,-272):V(8,-258);
  float s=-cheek.Y/373;
  var pos=V(cheek.X-(swing?79:95)*s+110*(1-Ease(t/.29f))+36*Ease((t-.96f)/.21f),-491*s);
  float a=Math.Clamp(Math.Min(t*10,(1.17f-t)*5),0,1);
  var source=new Rect2(pose%3*512,pose/3*512,512,512);
  canvas.DrawTextureRectRegion(Sheet(swing?21:19),new Rect2(pos,V(512*s,512*s)),source,Alpha(Colors.White,a));
  if(t>=.46f&&!slapped){slapped=true;PlayWave("Palm",0,-6);}
  if(t>=.46f&&t<.59f){
   float u=(t-.46f)/.13f;
   for(int i=0;i<8;i++){
    var ray=Vector2.Right.Rotated(i*.785f);
    canvas.DrawLine(cheek+ray*(5+u*23),cheek+ray*(19+u*27),Alpha(new Color("ffe0ae"),1-u),2,true);
   }
  }
 }
}
