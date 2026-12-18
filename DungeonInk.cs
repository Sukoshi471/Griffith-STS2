namespace WhiteHawk;

public sealed partial class Motion {
 public static float DungeonOpacity(float age)=>age>0&&age<.82f?
  Ease(age/.048f)*(1-Ease((age-.661f)/.159f)):0;
 public static bool DungeonBroken(bool burned,float age)=>burned&&age>=.122f;
 public static float DungeonLift(bool burned,float age){
  if(!DungeonBroken(burned,age))return 0;
  // The tension releases before the counterweight starts moving.
  return 57*Ease((age-.155f)/.228f)+3*Math.Max(0,Pulse((age-.383f)/.089f));
 }
 public static Vector2 DungeonLink(bool burned,int side,int index,float age){
  int s=side<0?-1:1;
  float u=Math.Clamp(index,0,5)/5f;
  float snap=burned?Ease((age-.122f)/.13f):0;
  float fall=burned?Ease((age-.192f)/.251f):0;
  float swing=fall*1.31f+.27f*Pulse(fall);
  var hinge=V(95+s*43,-248);
  // Each half recoils independently from its outer hinge. Arc length
  // stays nearly constant as the free end falls beside the jamb.
  return hinge+V(-s*40*u,11*u+5*Pulse(u)).Rotated(-s*swing)
   +V(s*u*8*snap,-u*13*Pulse(snap));
 }
 public static float DungeonPageTime(int draws,int index,float age){
  int count=Math.Clamp(draws,0,10);
  if(index<0||index>=count)return -1;
  float delay=.221f+index*Math.Min(.094f,.236f/Math.Max(1,count-1));
  return (age-delay)/.354f;
 }
 public static Vector2 DungeonPagePoint(int draws,int index,float phase){
  float t=Math.Clamp(phase,0,1);
  int n=Math.Clamp(draws,1,10);
  float s=n==1?0:2f*Math.Clamp(index,0,n-1)/(n-1)-1;
  return V(95+s*(10+28*Ease(t)), -221-36*Ease(t)-16*Pulse(t));
 }
 void DungeonInk(bool burned,int draws,float age){
  float a=DungeonOpacity(age);
  if(a<.003f)return;
  var p=V(95,-245);
  var hub=p-V(0,13);
  var ink=Alpha(EmberNight,a);
  var iron=Alpha(EmberAsh,a);
  var trim=Alpha(EmberHoney,a);
  var wall=Alpha(offerIron,a);
  float raise=DungeonLift(burned,age);
  bool broken=DungeonBroken(burned,age);
  canvas.DrawCircle(hub,36,ink);
  canvas.DrawRect(new Rect2(hub-V(36,0),V(72,61)),ink);
  // Bars slide into a dark lintel; their tops never project above the arch.
  float low=46-raise;
  for(int i=-2;i<=2;i++){
   float x=i*14;
   var top=p+V(x,-13-MathF.Sqrt(35*35-x*x));
   var end=p+V(x,low-7);
   canvas.DrawLine(top,end,wall,6,true);
   canvas.DrawLine(top-V(2,0),end-V(2,0),iron,1.3f,true);
   canvas.DrawColoredPolygon([end-V(4,0),end+V(4,0),end+V(0,8)],iron);
  }
  for(int row=0;row<2;row++){
   float y=low-12-row*27;
   if(y< -29)continue;
   var cross=p+V(0,y);
   canvas.DrawLine(cross-V(33,0),cross+V(33,0),wall,7,true);
   canvas.DrawLine(cross-V(33,3),cross+V(33,-3),iron,1.1f,true);
   for(int j=-2;j<=2;j++)canvas.DrawCircle(cross+V(j*14,0),1.5f,iron);
  }
  // Nine individually cut stones. The keystone is set lower than its pair.
  for(int i=0;i<9;i++){
   var l=Vector2.Left.Rotated(i*Mathf.Pi/9+.013f);
   var r=Vector2.Left.Rotated((i+1)*Mathf.Pi/9-.013f);
   float inside=i==4?31:35;
   var left=hub+l*inside;
   var right=hub+r*inside;
   canvas.DrawColoredPolygon([left,hub+l*48,hub+r*48,right],i%2==0?wall:ink);
   canvas.DrawLine(left,right,i==4?trim:iron,1.8f,true);
   canvas.DrawLine(hub+l*48,hub+r*48,iron,1.2f,true);
  }
  for(int s=-1;s<=1;s+=2){
   for(int i=0;i<4;i++){
    var stone=p+V(s*42,-6+16*i);
    canvas.DrawRect(new Rect2(stone-V(7,7),V(14,15)),i%2==0?wall:ink);
    canvas.DrawLine(stone-V(7,7),stone+V(7,-7),iron,1.3f,true);
   }
   var prev=DungeonLink(burned,s,0,age);
   canvas.DrawCircle(prev,5,ink);
   canvas.DrawCircle(prev,3,trim);
   for(int i=1;i<=5;i++){
    var next=DungeonLink(burned,s,i,age);
    var d=(next-prev).Normalized();
    canvas.DrawLine(prev-d,next+d,ink,6,true);
    canvas.DrawLine(prev,next,broken?trim:iron,i%2==1?4:2,true);
    if(i%2==1)canvas.DrawLine(prev+d,next-d,ink,1.4f,true);
    prev=next;
   }
  }
  var lockAt=p+V(0,8);
  if(!broken){
   canvas.DrawArc(lockAt-V(0,5),5,Mathf.Pi,Mathf.Tau,12,trim,2.4f,true);
   canvas.DrawRect(new Rect2(lockAt-V(7,5),V(14,13)),trim);
   canvas.DrawCircle(lockAt,2.2f,ink);
  }else{
   float f=(age-.122f)/.254f;
   if(f<1){
    for(int s=-1;s<=1;s+=2){
     var chip=lockAt+V(s*(4+20*f),37*f*f-7*Pulse(f));
     var axis=V(s*4,0).Rotated(s*f*3);
     canvas.DrawLine(chip-axis,chip+axis,Alpha(EmberHoney,a*(1-f)),7,true);
    }
    DawnGlint(lockAt,a*Pulse(f),19);
   }
  }
  // The page clock deliberately has no dependency on the chain state.
  for(int i=Math.Clamp(draws,0,10)-1;i>=0;i--){
   float t=DungeonPageTime(draws,i,age);
   if(t<=0||t>=1)continue;
   float fade=a*Ease(t/.12f)*(1-Ease((t-.75f)/.25f));
   var card=DungeonPagePoint(draws,i,t);
   float turn=(i%2==0?-1:1)*(.44f-.32f*Ease(t));
   var tail=card+V(0,15);
   canvas.DrawLine(tail,tail+V(0,13*Pulse(t)),Alpha(trapBlue,.79f*fade),1.7f,true);
   TrapBack(card,turn,6+5*Ease(t/.55f),fade,trapBlue);
  }
 }
}
