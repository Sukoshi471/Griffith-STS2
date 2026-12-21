namespace WhiteHawk;
public sealed partial class Motion {
 // Four guards whose blades can be drawn above the nearest companion.
 // The hand itself belongs to the painted pose, the point turns around the guard.
 public static int RankGuard(int key)=>key switch{
  3 or 11 or 68=>10,
  28 or 29 or 37=>14,
  32 or 89=>15,
  _=>13
 };
 // Rehearse a disengage at fencing distance: withdraw the arm, change line,
 // then extend. Neither the pose switch nor the follow-through creates a hit.
 public static (int pose,Vector2 foot,Vector2 tip) SilverPass(Vector2 target,int previous,float u){
  u=Math.Clamp(u,0,1);
  bool finish=previous==1;
  int next=previous+1;
  float peak=finish?.53f:.38f;
  float reach=Ease((u-peak)/(1-peak));
  float draw=Ease(u/peak)*(1-reach);
  int pose=finish?(u<.74f?3:4):(u<.23f?2:3);
  Vector2 cup=RapierRoot(pose);
  var enter=ClawReachAxis(target,previous);
  var leave=ClawReachAxis(target,next);
  var dir=enter.Slerp(leave,Ease(u)).Rotated((finish?-.31f:.17f)*draw);
  // The wrist changes height with the grounded drawing. Re-aim the point
  // at the new line before the thrust. At the end keep 12 px of clear air.
  float blade=cup.DistanceTo(RapierTip(pose));
  var edge=dir*blade;
  float clearance=12+(finish?86:52)*draw;
  var foot=V(target.X-clearance-edge.X-cup.X,0);
  return (pose,foot,foot+cup+edge);
 }
 // A texture sequence is selected by elapsed time, never by the number
 // of rendered frames. Only a confirmed wound can start the sequence.
 static readonly Texture2D[] silverPuncture=new Texture2D[12];
 static void WarmPuncture(){
  if(clawBare||silverPuncture[^1]!=null)return;
  for(int n=0;n<6;n++){
   silverPuncture[n]??=ReadTalon($"puncture-{n}.png");
   silverPuncture[n+6]??=ReadTalon($"puncture-gold-{n}.png");
  }
 }
 public static int GlintFrame(float age,bool final){
  if(age<0||!float.IsFinite(age))return -1;
  float phase=age/(final?.161f:.122f);
  return phase switch{<.12f=>0,<.23f=>1,<.44f=>2,<.58f=>3,<.79f=>4,<1=>5,_=>-1};
 }
 void SilverPuncture(Vector2 at,Vector2 axis,float age,bool third){
  if(!Silver||clawBare||!axis.IsFinite()||axis.LengthSquared()<.01f)return;
  int idx=GlintFrame(age,third);
  if(idx<0||silverPuncture[idx+(third?6:0)] is not {} tex)return;
  // Reserve the gold edge for the third hit earned by a prior sortie.
  // Map its axis onto the entering steel. Keep its centre just inside the point.
  var along=axis.Normalized();
  var pivot=at-along*(third?19:13);
  float scale=third?1.43f:1.18f;
  var u=along.Rotated(-Mathf.Pi*.75f)*scale;
  var v=V(-u.Y,u.X);
  float w=tex.GetWidth(),h=tex.GetHeight();
  var p=pivot-(u*w+v*h)*.5f;
  var a=u*w;var b=v*h;
  var tint=Alpha(Colors.White,.98f);
  ReadOnlySpan<Vector2> quad=stackalloc Vector2[4]{p,p+a,p+a+b,p+b};
  ReadOnlySpan<Vector2> uv=stackalloc Vector2[4]{V(0,0),V(1,0),V(1,1),V(0,1)};
  ReadOnlySpan<Color> colors=stackalloc Color[4]{tint,tint,tint,tint};
  canvas.DrawPrimitive(quad,colors,uv,tex);
 }
}
