namespace WhiteHawk;
public sealed partial class Motion {
 readonly Vector2[] clawHits=new Vector2[3];
 readonly int[] clawForms=new int[3];
 // Use the actual painted guard and select a thrust whose vertical reach
 // permits a grounded step. The downward sweep belongs between hits only.
 static readonly int[][] clawThrusts=[
  [4,2,9,1,3,12,16,11,17,7],
  [3,4,1,2,9,12,16,11,17,7],
  [2,4,9,12,3,1,16,11,17,7]
 ];
 public static int ClawPose(float y,int beat){
  float h=y+HitLevel(beat);
  var candidates=clawThrusts[Math.Clamp(beat,0,2)];
  int best=candidates[0];float smallest=float.MaxValue;
  foreach(int pose in candidates){
   float lift=h-RapierTip(pose).Y;
   // Exact point first, then prefer the closest grounded blade in that reach.
   float score=lift is >=-106 and <=8?Math.Abs(lift):1000+Math.Abs(lift-Math.Clamp(lift,-106,8));
   if(score<smallest){smallest=score;best=pose;}
   if(score<=21)break;
  }
  return best;
 }
 public static Vector2 ClawFoot(Vector2 p,int beat){
  var off=RapierTip(ClawPose(p.Y,beat));
  return V(p.X-off.X,Math.Clamp(p.Y+HitLevel(beat)-off.Y,-106,8));
 }
 void FoilWake(Vector2 foot,float amount,bool linked){
  if(amount<=0)return;
  for(int j=0;j<5;j++){
   var p=foot+V(22-17*(j%3),-66-j*27);
   canvas.DrawLine(p-V((49+j*11)*amount,3*j),p,Alpha(j==2?Colors.White:linked?gilt:ice,.43f*amount),j==2?2.4f:1.2f,true);
  }
 }

 // Choose a different low-line grip for the upright stop, drive and counter.
 // High targets keep the registered thrusts with a limited lift from the floor.
 public static int FoilLane(int key,int beat)=>key switch{
  89=>Math.Clamp(beat,0,2),3 or 29 or 68=>1,28 or 35=>2,_=>0
 };
 public static int FoilPose(int key,float y,int beat)=>ClawLow(y,beat)?
  2+FoilLane(key,beat):ClawReachPose(y,beat);
 public static Vector2 FoilPlant(int key,Vector2 point,int beat){
  if(!ClawLow(point.Y,beat))return ClawReachFoot(point,beat);
  int pose=FoilPose(key,point.Y,beat);
  var wrist=RapierRoot(pose);
  float dy=point.Y+HitLevel(beat)-wrist.Y;
  return V(point.X-wrist.X-MathF.Sqrt(Math.Max(0,wrist.DistanceSquaredTo(RapierTip(pose))-dy*dy)),0);
 }
 public static Vector2 FoilAxis(int key,Vector2 point,int beat){
  var hand=FoilPlant(key,point,beat)+RapierRoot(FoilPose(key,point.Y,beat));
  return (point+V(0,HitLevel(beat))-hand).Normalized();
 }
 // Armour opens transversely. A wound leaves one short asymmetric cut along
 // the stroke. Both can occur together, independently for every enemy.
 void FoilReceipt(Vector2 mark,Vector2 axis,Vector2 stroke,SteelSample sample,float age){
  if(age<0||age>=.184f||sample is {Visible:false})return;
  if(sample is {Metal:true})ClawParry(mark,axis,age,sample.surface==ClawSurface.Break);
  if(sample!=null&&sample.lost<=0)return;
  if(sample is {Visible:true,Metal:false,lost:>0})SilverPuncture(mark,axis,age,false);
  float left=1-Ease(age/.116f);
  if(left<.01f)return;
  var d=stroke.Normalized();
  var n=d.Orthogonal();
  var start=ClawFloorTip(mark-d*(18+12*left),12*left);
  var end=ClawFloorTip(mark+d*(38-14*left),12*left);
  if(!clawBare){
   var tint=form==1?riftBlood:form==2||swordLink?foilSun:foilSky;
   ClawBrush(start-n*2,end+n,10*left,Alpha(midnight,.90f*left));
   ClawBrush(start,end,5*left,Alpha(tint,.92f*left));
  }
  float point=1-Ease(age/.052f);
  if(point>.005f)canvas.DrawLine(ClawFloorTip(mark-d*14,2),ClawFloorTip(mark+d*9,2),Alpha(dawnPearl,point),2,true);
 }
 // The fan is cast from the cupped sword. The high arc is shared above
 // the played card. Only resolved recipients receive a falling feather.
 public static Vector2 FoilFanTip(int pose,float age){
  float pitch=-.18f+.53f*Ease((age+.114f)/.114f)-.27f*Ease((age-.045f)/.107f);
  var root=RapierRoot(pose);
  return root+Vector2.Up.Rotated(pitch)*root.DistanceTo(RapierTip(pose));
 }
 public static Vector2 FoilFanPoint(Vector2 pivot,Vector2 target,float centre,float t){
  if(t<=0)return pivot;
  if(t>=1)return target;
  if(target.X<=pivot.X+62)return pivot.Lerp(target,t);
  float crest=Math.Clamp(centre+42,pivot.X+30,target.X-30);
  float top=Math.Min(-552,pivot.Y-64);
  if(t<.4f){
   float u=t/.4f;
   return V(Mathf.Lerp(pivot.X,crest,u),Mathf.Lerp(pivot.Y,top,u*(2-u)));
  }
  float f=(t-.4f)/.6f;
  float width=Math.Clamp((target.X-crest-186)/450,0,1);
  return V(Mathf.Lerp(crest,target.X,f),Mathf.Lerp(top,target.Y,f*f*Mathf.Lerp(f,1,width)));
 }
 void FoilFanWake(Vector2 pivot,Vector2 mark,float centre,float age,bool shared,bool metal){
  if(clawBare||clawBrush==null||age>=.139f)return;
  float fade=1-Ease((age-.026f)/.113f);
  float pull=Ease((age-.008f)/.11f);
  int start=shared?8:0;
  Vector2 Point(float t)=>FoilFanPoint(pivot,mark,centre,t);
  var p=Point(start*.05f);
  var size=Vector2.Zero;
  var ink=Alpha(foilSky,0);
  var glint=Alpha(foilIvory,0);
  for(int j=start;j<=20;j++){
   float t=j*.05f;
   var q=Point(t);
   float local=Ease((t-pull)/.14f);
   float blade=.56f+.43f*Pulse((t-.35f)/.54f);
   float edge=fade*local*blade;
   var next=(Point(t+.005f)-Point(t-.005f)).Normalized().Orthogonal()*(1+12*edge);
   var sky=Alpha(foilSky,.79f*edge);
   var ivory=Alpha(t<=.4f||metal?ice:foilIvory,Math.Min(1,1.12f*edge));
   if(j>start&&t>=pull){
    ClawThread(p,q,size,next,t-.05f,t,ink,sky);
    ClawThread(p-size*.24f,q-next*.24f,size*.31f,next*.31f,t-.05f,t,glint,ivory);
   }
   p=q;size=next;ink=sky;glint=ivory;
  }
 }
 void FoilGust(Vector2 point,Vector2 mark,float age,SteelSample sample){
  if(age<0||age>=.184f)return;
  var d=(mark-point).Normalized();
  var n=d.Orthogonal();
  float alive=1-Ease(age/.147f);
  if(!clawBare&&alive>.014f){
   // Every gust originates on the near side, never across another hero.
   var heel=mark-d*(14+72*alive);
   var ridge=heel+n*(44*alive);
   var lip=heel-n*(28*alive);
   var edge=sample is {Metal:true}?ice:foilIvory;
   ClawBrush(ridge,mark,8*alive,Alpha(midnight,.90f*alive));
   ClawBrush(ridge,mark,4*alive,Alpha(edge,alive));
   ClawBrush(lip,mark,5*alive,Alpha(foilSky,.77f*alive));
  }
  FoilReceipt(mark,d,d,sample,age);
  SteelPainted(sample);
 }
 public static float WoundApproach(int beat,float offset,float sincePrevious){
  if(offset>=0||beat>0&&sincePrevious<.012f)return 0;
  return Math.Clamp(1+offset/(beat>0?.100f:.152f),0,.94f);
 }
 void WoundSteel(int key,int beat,float offset){
  if(offset<0){
   if(beat>steelNext)return;
   float since=0;
   if(beat>0){
    var prior=SteelSingle(beat-1);
    if(prior==null||prior.target?.IsAlive!=true)return;
    since=(float)(clock-prior.at);
   }
   float t=WoundApproach(beat,offset,since);
   if(t<=0)return;
   if(key==32){
    foreach(var p in main.Targets)WoundClawInk(p,beat,t,-1,false);
   }else if(main.HasAim)WoundClawInk(main.Aim+V(0,HitLevel(beat)),beat,t,-1,false);
   return;
  }
  foreach(var sample in steelSamples){
   if(sample.beat!=beat||!sample.Visible)continue;
   var hit=sample.point+V(0,HitLevel(beat));
   float age=sample.painted?(float)(clock-sample.at):0;
   var d=(hit-WoundBolt(hit,beat,woundHeight>250,.96f)).Normalized();
   WoundClawInk(hit,beat,1,age,sample.Metal);
   FoilReceipt(hit,d,d,sample,age);
   SteelPainted(sample);
  }
 }
}
