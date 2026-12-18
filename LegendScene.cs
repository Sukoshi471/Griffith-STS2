namespace WhiteHawk;
public sealed partial class Motion {
 // Far field, moving subject and foreground are separate registrations.
 // No source card border or labels enter the battlefield.
 static readonly RelicPiece[] LegendParts=[
  new(77,V(239,177),V(80,85),V(166,31),V(379,62),V(410,210),V(315,266),V(299,215),V(278,190),V(244,178),V(211,188),V(188,210),V(182,257),V(95,278)),
  new(77,V(238,234),V(231,180),V(259,185),V(295,215),V(299,288),V(271,345),V(149,326),V(211,240)),
  new(77,V(61,221),V(4,110),V(28,96),V(54,155),V(79,154),V(112,212),V(89,256),V(151,294),V(179,353),V(27,353)),
  new(78,V(227,182),V(12,125),V(88,26),V(221,0),V(273,92),V(249,140),V(285,176),V(237,229),V(270,299),V(192,354),V(54,327)),
  new(78,V(227,182),V(221,0),V(444,18),V(469,200),V(381,341),V(192,354),V(270,299),V(237,229),V(285,176),V(249,140),V(273,92)),
  new(79,V(168,180),V(1,111),V(62,37),V(91,101),V(174,54),V(224,22),V(213,112),V(162,171),V(139,224),V(81,301),V(5,326)),
  new(79,V(308,179),V(296,101),V(357,2),V(411,14),V(469,56),V(467,302),V(388,332),V(401,269),V(354,225),V(382,183),V(294,209)),
  new(80,V(265,189),V(115,160),V(190,116),V(199,63),V(210,62),V(212,113),V(242,104),V(249,36),V(272,22),V(351,44),V(342,71),V(399,80),V(423,26),V(444,68),V(464,227),V(383,293),V(244,264),V(163,213)),
  new(80,V(123,246),V(1,195),V(43,179),V(3,86),V(32,77),V(59,129),V(77,96),V(117,85),V(152,120),V(139,181),V(196,215),V(228,259),V(401,349),V(48,353),V(1,306)),
  new(81,V(266,232),V(99,208),V(220,7),V(444,5),V(387,190),V(319,306),V(102,257)),
  new(81,V(266,232),V(166,312),V(238,281),V(237,169),V(356,150),V(407,126),V(369,218),V(352,321),V(364,329),V(343,358),V(167,358)),
  new(86,V(230,157),V(5,176),V(135,104),V(139,64),V(166,50),V(183,64),V(211,61),V(232,32),V(262,51),V(264,83),V(387,106),V(420,76),V(469,90),V(469,182),V(24,274)),
  new(86,V(230,236),V(5,254),V(148,230),V(237,229),V(391,200),V(469,177),V(459,278),V(261,328),V(54,347))
 ];
 void LegendLayer(int cut,Vector2 p,float z,float turn,float a){
  if(a<.01f)return;
  var part=LegendParts[cut];
  if(!sceneTextures.TryGetValue(part.key,out var tex)){
   tex=Art.Tex("card"+part.key);
   sceneTextures[part.key]=tex;
  }
  if(tex==null)return;
  canvas.DrawSetTransform(p,turn,V(z,z));
  try{canvas.DrawPolygon(part.shape,new Color[]{Alpha(Colors.White,a)},part.uv,tex);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 public static float LegendOpacity(float wind,float age)=>age<0?
  Ease(wind/.6f)*(.68f+.32f*Ease((wind-.6f)/.4f)):1-Ease((age-.34f)/.24f);
 public static int LegendRider(float age)=>age<.02f?120:age<.155f?121:age<.235f?122:age<.33f?121:122;
 void LegendScene(int key,float wind,float age){
  float a=LegendOpacity(wind,age);
  if(a<.005f)return;
  float w=age<0?Ease(wind):1,t=Math.Max(age,0),outward=Ease(t/.48f);
  float flash=Pulse(t/.23f);
  switch(key){
   case 77:{
    // The company emerges under the arch. A nearer parapet moves against it.
    var arch=V(152,-242-62*w);
    LegendLayer(1,arch+V(-37*outward,38+22*w+48*outward),.72f+.28f*w+.37f*outward,0,a);
    LegendLayer(0,arch,.97f+.06f*w,0,a);
    LegendLayer(2,arch+V(-120-63*w-69*outward,83),1.13f,0,a);
    for(int j=0;j<3;j++){
     float q=Ease((t-.048f*j)/.21f);
     var tip=arch+V(44+j*61+43*q,105-29*j-38*w-68*q);
     canvas.DrawLine(tip,tip+V(-22,119),Alpha(dawnGold,a),2,true);
     var corner=tip+V(-43-51*q,12+6*Mathf.Sin((float)clock*6+j));
     canvas.DrawColoredPolygon([tip,corner,corner+V(24,11),corner+V(4,28),tip+V(-5,30)],Alpha(dawnSteel,a));
     canvas.DrawLine(tip,corner,Alpha(dawnPearl,a),2,true);
     DawnGlint(tip,a*(.38f+.62f*Pulse(q)),39);
    }
    break;
   }
   case 78:{
    // Close a jagged ravine on the small white figure's side of the cut.
    var p=V(113,-243-29*w);
    float rift=63-34*w-29*Ease(t/.145f);
    float flare=Pulse((t-.12f)/.25f);
    canvas.DrawPolyline([p+V(-6,-180),p+V(46,-90),p+V(22,-42),p+V(58,-6),p+V(10,47),p+V(43,117),p+V(-35,172)],Alpha(new Color("c30d25"),a),11+rift*1.5f,true);
    for(int s=-1;s<=1;s+=2)LegendLayer(s<0?3:4,p+V(s*rift,s*rift*.36f),1,-s*rift*.003f,a);
    var heart=p+V(96+rift,-74);
    for(int j=0;j<9;j++){
     var dir=Vector2.Right.Rotated(.698f*j+t);
     float d=118*(1-w*.42f)*(1-Ease(t/.145f))+7+85*flare;
     canvas.DrawLine(heart+dir*d,heart+dir*d*.58f,Alpha(j%2==0?dawnGold:new Color("ff474a"),a),2,true);
    }
    DawnGlint(heart,a*(.25f+.75f*flare),64);
    break;
   }
   case 79:{
    var p=V(121,-243);
    float rush=Ease((t-.01f)/.36f);
    float gap=117-75*w+65*rush;
    for(int s=-1;s<=1;s+=2)LegendLayer(s<0?5:6,p+V(s*(68+gap),-32*w+22*rush),1,s*(.13f*w-.35f*rush),a*.86f);
    var foot=p+V(-119+45*w+242*rush,119-46*Pulse(rush));
    Draw(LegendRider(age),foot,199+26*w+36*rush,a,false,true);
    if(t>.015f){
     var point=foot+V(107,-92);
     canvas.DrawLine(point-V(136*rush,-18),point,Alpha(dawnPearl,a*flash),4,true);
     DawnGlint(point,a*flash,52);
    }
    break;
   }
   case 80:{
    var hill=V(197,-237-65*w);
    LegendLayer(7,hill,.91f,0,.92f*a);
    LegendLayer(8,hill+V(-109-59*w-57*outward,132-22*w),.96f+.18f*w,0,a);
    for(int i=0;i<12;i++){
     float q=(i*.41f+.63f*(float)clock+t)%1;
     var p=hill+V(201-i*31-101*q,-137+239*q);
     canvas.DrawLine(p,p+V(-9-24*flash,6),Alpha(dawnPearl,a*Pulse(q)),2,true);
    }
    // Steel strikes the snow in staggered beats, then remains planted.
    for(int i=0;i<3;i++){
     float drop=Ease((t-.063f*i)/.117f);
     var h=hill+V(-61+104*i,1+i*31-92*(1-drop));
     var d=V((i-1)*.19f,1).Normalized();
     var n=d.Orthogonal();
     float light=a*(.26f+.74f*drop);
     canvas.DrawColoredPolygon([h-n*7,h+n*7,h+d*105],Alpha(dawnSteel,light));
     canvas.DrawLine(h+n*7,h+d*105,Alpha(dawnPearl,light),2,true);
     canvas.DrawLine(h-n*20,h+n*20,Alpha(dawnGold,light),5,true);
     canvas.DrawLine(h,h-d*32,Alpha(dawnSteel,light),6,true);
     DawnGlint(h+d*105,a*Pulse((t-.063f*i-.09f)/.15f),42);
    }
    break;
   }
   case 81:{
    var p=V(132,-175-66*w);
    LegendLayer(9,p+V(-61*w,-47*outward),.98f,-.11f*(1-w),a*.84f);
    LegendLayer(10,p+V(72-47*w,68*(1-w)-37*outward),1.1f,0,a);
    for(int i=0;i<6;i++){
     float q=Ease((t-.021f*i)/.39f);
     var c=p+V(-124+i*42+104*q,-12-i*16-71*q);
     float wing=Mathf.Sin((float)clock*9+i+q*5)*12;
     for(int s=-1;s<=1;s+=2)
      canvas.DrawPolyline([c,c+V(s*9,wing-5),c+V(s*24,wing*1.5f)],Alpha(dawnPearl,a),2.5f,true);
    }
    DawnGlint(p+V(94,-77-37*outward),a*flash,78);
    break;
   }
   case 86:{
    var p=V(118,-189-98*w);
    LegendLayer(11,p,.99f,0,a);
    LegendLayer(12,p+V(-33+39*w,135-53*w-22*Ease(t/.14f)),1.08f,0,a);
    for(int j=0;j<4;j++){
     float q=Ease((t-.044f*j)/.25f);
     var origin=p+V(-110+j*87,71-j*13);
     var tip=origin+V(119+31*j,-125+13*j)*q+V(0,-67*Pulse(q));
     if(q>.01f&&q<1){
      var d=V(119+31*j,-125+13*j-210*Mathf.Cos(q*Mathf.Pi)).Normalized();
      canvas.DrawLine(tip,tip-d*55,Alpha(dawnGold,a),2,true);
      canvas.DrawColoredPolygon([tip+d*10,tip+d.Orthogonal()*4,tip-d.Orthogonal()*4],Alpha(dawnPearl,a));
     }
     DawnGlint(origin,a*(.35f+.65f*Pulse(q*2)),36);
    }
    break;
   }
  }
 }
}
