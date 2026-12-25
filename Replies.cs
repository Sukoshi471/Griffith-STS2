namespace WhiteHawk;

public sealed partial class Motion {
 // A coat of mail is not a sword stroke. Resting actors can glance back,
 // brace on two feet or bring a weapon to attention without drawing a hit.
 readonly PlateLoad[] replyLoad=new PlateLoad[5];
 readonly Texture2D[] replySheet=new Texture2D[5];
 static readonly string[] replyNames=["reply-a.png","reply-b.png","reply-c.png","reply-d.png","reply-e.png"];
 static readonly int[] replyTop=[0,415,836,0,431,834,0,417,823,0,434,774,0,372,803];
 static readonly int[] replySoles=[410,829,1250,425,830,1251,411,819,1250,423,764,1240,352,784,1228];
 static readonly int[] replyPins=[
  193,576,984,204,607,999,218,614,1038, // foot midpoint minus the resting seat offset
  223,634,1050,184,603,1042,216,617,1041,
  200,600,1040,241,651,1075,177,592,1000,
  205,632,1038,221,622,1032,183,584,995,
  255,674,1093,219,632,1050,232,655,1060
 ];
 // Keep a constant size for a group of three drawings. Ducking must not
 // enlarge the actor. Use the reference standing height, not weapon length.
 static readonly float[] replyNominal=[403,405,406,406,395,409,430,386,397,417,319,416,319,402,397];
 public static int ReplyRow(int id,bool beast)=>id switch{
  <1 or >11=>-1,7 or 8 or 9 or 10 when beast=>id+4,
  11 when beast=>-1,_=>id-1
 };
 void ReadyReplies(int mask,int forms){
  for(int id=1;id<12;id++){
   if((mask&(1<<id))==0)continue;
   int row=ReplyRow(id,(forms&(1<<id))!=0);
   if(row<0)continue;
   int k=row/3;
   if(replySheet[k]==null&&replyLoad[k]==null)replyLoad[k]=new(replyNames[k]);
  }
 }
 void CloseReplies(){
  for(int i=0;i<replyLoad.Length;i++)PlateLoad.Discard(ref replyLoad[i]);
  Array.Clear(replySheet);
 }
 void StepReplies(){
  for(int k=0;k<replyLoad.Length;k++)
   if(PlateLoad.Commit(ref replyLoad[k],ref replySheet[k]))break;
 }
 bool Respond(int id,int slot,int f,Vector2 shift,float tilt,float a,bool guard=false){
  bool beast=(knownForms&(1<<id))!=0;
  int row=ReplyRow(id,beast);
  if(f is <0 or >2||row<0&&!(id==11&&beast))return false;
  int pose=WaitingPose(id,beast,fieldArmor);
  float height=ParkHeight(id,pose,slot);
  var home=StationFoot(slot);
  var foot=home+shift;
  if(id==5){
   // Keep Rickert kneeling at his anvil when he acknowledges the order.
   // The hammer, not the child's height, changes the crop on the upstroke.
   int tool=f==0?39:f==1?41:40;
   float scale=height/Frames.Regions[39].Size.Y;
   GroundInk(home,39,height,a);
   Draw(tool,home,Frames.Regions[tool].Size.Y*scale,a,false);return true;
  }
  if(id==7&&beast&&guard&&f==2&&replySheet[row/3]!=null){
   // The call opens the chest. Guard folds both arms across it, with
   // the same midpoint between planted feet as the crouched rest pose.
   f=1;
  }else if(id==7&&beast&&f!=0){
   // Brace through the fists and shoulder. Reuse the beast's own
   // crouch/extension so the horns and resting paws stay in register.
   GroundInk(home,pose,height,a,true);
   Draw(f==1?66:67,foot,height,a,false,true);return true;
  }
  if(id==11&&beast){
   // Night shroud curls inward, the face rises. Keep the cloth anchored.
   GroundInk(home,pose,height,a);
   Draw(f==1?136:135,foot,height,a,false);return true;
  }
  var sheet=replySheet[row/3];
  if(sheet==null)return false;
  int top=replyTop[row],bottom=row%3==2?1254:replyTop[row+1];
  var crop=new Rect2(418*f,top,418,bottom-top);
  var pin=V(replyPins[3*row+f],replySoles[row]);
  float k=height/replyNominal[row];
  GroundInk(V(foot.X,home.Y),pose,height,a,id==7&&beast,Math.Max(0,-shift.Y));
  canvas.DrawSetTransform(foot,tilt);
  canvas.DrawTextureRectRegion(sheet,new Rect2((crop.Position-pin)*k,crop.Size*k),crop,Alpha(Colors.White,a));
  Noel.Draw(canvas,Noel.Reply+row*3+f,new Rect2((crop.Position-pin)*k,crop.Size*k),a);
  canvas.DrawSetTransform(Vector2.Zero);
  return true;
 }
 static int ReplyPose(OrderBeat beat,bool calls,float t)=>beat switch{
  OrderBeat.Call when calls=>t<.19f?1:t<.535f?0:2,
  OrderBeat.Call=>t<.206f?0:2,
  OrderBeat.Answer=>0,
  OrderBeat.Set=>t<.223f?0:t<.643f?1:2,
  OrderBeat.Plant=>t<.099f?1:2,
  OrderBeat.Shuffle=>1,
  OrderBeat.Block=>2,
  _=>-1
 };
}
