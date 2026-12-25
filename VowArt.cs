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
  var t=RebirthIdle(mounted?3:2)??Art.Tex(mounted?"rider":"camp14");
  float height=mounted?319:214;
  body.Texture=t;body.Scale=Vector2.One*height/t.GetHeight();body.Position=new(0,-height/2);
  Form(body,0);
  if(actors.TryGetValue(body,out var m)){m.wounded=t;m.woundHeight=height;m.ResetWoundOrder();}
 }
 void DrawWounded(Vector2 origin,float fall){
  GroundInk(origin,woundHeight>250?-3:-2,woundHeight,1-fall);
  if(dead>=0||!WoundOrder(origin))WoundDrawing(origin,fall);
 }
 public static void Rebuke(Creature actor,bool light)=>Try(actor,m=>{
  if(m.dead>=0||m.form is not (1 or 2))return;
  m.slapStart=m.clock;m.slapped=false;m.next=0;
  if(clawTrace)GD.Print($"[WhiteHawk/palm] enter form={m.form} grid={m.omenChoosing} us={Time.GetTicksUsec()}");
  m.canvas.QueueRedraw();
 });
 const float PalmHit=.515f,PalmEnd=1.34f,PalmScale=.646f;
 bool PalmOnStage=>clock>=slapStart&&clock-slapStart<PalmEnd&&form is 1 or 2&&dead<0;
 // An actual card action always owns the actor. Never slap the empty
 // home position or hold up the command queue to finish this drawing.
 void PalmTick(double delta){
  if(!PalmOnStage||PalmReady)return;
  // Rickert can already be walking into the shot when the player plays
  // the reward. Keep him visible at the wind-up until the face returns.
  double age=clock-slapStart;
  if(slapped)slapStart=clock-Math.Max(age,.615);
  else if(omenChoosing)slapStart+=delta;
  else if(age>.32)slapStart+=Math.Min(delta,age-.32);
 }
 bool PalmReady=>PalmOnStage&&!omenChoosing&&main.Clip==null&&!talonPlaying&&clock-hurt>=.32;
 public static int PalmPose(float t)=>t switch{
  <0=>-1,<.151f=>0,<.28f=>1,<.453f=>2,<PalmHit=>6,<.614f=>3,
  <.695f=>8,<.79f=>9,<.91f=>10,<1.13f=>11,<PalmEnd=>1,_=>-1
 };
 public static Vector2 PalmCheek(int variant,double now){
  // rebirth/femto and light idle faces, including Femto's idle lift.
  const float k=310f/475;
  return variant==1?V((344-312)*k,(61-497)*k-6-5*MathF.Sin((float)now*2)):V((321-302)*k,(49-486)*k);
 }
 static float PalmRecoil(float age)=>Ease(age/.083f)*(1-Ease((age-.112f)/.263f));
 void SlapReceiver(Vector2 origin){
  float after=(float)(clock-slapStart)-PalmHit;
  float turn=PalmRecoil(after);
  // The receiver's feet stay on their own ground. No hurt event, no flash.
  GroundInk(origin,form==1?93:96,310,1,false,form==1?24:0);
  canvas.DrawSetTransform(origin,-.105f*turn+.009f*Pulse((after-.366f)/.168f));
  try{Draw(form==1?93:96,Vector2.Zero,310,1,false);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 // The forearm of rebuke[3] is separated from the coat by transparency
 // above y=176. Rotate about the rolled sleeve, leave both soles in place.
 static readonly Vector2 elbowPalm=V(196,115),padPalm=V(101,78);
 public static float PalmAngle(Vector2 cheek){
  var v=padPalm-elbowPalm;
  float y=(cheek.Y+7)/PalmScale+490-elbowPalm.Y;
  return MathF.Asin(Math.Clamp(-y/v.Length(),-.94f,.94f))-MathF.Atan2(-v.Y,-v.X);
 }
 static Vector2 PalmTurn(Vector2 p,float radians)=>elbowPalm+(p-elbowPalm).Rotated(radians);
 public static Vector2 PalmStand(Vector2 cheek)=>V(cheek.X-PalmScale*PalmTurn(padPalm,PalmAngle(cheek)).X,-7-490*PalmScale);
 public static Vector2 PalmLand(Vector2 cheek)=>PalmStand(cheek)+PalmTurn(padPalm,PalmAngle(cheek))*PalmScale;
 void PalmContact(Texture2D sheet,Vector2 place,float turn,Color color){
  var source=V(0,512);
  void Piece(float x,float y,float w,float h){
   var p=V(x,y);var d=V(w,h);
   canvas.DrawTextureRectRegion(sheet,new Rect2(place+p*PalmScale,d*PalmScale),new Rect2(source+p,d),color);
  }
  Piece(0,176,512,336);Piece(189,0,323,176);
  var a=V(0,0);var b=V(148,0);var c=V(148,176);var d=V(0,176);
  // Limit the sleeve to the painted area. Rotating its empty upper
  // corner past the fixed shoulder used to self-intersect the strip.
  var u=V(189,74);var v=V(189,176);
  void Strip(Vector2 p,Vector2 q,Vector2 r,Vector2 s,bool join){
   Vector2 P(Vector2 point,bool keep)=>place+PalmScale*(keep?point:PalmTurn(point,turn));
   Vector2 UV(Vector2 point)=>(point+source)/sheet.GetSize();
   canvas.DrawPolygon([P(p,false),P(q,join),P(r,join),P(s,false)],[color],[UV(p),UV(q),UV(r),UV(s)],sheet);
  }
  Strip(a,b,c,d,false);Strip(V(148,74),u,v,c,true);
 }
 void DrawSlap(){
  if(!PalmOnStage||omenChoosing)return;
  float t=(float)(clock-slapStart);
  // A command can also begin between Process and Draw.
  if(!PalmReady&&!slapped&&t>=.453f){slapStart=clock-.32;t=.32f;}
  int pose=PalmPose(t);
  if(pose<0)return;
  var cheek=PalmCheek(form,clock);
  float after=t-PalmHit;
  if(!slapped&&after>=0){
   // Keep one contact even if a slow frame crossed the entire hold.
   pose=3;slapped=true;PlayWave("Palm",0,-6);
   if(clawTrace)GD.Print($"[WhiteHawk/palm] contact form={form} grid={omenChoosing} err={PalmLand(cheek).DistanceTo(cheek):F3} age={t:F3} frame={Engine.GetProcessFrames()} us={Time.GetTicksUsec()}");
  }
  float enter=1-Ease(t/.224f),exit=Ease((t-1.096f)/.244f);
  float windup=Pulse((t-.22f)/.262f);
  float retreat=PalmRecoil(after);
  var place=PalmStand(cheek)+V(83*enter+59*exit+10*windup,-4*Pulse(t/.22f));
  float a=Ease(t/.105f)*(1-Ease((t-1.12f)/.20f));
  var color=Alpha(Colors.White,a);
  var ground=V(place.X+263*PalmScale,-7);
  GroundInk(ground,39,243,a);
  float shoulder=-.087f*retreat;
  canvas.DrawSetTransform(ground,shoulder);
  try{
   if(pose==3)PalmContact(Sheet(19),place-ground,PalmAngle(cheek),color);
   else{
    bool swing=pose>=6;
    int i=swing?pose-6:pose;
    var source=new Rect2(i%3*512,i/3*512,512,512);
    canvas.DrawTextureRectRegion(Sheet(swing?21:19),new Rect2(place-ground,Vector2.One*(512*PalmScale)),source,color);
   }
   Noel.Draw(canvas,470+pose,new Rect2(place-ground,Vector2.One*(512*PalmScale)),a);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
}
