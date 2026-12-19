namespace WhiteHawk;
public sealed partial class Motion {
 // The skyline, gate, avenue and wing joints use the same 472x359
 // registration as RelicScene. Each hinge carries its own rigid cut.
 static readonly RelicPiece[] KingdomParts=[
  new(18,V(238,62),V(128,16),V(341,16),V(455,195),V(360,207),V(318,333),V(164,333),V(102,208),V(14,194)),
  new(18,V(20,249),V(0,181),V(22,234),V(58,249),V(110,242),V(196,205),V(186,222),V(202,218),V(186,236),V(205,241),V(180,252),V(201,258),V(171,264),V(189,277),V(155,278),V(172,289),V(146,287),V(155,301),V(134,296),V(134,306),V(118,300),V(81,320),V(26,326),V(0,351)),
  new(18,V(453,249),V(472,179),V(452,237),V(414,249),V(372,239),V(304,206),V(313,224),V(278,216),V(294,236),V(274,241),V(294,251),V(272,258),V(301,263),V(284,276),V(316,275),V(305,289),V(327,286),V(320,301),V(343,297),V(342,306),V(360,301),V(399,321),V(445,326),V(472,351)),
  new(65,V(236,197),V(236,1),V(136,1),V(75,21),V(37,43),V(37,130),V(4,255),V(4,350),V(136,350),V(212,320),V(215,264),V(224,247),V(236,242)),
  new(65,V(236,197),V(235,1),V(338,1),V(394,20),V(435,43),V(435,130),V(468,255),V(468,350),V(351,350),V(261,320),V(258,264),V(248,247),V(235,242)),
  new(85,V(231,98),V(208,90),V(217,77),V(220,56),V(238,44),V(243,74),V(254,85),V(258,114),V(253,122),V(278,153),V(258,159),V(243,168),V(232,164),V(221,169),V(203,162),V(180,155),V(206,128)),
  new(85,V(213,98),V(224,87),V(186,73),V(112,22),V(119,32),V(33,4),V(60,24),V(8,13),V(49,36),V(2,29),V(18,41),V(65,45),V(15,50),V(42,56),V(71,51),V(40,63),V(74,59),V(58,70),V(88,64),V(72,76),V(96,70),V(86,80),V(110,77),V(119,86),V(177,111),V(221,119)),
  new(85,V(249,98),V(239,87),V(279,69),V(341,26),V(335,37),V(407,1),V(387,19),V(437,3),V(418,21),V(447,13),V(434,27),V(405,34),V(444,29),V(420,40),V(391,42),V(425,44),V(409,49),V(386,49),V(418,55),V(392,56),V(406,62),V(378,60),V(372,66),V(340,75),V(316,91),V(279,110),V(242,119))
 ];
 void KingdomLayer(int cut,Vector2 pivot,float scale,float turn,float a){
  if(a<.01f)return;
  var part=KingdomParts[cut];
  if(!sceneTextures.TryGetValue(part.key,out var tex)){
   tex=Art.Tex("card"+part.key);
   sceneTextures[part.key]=tex;
  }
  if(tex==null)return;
  canvas.DrawSetTransform(pivot,turn,V(scale,scale));
  try{InkEdge(part,tex,a,cut<5?17:10);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 public static float KingdomOpacity(float wind,float age)=>age<0?
  Ease(wind/.6f)*(.72f+.28f*Ease((wind-.6f)/.4f)):1-Ease((age-.34f)/.24f);
 public static bool KingdomVeil(int key,bool ready,float age)=>key==88&&ready&&age>=0&&age<.58f;
 public static float KingdomGateGap(float wind,float age)=>age<0?96-73*Ease(wind):23*(1-Ease(age/.085f));
 static readonly RelicPiece alley=new(16,V(243,164),
  V(5,143),V(91,114),V(158,7),V(297,32),V(305,0),V(416,1),V(444,122),V(469,92),
  V(374,307),V(359,262),V(154,350),V(52,303),V(112,247),V(17,274));
 void KingdomScene(int key,float wind,float age,bool ready){
  float a=KingdomOpacity(wind,age);
  if(a<.01f)return;
  float w=age<0?Ease(wind):1,t=Math.Max(0,age),strike=Pulse(t/.26f);
  if(key==16){
   // A child's outstretched hand reaches the bright opening. Keep
   // the perspective edge on the sunlit side of the alley.
   var p=V(-152,-480);
   Relief(alley,p,.77f,a);
   float reach=Ease(t/.29f);
   var high=p+V(23,-102);
   var low=p+V(90,46);
   var light=high.Lerp(low,reach);
   var shade=high.Lerp(low,Ease((t-.155f)/.29f));
   if(shade.DistanceSquaredTo(light)>1)canvas.DrawLine(shade,light,Alpha(dawnGold,a),3.2f,true);
  }else if(key==18){
   HillLight(18,wind,age,a,true);
  }else if(key==65){
   float gap=KingdomGateGap(wind,age);
   var p=V(29,-476-17*w+3*Pulse((t-.085f)/.09f));
   canvas.DrawRect(new Rect2(p+V(-gap-12,-88),V(2*gap+24,165)),Alpha(dawnGold,.51f*a));
   canvas.DrawLine(p+V(0,-113),p+V(0,72),Alpha(dawnPearl,a),8,true);
   KingdomLayer(3,p-V(gap,0),.63f,0,a);
   KingdomLayer(4,p+V(gap,0),.63f,0,a);
   if(t>.085f){
    float seal=Ease((t-.085f)/.24f);
    canvas.DrawLine(p-V(245*seal,0),p+V(245*seal,0),Alpha(dawnGold,a*(1-seal)),5,true);
    canvas.DrawLine(p+V(0,71),p-V(0,89*seal),Alpha(dawnPearl,a*(1-seal)),5,true);
   }
  }else if(key==85){
   float rise=Ease(t/.47f),z=.62f+.28f*w+.13f*strike;
   // The white bird rises over the left shoulder. The two shafts of
   // light pass its trailing edge. They do not draw rays at the player.
   var p=V(38+57*rise,-329-78*w-36*rise);
   for(int h=0;h<2;h++){
    var root=p+V(-32+85*h,32);
    var edge=V(15-8*h,0);
    var tip=root+V(-57,153+28*h);
    canvas.DrawPolygon([root-edge,root+edge,tip+2*edge,tip-edge],
     [Alpha(dawnPearl,.19f*a),Alpha(dawnGold,.68f*a),Alpha(dawnGold,0),Alpha(dawnPearl,0)]);
   }
   float flap=-.38f+.82f*w-1.03f*Ease(t/.14f)+1.21f*Ease((t-.14f)/.26f);
   KingdomLayer(6,p-V(18*z,0),z,flap,a);
   KingdomLayer(7,p+V(18*z,0),z,-flap,a);
   KingdomLayer(5,p,z,0,a);
  }else if(key==88){
   // One bending trunk. Secondary shoots originate at DIFFERENT knots,
   // not at the same centre. The after-eclipse buffer grows a shelter.
   Vector2 root=V(42,-271);
   var foot=root+V(-13,-17);
   var n1=root+V(8,-67*w);
   var n2=root+V(3,-110*w);
   var n3=root+V(22,-143*w);
   var tip=root+V(19,-194*w-30*Ease(t/.35f));
   var wine=new Color("6b4a5b");
   void Bough(Vector2 start,Vector2 end,float width,float gain){
    if(gain<.008f||(start-end).LengthSquared()<1.2f)return;
    var n=(end-start).Normalized().Orthogonal()*width;
    canvas.DrawColoredPolygon([start-n,end-n*.43f,end+n*.43f,start+n],Alpha(wine,gain));
    canvas.DrawLine(start-n*.8f,end-n*.3f,Alpha(dawnGold,gain),Math.Max(width*.52f,1),true);
    canvas.DrawLine(start,end,Alpha(dawnPearl,.81f*gain),Math.Max(width*.29f,1),true);
   }
   Bough(foot,n1,13,a);Bough(n1,n2,9,a);Bough(n2,n3,6,a);Bough(n3,tip,4,a);
   for(int i=0;i<7;i++){
    float grow=Ease((w+.76f*t-.056f*i)/.87f);
    if(grow<.035f)continue;
    int side=i%2==0?-1:1;
    var knot=i<2?n1:i<4?n2:i<6?n3:tip;
    var bend=knot+V(side*(77-i*7),-15-3*i)*grow;
    var end=bend+V(side*(37+9*(i%3)),-25-12*(i%3))*grow;
    Bough(knot,bend,5-i*.33f,a);Bough(bend,end,3,a);
    for(int j=0;j<4;j++){
     float open=Ease((grow-.39f-.108f*j)/.28f);
     if(open<.08f)continue;
     var point=bend.Lerp(end,.16f+j*.27f);
     var v=V(side*(j%2==0?3:17),j%2==0?-24:-4).Rotated(.28f*MathF.Sin(2.7f*i+4*t))*open;
     var mid=point+v*.5f;var half=v.Orthogonal()*.21f;
     canvas.DrawPolygon([point,mid-half,point+v,mid+half],
      [Alpha(dawnSteel,a),Alpha(dawnPearl,a),Alpha(dawnGold,a*open),Alpha(dawnGold,a*.6f)]);
    }
   }
   if(KingdomVeil(key,ready,age)){
    float spread=Ease(t/.31f);
    for(int s=-1;s<=1;s+=2){
     var prev=tip;
     for(int i=1;i<=12;i++){
      float v=i*spread/12f;
      var edge=tip+V(s*193*v,94*v*v+7*v*s);
      if((edge-prev).LengthSquared()>.01f){
       var shade=Alpha(dawnSteel,0);
       canvas.DrawPolygon([prev,edge,edge+V(0,37),prev+V(0,37)],[Alpha(dawnPearl,a*.72f),Alpha(dawnGold,a*.52f),shade,shade]);
       canvas.DrawLine(prev,edge,Alpha(dawnPearl,a),2,true);
      }
      prev=edge;
     }
    }
   }
  }
 }
}
