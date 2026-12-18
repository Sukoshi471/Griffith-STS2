namespace WhiteHawk;

public static partial class FateInk {
 // Registered to eclipse4 at 960x540. The asymmetric ribs stop at the
 // actual membrane tips. Nothing crosses the face, chest or open hands.
 static readonly Color birthCoal=new("110f18"),birthWine=new("92212b"),
  birthFlame=new("ff5c36"),birthIvory=new("ffe5ba"),birthLilac=new("b698ae");
 static float BirthEase(float q){
  q=Math.Clamp(q,0,1);
  return q*q*(3-2*q);
 }
 public static float BirthOpacity(float age)=>age<=0||age>=2.4f?0:BirthEase(age/.22f)*(1-BirthEase((age-1.88f)/.52f));
 static Color BirthColor(Color c,float a)=>new(c.R,c.G,c.B,Math.Clamp(a,0,1));
 static Vector2[] BirthCurve(Vector2 p,Vector2 a,Vector2 b,Vector2 end){
  var points=new Vector2[25];
  for(int i=0;i<points.Length;i++){
   float t=i/24f,r=1-t;
   points[i]=p*(r*r*r)+a*(3*r*r*t)+b*(3*r*t*t)+end*(t*t*t);
  }
  return points;
 }
 static readonly Vector2[][] birthRibs=[
  BirthCurve(new(348,199),new(268,203),new(226,48),new(298,5)),
  BirthCurve(new(588,216),new(672,217),new(726,49),new(653,5)),
  BirthCurve(new(289,5),new(210,10),new(91,51),new(3,109)),
  BirthCurve(new(661,4),new(753,11),new(891,64),new(957,104)),
  BirthCurve(new(285,7),new(129,69),new(59,148),new(2,280)),
  BirthCurve(new(660,8),new(822,75),new(872,111),new(957,237)),
  BirthCurve(new(285,8),new(120,133),new(33,282),new(23,436)),
  BirthCurve(new(657,8),new(796,116),new(887,260),new(894,425)),
  BirthCurve(new(286,9),new(209,98),new(173,279),new(182,465)),
  BirthCurve(new(659,9),new(702,119),new(746,267),new(740,468))
 ];

 // A narrow leading light followed by a second, cooler reflection.
 static void BirthTrace(CanvasItem canvas,Vector2[] rib,float u,float opacity,bool inner){
  if(u<=0||u>=1.52f)return;
  float left=Math.Max(0,u-.52f),right=Math.Min(1,u);
  int start=(int)(left*24),end=Math.Min(24,(int)Math.Ceiling(right*24));
  for(int i=start;i<end;i++){
   float d=u-(i+.5f)/24;
   float core=1-BirthEase((d-.02f)/.20f);
   float glow=opacity*(1-BirthEase((d-.09f)/.43f));
   var p=rib[i];
   var q=rib[i+1];
   canvas.DrawLine(p,q,BirthColor(inner?birthFlame:birthWine,.47f*glow),7,true);
   canvas.DrawLine(p,q,BirthColor(inner?birthIvory:birthLilac,glow*(.42f+.58f*core)),1.1f+1.5f*core,true);
  }
 }

 static void BirthWing(CanvasItem canvas,int side,float age,float opacity){
  // The tips stay pinned. A pressure fold sweeps across each bay between
  // pairs of neighboring ribs and dissipates before the trailing edge.
  for(int i=0;i<3;i++){
   float q=BirthEase((age-.55f-.092f*(2-i)-.03f*side)/.69f);
   if(q<=0||q>=1)continue;
   int index=2+side+2*i;
   var top=birthRibs[index];
   var bottom=birthRibs[index+2];
   float strength=opacity*Mathf.Sin(q*Mathf.Pi);
   var last=top[1].Lerp(bottom[1],q);
   for(int j=4;j<=22;j+=3){
    float r=j/24f;
    float wave=q+.14f*Mathf.Sin(r*4.1f)*Mathf.Sin(q*Mathf.Pi);
    var tip=top[j].Lerp(bottom[j],wave);
    float ink=strength*r*(1-r);
    canvas.DrawLine(last,tip,BirthColor(birthCoal,1.64f*ink),17+24*r,true);
    canvas.DrawLine(last,tip,BirthColor(birthLilac,.96f*ink),2.1f,true);
    last=tip;
   }
  }
 }

 static void BirthRubble(CanvasItem canvas,float age,float opacity){
  for(int i=0;i<26;i++){
   int side=i%2;
   float q=Math.Clamp((age-.73f-(i*13%17)*.031f)/1.02f,0,1);
   if(q<=0||q>=1)continue;
   float drive=1-(1-q)*(1-q);
   float x=45+(i*67%212);
   float y=514-(i*11%34);
   var p=new Vector2(side==0?x:960-x,y);
   p+=new Vector2((side==0?-1:1)*(16+i%6*7)*drive,-(142+17*(i%7))*drive+123*q*q);
   if(p.X<10||p.X>950)continue;
   float a=opacity*Mathf.Sin(q*Mathf.Pi);
   var dir=Vector2.Right.Rotated(i*2.4f+(i%3-1)*5*q);
   if(i%3==0){
    var d=dir*(3+i%5);
    var n=d.Orthogonal()*.58f;
    canvas.DrawColoredPolygon([p-d,p+n,p+d*.62f,p-n*.79f],BirthColor(birthCoal,a));
    canvas.DrawLine(p-d,p+n,BirthColor(birthFlame,.94f*a),1.2f,true);
   }else{
    canvas.DrawLine(p,p+new Vector2(side==0?3:-3,5+11*drive),BirthColor(birthFlame,a),1.9f,true);
    canvas.DrawCircle(p,1.65f,BirthColor(birthIvory,a));
   }
  }
 }

 internal static void Birth(CanvasItem canvas,float age){
  float a=BirthOpacity(age);
  if(a<.002f)return;
  var sun=new Vector2(482,153);
  float beat=BirthEase(age/.38f)*(1-BirthEase((age-.41f)/.47f));
  float back=BirthEase((age-1.13f)/.19f)*(1-BirthEase((age-1.32f)/.54f));
  for(int side=0;side<2;side++){
   float angle=side==0?3.015f:-1.064f;
   float end=side==0?4.213f:.114f;
   float light=a*(.81f*beat+.48f*back);
   canvas.DrawArc(sun,169,angle,end,34,BirthColor(birthFlame,.6f*light),13,true);
   canvas.DrawArc(sun,169,angle,end,34,BirthColor(birthIvory,light),2.4f,true);
   BirthWing(canvas,side,age,a);
   BirthTrace(canvas,birthRibs[side],(age-.095f)/.39f,a,true);
   for(int j=0;j<4;j++){
    var rib=birthRibs[2+side+j*2];
    float start=.45f+.057f*j+.025f*side;
    BirthTrace(canvas,rib,(age-start)/(.37f+.095f*j),a,false);
   }
   // Release a travelling ember along the underside of each scallop.
   for(int j=0;j<2;j++){
    float q=BirthEase((age-1.02f-j*.14f)/.56f);
    if(q<=0||q>=1)continue;
    var from=birthRibs[8+side][24];
    var to=j==0?birthRibs[6+side][24]:new Vector2(side==0?258:664,477);
    var p=from.Lerp(to,q)-new Vector2(0,(j==0?113:53)*Mathf.Sin(q*Mathf.Pi));
    float power=a*Mathf.Sin(q*Mathf.Pi);
    canvas.DrawCircle(p,7,BirthColor(birthFlame,.36f*power));
    canvas.DrawCircle(p,2.4f,BirthColor(birthIvory,power));
   }
  }
  BirthRubble(canvas,age,a);
 }
}
