namespace WhiteHawk;
public sealed partial class Motion {
 public static Vector2 DawnStep(Vector2 point){
  var step=SwordTarget(2,point,0)-SwordAnchor(2);
  return V(step.X,Math.Clamp(step.Y,-88,10));
 }
 public static Vector2 DawnMark(Vector2 point,int i)=>i==0?
  DawnStep(point)+SwordAnchor(2):point+V(0,HitLevel(i));
 public static Vector2 RelayStart(int form,Vector2 point,int i){
  if(form==1)return i==1?V(46,-273):V(156,-292);
  return i switch{
   0=>DawnMark(point,0),
   1=>DawnStep(point)*.895f+V(-65,-274),
   _=>DawnStep(point)*.655f+V(113,-236)
  };
 }
 public static Vector2 WoundBolt(Vector2 mark,int i,bool mounted,float t){
  float run=1-Math.Clamp(t,0,1);
  return mark-V((mounted?465:380)*run,(i switch{0=>151,1=>72,_=>252})*run+42*Pulse(run));
 }
 void WoundClawInk(Vector2 mark,int i,float t,float age,bool metal){
  bool mounted=woundHeight>250;
  float a=age<0?Ease(t/.36f):1-Ease(age/.173f);
  if(a<.003f)return;
  var tint=Alpha(metal?ice:i==2?gilt:dawnPearl,a);
  var p=WoundBolt(mark,i,mounted,t);
  var dir=(p-WoundBolt(mark,i,mounted,t-.025f)).Normalized();
  var n=dir.Orthogonal();
  var tail=p-dir*(mounted?85:63);
  if(age>=0&&age<.078f){
   float wake=1-Ease(age/.078f);
   canvas.DrawLine(tail-dir*(117*wake),tail,Alpha(metal?ice:dawnPearl,.64f*wake),2,true);
  }
  canvas.DrawLine(tail,p,Alpha(midnight,a),5,true);
  canvas.DrawLine(tail,p,tint,1.7f,true);
  canvas.DrawColoredPolygon([p,p-dir*17+n*5,p-dir*13,p-dir*17-n*5],tint);
  for(int s=-1;s<=1;s+=2)
   canvas.DrawColoredPolygon([tail,tail-dir*10+n*(s*6),tail+dir*16],tint);
  if(age<0)return;
  for(int j=0;j<6;j++){
   var ray=(-dir).Rotated((j-2.5f)*.57f);
   var q=p+ray*(8+Ease(age/.17f)*(38+9*(j%3)));
   canvas.DrawLine(q,q+ray*(14*a),tint,2,true);
  }
 }
}
