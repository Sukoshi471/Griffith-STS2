namespace WhiteHawk;
public sealed partial class Motion {
 // The reborn sheet uses three different blades. A short target needs the
 // lowered point in pose 12, not pose 13's horizontal edge above its head.
 public static int DawnTouchPose(float y)=>y>=-204?12:y>=-311?13:17;
 public static int DawnReadyPose(int pose,bool stacked)=>stacked&&pose is 12 or 13?16:pose;
 public static Vector2 DawnTip(int pose)=>pose switch{
  12=>V(1474-1228,326-480)*(310f/475),
  13=>V(602-338,664-962)*(310f/432),
  15=>V(204-302,481-486)*(310f/475),
  16=>V(910-797,498-984)*(310f/475),
  _=>V(923-780,10-486)*(310f/475)
 };
 public static Vector2 DawnStep(Vector2 point){
  var step=point-DawnTip(DawnTouchPose(point.Y));
  // Below the lowest steel line stay on the ground, letting the glint
  // carry the last short distance down to a low creature.
  return point.Y>DawnTip(12).Y?V(step.X-step.Y,0):V(step.X,Math.Clamp(step.Y,-106,10));
 }
 // The original steel fades out against the white knee. Continue along
 // the cup-to-knee axis rather than flashing on an invisible endpoint.
 void DawnSteel(int frame,Vector2 foot){
  if(frame!=12||clock-hurt<.32||main.Clip!=null&&main.Id==1&&IsGuard(main.CardKey)&&U(main) is >.22f and <.76f)return;
  var cup=V(1198-1228,273-480)*(310f/475);
  LongSteel(foot+cup.Lerp(DawnTip(12),.51f),foot+DawnTip(12),1);
 }
 Vector2 DawnReach(Vector2 tip,Vector2 mark,float age){
  if(mark.Y<=DawnTip(12).Y||age>=.066f||tip.DistanceSquaredTo(mark)<.001f)return tip;
  float a=1-Ease(age/.066f);
  var edge=(mark-tip).Normalized().Orthogonal()*(a*Ease(tip.DistanceTo(mark)/18));
  var bend=tip.Lerp(mark,.39f)+edge*6;
  canvas.DrawColoredPolygon([tip,bend+edge*3,mark,bend-edge*3],Alpha(dawnGold,a));
  canvas.DrawLine(tip,bend,Alpha(dawnPearl,a),1.7f,true);
  canvas.DrawLine(bend,mark,Alpha(dawnPearl,a),1.25f,true);
  return mark;
 }
 public static Vector2 DawnMark(Vector2 point,int i)=>i==0&&point.Y<=DawnTip(12).Y?
  DawnStep(point)+DawnTip(DawnTouchPose(point.Y)):point+V(0,HitLevel(i));
 public static Vector2 RelayStart(int form,Vector2 point,int i){
  if(form==1)return i==1?V(74,-244):V(123,-266);
  return i switch{
   0=>DawnMark(point,0),
   1=>DawnStep(point)*.895f+DawnTip(12),
   _=>DawnStep(point)*.965f+DawnTip(17)
  };
 }
 void WoundClawInk(Vector2 mark,int i,float t,float age,bool metal){
  if(!mark.IsFinite()||t<=.002f)return;
  bool mounted=woundHeight>250;
  float a=age<0?Ease(t/.18f):1-Ease((age-.037f)/.125f);
  if(a<.003f)return;
  var feather=metal?ice:i==2?gilt:dawnPearl;
  var p=WoundBolt(mark,i,mounted,t);
  var dir=(p-WoundBolt(mark,i,mounted,t-.014f)).Normalized();
  var n=dir.Orthogonal();
  float span=mounted?96:84;
  var tail=p-dir*span;
  ArrowWake(mark,i,mounted,t,age,metal?ice:i==2?gilt:foilSky);
  // The fletching and head remain distinct even when the native damage
  // number covers the middle of the shaft. No splash after a stopped bolt.
  canvas.DrawLine(tail,p,Alpha(midnight,a),6,true);
  canvas.DrawLine(tail,p,Alpha(feather,a),2.35f,true);
  canvas.DrawColoredPolygon([p,p-dir*22+n*6,p-dir*16,p-dir*22-n*6],Alpha(feather,a));
  for(int side=-1;side<=1;side+=2){
   var tip=tail-dir*9+n*(side*8);
   canvas.DrawColoredPolygon([tail,tip,tail+dir*14+n*(side*5),tail+dir*23],Alpha(midnight,a));
   canvas.DrawColoredPolygon([tail,tip,tail+dir*20],Alpha(feather,a));
  }
 }
}
