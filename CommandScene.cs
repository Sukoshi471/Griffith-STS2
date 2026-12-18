namespace WhiteHawk;
public sealed partial class Motion {
 // Portrait-space joints. Swords turn about the grip; the left boot on the
 // duelling sheet stays registered to the broad edge of the other blade.
 static readonly RelicPiece[] CommandCuts=[
  new(50,V(241,179),V(62,69),V(120,4),V(470,3),V(470,240),V(217,353),V(162,352),V(182,308),V(194,289),V(178,248),V(149,288),V(131,278),V(129,264),V(91,269),V(87,257),V(109,205),V(98,162),V(105,134)),
  new(51,V(153,215),V(72,243),V(95,197),V(83,179),V(112,152),V(82,114),V(94,76),V(132,47),V(182,46),V(241,4),V(216,28),V(300,4),V(219,51),V(192,62),V(230,130),V(247,201),V(275,254),V(267,350),V(143,350),V(117,308)),
  new(51,V(147,211),V(73,225),V(109,196),V(156,178),V(209,145),V(230,111),V(338,70),V(370,31),V(427,4),V(427,22),V(416,42),V(425,44),V(386,92),V(354,100),V(298,170),V(252,174),V(178,235),V(89,251),V(81,273)),
  new(52,V(262,241),V(132,2),V(188,27),V(285,228),V(274,233),V(285,270),V(276,270),V(259,242),V(237,241),V(109,50)),
  new(53,V(265,130),V(135,49),V(215,29),V(246,7),V(440,109),V(383,202),V(242,167),V(200,220),V(121,151)),
  new(53,V(47,211),V(4,198),V(32,168),V(69,186),V(60,213),V(46,222),V(52,248),V(21,251),V(32,220),V(9,210)),
  new(54,V(81,255),V(0,185),V(57,164),V(91,179),V(108,220),V(96,269),V(126,302),V(130,327),V(202,357),V(0,357)),
  new(54,V(406,99),V(371,0),V(470,0),V(471,151),V(439,174),V(419,162),V(424,142),V(413,139),V(414,122),V(394,127),V(399,97),V(384,65)),
  new(54,V(264,125),V(138,55),V(256,116),V(270,110),V(267,124),V(281,137),V(269,141),V(260,132),V(250,135),V(250,126)),
  new(55,V(150,279),V(55,320),V(99,199),V(85,166),V(102,125),V(88,89),V(72,90),V(63,116),V(75,131),V(52,156),V(35,132),V(47,112),V(65,74),V(121,41),V(171,30),V(189,50),V(175,82),V(153,85),V(177,153),V(213,202),V(196,205),V(178,184),V(154,259),V(178,280),V(137,286),V(130,226),V(76,317)),
  new(55,V(150,279),V(2,346),V(241,253),V(256,275),V(287,207),V(280,190),V(319,151),V(291,146),V(277,121),V(299,94),V(333,89),V(377,124),V(383,206),V(468,306),V(468,357),V(402,357),V(361,291),V(286,340),V(292,357),V(250,357),V(245,308),V(4,355)),
  new(56,V(160,152),V(5,80),V(74,3),V(213,1),V(267,89),V(244,238),V(175,275),V(35,139)),
  new(56,V(258,259),V(2,343),V(53,248),V(94,223),V(165,277),V(221,256),V(255,105),V(322,33),V(470,2),V(471,355),V(0,355))
 ];
 public static float CommandOpacity(float wind,float age)=>MarchOpacity(wind,age);
 public static float CommandSwordAngle(float wind,float age){
  float draw=Ease((wind-.35f)/.65f);
  return .18f-.53f*draw-.13f*Ease(age/.10f)+2.82f*Ease((age-.10f)/.11f)-.10f*Ease((age-.29f)/.22f);
 }
 void CommandScene(int key,float wind,float age){
  float a=CommandOpacity(wind,age);
  if(a<.01f)return;
  if(!sceneTextures.TryGetValue(key,out var tex))sceneTextures[key]=tex=Art.Tex("card"+key);
  void Cut(int i,Vector2 pivot,float size,float rotation=0,float opacity=1,bool flip=false){
   if(tex==null)return;
   var piece=CommandCuts[i];
   canvas.DrawSetTransform(pivot,rotation,V(flip?-size:size,size));
   try{canvas.DrawPolygon(piece.shape,new Color[]{Alpha(Colors.White,a*opacity)},piece.uv,tex);}
   finally{canvas.DrawSetTransform(Vector2.Zero);}
  }
  float t=Ease(age/.58f),snap=Ease(age/.145f),draw=Ease(wind),kick=Pulse(age/.28f);
  var gold=Alpha(PennonSun,a);var ice=Alpha(MarchAsh,a);var dark=Alpha(PennonInk,.91f*a);
  switch(key){
   case 50:{
    var p=V(39+71*draw+75*snap,-237-28*draw);
    for(int j=0;j<7;j++){
     var q=p+V(127-j*13,96-j*33);
     canvas.DrawColoredPolygon([q,q+V(-292,64),q+V(-285,88)],j%2==0?dark:Alpha(PennonRed,a));
    }
    float s=.73f+.17f*kick;
    Cut(0,p,s,0,1,true);
    var eye=p+V(92,3)*s;
    canvas.DrawLine(eye,eye+V(167*kick,-21*kick),Alpha(PennonSun,a*kick),3,true);
    DawnGlint(eye,kick*a,41);
    break;
   }
   case 51:{
    var p=V(158,-167-37*draw-21*snap);
    float angle=.54f*(1-.51f*draw)-.31f*snap;
    for(int j=0;j<4;j++){
     var q=p+V(35,-107+j*23);
     canvas.DrawColoredPolygon([q,q+V(-198-89*snap,j*14+36),q+V(-22,52)],Alpha(j%2==0?PennonRed:PennonInk,a*.91f));
    }
    Cut(1,p,.83f);
    Cut(2,p+V(-5,-3),.83f,angle);
    var hand=p+V(-5,-3)+V(280,-204).Rotated(angle)*.83f;
    if(kick>.01f)canvas.DrawArc(p,274,.25f-.92f*snap,.27f,19,Alpha(PennonSun,a*kick),4,true);
    DawnGlint(hand,a*kick,44);
    break;
   }
   case 52:{
    float fall=Ease((age-.10f)/.11f);
    float hit=Pulse((age-.21f)/.29f);
    var h=V(107+25*fall,-137-15*draw+24*fall);
    var tip=V(-130,-239)*.86f;
    var theta=CommandSwordAngle(wind,age);
    if(age>.10f&&age<.29f){
     float trail=a*Pulse((age-.10f)/.19f);
     float rad=tip.Angle();
     canvas.DrawArc(h,222,rad-.48f,rad+theta,30,Alpha(PennonInk,trail*.81f),24,true);
     canvas.DrawArc(h,234,rad-.48f,rad+theta,30,Alpha(MarchAsh,trail),4,true);
     Cut(3,h,.86f,CommandSwordAngle(wind,age-.04f),.25f);
    }
    Cut(3,h,.86f,theta);
    var end=h+tip.Rotated(theta);
    DawnGlint(end,a*draw*(1-fall)*.74f,28);
    if(age>=.21f){
     var q=V(132,-128)+tip.Rotated(2.34f);
     float burst=Ease((age-.21f)/.25f);
     for(int j=0;j<13;j++){
      var d=Vector2.Right.Rotated(-.15f-.233f*j);
      var x=q+d*(burst*(70+j%4*23));
      canvas.DrawLine(x-d*(18+16*hit),x,Alpha(j%2==0?PennonSun:MarchAsh,a*(1-burst)),3,true);
     }
     DawnGlint(q,a*(1-burst),98);
    }
    break;
   }
   case 53:{
    var p=V(179,-175-42*draw-16*t);
    Cut(4,p,1.12f);
    Cut(5,p+V(-145,11-38*t),1.37f,.26f-.51f*t);
    var spine=p+V(2,-15);
    float turn=Ease(age/.36f);
    var turnEdge=V(56*MathF.Cos(turn*MathF.PI),18-48*Pulse(turn));
    var page=V(-26,46);
    if(Math.Abs(turnEdge.Cross(page))>115){
     canvas.DrawColoredPolygon([spine,spine+turnEdge,spine+turnEdge+page,spine+page],Alpha(PennonPearl,.88f*a));
     for(int j=1;j<5;j++)canvas.DrawLine(spine+page*j/6+turnEdge*.1f,spine+page*j/6+turnEdge*.8f,dark,1,true);
    }
    for(int j=0;j<3;j++)DawnGlint(p+V(105+j*16,-85+j%2*19),a*(.56f+.39f*kick),21);
    break;
   }
   case 54:{
    float spread=188-69*draw+67*t;
    var p=V(143,-237);
    Cut(6,p+V(-spread,45),1.11f);
    Cut(7,p+V(spread,-45),1.17f);
    float theta=.53f*draw-.76f*snap;
    Cut(8,p+V(98,40),1.55f,theta);
    DawnGlint(p+V(98,40)+V(-126,-70).Rotated(theta)*1.55f,kick*a,44);
    for(int j=0;j<15;j++)canvas.DrawCircle(p+V(j*29-212-45*t,-124+j*43%196+55*t),1+j%3,ice);
    break;
   }
   case 55:{
    var p=V(90,-158-23*draw);
    float angle=.13f*draw-.21f*snap;
    Cut(10,p,.92f,angle);
    Cut(9,p+V(0,-3-52*kick),.92f,.10f*draw-.26f*kick);
    for(int j=0;j<3;j++){
     float u=(age-j*.105f)/.22f;
     if(u<=0||u>=1)continue;
     var arc=p+V(65,-107);
     float start=-2.93f+j*1.49f;
     canvas.DrawArc(arc,164+5*j,start,start+2.6f*Ease(u),23,Alpha(j==1?PennonSun:MarchAsh,a*Pulse(u)),4,true);
    }
    break;
   }
   case 56:{
    var p=V(139,-204-36*draw);
    for(int j=0;j<12;j++){
     var d=Vector2.Right.Rotated(-.24f*j);
     var spark=p+d*(129+t*(84+j%4*21));
     canvas.DrawLine(spark,spark-d*48,gold,2,true);
    }
    Cut(11,p+V(-15*kick,-22*kick),.89f,-.13f*kick);
    Cut(12,p+V(123-36*snap,122-27*snap),.89f,.18f*(1-snap));
    for(int j=0;j<3;j++){
     float f=Ease((age-.07f*j)/.17f);
     var q=p+V(64+j*33+94*(1-f),142-j*22);
     canvas.DrawColoredPolygon([q,q+V(46,-59),q+V(64,-49),q+V(19,9)],dark);
     canvas.DrawLine(q,q+V(46,-59),Alpha(PennonSun,a*f),3,true);
    }
    break;
   }
  }
 }
}
