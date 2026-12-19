namespace WhiteHawk;
public sealed partial class Motion {
 Texture2D farKeep;
 int partingId=-1;
 double farewellAt=-50,offerAt=-50,closingAt=-50;
 Vector2 partingFoot,markedFoot;
 bool partingArmor;
 float LeaveAge=>(float)(clock-farewellAt);
 bool Leaving=>partingId>=0&&LeaveAge<.8f;
 public static void OfferedView(Creature actor,int id)=>Try(actor,m=>{
  if(m.form!=5||m.visitor!=0||m.marked!=id||id<0)return;
  m.markedFoot=m.WitnessFoot(id);m.offerAt=m.clock;m.closingAt=-50;
  if(!CourtProof)m.farKeep??=Art.Tex("keep");
  HillTrace($"offer member={id}");
 });
 public static void LoseView(Creature actor)=>Try(actor,m=>{
  if(m.form!=5||m.visitor!=0||m.closingAt>=m.offerAt)return;
  m.closingAt=m.clock;
 });
 public static void AcceptedView(Creature actor,int id)=>Try(actor,h=>{
  int slot=FieldSlot(h.fieldMask,id);
  if(id<0||id>=7||slot<0||slot>2||!h.AtCouncil)return;
  h.partingFoot=h.StationFoot(slot);h.partingArmor=h.fieldArmor;
  h.partingId=id;h.farewellAt=h.clock;h.next=0;
  var m=h.pressure;m.closingAt=m.clock+.2f;
  HillTrace($"accepted member={id} slot={slot}");
 });
 void Departing(){
  if(!Leaving||FieldActive(partingId)||dead>=0||FieldSlot(fieldMask,partingId)>=0)return;
  float age=LeaveAge;
  int pose=WaitingPose(partingId,false,partingArmor);
  float height=ParkHeight(partingId,pose,0);
  float step=Ramp(age,.18f,.79f);
  float pivot=Ramp(age,.015f,.204f);
  float a=1-Ramp(age,.38f,.78f);
  float size=1-.38f*step;
  var foot=partingFoot-V(99*step,84*step+8*Pulse(pivot)+6*Pulse(step*2));
  if(age<.121f)pose=DawnGrip(partingId,pose,pivot);
  GroundInk(foot,pose,height*size,a,false);
  canvas.DrawSetTransform(foot,.044f*Pulse(pivot),V(pivot>.51f?-size:size,size));
  Draw(pose,Vector2.Zero,height,a,false);
  canvas.DrawSetTransform(Vector2.Zero);
 }
 void LookBack(int slot,ref float tilt,ref Vector2 shift){
  if(!Leaving)return;
  float watch=Hold(LeaveAge,.07f,.25f,.4f,.79f);
  float dx=partingFoot.X-StationFoot(slot).X;
  shift.X+=Math.Sign(dx)*watch*17;
  tilt+=Math.Sign(dx)*watch*.052f;
 }
 void WatchMark(){
  if(visitor!=0||witness==null||TurnTime<0||CourtProof||main.Clip!=null||dead>=0)return;
  float f=Hold(TurnTime,.076f,.31f,.47f,.86f);
  if(f<.001f)return;
  var src=courtPins[0];
  var dest=WitnessFoot(marked)+V(0,marked<0?-155:-226);
  var d=dest-src;
  if(d.Length()<20)return;
  var n=d.Normalized().Orthogonal();
  var tip=src.Lerp(dest,Ramp(TurnTime,.07f,.39f));
  var taper=src.Lerp(tip,.16f);
  Color ink=Alpha(new Color("edd5a7"),.9f*f);
  canvas.DrawColoredPolygon([src+n*1.8f,taper+n*2.3f,tip,taper-n*2.3f,src-n*1.8f],ink);
  canvas.DrawCircle(src,4.8f*f,ink);
 }
 void KeepOnRidge(){
  if(farKeep==null||visitor!=0||dead>=0)return;
  float fade=closingAt>=offerAt?1-Ramp((float)(clock-closingAt),0,.28f):1;
  float a=fade*Ramp((float)(clock-offerAt),.06f,.38f);
  if(a<=.001f)return;
  // The left quarter of the council engraving holds the keep. Use a
  // feathered, irregular edge to lose its paper boundary in the sky.
  var c=markedFoot+V(-56,-336+13*(1-a));
  const int count=19;
  var center=V(.267f,.36f);
  Vector2 Radius(int i){
   float phase=(i%count)*MathF.Tau/count;
   return V(MathF.Cos(phase),MathF.Sin(phase))*(1-.098f*Grain(i%count+55));
  }
  Color light=new(1,.96f,.9f,.94f*a),clear=Alpha(light,0);
  for(int i=0;i<count;i++){
   var x=Radius(i);var y=Radius(i+1);
   var p=x*V(168,135);var q=y*V(168,135);
   var u=x*V(.265f,.28f);var v=y*V(.265f,.28f);
   const float core=.57f;
   ridge.DrawPolygon([c,c+p*core,c+q*core],[light,light,light],[center,center+u*core,center+v*core],farKeep);
   ridge.DrawPolygon([c+p*core,c+p,c+q,c+q*core],[light,clear,clear,light],[center+u*core,center+u,center+v,center+v*core],farKeep);
  }
 }
}
