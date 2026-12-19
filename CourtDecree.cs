namespace WhiteHawk;
public sealed partial class Motion {
 // The relic is the single source of truth even when the rift is
 // consumed by a card whose attack never acquires a valid target.
 WeakReference<CrimsonEgg> mirrorOwner;
 PlateLoad decreeRequest;
 Texture2D decreeSheet;
 bool handRaised;
 double handChanged=-80;
 void OpenDecree(){
  decreeRequest??=new("decree.png");
 }
 void DropDecree(){
  PlateLoad.Discard(ref decreeRequest);decreeSheet=null;mirrorOwner=null;
  handRaised=false;handChanged=-80;
 }
 void ReadHand(){
  bool value=threads<0&&visitor==3&&mirrorOwner!=null&&
    mirrorOwner.TryGetTarget(out var owner)&&owner.Mirrors;
  if(handRaised==value)return;
  handRaised=value;handChanged=clock;next=0;
  canvas.QueueRedraw();
  HillTrace($"palm={value} visitor={visitor} threads={threads}");
 }
 float HandAge=>(float)(clock-handChanged);
 // Keep the planted hand on the crest as long as the rule is live.
 // Only the attack command can invert the slope completely.
 float MirrorTension=>handRaised?Ramp(HandAge,.052f,.283f):
   visitor==3&&threads<0?1-Ramp(HandAge,0,.152f):0;
 // Make a visible passage for the hand before the decree. The three
 // witnesses hold or yield their own footing. Only the floating figure
 // can rise. The incoming turn releases that passage without a snap.
 public static float GiveTheHand(int who,int previous,float elapsed,float rise){
  float gain=who==3?Ramp(elapsed,0,.29f):previous==3?1-Ramp(elapsed,0,.37f):0;
  return Math.Max(gain,Hold(rise,.053f,.29f,.737f,1.038f));
 }
 // The row is already under load. Invert individual hilts in order, only
 // after the command has selected its real target. Release in reverse.
 public static float BuckleRow(float age,float depth){
  float d=Math.Clamp(depth,0,1);
  return Hold(age,.078f*d,.082f+.085f*d,.225f+.11f*(1-d),.453f+.114f*(1-d));
 }
 // Each pose registers the actual lens centre or the base of the index
 // finger. Anchor the cowl on the nape to keep the inquisitive head small.
 static readonly CouncilGripPose[] decrees=[
  new(new(112,1,353,419),new(258,398),new(149,344),.349f),
  new(new(547,76,454,317),new(726,380),new(585,289),.378f),
  new(new(1080,2,388,414),new(1288,404),new(1259,308),.376f),
  new(new(0,438,501,552),new(254,975),new(83,745),.678f),
  new(new(517,438,476,552),new(764,975),new(613,520),.684f),
  new(new(1007,438,527,552),new(1310,975),new(1076,636),.689f)
 ];
 // Eyes stay turned away while hidden. Face the player once and
 // only then dive across the ridge towards the intended witness.
 public static int Listener(int owner,float entry,float turn,float swing,float recoil){
  if(recoil>.37f)return 0;
  if(swing>=0)return swing<.14f?0:swing<.32f?2:1;
  if(entry<1.65f)return 0;
  if(owner==0)return turn<.113f?2:1;
  return owner<0&&entry<4?2:0;
 }
 public static int Arbiter(bool armed,float age,float redirect,float rise,float strike,bool doom){
  if(redirect<.218f&&strike<0)return 5;
  if(strike>=0){
   if(doom)return strike<.315f?4:5;
   return strike<.226f?4:strike<.669f?5:3;
  }
  if(rise<.16f)return 3;
  if(rise<.287f)return -1;
  if(rise<.825f)return 4;
  if(rise<1.01f)return 5;
  if(armed)return age<.087f?-1:4;
  if(age<.17f)return 5;
  return -1;
 }
 int CurrentDecree(int id,float t,float swing,float recoil){
  if(decreeSheet==null)return -1;
  if(id==0)return Listener(visitor,t,TurnTime,swing,recoil);
  if(id!=3)return -1;
  if(recoil>.43f)return -1;
  if(t<1.047f)return -1;
  if(t<1.398f)return 3;
  if(swing<0&&IsDoom&&AfterDoom<.89f)return 5;
  // Returning to neutral after a suspended judgement never fires a hit.
  return Arbiter(handRaised,HandAge,Redirection,RiseTime,swing,IsDoom);
 }
 void DrawDecree(int member,int pose,Vector2 foot,float tilt,Color shade){
  var d=decrees[pose];
  var local=(d.Region.Position-d.Sole)*d.Scale;
  canvas.DrawSetTransform(foot,tilt);
  canvas.DrawTextureRectRegion(decreeSheet,new Rect2(local,d.Region.Size*d.Scale),d.Region,shade);
  canvas.DrawSetTransform(Vector2.Zero);
  courtPins[member]=foot+((d.Hand-d.Sole)*d.Scale).Rotated(tilt);
 }
}

