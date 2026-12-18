namespace WhiteHawk;
public sealed partial class Motion {
 // These actions can happen inside another unit's reveal or during a card's
 // attack. Keep one independent clock per passive and never claim a body lane.
 readonly double[] echoAt=[-10,-10,-10,-10];
 readonly List<Vector2>[] echoPoints=[new(),new(),new(),new()];
 double echoStop=-10;
 bool EchoMoving=>clock<echoStop&&form<3&&dead<0;
 public static float EchoLife(int id)=>id switch{8=>.54f,9=>.31f,10=>.47f,11=>.39f,_=>0};
 public static float EchoLead(int id)=>id switch{8=>.25f,9=>.19f,_=>0};
 public static Vector2 EchoTravel(int id,Vector2 start,Vector2 target,float phase){
  float u=Math.Clamp(phase,0,1);
  if(u==1)return target;
  return start.Lerp(target,u)-V(0,(id==8?46:16)*Pulse(u));
 }
 public static Task ApostleEcho(Creature owner,int id,params Creature[] foes){
  float wait=0;
  if(EchoLife(id)<=0)return Task.CompletedTask;
  Try(owner,m=>{
  if(m.form>=3||m.dead>=0)return;
  int slot=id-8;
  var points=m.echoPoints[slot];points.Clear();
  foreach(var foe in foes)if(m.Point(foe,out var mark))points.Add(mark);
  if(id!=10&&points.Count==0){m.echoAt[slot]=-10;return;}
  float lead=EchoLead(id);
  var reveal=m.reveals[id-7];
  var launch=lead>0&&reveal.Clip!=null?Math.Max(m.clock,reveal.Start+reveal.Duration):m.clock;
  m.echoAt[slot]=launch+lead/m.BandTempo;
  m.echoStop=Math.Max(m.echoStop,m.echoAt[slot]+EchoLife(id));m.next=0;
  if(lead>0&&owner.Player?.RunState?.Players.Count==1&&m.tree!=null&&!m.broken)
   wait=(float)(m.echoAt[slot]-m.clock);
  m.canvas.QueueRedraw();
  });
  return wait>0?BeatWait(wait):Task.CompletedTask;
 }
 // Only replace the resting sprite. A simultaneous guard, support action
 // or transformation retains body ownership and still fires the effect.
 bool EchoActor(int id){
  if(id is not (8 or 9)||!EchoMoving||echoPoints[id-8].Count==0)return false;
  float sec=(float)(clock-echoAt[id-8])*BandTempo;
  float u=1+sec/EchoLead(id);
  if(u<0||sec>=.21f)return false;
  var home=BandHome(id);var ink=new Color(Clips.Ascended[id-7].Ink);
  float drive=Ease(u)*(1-Ease((sec-.065f)/.145f));
  int frame=id==8?(drive<.18f?127:u<.58f?126:128):(drive<.12f?129:u<.62f?130:131);
  var root=home+V(drive*(id==8?29:70),-Pulse(Math.Clamp(u,0,1))*19);
  float h=FormScale(frame)*Frames.Regions[frame].Size.Y;
  GroundInk(V(root.X,home.Y),frame,h,1,false,home.Y-root.Y);
  Draw(frame,root,h,1,false);
  if(drive>.1f)canvas.DrawArc(root+V(0,-7),73+drive*40,-3.1f,-.04f,21,Alpha(ink,.56f*drive),3,true);
  return true;
 }
 void EchoInk(){
  if(!EchoMoving)return;
  for(int id=8;id<=11;id++){
   float t=(float)(clock-echoAt[id-8])/EchoLife(id);
   if(t>=1)continue;
   var hue=new Color(Clips.Ascended[id-7].Ink);
   var home=BandHome(id);
   if(t<0){
    float lead=EchoLead(id);
    if(lead<=0)continue;
    float phase=1+t*EchoLife(id)*BandTempo/lead;
    if(phase<0)continue;
    var source=home+(id==8?V(107,-204):V(170,-209));
    foreach(var mark in echoPoints[id-8])EchoFlight(id,source,mark,phase,hue);
    continue;
   }
   if(id==10){HunterEcho(home,t);continue;}
   foreach(var mark in echoPoints[id-8]){
    if(id==8)CinderSpire(mark,t,hue);
    else if(id==9)MoonPoint(mark,t,hue);
    else ShadowOrder(mark,t,hue);
   }
  }
 }
 void EchoFlight(int id,Vector2 from,Vector2 mark,float t,Color hue){
  var tip=EchoTravel(id,from,mark,t);
  var dir=(mark-from).Normalized();
  var normal=dir.Orthogonal();
  var rear=tip-dir*(id==8?47:129);
  if(mark.DistanceTo(from)<1)return;
  for(int i=1;i<=7;i++){
   var tail=EchoTravel(id,from,mark,t-i*.049f);
   var mid=EchoTravel(id,from,mark,t-(i-1)*.049f);
   canvas.DrawLine(tail,mid,Alpha(hue,1-i*.115f),19-i*2,true);
  }
  var side=normal*(id==8?16:9);
  var neck=tip-dir*34;
  canvas.DrawColoredPolygon([tip,neck+side,rear,neck-side],hue);
  canvas.DrawLine(rear,tip,Colors.White,3,true);
  if(id==8)IronSparks(tip,t,hue,.86f,6);
  else canvas.DrawArc(neck,17+9*t,dir.Angle()+1.5f,dir.Angle()+4.8f,18,hue,2,true);
 }
 void CinderSpire(Vector2 mark,float t,Color hue){
  var root=mark+V(0,89);
  float fade=1-Ease(t);
  for(int j=-2;j<=2;j++){
   float s=(t-.035f*Math.Abs(j))/.91f;
   if(s<=0||s>=1)continue;
   var basePt=root+V(j*35,9*MathF.Sin(j*3));
   var tip=basePt+V(j*21,-(202-35*Math.Abs(j)))*Ease(s/.32f);
   var broad=V(17*(1-s),0);
   var flank=basePt.Lerp(tip,.49f)+V(12*MathF.Sin(j+5*s),0);
   canvas.DrawColoredPolygon([basePt-broad,tip,basePt+broad],Alpha(new Color("9d2519"),fade));
   canvas.DrawColoredPolygon([basePt-broad*.55f,flank,basePt+broad*.55f],Alpha(hue,fade));
   canvas.DrawLine(basePt,tip,Alpha(new Color("ffec9b"),fade),3,true);
  }
  IronSparks(mark,t,hue,fade,13);
 }
 void MoonPoint(Vector2 mark,float t,Color hue){
  var dir=(mark-BandHome(9)-V(152,-208)).Normalized();
  if(dir.LengthSquared()<.5f)dir=Vector2.Right;var n=dir.Orthogonal();
  float flash=1-Ease(t);
  var shaft=mark-dir*(212-157*t);var end=mark+dir*(50+105*Ease(t));
  canvas.DrawColoredPolygon([shaft-n*4,mark+n*18,end,mark-n*18],Alpha(hue,.71f*flash));
  canvas.DrawLine(shaft,end,Alpha(Colors.White,flash),3,true);
  for(int j=0;j<3;j++){
   var p=mark-dir*(45+j*55-94*t);float r=13+35*t;
   canvas.DrawArc(p,r,1.5f,4.32f,16,Alpha(hue,flash),2,true);
  }
  IronSparks(mark,t,hue,flash,7);
 }
 void HunterEcho(Vector2 home,float t){
  // Ambush recovery is already animated by the game. Only glint at the antler.
  var p=home+V(131,-276);
  float flash=Pulse(t/.55f);
  if(flash<=0)return;
  canvas.DrawLine(p-V(42,0)*flash,p+V(42,0)*flash,Alpha(arrowEdge,flash),2,true);
  canvas.DrawLine(p-V(0,16)*flash,p+V(0,16)*flash,Alpha(arrowGold,flash),3,true);
 }
 void ShadowOrder(Vector2 mark,float t,Color hue){
  // A mask closes around the discarded attack's target. The card itself
  // provides all contact effects, including attacks that subsequently retarget.
  float a=Pulse(t);var hub=mark-V(0,92+19*t);
  for(int k=-1;k<=1;k+=2){
   var eye=hub+V(k*(19+31*(1-a)),0);
   var brow=eye+V(32*k,-16);
   var origin=BandHome(11)+V(68,-242);
   var q=origin.Lerp(eye,Ease(t/.48f))+V(0,k*34*Pulse(t/.48f));
   canvas.DrawLine(origin.Lerp(q,Ease(t)),q,Alpha(hue,.63f*a),3,true);
   canvas.DrawColoredPolygon([eye-V(13*k,0),brow,eye+V(k*8,26)],Alpha(new Color("180f29"),a));
   canvas.DrawLine(eye-V(8*k,0),eye+V(k*18,-7),Alpha(hue,a),4,true);
   canvas.DrawArc(mark,68+57*(1-a),k*1.63f-.53f,k*1.63f+.53f,18,Alpha(hue,a),3,true);
  }
 }
}
