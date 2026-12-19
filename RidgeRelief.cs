namespace WhiteHawk;
public sealed partial class Motion {
 int reliefId=-1;
 bool reliefReady;
 double reliefAt=-80;
 float AidTime=>(float)(clock-reliefAt);
 bool ReceivingAid=>reliefId>0&&AtCouncil&&pressure.threads>0&&!pressure.releasedHill&&
  dead<0&&!ending&&AidTime<(reliefReady?.972f:.514f)&&(fieldMask&(1<<reliefId))!=0;

 internal static void HoldTheLine(Creature owner,int member,bool eligible)=>Try(owner,m=>{
  if(!m.AtCouncil||member is <1 or >6||(m.fieldMask&(1<<member))==0)return;
  m.reliefId=member;m.reliefAt=m.clock;m.reliefReady=eligible;m.next=0;
  // Choosing an ally is not a rally, a hit, a draw or a new target.
  // Any card-specific feedback remains owned by the real card command.
  HillTrace($"assist member={member} ready={eligible} team={m.fieldMask}");
 });

 // A hand reaching for an empty pouch stops there. When there are no
 // traps or recoverable cards, the party does not advance behind it.
 public static int AidFrame(int member,bool eligible,float t){
  if(!eligible)return t<.173f?0:t<.334f?1:0;
  return member switch{
   1=>t<.131f?0:t<.691f?1:2,
   2=>t<.193f?0:t<.538f?1:0,
   3=>t<.18f?0:t<.488f?1:2,
   4=>t<.435f?0:t<.72f?1:0,
   5=>t<.28f?0:t<.536f?1:2,
   6=>t<.258f?1:t<.582f?0:2,
   _=>-1
  };
 }
 bool ReliefRank(int id,int slot,ref Vector2 shift,ref float tilt,float opacity){
  if(!ReceivingAid)return false;
  float t=AidTime;
  if(id!=reliefId){
   if(reliefReady){
    float wave=Hold(t,.06f+.047f*slot,.32f,.547f,.905f);
    tilt+=.018f*wave;
    shift.X+=6*wave;
   }
   return false;
  }
  float set=reliefReady?Hold(t,0,.225f,.633f,.948f):Hold(t,0,.15f,.29f,.493f);
  int f=AidFrame(id,reliefReady,t);
  float reach=reliefReady?id switch{1=>42,3=>24,2=>9,_=>-13}:0;
  float toward=StationFoot(slot).X<0?1:-1;
  if(id==1||id==3)reach*=toward;
  // Take one short step from the actual seat. A signal never passes
  // through a neighbour or spawns the same person under the horse.
  shift+=V(reach*set,-Math.Abs(reach)*.116f*Pulse(t/.224f));
  tilt+=set*(id is 1 or 3?.026f:-.017f);
  return Respond(id,slot,f,shift,tilt,opacity);
 }
 bool WatchRidge(int id,int slot,ref int pose,ref Vector2 shift,ref float tilt,float opacity){
  if(!AtCouncil||dead>=0||ending)return false;
  float t=pressure.OpeningTime;
  if(t>2.93f)return false;
  float close=Hold(t,1.87f,2.29f,2.53f,2.92f);
  float watch=Hold(t,slot==0?.39f:.61f,.94f+.08f*slot,2.24f,2.9f);
  if(watch<=0&&close<=0)return false;
  tilt+=.038f*Pulse((t-.38f-slot*.09f)/.49f)-.023f*watch;
  shift+=V((slot==1?1:-1)*close*(slot==2?26:19),-5*Pulse((t-1.87f)/.42f));
  if(watch<.115f&&close<.1f)return false;
  if(id!=0){
   int f=t<1.03f+.107f*slot?1:t<2.05f?2:0;
   return Respond(id,slot,f,shift,tilt,opacity);
  }
  if((fieldArmor?ironSheet:captainSheet)==null){
   pose=DawnGrip(id,pose,watch);
   return false;
  }
  var foot=StationFoot(slot)+shift;
  int frame=t<.927f?3:t<1.467f?4:t<2.073f?0:3;
  GroundInk(V(foot.X,StationFoot(slot).Y),pose,ParkHeight(id,pose,slot),opacity);
  DrawOrder(true,frame,foot,tilt,opacity);
  return true;
 }
}
