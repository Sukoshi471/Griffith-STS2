namespace WhiteHawk;

public sealed partial class Motion {
 // The clearing and bridge use opposite screen directions and share only
 // the 185 x 80 vignette. Opening a route is separate from a paid reward.
 public static float EscapeOpacity(float age)=>age>0&&age<.78f?
  Ease(age/.061f)*(1-Ease((age-.59f)/.19f)):0;
 public static float EscapeGap(bool qualified,float age)=>qualified?Ease((age-.084f)/.208f):0;
 public static Vector2 EscapePoint(int key,bool qualified,float age){
  float t=Ease((age-.016f)/.65f);
  float run=qualified?t:Math.Min(t,.37f)+.06f*Pulse((age-.269f)/.234f);
  return V(45,-225)+(key switch{
   41=>V(-61+122*run,15-18*Pulse(run)-7*run),
   61=>V(48-109*run,-1+13*run),
   _=>Vector2.Zero
  });
 }
 // Two articulated leg pairs, offset diagonally in a trot. The rider's
 // horse extends the front legs farther as it clears the last fir.
 void EscapeHorse(Vector2 p,float stride,bool ridden,Color ink,Color edge){
  float s=ridden?1:-.76f,h=Math.Abs(s);
  Vector2 At(float x,float y)=>p+V(s*x,h*y);
  for(int j=0;j<4;j++){
   int pair=j<2?-1:1;
   float a=stride+(j is 0 or 3?0:Mathf.Pi);
   float sweep=MathF.Cos(a)*(ridden?6:4);
   float rise=Math.Max(0,MathF.Sin(a));
   var joint=At(pair*9,1);
   var knee=At(pair*9+sweep*.54f+pair*rise*2,7-rise);
   var hoof=At(pair*10+sweep,13-rise*4);
   canvas.DrawLine(joint,knee,ink,3*h,true);
   canvas.DrawLine(knee,hoof,ink,2*h,true);
  }
  canvas.DrawLine(At(-10,0),At(10,-1),ink,10*h,true);
  canvas.DrawCircle(At(-9,0),5.6f*h,ink);
  canvas.DrawLine(At(9,-1),At(15,-12),ink,7*h,true);
  canvas.DrawLine(At(14,-12),At(21,-8),ink,5*h,true);
  canvas.DrawLine(At(13,-11),At(14,-16),ink,2*h,true);
  canvas.DrawLine(At(-11,-2),At(-21,2+3*MathF.Sin(stride)),ink,3*h,true);
  canvas.DrawLine(At(9,-6),At(14,-14),edge,1.5f,true);
  if(!ridden)return;
  var shoulder=At(3,-14+1.4f*MathF.Sin(stride*2));
  canvas.DrawColoredPolygon([shoulder,At(-22,-9+2*MathF.Cos(stride)),At(-10,-3),At(0,-2)],ink);
  canvas.DrawLine(At(0,-3),shoulder,ink,6,true);
  canvas.DrawCircle(shoulder+V(2,-5),4,ink);
  canvas.DrawLine(shoulder,At(11,-7),ink,2.6f,true);
  canvas.DrawLine(At(5,-2),At(22,-24),edge,1.8f,true);
  canvas.DrawLine(shoulder,At(-17,-9+2*MathF.Cos(stride)),edge,1.5f,true);
 }
 void EscapeInk(int key,bool qualified,bool paid,float age){
  float a=EscapeOpacity(age);
  if(a<.004f||key is not (41 or 61))return;
  var center=V(45,-225);
  float gap=EscapeGap(qualified,age);
  var p=EscapePoint(key,qualified,age);
  var ink=Alpha(EmberNight,a);
  var edge=Alpha(paid?trapGold:qualified?trapBlue:EmberAsh,a);
  var origin=EmberFocus(key,1,age);
  Relief(key==41?clearing:escapeBridge,origin,.82f,.81f*a);
  // A cut-paper silhouette follows the ground just under the treeline.
  // Keep it off the player's portrait, even when the route stays closed.
  var offset=origin+V(-26,64)-center*1.48f;
  canvas.DrawSetTransform(offset,0,V(1.48f,1.48f));
  try{
  if(key==41){
   void Fir(float x,float y,float height,float opacity){
    var basePt=center+V(x,y);
    var shade=Alpha(EmberNight,a*opacity);
    canvas.DrawLine(basePt,basePt-V(0,height),shade,3,true);
    for(int j=0;j<2;j++){
     var peak=basePt-V(0,height*(1-.26f*j));
     canvas.DrawColoredPolygon([peak,peak+V(-7-j*2,height*.49f),peak+V(7+j*2,height*.49f)],shade);
    }
   }
   for(int j=0;j<6;j++)Fir(-74+29*j,3,27+4*(j%3),.52f);
   var arch=center+V(13+54*gap,12);
   canvas.DrawLine(arch,arch-V(3,42),ink,5,true);
   canvas.DrawLine(arch+V(-2,-23),arch+V(-13,-34),ink,3,true);
   float stride=(p.X-center.X+61)*.148f;
   EscapeHorse(p-V(0,1.5f*MathF.Sin(stride*2)),stride,true,ink,edge);
   Fir(-77,27,53,.94f);
   Fir(17+62*gap,28,49,.96f);
   canvas.DrawLine(center+V(-77,28),center+V(77,22),edge,1.4f,true);
  }else{
   // Rotate both wheels from distance travelled. The cart and horse stop
   // together when the wooden barrier stays down.
   Vector2 Deck(float x)=>center+V(x,15-(x-1)*13/109f);
   for(int i=-1;i<=1;i++){
    var hub=Deck(i*56)+V(0,22);
    canvas.DrawArc(hub,21,Mathf.Pi+.7f,Mathf.Tau-.7f,15,ink,6,true);
   }
   canvas.DrawLine(Deck(-87),Deck(87),ink,6,true);
   canvas.DrawLine(Deck(-87)-V(0,3),Deck(87)-V(0,3),edge,2,true);
   var gate=Deck(-29)-V(0,4);
   var arm=V(0,-32).Rotated(-1.54f*gap);
   canvas.DrawLine(gate,gate+arm,ink,5,true);
   canvas.DrawLine(gate,gate+arm,edge,1.5f,true);
   canvas.DrawCircle(gate,3,ink);
   float run=48+center.X-p.X;
   var cart=p+V(18,-3);
   EscapeHorse(p-V(10,-2),run*.18f,false,ink,edge);
   canvas.DrawLine(p-V(8,3),cart+V(0,4),ink,2,true);
   canvas.DrawRect(new Rect2(cart-V(13,9),V(27,12)),ink);
   canvas.DrawArc(cart-V(0,8),12,Mathf.Pi,Mathf.Tau,16,ink,4,true);
   canvas.DrawLine(cart-V(12,8),cart+V(13,-8),edge,1.6f,true);
   for(int s=-1;s<=1;s+=2){
    var hub=cart+V(9*s,6-s);
    canvas.DrawCircle(hub,6,ink);
    for(int j=0;j<2;j++){
     var spoke=Vector2.Right.Rotated(j*1.5708f-run/6)*4;
     canvas.DrawLine(hub-spoke,hub+spoke,edge,1.3f,true);
    }
   }
  }
  if(!paid)return;
  var glint=p+(key==41?V(22,-24):V(18,-18));
  canvas.DrawLine(glint,glint+V(-8,3),Alpha(EmberHoney,a*Pulse((age-.29f)/.41f)),2.4f,true);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
}
