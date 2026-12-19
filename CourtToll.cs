namespace WhiteHawk;
public sealed partial class Motion {
 // Declared by CouncilClock. The hand remains at three for the
 // initial heal AND the first action, even if a turn is taken early.
 PlateLoad tollRequest;
 Texture2D tollSheet;
 public static int CountGesture(int n,int before,float rise,float change){
  if(n<1||n>3||rise<.774f)return -1;
  int raised=before>n&&change<.096f?before:n;
  return 3-raised;
 }
 // The head is registered over the same collar and the feet stay on
 // the ridge. The open hand curls on each received change of the clock.
 static readonly CouncilGripPose[] tolls=[
  new(new(8,38,548,846),new(283,849),new(93,158),.447f),
  new(new(563,42,564,845),new(853,849),new(607,244),.447f),
  new(new(1128,50,555,842),new(1418,849),new(1181,331),.447f)];
 static readonly Vector2[] joints=[
  new(66,132),new(95,115),new(120,133),new(581,204),new(624,204),new(1181,278)];
 float TollAge=>(float)(clock-threadChange);
 int HoldingThreads=>tollSheet==null?-1:CountGesture(threads,former,RiseTime,TollAge);
 Vector2 TollRoot(){
  float catchUp=former>threads?Pulse(TollAge/.237f):0;
  return bases[3]+V(Usher(3,VacantLane(OpeningTime,RiseTime))+4*catchUp,0);
 }
 // One source of truth for both the sleeve contact and the two drawing
 // surfaces. Draw order is different on the frame an enemy is reparented.
 float TollTilt(int key){
  float give=Pulse((float)(clock-hurt)/.195f);
  float dip=former>threads?Pulse(TollAge/.192f):Pulse((RiseTime-.774f)/.194f);
  return .036f*give-.024f*dip+.003f*MathF.Sin((float)clock*1.26f+key);
 }
 bool DrawCount(Color shade){
  int key=HoldingThreads;
  if(key<0)return false;
  var g=tolls[key];
  var foot=TollRoot();
  float tilt=TollTilt(key);
  canvas.DrawSetTransform(foot,tilt);
  canvas.DrawTextureRectRegion(tollSheet,new Rect2((g.Region.Position-g.Sole)*g.Scale,g.Region.Size*g.Scale),g.Region,shade);
  canvas.DrawSetTransform(Vector2.Zero);
  courtPins[3]=foot+((g.Hand-g.Sole)*g.Scale).Rotated(tilt);
  return true;
 }
 void FingerKnot(int index,Vector2 needle,float alpha){
  int key=HoldingThreads;
  if(key<0||index+key>=3||CourtProof||alpha<.01f)return;
  int j=(key==0?0:key==1?3:5)+index;
  var g=tolls[key];
  var finger=TollRoot()+((joints[j]-g.Sole)*g.Scale).Rotated(TollTilt(key));
  float take=Ramp(RiseTime,.774f,.953f);
  var joint=finger.Lerp(needle,.42f)+V(-6+6*index-3*Pulse(TollAge/.17f),10);
  float a=alpha*take;
  if(a<.014f)return;
  loom.DrawPolyline([finger,joint,needle],Alpha(ironBlack,.72f*a),2.9f,true);
  loom.DrawPolyline([finger,joint,needle],Alpha(new Color("ec7770"),.83f*a),1.29f,true);
  loom.DrawLine(finger+V(-5,-2),finger+V(5,0),Alpha(ironBlack,a),6.4f,true);
  loom.DrawLine(finger+V(-5,-2),finger+V(5,0),Alpha(stitchLight,a),2.6f,true);
  loom.DrawLine(finger+V(-4,1),finger+V(4,3),Alpha(stitchBlood,a),2.4f,true);
 }
}

