namespace WhiteHawk;
public sealed partial class Motion {
 // Separate silhouettes from the local portrait sheets, in 472x359 proof coordinates.
 static readonly RelicPiece[] MarchLayers=[
  new(21,V(237,74),V(12,91),V(38,69),V(105,49),V(134,49),V(139,5),V(160,5),V(164,49),V(267,24),V(321,38),V(351,12),V(358,28),V(464,43),V(448,104),V(38,121)),
  new(21,V(186,178),V(53,200),V(76,166),V(86,140),V(72,89),V(102,111),V(120,119),V(115,95),V(124,77),V(141,73),V(156,91),V(199,108),V(210,84),V(229,79),V(269,99),V(279,127),V(311,166),V(271,201),V(224,228),V(195,259),V(98,256),V(101,218),V(63,236)),
  new(21,V(367,202),V(292,265),V(316,248),V(359,229),V(345,216),V(305,175),V(309,143),V(337,129),V(327,111),V(333,104),V(352,96),V(373,109),V(375,129),V(423,153),V(449,183),V(468,187),V(468,315),V(386,324),V(340,303),V(311,316),V(294,301)),
  new(36,V(108,271),V(0,268),V(78,254),V(97,239),V(96,210),V(75,188),V(32,202),V(36,189),V(0,172),V(0,101),V(29,91),V(21,83),V(90,58),V(148,51),V(208,73),V(246,106),V(240,115),V(287,137),V(299,165),V(246,188),V(200,185),V(178,201),V(148,192),V(128,217),V(134,253),V(142,251),V(140,222),V(148,210),V(160,228),V(164,225),V(180,253),V(235,272),V(372,325),V(0,290)),
  new(39,V(237,54),V(0,52),V(98,33),V(170,24),V(230,4),V(261,3),V(345,30),V(470,39),V(456,73),V(359,80),V(238,70),V(10,86)),
  new(72,V(222,134),V(99,99),V(105,102),V(117,87),V(153,81),V(182,88),V(181,100),V(198,81),V(209,83),V(215,58),V(227,58),V(241,85),V(266,101),V(324,135),V(350,164),V(300,151),V(352,179),V(290,161),V(318,199),V(270,176),V(256,187),V(211,151),V(147,144),V(156,116),V(130,112),V(123,119),V(132,144),V(119,148)),
  new(72,V(157,144),V(142,134),V(173,138),V(193,189),V(159,162),V(170,180),V(149,158)),
  new(72,V(259,170),V(232,158),V(268,160),V(287,201),V(303,241),V(278,219),V(264,191),V(265,207),V(244,185)),
  new(72,V(410,274),V(161,277),V(192,262),V(243,274),V(279,264),V(252,240),V(215,224),V(267,240),V(298,256),V(370,265),V(390,272),V(399,248),V(409,204),V(419,250),V(418,316),V(469,284),V(469,308),V(418,330),V(411,351),V(381,351),V(383,292),V(340,278),V(286,294),V(323,270),V(291,268),V(244,285),V(196,267))
 ];
 public static float MarchOpacity(float wind,float age)=>age<0?Ease(wind/.58f)*(.7f+.3f*Ease((wind-.6f)/.4f)):1-Ease((age-.36f)/.22f);
 public static Vector2 MarchFocus(int key,float wind,float age){
  float u=age<0?Ease(wind):1,t=Ease(age/.58f);
  return key switch{
   21=>V(130-40*u-130*t,-187-28*u-28*t),
   36=>V(182-32*u-12*t,-106-9*u-17*t),
   39=>V(154,-210-74*u-51*t),
   72=>V(352-64*u-308*t,-180-77*u-106*Pulse(t)+54*t),
   _=>Vector2.Zero
  };
 }
 static readonly Color MarchSky=new("13214c"),MarchFire=new("ff954e"),MarchAsh=new("e7f6ff");
 void MarchScene(int key,float wind,float age,bool ready){
  float a=MarchOpacity(wind,age);
  if(a<.01f)return;
  if(!sceneTextures.TryGetValue(key,out var tex))sceneTextures[key]=tex=Art.Tex("card"+key);
  void Layer(int i,Vector2 origin,float scale,float angle=0,float opacity=1){
   if(tex==null)return;
   var part=MarchLayers[i];
   canvas.DrawSetTransform(origin,angle,V(scale,scale));
   try{canvas.DrawPolygon(part.shape,new Color[]{Alpha(Colors.White,a*opacity)},part.uv,tex);}
   finally{canvas.DrawSetTransform(Vector2.Zero);}
  }
  var p=MarchFocus(key,wind,age);
  float t=Ease(age/.58f),flash=Pulse(age/.34f),ph=(float)((clock*11)%Math.Tau);
  var gold=Alpha(PennonSun,a);var ice=Alpha(MarchAsh,a);
  switch(key){
   case 21:
    Layer(0,V(120-30*t,-296),.94f,0,.81f);
    for(int i=0;i<8;i++){
     float f=ph+i*2.7f;
     var tip=V(-54+i*61-57*t,-273+i%3*14+5*MathF.Sin(f));
     canvas.DrawLine(tip,tip+V(11,55),gold,3,true);
     canvas.DrawCircle(tip,13,Alpha(MarchFire,.26f*a));
     canvas.DrawColoredPolygon([tip+V(-5,1),tip+V(7+6*MathF.Cos(f),-19+4*MathF.Sin(f)),tip+V(5,4)],gold);
    }
    Layer(1,p+V(-30,5*MathF.Cos(ph+5*t)),1.01f);
    Layer(2,p+V(231-94*t,42+9*MathF.Sin(ph+9*t)),1.27f,-.05f+.04f*flash);
    break;
   case 36:
    for(int j=0;j<4;j++){
     for(int i=0;i<8;i++){
      var q=p+V(-215+61*i+j%2*27,-148+34*j+7*MathF.Sin(i*5+j)-14*t);
      float wave=ready?Pulse((age-.018f*(j+i))/.29f):0;
      float r=2+j+wave*6+MathF.Sin(ph+5*i+j);
      canvas.DrawCircle(q,2.7f*r,Alpha(MarchFire,a*(.21f+.2f*wave)));
      canvas.DrawCircle(q,r,gold);
     }
    }
    Layer(3,p,.97f+.09f*t);
    if(ready)DawnGlint(p+V(52,-36),a*.93f,13+26*flash);
    break;
   case 39:
    Layer(4,p,1+.11f*flash);
    for(int j=0;j<3;j++){
     var start=p+V(-209-j*28,73+j*53);
     var end=start+V(434,14-j*13);
     canvas.DrawLine(start,end,Alpha(PennonInk,.82f*a),20,true);
     canvas.DrawLine(start,end,gold,2,true);
     if(!ready)continue;
     for(int i=0;i<8;i++){
      var basePt=start.Lerp(end,(i+.5f)/8);
      var point=basePt+V(24+13*flash,-17-15*Ease((age-j*.046f)/.18f));
      canvas.DrawColoredPolygon([basePt+V(-8,0),point,basePt+V(8,0)],gold);
      canvas.DrawLine(basePt+V(-8,0),point,ice,2,true);
     }
    }
    break;
   case 72:
    var moon=V(178,-298-23*t);
    canvas.DrawCircle(moon,112,Alpha(MarchSky,.51f*a));
    canvas.DrawCircle(moon,85+12*flash,ice);
    canvas.DrawArc(moon,97+16*t,-2.9f+t,.73f+t,36,ice,2,true);
    float rot=.16f*(1-wind)-.16f*flash+.32f*t;
    float size=.7f+.35f*t;
    Layer(7,p+V(37,36).Rotated(rot)*size,size,rot+.42f*Pulse((age-.08f)/.4f));
    Layer(6,p+V(-65,10).Rotated(rot)*size,size,rot+.68f*flash-.33f*t);
    Layer(5,p,size,rot);
    Layer(8,V(271+136*t,-115-23*wind),1.13f);
    break;
  }
 }
}
