namespace WhiteHawk;
public sealed partial class Motion {
 // The empty seat acts only on the terminal command. Do not play the
 // impact on turn four alone: execution can be cancelled before a result.
 int printedBrace=-1;
 PlateLoad ceilingRequest;
 Texture2D ceilingSheet;
 void ReadyBrace(){
  if((fieldMask&3)!=0&&ceilingSheet==null&&ceilingRequest==null)
   ceilingRequest=new("skybrace.png");
  if((fieldMask&28)!=0&&laneSheet==null&&laneRequest==null)laneRequest=new("give-way.png");
  if((fieldMask&96)!=0&&rearSheet==null&&rearRequest==null)rearRequest=new("give-way-rear.png");
 }
 bool UnderStone=>AtCouncil&&pressure.IsDoom&&pressure.AfterDoom<1.42f;
 public static int BraceStep(float cast,int slot,bool inFlight,bool landed,float contact,bool gone){
  if(slot<0||slot>=3||cast<0||cast>=1.42f)return -1;
  if(landed){
   if(gone||contact<.229f)return 2;
   if(contact<.383f)return 1;
   if(contact<.584f)return 0;
   return -1;
  }
  if(gone)return -1;
  // A nullified command lowers the blades without dropping to a knee.
  if(!inFlight&&cast>.65f)return cast<.792f?0:-1;
  float anticipate=cast-slot*.034f;
  if(anticipate<.018f)return -1;
  if(anticipate<.178f)return 0;
  return 1;
 }
 int PressurePose(int slot)=>UnderStone?BraceStep(pressure.AfterDoom,slot,
    pressure.enemyAccepting,pressure.enemyMove==3&&pressure.enemyCount>0,pressure.AfterClash,dead>=0):-1;
 // Bind the forward boot rather than the chest, which drops by a full head.
 // Around the centre of the hoofprints this leaves room for the reins.
 static readonly Vector2[] bracePins=[
  new(216,406),new(634,406),new(1039,406),
  new(201,823),new(632,823),new(1039,823),
  new(229,1241),new(642,1241),new(1052,1241)];
 bool BraceForDoom(int id,int slot,float opacity){
  if(!UnderStone||id>6)return false;
  int key=PressurePose(slot);
  if(key<0)return false;
  if(slot==0&&clawTrace&&key!=printedBrace){
   HillTrace($"brace key={key} contact={pressure.enemyCount} dead={dead>=0}");
   printedBrace=key;
  }
  var foot=StationFoot(slot);
  if(id>1){
   // Go down on one knee as the stone nears. On release, use the
   // opposite foot to stand. Never create a missing survivor.
   int crouch=key==0?(pressure.enemyCount==0?0:2):1;
   if(id==5&&pressure.enemyCount==0)return Respond(id,slot,1,Vector2.Zero,0,opacity);
   var rest=WaitingPose(id,false,false);
   return DrawLowered(id,crouch,rest,foot,opacity,0);
  }
  if(ceilingSheet==null)return false;
  int row=id==1?2:fieldArmor?1:0;
  var region=new Rect2(key*418,row*418,418,418);
  float k=row switch{0=>.915f,1=>1.036f,_=>.791f};
  var pin=bracePins[3*row+key];
  var pose=WaitingPose(id,false,fieldArmor);
  GroundInk(foot,pose,ParkHeight(id,pose,slot),opacity);
  canvas.DrawTextureRectRegion(ceilingSheet,new Rect2(foot+(region.Position-pin)*k,region.Size*k),
    region,Alpha(Colors.White,opacity));
  return true;
 }
}
