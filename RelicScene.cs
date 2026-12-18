namespace WhiteHawk;
public sealed partial class Motion {
 // Registration is in 472 x 359 proof coordinates of the project's 1000 x
 // 760 portraits. Rigid pieces turn at the wrist or hinge, not at the crop.
 sealed class RelicPiece {
  public readonly int key;
  public readonly Vector2[] shape,uv;
  public RelicPiece(int key,Vector2 pivot,params Vector2[] outline){
   this.key=key;
   shape=Array.ConvertAll(outline,x=>x-pivot);
   uv=Array.ConvertAll(outline,x=>x/V(472,359));
  }
 }
 static readonly RelicPiece[] RelicCuts=[
  new(4,V(230,169),V(148,220),V(176,204),V(179,182),V(196,177),V(197,143),V(209,141),V(212,113),V(223,110),V(230,94),V(235,111),V(235,128),V(247,124),V(251,111),V(257,115),V(261,110),V(266,119),V(265,151),V(272,157),V(272,186),V(285,190),V(285,202),V(304,206),V(305,224),V(265,234),V(227,223),V(181,234)),
  new(23,V(251,167),V(60,108),V(91,54),V(133,21),V(207,4),V(345,4),V(398,23),V(438,75),V(466,149),V(455,237),V(417,309),V(366,348),V(224,356),V(140,319),V(76,246),V(53,164)),
  new(44,V(201,192),V(168,122),V(202,116),V(341,83),V(372,67),V(425,57),V(468,58),V(468,240),V(422,245),V(352,238),V(224,247),V(188,224)),
  new(44,V(201,192),V(14,126),V(20,114),V(73,91),V(81,76),V(100,80),V(163,118),V(190,163),V(223,194),V(222,232),V(208,245),V(168,248),V(128,233),V(95,250),V(71,245),V(57,229),V(34,223),V(30,212),V(14,213),V(21,162)),
  new(63,V(312,277),V(261,22),V(285,6),V(309,9),V(332,36),V(337,83),V(365,129),V(413,235),V(416,263),V(396,281),V(323,302),V(292,289),V(298,245),V(359,231),V(325,131),V(310,96),V(276,76),V(262,38),V(270,29),V(283,54),V(287,25)),
  new(63,V(312,277),V(16,316),V(49,295),V(114,291),V(142,302),V(216,281),V(249,250),V(269,242),V(288,261),V(344,263),V(351,275),V(302,282),V(349,299),V(342,310),V(312,306),V(295,338),V(253,334),V(195,344),V(80,353),V(16,352))
 ];
 readonly Dictionary<int,Texture2D> sceneTextures=new();
 void RelicLayer(int cut,Vector2 pivot,float size,float angle,float a){
  var piece=RelicCuts[cut];
  if(!sceneTextures.TryGetValue(piece.key,out var texture)){
   texture=Art.Tex("card"+piece.key);
   sceneTextures[piece.key]=texture;
  }
  if(texture==null||a<.01f)return;
  canvas.DrawSetTransform(pivot,angle,V(size,size));
  try{canvas.DrawPolygon(piece.shape,new Color[]{Alpha(Colors.White,a)},piece.uv,texture);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 public static float RelicOpacity(float wind,float age)=>age<0?.81f*Ease(wind/.58f):1-Ease((age-.37f)/.21f);
 public static Vector2 RelicFocus(int key,float wind,float age){
  float rise=age<0?Ease(wind):1;
  float t=Ease(age/.58f);
  return key switch{
   4=>V(139+36*rise,-245-56*rise-45*t),
   23=>V(219,-203-49*rise-31*t),
   43=>V(140,-201-64*rise-79*t),
   44=>V(279-89*rise-43*Pulse(t),-156-32*rise),
   59=>V(148,-210-14*rise-22*t),
   63=>V(178+34*rise,-128-44*rise-28*t),
   _=>Vector2.Zero
  };
 }
 void RelicScene(int key,float wind,float age){
  float a=RelicOpacity(wind,age);
  if(a<.006f)return;
  var p=RelicFocus(key,wind,age);
  float t=Math.Clamp(age/.58f,0,1);
  float armed=age<0?Ease(wind):1;
  switch(key){
   case 4:CastleVision(p,armed,t,a);break;
   case 23:FateEyes(p,armed,t,a);break;
   case 43:BeforeSun(p,armed,t,a);break;
   case 44:IronWrist(p,armed,t,a);break;
   case 59:SpiralWell(p,armed,t,a);break;
   case 63:RecoveredGrip(p,armed,t,a);break;
  }
 }
 void CastleVision(Vector2 p,float wind,float t,float a){
  var glow=p+V(18,-39);
  canvas.DrawCircle(glow,93,Alpha(EmberHoney,a*.17f));
  for(int j=0;j<13;j++){
   var d=Vector2.Right.Rotated(-2.88f+.22f*j);
   float reach=84+31*(j%3)+Pulse(t)*63;
   var basePt=glow+d*29;
   var tip=glow+d*reach;
   canvas.DrawColoredPolygon([basePt-d.Orthogonal()*9,tip,basePt+d.Orthogonal()*9],Alpha(EmberHoney,.43f*a));
  }
  RelicLayer(0,p,1.22f,0,a);
  for(int i=0;i<8;i++){
   float v=Ease((wind+t*.8f-i*.09f)/.87f);
   if(v<.02f)continue;
   var step=p+V(-22-i*9,65+i*17);
   var edge=V((18+i*5)*v,0);
   canvas.DrawLine(step-edge,step+edge,Alpha(EmberNight,a),7,true);
   canvas.DrawLine(step-edge,step+edge,Alpha(EmberHoney,a),2,true);
  }
  DawnGlint(p+V(0,-89),a*Pulse(t),51);
 }
 void FateEyes(Vector2 p,float wind,float t,float a){
  // Eyelids are local shutters matching the two oblique sockets. The seal
  // opens only after play, then the tears trail from separate corners.
  const float scale=.56f;
  var red=new Color("771e22");
  canvas.DrawCircle(p,121,Alpha(EmberNight,a*.75f));
  RelicLayer(1,p,scale,0,a);
  float open=Ease((t-.035f)/.3f);
  for(int i=0;i<2;i++){
   var eye=p+(i==0?V(-71,-45):V(117,-100))*scale;
   var d=Vector2.Right.Rotated(i==0?-.51f:.19f);
   var n=d.Orthogonal();
   for(int side=-1;side<=1;side+=2){
    float gap=(1-open)*(1-.16f*wind);
    if(gap<.02f)continue;
    var lip=eye+n*(side*(1-gap)*16);
    canvas.DrawLine(lip-d*21,lip+d*21,Alpha(red,a),18*gap,true);
    canvas.DrawLine(lip-d*25,lip+d*25,Alpha(EmberNight,a),2,true);
   }
   DawnGlint(eye,a*Pulse(t/.57f),29);
   if(open<.05f)continue;
   var corner=eye+V(i==0?-7:14,19);
   var end=corner+V(i==0?17:26,(i==0?103:57)*Ease((t-.135f)/.72f));
   canvas.DrawLine(corner,end,Alpha(EmberNight,a*open),5,true);
   canvas.DrawCircle(end,5,Alpha(EmberNight,a*open));
   canvas.DrawCircle(end-V(1,2),1.5f,Alpha(EmberHoney,a*open));
  }
 }
 void BeforeSun(Vector2 p,float wind,float t,float a){
  var blue=new Color("6ba4cc");
  float dawn=Ease(t/.66f);
  float radius=33+22*dawn;
  canvas.DrawCircle(p,radius+23,Alpha(blue,.23f*a));
  canvas.DrawCircle(p,radius,Alpha(EmberHoney,a*dawn));
  canvas.DrawArc(p,radius,Mathf.Pi,Mathf.Tau,24,Alpha(EmberAsh,a),3,true);
  for(int side=-1;side<=1;side+=2){
   for(int i=0;i<4;i++){
    var prev=p+V(side*(14+101*dawn),195-i*29);
    for(int j=1;j<=12;j++){
     float f=j/12f;
     float wave=MathF.Sin(f*7+wind*3+i*.76f-t*5);
     var point=p+V(side*(14+101*dawn+124*f+23*wave),195-i*29-212*f);
     float width=(5+13*Pulse(f))*(1-.72f*dawn);
     canvas.DrawLine(prev,point,Alpha(blue,a*.41f),width,true);
     canvas.DrawLine(prev,point,Alpha(EmberAsh,.78f*a),1.7f,true);
     prev=point;
    }
   }
   var tip=p+V(side*(78+124*dawn),0);
   canvas.DrawLine(p,tip,Alpha(EmberHoney,a*dawn),2.4f,true);
  }
  DawnGlint(p,a*Pulse(t),93);
 }
 void IronWrist(Vector2 p,float wind,float t,float a){
  // The fist and forearm share the rivet, not a sliding texture seam.
  float rotation=.24f*(1-wind)-.22f*Pulse(t/.36f);
  var rim=new Color("e78046");
  var offset=V(6,34)*.78f;
  var bolt=p+offset;
  RelicLayer(2,p,.78f,0,a);
  RelicLayer(3,bolt-offset.Rotated(rotation),.78f,rotation,a);
  for(int i=0;i<3;i++){
   float phase=i*2.094f+wind*1.8f-t*4.1f;
   canvas.DrawArc(bolt,21,phase,phase+1.62f,13,Alpha(rim,a),3,true);
  }
  if(t>0){
   IronSparks(bolt,t,rim,a,12);
   float gleam=Pulse(t/.82f);
   var cut=p+V(25+135*Ease(t/.82f),-45);
   canvas.DrawLine(cut-V(7,19),cut+V(8,17),Alpha(Colors.White,a*gleam),3,true);
  }
 }
 // Stone steps rise on a projected helix. The handedness stays constant
 // while the stair turns. No tokens appear before an actual selection.
 public static Vector2 RelicStep(int index,float phase){
  float angle=index*.476f+phase;
  float r=50+index*4.1f;
  return V(r*MathF.Cos(angle),75-index*7.5f+.33f*r*MathF.Sin(angle));
 }
 void SpiralWell(Vector2 p,float wind,float t,float a){
  float phase=wind*.84f+Ease(t)*2.62f;
  canvas.DrawCircle(p+V(0,37),73,Alpha(EmberNight,.78f*a));
  var steps=new Vector2[4];
  for(int i=0;i<29;i++){
   float angle=i*.476f+phase;
   var point=p+RelicStep(i,phase);
   var d=V(MathF.Cos(angle),.33f*MathF.Sin(angle));
   var across=V(-MathF.Sin(angle),.33f*MathF.Cos(angle));
   var inside=point-d*18;
   var outside=point+d*18;
   var edge=across*(11+i*.92f);
   steps[0]=inside-edge*.7f;steps[1]=outside-edge;steps[2]=outside+edge;steps[3]=inside+edge*.7f;
   var shade=i%3==0?new Color("506176"):new Color("384761");
   canvas.DrawLine(steps[0]+V(0,4),steps[1]+V(0,4),Alpha(EmberNight,a),8,true);
   canvas.DrawColoredPolygon(steps,Alpha(shade,.96f*a));
   canvas.DrawLine(steps[2],steps[3],Alpha(EmberAsh,a*.8f),2,true);
   if(t>0&&Math.Abs(i-28*t)<2)canvas.DrawLine(steps[1],steps[2],Alpha(EmberHoney,a),3,true);
  }
  for(int i=0;i<16;i++){
   float f=i/15f;
   var link=p+V(279*f-136,-152+63*Pulse(f)+22*f+11*Pulse(t));
   var dir=V(10,7*MathF.Cos(f*Mathf.Pi));
   canvas.DrawLine(link-dir,link+dir,Alpha(EmberNight,a),7,true);
   canvas.DrawLine(link-dir,link+dir,Alpha(EmberHoney,a*.72f),i%2==0?2:4,true);
  }
 }
 void RecoveredGrip(Vector2 p,float wind,float t,float a){
  var cold=new Color("8dc4db");
  float clasp=Ease(t/.42f);
  var gap=V(23+28*(1-wind),-8)*(1-clasp);
  RelicLayer(4,p+gap,.78f,.15f*(1-clasp),a);
  RelicLayer(5,p-gap,.78f,-.13f*(1-clasp),a);
  // Bindings converge at the illustrated wrist, then unwind on the return.
  for(int i=0;i<3;i++){
   float f=Math.Clamp((t-i*.055f)/.68f,0,1);
   float alpha=a*Pulse(f);
   if(alpha<.015f)continue;
   float angle=-2.11f-i*.63f;
   canvas.DrawArc(p,42+i*17,angle,angle+5.8f*f,27,Alpha(i==1?EmberHoney:cold,alpha),3-i*.55f,true);
  }
  DawnGlint(p,a*Pulse((t-.285f)/.45f),39);
 }
}
