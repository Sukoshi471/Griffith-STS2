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
  new(44,V(201,192),V(14,126),V(20,114),V(73,91),V(81,76),V(100,80),V(163,118),V(190,163),V(223,194),V(222,232),V(208,245),V(168,248),V(128,233),V(95,250),V(71,245),V(57,229),V(34,223),V(30,212),V(14,213),V(21,162))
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
   23=>V(-18,-467),
   43 or 59 or 63=>V(-47,-478),
   44=>V(-81,-454),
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
  // Window light falls from the keep. A wider pool below, never a sunburst.
  p+=V(-62,-83);
  float reveal=Ease((wind+.62f*t)/.86f);
  var lintel=p+V(-15,-13);
  var stone=new Color("9f7053");
  for(int i=0;i<4;i++){
   float f=i/3f;
   var toe=lintel+V(-41-9*f,107+32*f);
   float width=(14+44*f)*reveal;
   canvas.DrawColoredPolygon([lintel-V(8,0),lintel+V(9,0),toe+V(width,0),toe-V(width,0)],
    Alpha(EmberHoney,a*reveal*(.25f-.05f*i)));
  }
  RelicLayer(0,p,1.32f,0,a);
  // Stair edges carry the light toward the distant gate.
  for(int i=0;i<8;i++){
   float v=Ease((wind+t*1.36f-(7-i)*.087f)/.83f);
   if(v<.01f)continue;
   var step=p+V(-18-6*i,68+6*i+i*i*.66f);
   var edge=V((13+6*i)*v,0);
   var tread=V(-2,2+i*.63f);
   canvas.DrawColoredPolygon([step-edge,step+edge,step+edge+tread,step-edge+tread],Alpha(EmberNight,a*v));
   canvas.DrawLine(step-edge,step+edge,Alpha(stone,a),2,true);
   float light=Pulse((t-.038f*(7-i))/.5f);
   canvas.DrawLine(step-edge,step+edge*.74f,Alpha(EmberHoney,a*(.36f+.61f*light)),1.6f,true);
  }
  var window=p+V(-15,-54);
  canvas.DrawLine(window,window+V(-2,19),Alpha(EmberHoney,a*(.48f+.5f*Pulse(t))),2.6f,true);
 }
 void FateEyes(Vector2 p,float wind,float t,float a){
  // Eyelids are local shutters matching the two oblique sockets. The seal
  // opens only after play, then the tears trail from separate corners.
  const float scale=.56f;
  var red=new Color("771e22");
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
   if(open<.05f)continue;
   var corner=eye+V(i==0?-7:14,19);
   var end=corner+V(i==0?17:26,(i==0?103:57)*Ease((t-.135f)/.72f));
   canvas.DrawLine(corner,end,Alpha(EmberNight,a*open),5,true);
   canvas.DrawCircle(end,5,Alpha(EmberNight,a*open));
   canvas.DrawCircle(end-V(1,2),1.5f,Alpha(EmberHoney,a*open));
  }
 }
 static readonly RelicPiece smokeRoad=new(43,V(232,178),
  V(13,24),V(137,76),V(101,9),V(245,36),V(282,3),V(417,6),V(436,33),V(468,20),V(419,157),V(472,112),
  V(441,235),V(365,355),V(276,333),V(216,355),V(177,281),V(22,218),V(106,207),V(42,160),V(115,165));
 void BeforeSun(Vector2 p,float wind,float t,float a){
  const float scale=.76f;
  Relief(smokeRoad,p,scale,a);
  // The lower cleft in the smoke clears first. Light travels up
  // the blunt left edge of the blade, ending at the raised hilt.
  Vector2 Pin(float x,float y)=>p+V(x-232,y-178)*scale;
  var foot=Pin(277,272);var shoulder=Pin(319,72);
  float pass=Ease(t/.69f);
  if(t>0){
   var front=foot.Lerp(shoulder,pass);
   var trail=foot.Lerp(shoulder,Ease((t-.21f)/.69f));
   if(front.DistanceSquaredTo(trail)>1){
    canvas.DrawLine(trail,front,Alpha(EmberAsh,a*Pulse(t)),4,true);
    canvas.DrawLine(trail,front,Alpha(hotSpine,a*Pulse(t)),1.4f,true);
   }
  }
  for(int i=0;i<3;i++){
   float f=(t-.083f*i)/.83f;
   if(f<=0||f>=1)continue;
   var turn=Pin(222-82*f,280-i*30-71*f);
   var tip=turn+V(-77,-24-8*i);var skirt=turn+V(43,16);
   var lip=turn-V(0,9*Pulse(f));
   canvas.DrawColoredPolygon([skirt,lip,tip,turn+V(0,4)],Alpha(EmberAsh,.52f*a*Pulse(f)));
  }
 }
 void IronWrist(Vector2 p,float wind,float t,float a){
  // The fist and forearm share the rivet, not a sliding texture seam.
  float rotation=.24f*(1-wind)-.22f*Pulse(t/.36f);
  var rim=new Color("e78046");
  var offset=V(6,34)*.78f;
  var bolt=p+offset;
  RelicLayer(2,p,.78f,0,a);
  RelicLayer(3,bolt-offset.Rotated(rotation),.78f,rotation,a);
  if(t>0){
   if(t>.15f)ChipSpray(bolt,V(-.61f,.64f),(t-.15f)/.76f,rim,a,3,44,false);
   float gleam=Pulse(t/.82f);
   var cut=p+V(25+135*Ease(t/.82f),-45);
   canvas.DrawLine(cut-V(7,19),cut+V(8,17),Alpha(Colors.White,a*gleam),3,true);
  }
 }
 static readonly RelicPiece wellPrint=new(59,V(233,177),
  V(11,64),V(79,8),V(130,33),V(230,0),V(269,33),V(397,4),V(368,49),V(469,35),V(421,169),
  V(468,169),V(427,244),V(329,347),V(161,338),V(44,287),V(61,231),V(4,193),V(59,172),V(28,136));
 void SpiralWell(Vector2 p,float wind,float t,float a){
  const float k=.81f;
  Relief(wellPrint,p,k,a);
  Vector2 Pin(float x,float y)=>p+V(x-233,y-177)*k;
  // Each short glint is a link on the lower chain, including its sag.
  for(int i=0;i<21;i++){
   float f=i/21f,age=(t-f*.54f)/.34f;
   if(age>=1||age<=0)continue;
   var link=Pin(21+410*f,177+55*f+10*Pulse(f));
   canvas.DrawLine(link,link+V(6,1),Alpha(EmberHoney,a*Pulse(age)),2.4f,true);
  }
  // Firelight from the two lamps at the lower lip disappears into
  // the shaft. No rotation of the stone or the figures on the rim.
  var torch=Pin(261,293);
  var depth=Pin(267,227);
  float glow=a*Pulse(t);
  if(glow<.002f)return;
  canvas.DrawPolygon([torch+V(-19,2),torch+V(19,4),depth+V(52,-5),depth-V(61,4)],
   [Alpha(EmberHoney,.64f*glow),Alpha(EmberHoney,.49f*glow),Alpha(EmberHoney,0),Alpha(EmberHoney,0)]);
  canvas.DrawLine(torch,torch+V(4,-10-8*Pulse(t*2)),Alpha(hotSpine,glow),3,true);
 }
 static readonly RelicPiece reunion=new(63,V(231,176),
  V(4,246),V(49,169),V(4,168),V(56,48),V(107,3),V(219,7),V(240,38),V(260,2),V(363,8),
  V(339,48),V(462,134),V(425,167),V(468,239),V(425,238),V(451,315),V(268,359),V(148,336),V(14,358),V(63,292));
 void RecoveredGrip(Vector2 p,float wind,float t,float a){
  // Keep both hands and the face together. The bandage catches
  // a travelling edge down to the place where the hands meet.
  const float k=.80f;
  Relief(reunion,p,k,a);
  var palm=p+V(59,-129)*k;
  var elbow=p+V(153,78)*k;
  var hold=p+V(44,102)*k;
  float travel=Ease(t/.78f);
  var glint=travel<.66f?palm.Lerp(elbow,travel/.66f):elbow.Lerp(hold,(travel-.66f)/.34f);
  var tangent=(travel<.66f?elbow-palm:hold-elbow).Normalized();
  if(t>0)canvas.DrawLine(glint-tangent*13,glint+tangent*5,Alpha(EmberHoney,a*Pulse(t/.8f)),2.3f,true);
 }
}
