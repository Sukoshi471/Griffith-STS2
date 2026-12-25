namespace WhiteHawk;

public sealed partial class Motion {
 // A single step to clear the sword lane. This pose belongs to a waiting
 // companion only. Their actual action, aid, death or departure takes priority.
 PlateLoad laneRequest,rearRequest;
 Texture2D laneSheet,rearSheet;
 void LoadLane(int mask){
  if((mask&1)==0||System.Numerics.BitOperations.PopCount((uint)mask)!=3)return;
  if((mask&96)!=0){
   if(rearSheet==null&&rearRequest==null)rearRequest=new("give-way-rear.png");
  }else if((mask&28)!=0&&laneSheet==null&&laneRequest==null)laneRequest=new("give-way.png");
 }
 void ClearLane(){
  PlateLoad.Discard(ref ceilingRequest);ceilingSheet=null;
  PlateLoad.Discard(ref laneRequest);laneSheet=null;
  PlateLoad.Discard(ref rearRequest);rearSheet=null;
 }
 void StepLane(){
  if(PlateLoad.Commit(ref ceilingRequest,ref ceilingSheet))return;
  if(!PlateLoad.Commit(ref laneRequest,ref laneSheet))PlateLoad.Commit(ref rearRequest,ref rearSheet);
 }
 public static int YieldPose(float approach,float after){
  if(after<0)return approach<.085f?-1:approach<.59f?0:1;
  return after<.161f?1:after<.398f?2:-1;
 }
 static readonly int[] guardSoles=[413,823,1223,487,994];
 // Front foot at each cel. Use the leading foot as a pivot on the
 // weight-bearing pose so the fingertips land on the ground with it.
 static readonly int[] guardToe=[291,704,1099,255,703,1115,272,701,1118,335,833,1359,338,852,1394];
 // Wait for the striker to take the inner lane before opening it back
 // up. Reserve the actual inside neighbour's reach even with swapped seats.
 static float ClearInterval(float lead,float after)=>after<0?Ease((lead-.075f)/.645f):1-Ease((after-.15f)/.266f);
 // The feet under the crouch must leave space for both the inner guard
 // and the hem sweeping behind the striker. Use the same heel displacement
 // here as on the inner actor, so neither offset is counted twice.
 const float InnerHeel=72;
 public static float LaneRest(float neighbour,bool mounted)=>
  Math.Max(mounted?287:184,neighbour-(neighbour>0?InnerHeel:0)+95);
 void InsideStep(int slot,ref Vector2 shift,ref float tilt){
  if(slot!=1||StationFoot(slot).X<=0||!OwnGuts||holdAdvance||main.Style?.Key!=32)return;
  float retreat=ClearInterval(AttackWind,WindTime);
  shift-=V(InnerHeel*retreat,6*Pulse(retreat));
  tilt-=.055f*retreat;
 }
 bool ClearSwordLane(int id,int slot,float opacity){
  if(slot!=2||id is <2 or >6||!OwnGuts||main.Style?.Key!=32)return false;
  float seconds=WindTime,lead=AttackWind;
  int cel=YieldPose(lead,seconds);
  if(cel<0)return false;
  var anchor=StationFoot(slot);
  // Step across the opening left by Guts. A reflected cut never
  // vacates that place: in that case only duck, without crossing him.
  float step=ClearInterval(lead,seconds);
  float room=LaneRest(StationFoot(1).X,AtCouncil&&woundHeight>250);
  if(cutArmor&&StationFoot(1).X<0&&!AtCouncil)room-=17;
  float distance=holdAdvance?17:Math.Max(0,anchor.X-room);
  float lift=holdAdvance?0:Pulse(step)*(seconds<0?26:15);
  var sole=anchor-V(distance*step,(holdAdvance?0:17)*step);
  return DrawLowered(id,cel,WaitingPose(id,false,false),sole,opacity,lift);
 }
 bool DrawLowered(int id,int cel,int pose,Vector2 sole,float opacity,float lift){
  int row=id-2;
  var sheet=row>2?rearSheet:laneSheet;
  if(sheet==null)return false;
  float h=FieldHeight(id);
  GroundInk(sole,pose,h,opacity,false,lift);
  sole.Y-=lift;
  var tile=row<3?new Rect2(cel*418,row*418,418,418):new Rect2(cel*512,(row-3)*512,512,512);
  float s=row switch{0=>.627f,1=>.661f,2=>.616f,3=>.432f,_=>.485f};
  var toe=V(guardToe[row*3+cel],guardSoles[row]);
  float x=row switch{0=>76,3=>55,_=>37};
  canvas.DrawTextureRectRegion(sheet,new Rect2(sole+V(x,0)+(tile.Position-toe)*s,tile.Size*s),tile,Alpha(Colors.White,opacity));
  Noel.Draw(canvas,Noel.Yield+row*3+cel,new Rect2(sole+V(x,0)+(tile.Position-toe)*s,tile.Size*s),opacity);
  return true;
 }
}

