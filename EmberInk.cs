namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color EmberNight=new("182133"),EmberHoney=new("ffd18b"),EmberAsh=new("95b2c9"),EmberRust=new("e3542b");
 // A readied hand can change while choosing a discard. Never carry the
 // preview colour into the actual resolution or predict a reward.
 public static bool EmberHighlight(int key,float age,bool ready)=>age<0&&ready&&key is 40 or 61 or 90;
 public static float EmberOpacity(float wind,float age)=>age<0?.78f*Ease(wind/.59f):1-Ease((age-.336f)/.204f);
 public static Vector2 EmberFocus(int key,float wind,float age){
  float grow=age<0?Ease(wind):1;
  float t=Ease(age/.54f);
  return key switch{
   38=>V(157,-168-71*grow-36*t),
   40=>V(192,-77-23*grow-8*t),
   41=>V(114+57*grow+76*t,-222+47*t),
   60=>V(179,-127-41*grow+25*t),
   61=>V(127+46*grow-69*t,-115-35*grow),
   70=>V(88,-312-36*grow+18*t),
   90=>V(153,-213-77*grow+49*t),
   _=>Vector2.Zero
  };
 }
 void EmberInk(int key,float wind,float age,bool ready){
  float a=EmberOpacity(wind,age);
  if(a<.008f)return;
  var p=EmberFocus(key,wind,age);
  bool lit=EmberHighlight(key,age,ready);
  float t=Math.Clamp(age/.54f,0,1);
  float phase=(float)clock;
  switch(key){
   case 38:EmberGate(p,a,t,phase);break;
   case 40:SupplyFires(p,a,t,phase,lit);break;
   case 41:ForestColumn(p,a,t,phase);break;
   case 60:PrisonLock(p,a,0,phase);break;
   case 61:WinterBridge(p,a,t,lit);break;
   case 70:PalaceDance(p,a,t,phase);break;
   case 90:LastSun(p,a,t,phase,lit);break;
  }
 }
 void FireTongue(Vector2 p,float h,float a,float phase,Color rim){
  float sway=MathF.Sin(phase*14+p.X*.014f);
  var left=p-V(h*.32f,0);
  var right=p+V(h*.31f,0);
  var peak=p+V(h*(.24f*sway+.12f),-h*(.92f+.13f*sway));
  canvas.DrawCircle(p-V(0,.26f*h),h*.71f,Alpha(rim,a*.13f));
  canvas.DrawColoredPolygon([left,peak,right],Alpha(rim,.88f*a));
  canvas.DrawColoredPolygon([p-V(.19f*h,0),p+V(-.1f*h,-.67f*h),p+V(.21f*h,0)],Alpha(EmberHoney,a));
 }
 void EmberGate(Vector2 p,float a,float t,float phase){
  // The two gate leaves separate under the arch; sparks rise above the stone.
  for(int j=0;j<11;j++){
   float angle=Mathf.Pi+(j+.5f)*Mathf.Pi/11;
   var d=Vector2.Right.Rotated(angle);
   var n=d.Orthogonal();
   var outer=p+d*111;var inner=p+d*87;
   canvas.DrawColoredPolygon([inner-n*11,outer-n*14,outer+n*14,inner+n*11],Alpha(EmberNight,.84f*a));
   canvas.DrawLine(inner-n*11,inner+n*11,Alpha(EmberHoney,a),2,true);
   FireTongue(outer,21+9*(j%3)+51*Pulse(t),a,phase+j,EmberRust);
  }
  for(int side=-1;side<=1;side+=2){
   var post=p+V(99*side,0);
   canvas.DrawLine(post,post+V(0,153),Alpha(EmberNight,.86f*a),24,true);
   canvas.DrawLine(post,post+V(0,153),Alpha(EmberHoney,.58f*a),2,true);
   for(int j=0;j<4;j++){
    float x=10+j*21;
    var plank=p+V(side*(x+(86-x)*Ease(t/.71f)),-MathF.Sqrt(86*86-x*x));
    canvas.DrawLine(plank,V(plank.X,p.Y+148),Alpha(new Color("642d26"),.74f*a),17,true);
   }
  }
  for(int j=0;j<13;j++){
   float f=Mathf.PosMod(.173f*j+t,.999f);
   var coal=p+V(82*MathF.Sin(4*j+f),-89-148*f);
   canvas.DrawLine(coal,coal+V(3,-10),Alpha(EmberHoney,(1-f)*a),2,true);
  }
 }
 void SupplyFires(Vector2 p,float a,float t,float phase,bool lit){
  // From the far camp to the nearest fire, in successive ridges of lights.
  var rim=lit?new Color("ffdb68"):EmberRust;
  for(int j=0;j<22;j++){
   int row=j%3;
   float pulse=Pulse((t-row*.08f)/.72f);
   var speck=p+V((j*83)%316-188,-204+row*48+14*MathF.Sin(j*2.39f));
   float r=1.5f+row*.57f+1.3f*pulse+.45f*MathF.Sin(phase*7+j);
   canvas.DrawCircle(speck,r*3,Alpha(rim,.22f*a));
   canvas.DrawCircle(speck,r,Alpha(EmberHoney,a));
  }
  if(lit)canvas.DrawCircle(p-V(0,35),66,Alpha(rim,.21f*a));
  for(int side=-1;side<=1;side+=2){
   var dir=V(58,side*14);
   canvas.DrawLine(p-dir,p+dir,Alpha(EmberNight,a),13,true);
   canvas.DrawLine(p-dir-V(0,5),p+dir-V(0,5),Alpha(EmberHoney,a),2,true);
  }
  for(int j=-2;j<=2;j++)FireTongue(p+V(j*15,-8),(88-19*Math.Abs(j))*(1+.36f*Pulse(t)),a,phase+j,rim);
 }
 void ForestColumn(Vector2 p,float a,float t,float phase){
  var foliage=new Color("48634b");
  for(int j=0;j<11;j++){
   var basePt=p+V(j*39-228,-47-24*MathF.Sin(j*3.34f));
   float h=73+18*(j%4);
   canvas.DrawLine(basePt,basePt-V(0,h),Alpha(EmberNight,a*.8f),4,true);
   for(int k=0;k<2;k++){
    var top=basePt-V(0,h*(1-k*.31f));
    canvas.DrawColoredPolygon([top,top+V(23,56),top+V(-21,54)],Alpha(k==0?foliage:EmberNight,a*.72f));
   }
  }
  // Three files at different depths. Hooves lift on opposite beats and
  // the dust follows the hind feet instead of moving with the spearheads.
  for(int j=0;j<12;j++){
   int row=j%3;
   float stride=MathF.Sin(phase*8+j*2.61f+t*14);
   float size=.65f+row*.26f;
   var h=p+V(j/3*69-214+row*37+(90+18*row)*Ease(t),13+row*43+stride*3);
   var shade=Alpha(EmberNight,a*(.66f+.15f*row));
   canvas.DrawCircle(h-V(0,12*size),6*size,shade);
   canvas.DrawLine(h-V(12*size,0),h+V(16*size,0),shade,11*size,true);
   canvas.DrawLine(h+V(10*size,0),h+V(19*size,-11*size),shade,7*size,true);
   canvas.DrawLine(h,h+V(25,-51)*size,Alpha(EmberHoney,a),1.6f,true);
   for(int s=-1;s<=1;s+=2){
    var hoof=h+V(s*(12+7*stride),14)*size;
    canvas.DrawLine(h+V(s*9,0)*size,hoof,shade,3*size,true);
   }
   canvas.DrawLine(h+V(-13,11),h+V(-33-27*t,9),Alpha(EmberHoney,.47f*a),2+row,true);
  }
 }
 void PrisonLock(Vector2 p,float a,float t,float phase){
  var lamp=p+V(93,-104);
  FireTongue(lamp,57,a,phase,EmberRust);
  for(int j=-3;j<=3;j++){
   var top=p+V(j*37,-201+j*j*5);
   var basePt=p+V(j*37,104);
   canvas.DrawLine(top,basePt,Alpha(EmberNight,a*.81f),13,true);
   canvas.DrawLine(top+V(5,0),basePt+V(5,0),Alpha(EmberAsh,a*.76f),2,true);
  }
  for(int side=-1;side<=1;side+=2){
   float pull=Ease(t/.52f);
   for(int j=0;j<8;j++){
    var link=p+V(side*(17+j*20+pull*99),-j*(4+4*pull)+Pulse(t)*(8-j)*7);
    var d=V(1,-side*.28f).Normalized();
    var axis=d*(j%2==0?6:8);
    canvas.DrawLine(link-axis,link+axis,Alpha(EmberNight,a),12,true);
    canvas.DrawLine(link-axis,link+axis,Alpha(EmberAsh,a),7,true);
    if(j%2==0)canvas.DrawLine(link-axis,link+axis,Alpha(EmberNight,a),3,true);
   }
  }
  var lockPt=p+V(0,69*Ease(t/.86f));
  canvas.DrawArc(lockPt-V(0,14),14,Mathf.Pi,Mathf.Tau,17,Alpha(EmberHoney,a),5,true);
  canvas.DrawRect(new Rect2(lockPt-V(19,16),V(38,32)),Alpha(EmberHoney,a));
  canvas.DrawCircle(lockPt,6,Alpha(EmberNight,a));
  if(t>0)IronSparks(p,t,EmberHoney,a,7);
 }
 void WinterBridge(Vector2 p,float a,float t,bool lit){
  var edge=lit?EmberHoney:EmberAsh;
  for(int j=0;j<4;j++){
   var stone=p+V(j*96-153,-j*26);
   canvas.DrawArc(stone,48,Mathf.Pi,Mathf.Tau,22,Alpha(EmberNight,.81f*a),18,true);
   canvas.DrawArc(stone,48,Mathf.Pi,Mathf.Tau,22,Alpha(edge,a),3,true);
   canvas.DrawLine(stone-V(48,0),stone-V(48,-56),Alpha(EmberNight,.76f*a),18,true);
  }
  var from=p-V(210,43);var to=p+V(189,-151);
  canvas.DrawLine(from,to,Alpha(EmberNight,a),16,true);
  canvas.DrawLine(from-V(0,7),to-V(0,7),Alpha(edge,a),3,true);
  var cart=from.Lerp(to,.76f-.54f*Ease(t))-V(0,20);
  for(int i=-1;i<=1;i+=2){
   var hub=cart+V(16*i,-4*i);
   canvas.DrawArc(hub,10,0,Mathf.Tau,15,Alpha(edge,a),3,true);
   var spoke=Vector2.Right.Rotated(-t*14)*9;
   canvas.DrawLine(hub-spoke,hub+spoke,Alpha(edge,a),2,true);
  }
  canvas.DrawLine(cart-V(25,5),cart+V(25,-19),Alpha(EmberNight,a),19,true);
  canvas.DrawLine(cart-V(25,14),cart+V(25,-28),Alpha(edge,a),3,true);
  for(int i=0;i<16;i++){
   var snow=p+V((i*83)%377-136-68*t,(i*131)%199-223+61*t);
   canvas.DrawLine(snow,snow+V(-6,5),Alpha(Colors.White,.71f*a),1.6f,true);
  }
 }
 void PalaceDance(Vector2 p,float a,float t,float phase){
  for(int j=-1;j<=1;j++){
   var c=p+V(j*137,-36*Math.Abs(j));
   canvas.DrawLine(c-V(0,66),c,Alpha(EmberHoney,a),2,true);
   canvas.DrawArc(c-V(0,20),47,.35f,Mathf.Pi-.35f,26,Alpha(EmberHoney,a),3,true);
   for(int i=-2;i<=2;i++){
    var candle=c+V(i*20,19-i*i*5);
    canvas.DrawLine(candle,candle+V(0,16),Alpha(EmberHoney,a),2,true);
    FireTongue(candle,14,a,phase+i,EmberRust);
   }
  }
  // Two fabric trains turn around a shared axis, crossing at alternate heights.
  for(int side=-1;side<=1;side+=2){
   var silk=side==1?new Color("ffe9cb"):new Color("bd4442");
   var previous=p+V(side*102*MathF.Cos(Ease(t)*Mathf.Tau),41);
   for(int i=1;i<=18;i++){
    float f=i/18f;
    float angle=f*6.7f+Ease(t)*Mathf.Tau;
    var cur=p+V(side*(102+54*f)*MathF.Cos(angle),41+222*f);
    float width=5+5*f+3*MathF.Sin(angle)*side;
    canvas.DrawLine(previous,cur,Alpha(silk,.78f*a),width,true);
    canvas.DrawLine(previous+V(3,0),cur+V(3,0),Alpha(EmberHoney,a),1.2f,true);
    previous=cur;
   }
  }
 }
 void LastSun(Vector2 p,float a,float t,float phase,bool lit){
  var sun=lit?new Color("ffe885"):new Color("ffab78");
  canvas.DrawCircle(p,81,Alpha(EmberRust,.21f*a));
  canvas.DrawCircle(p,55,Alpha(sun,a));
  for(int i=0;i<6;i++){
   var haze=p+V(23*MathF.Sin(i*8)+71*t,i*18-47);
   canvas.DrawLine(haze-V(83+i*7,0),haze+V(76,0),Alpha(EmberNight,.57f*a),4+i%3*3,true);
  }
  var horizon=p+V(0,89-47*t);
  for(int i=0;i<13;i++){
   var mid=horizon+V(11*MathF.Sin(phase*4+i),i*8);
   float length=7+(12-i)*3+8*Pulse(t);
   canvas.DrawLine(mid-V(length,0),mid+V(length,0),Alpha(sun,a*(1-i*.062f)),2+i%3,true);
  }
  if(t>0)for(int j=0;j<3;j++){
   float f=Ease((t-j*.11f)/.64f);
   if(f<.01f)continue;
   var mid=horizon+V(0,51);
   for(int s=-1;s<=1;s+=2){
    var prev=mid+V(145*f,0);
    for(int i=1;i<=14;i++){
     float angle=i*Mathf.Pi/14;
     var point=mid+V(145*f*MathF.Cos(angle),24*s*f*MathF.Sin(angle));
     canvas.DrawLine(prev,point,Alpha(EmberHoney,a*(1-f)),1.8f,true);prev=point;
    }
   }
  }
 }
}
