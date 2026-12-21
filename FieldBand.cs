namespace WhiteHawk;
public sealed partial class Motion {
 int fieldMask,knownForms;
 bool fieldArmor;
 float BandTempo=>1f; // shared motion clock already applies the selected speed
 public static float SupportSeconds(float seconds,bool fast)=>seconds*(fast?.8125f:1.3f);
 public static int FieldSlot(int mask,int id){
  if(id<0||id>=12||(mask&(1<<id))==0)return -1;
  return System.Numerics.BitOperations.PopCount((uint)(mask&((1<<id)-1)));
 }
 public static Vector2 FieldPosition(int slot)=>slot switch{
  0=>V(216,0),1=>V(-224,-5),2=>V(450,-9),_=>V(124,13)
 };
 // The flanks open out before the giants, without moving a single body
 // between seats when the other companions leave to attack.
 public static Vector2 RankOffset(int slot,int mask,int forms){
  if(slot<0||slot>2||(mask&0xf80)==0)return Vector2.Zero;
  bool giant=(mask&forms&0x780)!=0;
  return slot switch{
   0=>giant?V(5,0):V(14,0),
   1=>giant?V(-42,0):V(-13,0),
   _=>giant?V(106,0):V(42,0)
  };
 }
 static Vector2 BaselineShift(int slot,int fieldMask,int knownForms,bool fieldArmor,bool mounted){
  // In the fourth act the white horse occupies a much wider saddle than
  // the original infantry stance. Keep it clear of the leader's sword.
  if(mounted&&(fieldMask&0xf80)==0)
   return V(slot switch{0=>96,1=>-63,_=>73},0);
  if(fieldArmor&&(fieldMask&1)!=0){
   if(slot==0)return V(55,0);
   if(slot==2)return V(144,0);
  }
  if((fieldMask&1)!=0&&!fieldArmor&&(fieldMask&0xf80)==0)
   return V(slot==0?37:slot==2?51:0,0);
  return RankOffset(slot,fieldMask,knownForms);
 }
 Vector2 RankShift(int slot)=>StationFoot(slot)-FieldPosition(slot);
 Vector2 StationFoot(int slot)=>spacing.Fitted&&slot is >=0 and <=2?spacing.Foot(slot):
  FieldPosition(slot)+BaselineShift(slot,fieldMask,knownForms,fieldArmor,AtCouncil&&woundHeight>250);
 Vector2 BandHome(int id)=>StationFoot(FieldSlot(fieldMask,id));
 Vector2 BondRise(int slot){
  for(int id=0;id<12;id++){
   if(slot<0||FieldSlot(fieldMask,id)!=slot)continue;
   int pose=WaitingPose(id,(knownForms&(1<<id))!=0,fieldArmor);
   float h=ParkHeight(id,pose,slot);
   float visible=pose switch{26=>h*384/370,113=>h*252/370,45=>h*324/352,48=>h*370/352,66=>h*336/365,_=>h};
   return RankShift(slot)-V(0,visible+36-(slot==0?285:242));
  }
  return RankShift(slot);
 }
 Vector2 GutsHome()=>BandHome(0);
 public static int WaitingPose(int id,bool released,bool armor){
  if(id==0&&armor)return 113;
  if(id>=7&&released)return id switch{7=>66,8=>127,9=>129,10=>132,_=>135};
  return id switch{0=>26,1=>27,2=>30,3=>162,4=>36,5=>39,6=>42,7=>45,8=>48,9=>51,10=>54,11=>57,_=>-1};
 }
 // Body landmarks in the original art, calibrated to the white hawk's
 // 310-unit standing pose. A kneeling boy and a bent swordsman stay bent.
 public static float FieldHeight(int id)=>id switch{
  0=>339,1=>278,2=>275,3=>362,4=>296,5=>201,6=>292,
  7=>407,8=>412,9=>345,10=>315,11=>300,12=>550,_=>310
 };
 // Scale belongs to the actor. Never fit an axe, antlers or a sword into a seat.
 public static float ParkHeight(int id,int pose,int slot)=>pose switch{
  113=>FieldHeight(12),66=>518,127=>363,129=>421,132=>383,135=>366,_=>FieldHeight(id)
 };
 static float Approach(float u)=>Ease(u/.26f)*(1-Ease((u-.72f)/.28f));
 bool FieldActive(int id){
  if(id==7&&SiegeZoddActive)return true;
  if(SkirmishPartnerActive(id))return true;
  if(id==0&&(GutsPerforming||OwnGuts||EdgeReady&&(fieldArmor?wolfSheet:sweepSheet)!=null)||id==7&&ZoddPerforming)return true;
  if(id>=7&&reveals[id-7].Clip!=null&&clock>=reveals[id-7].Start)return true;
  bool Playing(Track tr)=>tr.Clip!=null&&tr.Id==id&&clock>=tr.Start;
  return Playing(chase)||Playing(left)||Playing(right)||Playing(rear);
 }
 // Each companion closes the exposed gap using their own stance, then
 // gives the lane back. Never move the anchors of an attack or a relay.
 public static float DawnBrace(float age,int slot){
  if(slot is <0 or >2||age<=0||age>=1.12f)return 0;
  float t=age-DawnGuardLatch(slot);
  return Ease((t+.19f)/.215f)*(1-Ease((age-.683f-.035f*slot)/.323f));
 }
 static float DawnStep(int slot,bool mounted)=>slot switch{0=>mounted?-19:-44,1=>31,_=>-34};
 public static int DawnGrip(int member,int rest,float weight){
  if(weight<.4f)return rest;
  return (member,rest) switch{(0,26)=>19,(1,27)=>28,(3,162)=>34,(4,36)=>37,_=>rest};
 }
 void CloseRanks(int id,int slot,ref int pose,ref Vector2 shift,ref float tilt){
  float age=(float)(clock-guardDawnAt);
  float weight=DawnBrace(age,slot);
  if(weight<=0||dead>=0||form!=0)return;
  bool front=slot==0;
  float t=age-DawnGuardLatch(slot);
  float brace=Pulse(t/.18f);
  float plant=Pulse((t+.171f)/.18f);
  shift+=V(DawnStep(slot,woundHeight>250)*weight-brace*4,(front?4:2)*weight-plant*6);
  tilt+=weight*(front?.037f:.027f)-.047f*brace;
  pose=DawnGrip(id,pose,weight);
 }
 void WaitingBand(float fall){
  Departing();
  if(form>=3||fieldMask==0||fall>=1)return;
  for(int id=11;id>=0;id--){
   int slot=FieldSlot(fieldMask,id);
   if(slot<0||slot>=3||FieldActive(id))continue;
   if(fall==0&&EchoActor(id))continue;
   if(fall==0&&ClearSwordLane(id,slot,.96f))continue;
   bool beast=(knownForms&(1<<id))!=0;
   float renew=RenewAge(id);
   var (pose,nod,shift)=RenewPose(id,beast,fieldArmor,renew);
   var foot=StationFoot(slot);
   float opacity=(1-fall)*.96f;
   float h=ParkHeight(id,pose,slot);
   float breath=MathF.Sin((float)clock*2.65f+id*2.31f);
   // Feet stay planted; a tiny shift in weight follows the actor's breathing.
   float tilt=.008f*breath+nod;
   if(clock-guardDawnAt<1.12)CloseRanks(id,slot,ref pose,ref shift,ref tilt);
   LookBack(slot,ref tilt,ref shift);
   if(BraceForDoom(id,slot,opacity))continue;
   if(lineBusy&&OrderFollower(id,slot,ref pose,ref shift,ref tilt,opacity))continue;
   if(DressRank(id,slot,ref pose,ref shift,ref tilt,opacity))continue;
   if(ReliefRank(id,slot,ref shift,ref tilt,opacity))continue;
   if(WatchRidge(id,slot,ref pose,ref shift,ref tilt,opacity))continue;
   if(fall==0)InsideStep(slot,ref shift,ref tilt);
   h=ParkHeight(id,pose,slot);
   // Give the returning foil a little room. No step or swing is inferred
   // from card order. Only a confirmed pursuit can leave the station.
   if(id==0&&pose==26&&!fieldArmor&&fall==0&&main.Clip!=null&&main.Style?.Key==0&&SteelBound&&steelRecorded>0){
    float give=Pulse((float)(clock-steelAt[0])/.184f);
    tilt-=.058f*give;
    shift.X-=9*give;
   }
   foot+=shift;
   GroundInk(V(foot.X,StationFoot(slot).Y),pose,h,opacity,id==7&&beast,Math.Max(0,-shift.Y));
   canvas.DrawSetTransform(foot,tilt);
   if(id==7&&beast)canvas.DrawSetTransform(foot,tilt,V(-1,1));
   Draw(pose,Vector2.Zero,h,opacity,false);
   canvas.DrawSetTransform(Vector2.Zero);
   if(renew>0&&renew<.46f&&dead<0)RenewDust(id,foot,renew);
  }
 }
}
