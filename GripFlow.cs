namespace WhiteHawk;
public sealed partial class Motion {
 float gripOrigin,heavyFrom,latchFrom;
 double sightLost=-60;
 Vector2 sightPosition;
 int sightKey,sightCuts;
 bool sightLive,gripLocked;
 Creature gripOwner;
 bool ZoddChasing=>chase.Clip!=null&&chase.Id==7&&clock>=chase.Start||reveals[0].Clip!=null;
 bool GripFree=>!ArmorLatch&&!HeavyDrawing&&(handKey==14?!ZoddChasing:!GutsChasing);
 bool GripBody=>HeavyHandVisible&&GripFree;
 float GripAge=>(float)(clock-handTime)*BandTempo;
 public static float GripBlend(int key,int stage,float from,float age){
  float duration=stage==0?.16f:key==76?.19f:key==14?.14f:.18f;
  return Mathf.Lerp(from,stage==0?0:1,Ease(age/duration));
 }
 float GripAmount=>GripBlend(handKey,handStage,gripOrigin,GripAge);
 Vector2 GripHome(int id,float from){
  if(FieldSlot(fieldMask,id)>=0)return BandHome(id);
  var edge=canvas.GetGlobalTransformWithCanvas().AffineInverse()*Vector2.Zero;
  return V(Math.Clamp(edge.X-180,-640,-275),13).Lerp(BandHome(id),Ease(from));
 }
 public static int GripPose(int key,bool armor,bool beast,bool locked,float amount){
  if(amount<.16f)return WaitingPose(key==14?7:0,beast,armor);
  if(key==14)return locked&&amount>.52f?61:60;
  if(key==76)return amount<.57f?109:110;
  return (armor?90:0)+(locked&&amount>.54f?20:19);
 }
 void LoseGripSight(){
  if(sightLive)sightLost=clock;
  sightLive=false;
 }
 void SetGrip(Creature actor,int key,int stage,Creature target){
  if(form>=3||dead>=0)return;
  bool same=handKey==key&&HeavyHandVisible;
  if(stage is 0 or 3&&(!same||handStage==0))return;
  if(stage!=2)LoseGripSight();
  if(stage!=0)gripLocked=stage>=2;
  bool start=!same||handStage==0;
  gripOrigin=same?GripAmount:0;
  if(start||stage!=1)GripAudio(key,stage);
  handKey=key;handStage=stage;handTime=clock;handTarget=target;
  gripOwner=stage==0?null:actor;
  next=0;canvas.QueueRedraw();
 }
 float TakeGrip(bool retract){
  float value=GripBody?GripAmount:0;
  gripOrigin=value;handStage=0;handTarget=null;gripOwner=null;
  handTime=retract?clock:-60;
  LoseGripSight();
  return value;
 }
 void DrawGrip(){
  if(handStage!=0&&(clock-handTime>(handStage==3?1.6:45))&&
    (handStage==3||!TalonInput.Holding(gripOwner,handKey)))TakeGrip(true);
  if(GripBody){
   int id=handKey==14?7:0;
   float mix=GripAmount;
   bool beast=id==7&&(knownForms&128)!=0;
   bool seated=FieldSlot(fieldMask,id)>=0;
   int pose=GripPose(handKey,fieldArmor,beast,gripLocked,mix);
   var foot=GripHome(id,mix)+V((id==7?39:36)*mix,0);
   float h=Mathf.Lerp(ParkHeight(id,WaitingPose(id,beast,fieldArmor),FieldSlot(fieldMask,id)),handKey==76?323:315,mix);
   Draw(pose,foot,h,seated?.91f+.09f*mix:mix,true,pose==66);
  }
  if(handStage==2&&Point(handTarget,out var point)){
   sightKey=handKey;sightLive=true;sightPosition=point;
   if(handKey==58)hundredX.Refresh();
   sightCuts=handKey==58?hundredX.Total:1;
   GripSight(handKey,point,GripAge,1,sightCuts);
  }else{
   LoseGripSight();
   float elapsed=(float)(clock-sightLost)*BandTempo;
   if(elapsed<.115f)GripSight(sightKey,sightPosition,.16f+elapsed,1-Ease(elapsed/.115f),sightCuts);
  }
 }
}
