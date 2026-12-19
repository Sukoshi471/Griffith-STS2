namespace WhiteHawk;
public sealed partial class Motion {
 int ClawLook=>wounded!=null?(woundHeight>250?4:3):form;
 double clawReleaseAt=-40,clawEchoAt=-40;
 Vector2 clawLastPoint;
 float clawLastAge,clawLastAlpha;
 int clawLastCount,clawSightLook;
 bool clawSeen;
 public static float ClawFade(float age,float released)=>Ease(age/.055f)*(1-Ease(released/.134f));
 public static bool OwnsClaw(int blade,int stage)=>blade==31&&stage==3;
 public static bool ClawEcho(int segment,int count)=>segment==2&&count==3;
 bool ClawMoving=>clock-clawReleaseAt<.14||clock-clawEchoAt<.22;
 void LoseClaw(){
  if(clawSeen){clawReleaseAt=clock;clawSeen=false;}
 }
 void SightInk(){
  bool held=selectedBlade==31&&intent==2;
  if(held&&lockTarget?.IsAlive==true&&Point(lockTarget,out var point)){
   clawSeen=true;clawLastPoint=point;clawSightLook=ClawLook;
   clawLastAge=(float)(clock-intentAt);clawLastAlpha=ClawFade(clawLastAge,0);
   clawLastCount=FalconCard.AttackBeats(31,previewEgg?.VanguardActed==true,0,0,false);
   ClawSight(point,clawLastCount,ClawLook,clawLastAge,clawLastAlpha,false);
   return;
  }
  if(clawSeen)LoseClaw();
  float elapsed=(float)(clock-clawReleaseAt);
  if(elapsed>=0&&elapsed<.134f)ClawSight(clawLastPoint,clawLastCount,clawSightLook,clawLastAge,
   clawLastAlpha*(1-Ease(elapsed/.134f)),true);
 }
 Vector2 ClawMark(int i)=>clawForms[i]==2?DawnMark(clawHits[i],i):clawHits[i]+V(0,HitLevel(i));
 void CaptureClaw(int i){
  if(ClawEcho(i,talonCount))clawEchoAt=clock;
  var p=ClawMark(i);
  clawOrigins[i]=RelayStart(form,clawHits[i],i);
  // A first derivative from the measured blade replaces this fallback at
  // draw time. A frame skipped during a hitch cannot generate a long streak.
  if(wounded!=null)clawStroke[i]=(p-WoundBolt(p,i,woundHeight>250,.97f)).Normalized();
  else if(form==1)clawStroke[i]=V(.66f,i==1?-1:1).Normalized();
  else if(form==2)clawStroke[i]=i==0?Vector2.Right:V(.33f,i==1?-1:1).Normalized();
  else clawStroke[i]=ClawReachAxis(clawHits[i],i);
 }
}
