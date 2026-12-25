namespace WhiteHawk;
public sealed partial class Motion {
 // Per-drawing ground registration: source x, y, width, height, spine anchor, ground.
 static readonly int[] woundCels=[0,1,2,2,3,1,5,4,5];
 public static int[] WoundRect(bool mounted,int frame)=>framesByForm[mounted?3:2][woundCels[frame]];
 public static int WoundPose(double now,int action,float phase,float contact,float sinceHit,bool shield,float fall){
  if(fall>0)return fall<.24f?6:fall<.6f?7:8;
  if(sinceHit>=0&&sinceHit<.42f){
   if(shield)return sinceHit<.09f?2:sinceHit<.23f?1:0;
   return sinceHit<.085f?6:sinceHit<.17f?5:sinceHit<.32f?7:0;
  }
  if(action==0){
   float beat=Math.Clamp(contact,.12f,.88f);
   float f=phase<beat?phase/beat:1+(phase-beat)/(1-beat);
   return f<.17f?0:f<.41f?1:f<.69f?2:f<.93f?3:f<1.26f?4:f<1.48f?3:f<1.63f?2:f<1.85f?5:0;
  }
  if(action==1)return phase<.17f?1:phase<.44f?5:phase<.68f?7:phase<.84f?5:0;
  if(action==2)return phase<.16f?1:phase<.32f?2:phase<.64f?3:phase<.82f?2:1;
  return (now%4.8) switch{<1.85=>0,<2.25=>1,<2.72=>2,<3.1=>1,<4.12=>0,<4.45=>1,_=>0};
 }
 // The cavalry close-up still samples a specific neck detail from this atlas.
 static Texture2D horseDetail;
 static Texture2D HorseDetail(){
  if(horseDetail!=null)return horseDetail;
  return horseDetail=ReadTalon("rider-motion.png");
 }
 void WoundDrawing(Vector2 origin,float fall){
  bool mounted=woundHeight>250;
  var sheet=RebirthSheet(mounted?3:2);
  if(sheet==null){
   var size=wounded.GetSize()*(woundHeight/wounded.GetHeight());
   canvas.DrawTextureRect(wounded,new Rect2(origin-V(size.X*.5f,size.Y),size),false,Alpha(Colors.White,1-fall));
   return;
  }
  int action=talonPlaying?0:main.Clip==null?(intent>0?2:-1):main.Id;
  float phase=talonPlaying?(talonBeat>0?.54f:.27f):main.Clip==null?.4f:U(main);
  float impact=action==0&&!talonPlaying?Contact(main,0,false):.5f;
  int pose=WoundPose(clock,action,phase,impact,(float)(clock-hurt),blocked,fall);
  if(action<0&&fall==0&&clock-hurt>.42)pose=HeldReins(pose);
  if(fall==0&&clock-hurt>.42)pose=OrderReins(pose);
  if(StrokePlaying&&fall==0&&clock-hurt>.42&&!talonPlaying)pose=WindTime<0?1:WindTime<.14?3:WindTime<.26?2:1;
  var r=WoundRect(mounted,pose);
  float k=woundHeight/(mounted?410:400);
  var source=new Rect2(r[0],r[1],r[2],r[3]);
  var dest=new Rect2(origin+V(r[0]-r[4],r[1]-r[5])*k,source.Size*k);
  canvas.DrawTextureRectRegion(sheet,dest,source,Alpha(Colors.White,1-fall));
  Noel.Draw(canvas,Noel.Reborn+(mounted?18:12)+woundCels[pose],dest,1-fall);
  if(StrokePlaying||talonPlaying||dead>=0||action!=0||!main.HasAim||clock-hurt<.42)return;
  for(int i=0;i<main.Hits;i++){
   float age=(phase-Contact(main,i,false))*main.Duration;
   if(age<-.08f||age>.14f)continue;
   float t=(age+.08f)/.22f;
   var target=main.Aim+V(0,i%2==0?-8:8);
   var dir=V(1,i%2==0?-.52f:.52f);
   var a=target+dir*(-145+205*t);var b=target+dir*(40+122*t);
   canvas.DrawLine(a,b,Alpha(new Color("6596d1"),.5f*(1-t)),11*(1-t)+1,true);
   canvas.DrawLine(a,b,Alpha(new Color("f8fbff"),1-t),3*(1-t)+1,true);
  }
 }
}
