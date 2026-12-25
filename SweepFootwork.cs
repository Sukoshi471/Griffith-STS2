namespace WhiteHawk;
public sealed partial class Motion {
 // The rising knee, front-facing hilt pass and braking step have their
 // own drawings. They share the command's existing clock, never a wait.
 PlateLoad turnRequest;
 Texture2D turnSheet;
 void ReadyTurn(){
  if(turnSheet==null&&turnRequest==null)turnRequest=new("sweep-turn.png");
 }
 public static int SweepStride(float lead,float after,bool running){
  if(after<0){
   if(lead<.12f)return 0;
   if(running&&lead<.39f)return 6;
   if(lead<.596f)return 1;
   return lead<.805f?2:7;
  }
  return after<.061f?3:after<.13f?4:after<.208f?5:8;
 }
 void DrawTurnCel(int frame){
  int col=frame==6?0:frame==7?1:2;
  int row=cutArmor?1:0;
  int left=col switch{0=>0,1=>512,_=>1006};
  int right=col switch{0=>512,1=>1006,_=>1536};
  var rect=new Rect2(left,512*row,right-left,512);
  var pin=col switch{
   0=>V(264,row==0?502:1012),
   1=>V(739,row==0?503:1014),
   _=>V(1100,row==0?501:1014)
  };
  float k=cutArmor?.891f:.808f;
  canvas.DrawTextureRectRegion(turnSheet,new Rect2(cutFoot+(rect.Position-pin)*k,rect.Size*k),rect);
  Noel.Draw(canvas,Noel.Turn+row*3+col,new Rect2(cutFoot+(rect.Position-pin)*k,rect.Size*k));
 }
 // Boot contact centres relative to the origin in each drawing. The low
 // stroke uses a separate scale and its own front knee. A toe on the way
 // up keeps a cast shadow but leaves no false heel print on the ground.
 public static Vector2 StrokeSoles(int frame,int low,bool armored){
  if(low>=0&&frame is 3 or 4){
   bool deep=frame==4||low==1;
   return (deep?V(-174,233):V(-213,220))*(armored?.818f:.748f);
  }
  var soles=frame switch{
   0=>V(-169,193),1=>V(-156,184),2=>V(-137,141),
   3=>V(-153,188),4=>V(-166,191),5=>V(-145,118),
   6=>V(-220,88),7=>V(-175,180),_=>V(-21,115)
  };
  return soles*(armored?.891f:.808f);
 }
 // Lock the leading boot through the compressed hips, grip passing the
 // chest and the blade contact. The heel rises *after* the blow.
 public static float FootLock(int frame,int low,bool armor){
  if(frame is 0 or 6)return 0;
  return StrokeSoles(3,low,armor).Y-StrokeSoles(frame,low,armor).Y;
 }
 void CastSoles(int frame,int low,float lift){
  var soles=StrokeSoles(frame,low,cutArmor);
  var p=cutFoot+V(0,lift);
  int k=cutArmor?34:28;
  float span=(soles.Y-soles.X)*.5f;
  float center=soles.X+span;
  Spot(center-9,span+71,15,.095f);
  Spot(center,span+39,10,.174f);
  float touch=1-Ease(lift/18);
  if(touch>0){
   Spot(soles.X,k,5,touch*(frame is 3 or 4 or 7?.22f:.46f));
   if(frame is not (6 or 8))Spot(soles.Y,k+4,5,touch*.5f);
  }
  canvas.DrawSetTransform(Vector2.Zero);
  void Spot(float x,float radius,float deep,float amount){
   canvas.DrawSetTransform(p+V(x,0),0,V(1,deep/radius));
   canvas.DrawCircle(Vector2.Zero,radius,Alpha(Colors.Black,amount));
  }
 }
 void PlantSweep(int frame,Vector2 step,Vector2 home,int low,float w,float t,out float lift){
  if(t<0){
   float cross=Ease((w-.095f)/.532f);
   lift=frame==6?6*Pulse(cross):0;
   float lane=cutBegin.X<0?17:5;
   step.X+=FootLock(frame,low,cutArmor);
   cutFoot=cutBegin.Lerp(step,cross)+V(0,lane*Pulse(cross)-lift);
  }else{
   float returning=Ease((t-.248f)/.264f);
   var held=step+V(FootLock(frame,low,cutArmor),0);
   lift=9*Pulse(returning);
   cutFoot=held.Lerp(home,returning)-V(0,lift);
  }
 }
}

