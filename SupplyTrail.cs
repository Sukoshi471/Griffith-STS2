namespace WhiteHawk;

public sealed partial class Motion {
 public static float SupplyOpacity(float age)=>age<=0||age>=.57f?0:Ease(age/.034f)*(1-Ease((age-.402f)/.168f));
 public static Vector2 SupplyPoint(int kind,float age){
  var discard=OfferingCenter(0);
  if(kind==2){
   float rise=Math.Clamp(age/.57f,0,1);
   return discard-V(91*rise,68*(1-(1-rise)*(1-rise)));
  }
  if(kind is not (0 or 1))return Vector2.Zero;
  float t=Math.Clamp(age/.31f,0,1);
  var fire=EmberFocus(40,1,.54f);
  if(t>=1)return fire;
  if(kind==0){
   // Unroll from the actual draw-to-discard landing, then join the tinder.
   var start=V(61,-34);
   return start.Lerp(fire,Ease(t))-V(0,19*Pulse(Ease(t)));
  }
  // The hand discard crosses high over the player, then falls steeply.
  return V(Mathf.Lerp(discard.X,fire.X,1-(1-t)*(1-t)),Mathf.Lerp(discard.Y,fire.Y,t*t));
 }
 public static Vector2 SupplyPath(int kind,int lane,float age){
  var offset=OfferingCenter(lane)-OfferingCenter(0);
  return SupplyPoint(kind,age)+offset*(kind==2?1:kind==1?1-Ease(age/.31f):0);
 }
 void SupplyTrail(int kind,int count,float age){
  if(count<=0||kind is <0 or >2||!float.IsFinite(age))return;
  float a=SupplyOpacity(age);
  if(a<.002f)return;
  // The short-lived count changes density, not the number of fires or rewards.
  int density=Math.Min(6,count);
  if(kind==2){
   // Cold paper ash, carried upwind. It never joins the two supply paths.
   for(int i=0;i<3+density;i++){
    float t=age-i*.014f;
    if(t<=0)continue;
    float drift=Ease(t/.43f);
    var q=SupplyPath(2,supplyLane[2],t)+V(-4*(i%3)*drift,(i%2==0?1:-1)*(4+i*2)*drift);
    var axis=Vector2.Right.Rotated(i*2.42f+t*(7+i));
    var n=axis.Orthogonal();
    float r=(4+i%3)*(1-.65f*drift);
    var shade=Alpha(i%2==0?EmberAsh:GuardRim,a*(.85f-.26f*drift));
    canvas.DrawColoredPolygon([q-axis*r,q+n*r*.57f,q+axis*r,q-n*r*.43f],shade);
    canvas.DrawLine(q-n*r*.43f,q+axis*r,Alpha(EmberNight,a),1,true);
   }
   return;
  }
  float travel=a*(1-Ease((age-.294f)/.081f));
  if(travel>.002f){
   var head=SupplyPath(kind,supplyLane[kind],age);
   var tail=head;
   float glow=Ease((age-.166f)/.144f);
   var color=(kind==0?trapBlue:trapPaper).Lerp(EmberHoney,glow);
   for(int j=1;j<=9&&age>(j-1)*.009f;j++){
    var p=SupplyPath(kind,supplyLane[kind],age-j*.009f);
    if(tail.DistanceSquaredTo(p)>.04f){
     float alpha=travel*(1-j*.096f);
     canvas.DrawLine(tail,p,Alpha(EmberNight,alpha*.76f),5.3f,true);
     canvas.DrawLine(tail,p,Alpha(color,alpha),2.8f,true);
    }
    tail=p;
   }
   for(int j=1;j<density;j++){
    float local=age-.017f*j;
    if(local<=0)continue;
    var speck=SupplyPath(kind,supplyLane[kind],local)+V(0,(j%2==0?1:-1)*(5+j)*Pulse(local/.31f));
    canvas.DrawCircle(speck,2.1f,Alpha(color,travel*.82f));
   }
   canvas.DrawCircle(head,7,Alpha(color,travel*.24f));
   canvas.DrawCircle(head,3.2f,Alpha(color,travel));
  }
  if(age<=.285f||kind==1&&Math.Abs(supplyAt[0]-supplyAt[1])<.115)return;
  float ignition=Ease((age-.285f)/.068f);
  float flare=Pulse((age-.31f)/.26f);
  var hearth=SupplyPoint(kind,.31f);
  float opacity=a*ignition;
  for(int side=-1;side<=1;side+=2){
   var log=V(16,side*4);
   canvas.DrawLine(hearth-log,hearth+log,Alpha(EmberNight,opacity),5,true);
   canvas.DrawLine(hearth-log-V(0,2),hearth+log-V(0,2),Alpha(EmberHoney,opacity),1.4f,true);
  }
  if(ignition<.06f)return;
  for(int j=-1;j<=1;j++){
   float h=(20+9*flare-8*Math.Abs(j))*ignition;
   FireTongue(hearth+V(j*6,-3),h,opacity,age+j,EmberRust);
  }
  for(int j=0;j<density;j++){
   float t=(age-.33f-j*.019f)/.143f;
   if(t<=0||t>=1)continue;
   var q=hearth+V((j%2==0?-1:1)*(4+2*j)*t,-13-25*t);
   canvas.DrawLine(q,q+V(1,4),Alpha(EmberHoney,a*Pulse(t)),1.6f,true);
  }
 }
}
