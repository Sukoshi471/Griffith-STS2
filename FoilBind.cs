namespace WhiteHawk;

public sealed partial class Motion {
 // The tip is already registered by the combat pose. Nothing in this
 // layer changes the blade, its attack clock, or the contact position.
 public static float FoilBindOpacity(float age)=>age>=0&&age<.13f?
  (1-Ease((age-.028f)/.102f)):0;
 // X is foreshortening along the blade, Y is the transverse radius.
 public static Vector2 FoilBindRadii(float age){
  if(!(age>=0&&age<.13f))return Vector2.Zero;
  float press=Ease(age/.033f);
  float release=Ease((age-.033f)/.097f);
  return V(5.3f-3.6f*press+2.3f*release,7+10*press+6*release);
 }
 public static Vector2 FoilBindPoint(Vector2 root,Vector2 tip,float age,float radians){
  var blade=tip-root;
  if(!blade.IsFinite()||blade.LengthSquared()<.01f)return tip;
  var d=blade.Normalized();
  var r=FoilBindRadii(age);
  return tip+d*(r.X*MathF.Cos(radians))+d.Orthogonal()*(r.Y*MathF.Sin(radians));
 }
 void FoilBind(Vector2 root,Vector2 tip,int index,bool metal,float age){
  float a=FoilBindOpacity(age);
  var edge=tip-root;
  if(a<.006f||!edge.IsFinite()||edge.LengthSquared()<.01f)return;
  var d=edge.Normalized();
  var n=d.Orthogonal()*((index&1)==0?1:-1);
  float t=age/.13f;
  if(!metal){
   // A single diminishing ribbon peels off the trailing side. No ring
   // or particles on an unblocked thrust.
   var head=tip+d*(3+14*t)+n*(2+7*t);
   var turn=tip-d*(9+8*t)+n*(6+10*t);
   var tail=tip-d*(28+17*t)+n*(3+6*t);
   canvas.DrawLine(head,turn,Alpha(dawnPearl,.63f*a),1.35f,true);
   canvas.DrawLine(turn,tail,Alpha(ice,.46f*a),1.1f,true);
   return;
  }
  // Both halves share the same transverse diameter. A dimmer back rim
  // leaves the steel edge legible through the bright half of the bind.
  var radius=FoilBindRadii(age);
  var prev=tip-n*radius.Y;
  for(int i=1;i<=18;i++){
   float angle=Mathf.Tau*i/18-.5f*Mathf.Pi;
   var p=tip+d*(radius.X*MathF.Cos(angle))+n*(radius.Y*MathF.Sin(angle));
   bool front=i>9;
   canvas.DrawLine(prev,p,front?Alpha(dawnPearl,.94f*a):Alpha(ice,.56f*a),front?1.85f:1.2f,true);
   prev=p;
  }
  for(int j=0;j<3;j++){
   float u=(age-.009f*j)/.105f;
   if(u<=0||u>=1)continue;
   var side=n*(j==1?-1:1);
   var travel=side*(13+8*j)-d*(j==0?29:14);
   var chip=tip+side*6+travel*(u*(1.65f-.65f*u))+V(0,8*u*u);
   var axis=travel.Normalized().Rotated((j-1)*u*1.8f);
   var from=chip-axis*(6-3*u);
   canvas.DrawLine(from,chip,Alpha(j==0?ice:dawnPearl,a*Pulse(u)),1.7f,true);
  }
 }
}
