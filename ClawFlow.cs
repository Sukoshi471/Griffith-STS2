namespace WhiteHawk;
public sealed partial class Motion {
 int ClawLook=>wounded!=null?(woundHeight>250?4:3):form;
 double clawReleaseAt=-40,clawEchoAt=-40;
 Vector2 clawLastPoint,clawEchoPoint;
 float clawLastAge,clawLastAlpha;
 int clawLastCount,clawSightLook,clawSource,clawEchoSource,clawEchoLook;
 bool clawSeen,clawEchoMetal;
 public static int ClawVanguard(bool dark,bool armored)=>dark?7:armored?12:0;
 public static float ClawFade(float age,float released)=>Ease(age/.055f)*(1-Ease(released/.134f));
 public static bool OwnsClaw(int blade,int stage)=>blade==31&&stage==3;
 public static bool ClawEcho(int segment,int count)=>segment==2&&count==3;
 bool ClawMoving=>clock-clawReleaseAt<.14||clock-clawEchoAt<.34;
 void LoseClaw(){
  if(clawSeen){clawReleaseAt=clock;clawSeen=false;}
 }
 void ClawBackdrop(){
  if(form>=3||dead>=0)return;
  float t=(float)(clock-clawEchoAt);
  if(t>=0&&t<.34f)ClawLink(clawEchoPoint,clawEchoLook,t,clawEchoSource,clawEchoMetal);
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
 void CaptureClaw(int index){
  if(!ClawEcho(index,talonCount))return;
  clawEchoAt=clock;clawEchoSource=clawSource;
  clawEchoPoint=talonPoint+V(0,HitLevel(index));
  clawEchoLook=ClawLook;clawEchoMetal=talonMetal;
 }
}
