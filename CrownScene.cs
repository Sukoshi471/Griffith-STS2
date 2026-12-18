namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color crownInk=new("151628"),crownSky=new("94b1dd"),crownSnow=new("edf5ff"),
  crownFlame=new("ff9c3e"),crownSun=new("ffe29f"),crownSteel=new("475876");
 static Texture2D crownEgg;
 public static float CrownOpacity(float wind,float age)=>age<0?
  Ease(wind/.57f)*(.54f+.46f*Ease((wind-.58f)/.42f)):1-Ease((age-.316f)/.264f);
 public static int CrownKnightFrame(float wind,float age)=>age<0?(wind<.72f?158:157):
  age<.078f?157:age<.346f?156:158;
 // Unbroken deck on pickup. The centre stones carry more upward impulse.
 public static Vector2 CrownStone(int i,float age){
  float t=Math.Max(age,0),side=i<0?-1:1;
  int n=Math.Abs(i);
  return V(109+i*22+side*t*(53+23*(n%4)),-322-(320-34*n)*t+1190*t*t);
 }
 void CrownScene(int key,float wind,float age){
  float a=CrownOpacity(wind,age);
  if(a<.008f)return;
  float t=Math.Max(age,0);
  float w=age<0?Math.Clamp(wind,0,1):1;
  switch(key){
   case 73:CrownBridge(t,w,a);break;
   case 75:CrownRider(w,age,a);break;
   case 82:CrownReversal(w,t,a);break;
   case 84:CrownPendant(w,t,a);break;
   case 87:CrownFarewell(w,t,a);break;
  }
 }
 void CrownBridge(float t,float w,float a){
  var stone=new Color("716358");
  var lit=new Color("d8b988");
  // Two surviving arches flank the unsupported span. Keep the gaps clear.
  for(int side=-1;side<=1;side+=2){
   var center=V(109+side*175,-223);
   for(int k=0;k<9;k++){
    float angle=Mathf.Pi+k*Mathf.Pi/9;
    var d0=Vector2.Right.Rotated(angle);
    var d1=Vector2.Right.Rotated(angle+Mathf.Pi/9-.014f);
    canvas.DrawColoredPolygon([center+d0*69,center+d0*103,center+d1*103,center+d1*69],
     Alpha(k%2==0?stone:new Color("927b67"),a));
   }
   canvas.DrawArc(center,69,Mathf.Pi,Mathf.Tau,24,Alpha(lit,a),3,true);
   canvas.DrawRect(new Rect2(center-V(105,108),V(210,21)),Alpha(stone,a));
   canvas.DrawLine(center-V(105,108),center+V(105,-108),Alpha(lit,a),3,true);
   for(int s=-1;s<=1;s+=2){
    var basePt=center+V(s*86,0);
    canvas.DrawRect(new Rect2(basePt-V(17,1),V(34,158)),Alpha(stone,.87f*a));
    canvas.DrawLine(basePt-V(17,0),basePt+V(-17,152),Alpha(lit,.7f*a),2,true);
   }
  }
  var blast=V(109,-320);
  float spark=Ease((w-.5f)/.5f)*(1-Ease(t/.09f));
  if(spark>.01f)canvas.DrawCircle(blast-V(0,15),8*spark,Alpha(crownSun,a));
  if(t<.279f&&t>0){
   float flare=Pulse(t/.28f);
   canvas.DrawCircle(blast,117*flare,Alpha(crownFlame,.39f*a*flare));
   for(int j=0;j<15;j++){
    var d=Vector2.Right.Rotated(2.4f*j);
    var n=d.Orthogonal()*15*flare;
    canvas.DrawColoredPolygon([blast-n,blast+d*(65+j%5*27)*Ease(t/.119f),blast+n],
     Alpha(j%2==0?crownSun:crownFlame,flare*a));
   }
   canvas.DrawCircle(blast,52*flare,Alpha(crownSnow,.93f*flare*a));
  }
  for(int i=-3;i<=3;i++){
   var p=CrownStone(i,t);
   if(p.Y>-47)continue;
   var x=Vector2.Right.Rotated((i*3+2)*t)*10.7f;
   var y=x.Orthogonal()*.93f;
   canvas.DrawColoredPolygon([p-x-y,p+x-y,p+x+y,p-x+y],Alpha(stone,a));
   canvas.DrawLine(p-x+y,p+x+y,Alpha(lit,a),2,true);
  }
 }
 void CrownRider(float w,float age,float a){
  float t=Math.Max(0,age);
  var moon=V(257,-369);
  canvas.DrawCircle(moon,88,Alpha(crownSky,.19f*a));
  canvas.DrawCircle(moon,64,Alpha(crownSun,.89f*a));
  for(int i=0;i<5;i++){
   var cloud=moon+V(-112+83*Ease(t/.58f)+i%2*53,-35+21*i);
   canvas.DrawColoredPolygon([cloud,cloud+V(118,-7),cloud+V(189,6)],Alpha(crownSteel,.51f*a));
  }
  // Same three mounted drawings as the rider encounter. Keep the cloak
  // trailing the horse. Rear on the planted hind legs and settle in place.
  int frame=CrownKnightFrame(w,age);
  var rect=Frames.Regions[frame];
  float rate=frame switch{156=>.934f,157=>1.185f,_=>1.021f};
  var size=rect.Size*rate;
  float rush=Ease((w-.54f)/.46f);
  var foot=V(318-113*rush-56*Ease(t/.104f),-61-38*Pulse(rush)-21*Pulse(t/.108f));
  if(frame==156)foot.X-=34;
  canvas.DrawTextureRectRegion(Sheet(17),new Rect2(foot-V(size.X/2,size.Y),size),rect,Alpha(crownSnow,a*.90f));
  if(t<.1f)return;
  for(int j=0;j<3;j++){
   float v=(t-.1f-j*.047f)/.29f;
   if(v<=0||v>=1)continue;
   var c=V(18,-182);
   canvas.DrawArc(c,161+54*Ease(v),-1.24f,1.14f,36,Alpha(j==0?crownSun:crownSky,Pulse(v)*a),4-j,true);
  }
 }
 void CrownReversal(float w,float t,float a){
  var p=V(146,-317);
  float turn=Ease(t/.346f);
  float phase=1.63f*w-4.76f*turn;
  var rim=new Color("c4a2ee");
  canvas.DrawCircle(p,86,Alpha(crownInk,.85f*a));
  // Two counter-rotating discontinuities reverse at resolution. The five
  // articulated gauntlet tips curl inward instead of pointing at an enemy.
  for(int s=-1;s<=1;s+=2){
   float begin=phase*s+s*1.3f;
   canvas.DrawArc(p,105+s*14,begin,begin+3.97f,42,Alpha(rim,a),3,true);
   var axis=Vector2.Right.Rotated(begin);
   var point=p+axis*(105+s*14);
   canvas.DrawColoredPolygon([point-axis*8,point+axis.Orthogonal()*26,point+axis*8],Alpha(crownSnow,a));
  }
  for(int i=-2;i<=2;i++){
   float length=85-10*Math.Abs(i);
   var joint=p+V(i*23,82);
   var d=Vector2.Up.Rotated(.19f*i+.32f);
   var mid=joint+d*length;
   var tip=mid+d.Rotated(-.68f*turn-.16f*i)*length*.62f;
   var n=d.Orthogonal()*9;
   canvas.DrawPolyline([joint,mid,tip],Alpha(crownInk,a),17,true);
   canvas.DrawPolyline([joint+n,mid+n,tip],Alpha(rim,a),2,true);
   canvas.DrawLine(mid-n,mid+n,Alpha(crownSky,a),3,true);
   canvas.DrawColoredPolygon([tip-n,tip+(tip-mid)*.64f,tip+n],Alpha(crownSky,a));
  }
  float slit=1-.88f*Pulse(t/.32f);
  canvas.DrawLine(p-V(49*slit,0),p+V(49*slit,0),Alpha(riftBlood,a),4,true);
 }
 void CrownPendant(float w,float t,float a){
  crownEgg??=Art.Tex("egg");
  var link=V(127,-418);
  float angle=.36f*MathF.Sin(3.1f*w+13*t)*MathF.Exp(-3.2f*t);
  var direction=Vector2.Down.Rotated(angle);
  var gem=link+direction*87;
  float shine=Pulse(t/.52f);
  for(int s=-1;s<=1;s+=2){
   var start=link+V(46*s,-16);
   canvas.DrawLine(start,gem-direction*36,Alpha(crownInk,a),5,true);
   canvas.DrawLine(start,gem-direction*36,Alpha(crownSun,a),1.6f,true);
  }
  canvas.DrawCircle(gem,60+26*shine,Alpha(crownSun,(.14f+.22f*shine)*a));
  for(int j=0;j<15;j++){
   var ray=Vector2.Right.Rotated(j*Mathf.Tau/15+t*.68f);
   var point=gem+ray*(52+22*shine);
   var rim=ray.Orthogonal()*4;
   canvas.DrawColoredPolygon([point-rim,point+ray*(11+shine*(37+j%3*19)),point+rim],Alpha(crownSun,a));
  }
  if(crownEgg==null)return;
  float size=83+13*shine;
  canvas.DrawSetTransform(gem,angle);
  canvas.DrawTextureRect(crownEgg,new Rect2(-size/2,-size/2,size,size),false,Alpha(Colors.White,a));
  canvas.DrawSetTransform(Vector2.Zero);
 }
 void CrownFarewell(float w,float t,float a){
  var sun=V(112,-352);
  float flare=Pulse(t/.43f);
  canvas.DrawCircle(sun,95+46*flare,Alpha(crownSun,.23f*a));
  for(int i=-3;i<=3;i++){
   var top=sun+V(i*82,69+27*MathF.Sin(i*2.23f));
   var left=top+V(-119,126);
   var right=top+V(127,126);
   canvas.DrawColoredPolygon([left,top,right],Alpha(crownSteel,a*.83f));
   canvas.DrawColoredPolygon([left,top,top+V(16,46)],Alpha(crownSnow,.88f*a));
  }
  for(int i=-2;i<=2;i++){
   var pine=sun+V(i*107+18,73+24*(i%2));
   for(int j=0;j<3;j++){
    var q=pine+V(0,j*41);
    canvas.DrawColoredPolygon([q,q+V(-21-9*j,78),q+V(21+9*j,78)],Alpha(crownInk,.76f*a));
   }
  }
  for(int s=-1;s<=1;s+=2){
   var hilt=sun+V(s*202,159);
   var tip=sun+V(s*(104*(1-w)+127*Ease(t/.41f)),62*(1-w)+71*Ease(t/.41f));
   var normal=(tip-hilt).Normalized().Orthogonal();
   canvas.DrawLine(hilt-normal*27,hilt+normal*27,Alpha(crownSun,a),5,true);
   canvas.DrawColoredPolygon([hilt-normal*8,tip,hilt+normal*8],Alpha(crownSnow,a));
   canvas.DrawLine(hilt-normal*8,tip,Alpha(crownSky,a),2,true);
  }
  canvas.DrawCircle(sun,18+14*flare,Alpha(crownSnow,a));
  for(int j=0;j<13;j++){
   var d=Vector2.Right.Rotated(j*2.4f);
   canvas.DrawLine(sun,sun+d*(31+flare*(71+j%5*16)),Alpha(crownSun,a),2,true);
   var flake=sun+V((j*107)%491-245+39*t,(j*61)%228-44+95*t);
   canvas.DrawCircle(flake,1.8f+j%3,Alpha(crownSnow,a));
  }
 }
}
