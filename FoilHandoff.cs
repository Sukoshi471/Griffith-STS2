namespace WhiteHawk;
public sealed partial class Motion {
 Creature foilOwner;
 bool foilLocked;
 int foilSerial;
 Vector2 foilLaunch;
 public static bool FoilExpired(int stage,float age,bool holding)=>stage==3?age>1.6f:stage is 1 or 2&&!holding&&age>45;
 public static float FoilRecovery(float sinceHit,float sinceEnd){
  float carry=Math.Clamp((sinceHit-Math.Max(0,sinceEnd)-.07f)/.42f,0,.31f);
  return Math.Clamp(carry+Math.Max(0,sinceEnd)/.28f,0,1);
 }
 public static float FoilTransfer(float u,float first){
  float start=Math.Min(.19f,first*.62f);
  return Ease((u-start)/Math.Max(.001f,first-start));
 }
 public static Vector2 FoilHome(Vector2 start,float u)=>start.Lerp(Vector2.Zero,Ease((u-.19f)/.66f))-V(0,21*Pulse(u));
 // Only the part of a completed return still ahead of a newly accepted card
 // can be tightened. Never seek past a contact, skip a pose or move the clock.
 const float ReturnLength=.28f;
 double nextOrderAt=-90;
 public static float QueuedReturn(float age,float joined){
  if(joined<0||joined>=ReturnLength||age<=joined)return age;
  return Math.Min(ReturnLength,age+(age-joined)*.39f);
 }
 public static float QueuedReturnEnd(float joined)=>joined<0||joined>=ReturnLength?
  ReturnLength:joined+(ReturnLength-joined)/1.39f;
 float QueuedAt=>Silver&&nextOrderAt>=talonEnd?(float)(nextOrderAt-talonEnd):-1;
 // At most the immediately preceding drawing can supply the next foot.
 // The input preview, a turn spent at rest or another sword invalidates it.
 int joinedSteel=-1,drawnSteel=-1;
 ulong drawnSteelFrame;
 Vector2 drawnSteelFoot;
 void StoreSteelFoot(Vector2 p){
  if(!Silver||!SteelBound||steelRecorded<=0)return;
  drawnSteelFrame=Engine.GetProcessFrames();drawnSteel=steelSerial;drawnSteelFoot=p;
 }
 public static bool FoilJoined(int current,int joined,int drawn,ulong elapsed)=>
  current>=0&&current==joined&&current==drawn&&elapsed<=1;
 public static Vector2 FoilWithdraw(Vector2 start,float age,float span){
  float t=Math.Clamp((age-.055f)/Math.Max(.025f,span-.055f),0,1);
  return start*(1-Ease(t))-V(0,13*Pulse(t));
 }
 public static Vector2 FoilAdvance(Vector2 from,Vector2 to,float phase,bool linked){
  float u=Math.Clamp(phase,0,1);
  if(u<=0)return from;
  if(u>=1)return to;
  // Only 3-5 pictures may fit an immediate follow-up. Give each of
  // them travel; the stand-alone version retains its weight shift.
  float drive=linked?u*(1.34f-.34f*u):Ease((u-.19f)/.81f);
  return from.Lerp(to,drive)-V(linked?0:16*Pulse(u/.43f),11*Pulse(u));
 }
 public static bool FoilCrossing(float x,float front)=>front>0&&x<front-12;
 // Never play the low walking guard between two high parries on long
 // returns. The forward shoulder clears the front rank at the old mark.
 public static int WingLift(int pose,float age,float x,float front)=>
  x<=42||age<.091f?pose:FoilCrossing(x,front)?13:10;
 // On the way back raise the cup after the point has cleared the opponent.
 // Pivot the original full-length blade, not a second stroke or a flash.
 public static Vector2 WingReturnPoint(int pose,float height,float age){
  var cup=RapierRoot(pose);
  var ready=ClawReadyPoint(pose,height,1)-cup;
  var slope=Mathf.Lerp(-.34f,ready.Angle(),Ease((age-.084f)/.062f));
  return cup+Vector2.Right.Rotated(slope)*ready.Length();
 }
 float FoilFront=>fieldMask==0?0:Flight.Count(fieldMask)>2?Math.Max(StationFoot(0).X,StationFoot(2).X):StationFoot(0).X;
 void JoinRecovery(){
  joinedSteel=Silver&&SteelBound&&main.Style!=null&&main.Clip!=null&&steelRecorded>0?steelSerial:-1;
  if(Silver&&!talonPlaying&&talonBeat>0&&clock>=talonEnd&&clock-talonEnd<ReturnLength&&nextOrderAt<talonEnd)
   nextOrderAt=clock;
 }
 float ReturnPhase{
  get{
   if(talonPlaying)return FoilRecovery((float)(clock-lastBeat),-1);
   float t=QueuedReturn((float)(clock-talonEnd),QueuedAt);
   return FoilRecovery((float)(talonEnd-lastBeat)+t,t);
  }
 }
 Vector2 ReturningFoot(){
  if(!Silver)return Vector2.Zero;
  if(talonBeat>0&&clock-talonEnd<.28)return FoilHome(ClawReachFoot(talonPoint,talonBeat-1),ReturnPhase);
  if(!talonLinked||!FoilJoined(steelSerial,joinedSteel,drawnSteel,Engine.GetProcessFrames()-drawnSteelFrame))
   return Vector2.Zero;
  joinedSteel=-1;
  return drawnSteelFoot;
 }
 void DropFoil(){
  intent=0;intentAt=-30;lockTarget=null;previewEgg=null;foilOwner=null;
  clawSeen=false;clawReleaseAt=-40;next=0;
 }
}
