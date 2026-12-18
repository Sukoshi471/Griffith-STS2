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
  try{canvas.DrawPolygon(part.shape,new Color[]{Alpha(Colors.White,a)},part.uv,tex);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 public static float KingdomOpacity(float wind,float age)=>age<0?
  Ease(wind/.6f)*(.72f+.28f*Ease((wind-.6f)/.4f)):1-Ease((age-.34f)/.24f);
 public static bool KingdomVeil(int key,bool ready,float age)=>key==88&&ready&&age>=0&&age<.58f;
 public static float KingdomGateGap(float wind,float age)=>age<0?96-73*Ease(wind):23*(1-Ease(age/.085f));
 void KingdomScene(int key,float wind,float age,bool ready){
  float a=KingdomOpacity(wind,age);
  if(a<.01f)return;
  float w=age<0?Ease(wind):1,t=Math.Max(0,age),strike=Pulse(t/.26f);
  if(key==16){
   // A running child's sightline: rooftops slide out faster than the castle.
   var star=V(150+19*w,-243-58*w-58*Ease(t/.49f));
   float gap=18+58*w+83*Ease(t/.31f);
   canvas.DrawColoredPolygon([star+V(-125,-87),star+V(131,-105),star+V(66,150),star+V(-62,158)],Alpha(dawnSteel,.69f*a));
   canvas.DrawCircle(star,57+26*w,Alpha(dawnGold,a*(.41f+.18f*strike)));
   RelicLayer(0,star, .47f+.35f*w+.14f*Ease(t/.4f),0,a);
   for(int s=-1;s<=1;s+=2){
    var p=star+V(s*gap,0);
    var e=p+V(49*s,-120);
    var f=p+V(-19*s,143);
    canvas.DrawColoredPolygon([e,p+V(131*s,-53),p+V(147*s,111),f],Alpha(new Color("11172b"),a*(.95f-.67f*Ease(t/.38f))));
    canvas.DrawLine(e,f,Alpha(dawnGold,a),2,true);
   }
   for(int i=0;i<10;i++){
    float q=(i*.31f+.41f*(float)clock+t*.9f)%1;
    var p=star+V(Mathf.Sin(i*23+q)*gap*.73f,141-232*q);
    canvas.DrawLine(p,p+V(3,-5-11*strike),Alpha(dawnPearl,a*Pulse(q)),2,true);
   }
   DawnGlint(star+V(0,-71),a*(.46f+.54f*strike),68);
  }else if(key==18){
   var p=V(132,-281-56*w-24*Ease(t/.4f));
   float z=.72f+.18f*w+.11f*Ease(t/.29f);
   KingdomLayer(0,p,z,0,.8f*a);
   for(int s=-1;s<=1;s+=2){
    for(int j=0;j<3;j++){
     float q=(.32f*j+.47f*w+1.7f*t)%1;
     var b=p+V(s*(6+24*q),245*q)*z;
     canvas.DrawLine(b,b+V(5*s,48)*z,Alpha(dawnPearl,a*Pulse(q)),2+4*q,true);
    }
    var joint=p+V(s*(194+36*w+56*Ease(t/.27f)),165+52*Ease(t/.32f));
    KingdomLayer(s<0?1:2,joint,z,s*(.69f-.54f*w-.54f*Ease(t/.22f)),a);
   }
   DawnGlint(p,a*(.37f+.63f*strike),75);
  }else if(key==65){
   float gap=KingdomGateGap(wind,age);
   var p=V(124,-209-51*w+6*Pulse((t-.085f)/.09f));
   canvas.DrawRect(new Rect2(p+V(-gap-17,-124),V(2*gap+34,236)),Alpha(dawnGold,.51f*a));
   canvas.DrawLine(p+V(0,-113),p+V(0,105),Alpha(dawnPearl,a),18,true);
   KingdomLayer(3,p-V(gap,0),.84f,0,a);
   KingdomLayer(4,p+V(gap,0),.84f,0,a);
   if(t>.085f){
    float seal=Ease((t-.085f)/.24f);
    canvas.DrawLine(p-V(245*seal,0),p+V(245*seal,0),Alpha(dawnGold,a*(1-seal)),5,true);
    DawnGlint(p,a*(1-.73f*seal),96);
   }
  }else if(key==85){
   float rise=Ease(t/.47f),z=.62f+.28f*w+.13f*strike;
   var p=V(124+57*rise,-184-94*w-78*rise);
   for(int i=-3;i<=3;i++){
    float k=i*48;
    var root=p+V(0,22);
    var elbow=root+V(k*.59f,68+16*Mathf.Cos(i*4));
    var toe=p+V(k,151+34*rise);
    float glow=a*(.48f+.5f*strike);
    canvas.DrawPolyline([root,elbow,elbow+V(-k*.08f,22),toe],Alpha(dawnPearl,glow),2+2*strike,true);
    canvas.DrawLine(elbow,elbow+V(39*Mathf.Cos(i),37),Alpha(dawnGold,glow),1.5f,true);
   }
   float flap=-.38f+.82f*w-1.03f*Ease(t/.14f)+1.21f*Ease((t-.14f)/.26f);
   canvas.DrawCircle(p,48*z,Alpha(dawnGold,a*.45f));
   KingdomLayer(6,p-V(18*z,0),z,flap,a);
   KingdomLayer(7,p+V(18*z,0),z,-flap,a);
   KingdomLayer(5,p,z,0,a);
   DawnGlint(p+V(0,57*z),a*strike,78);
  }else if(key==88){
   var basePoint=V(146,-91);
   var fork=basePoint-V(0,85+68*w+19*Ease(t/.29f));
   for(int s=-1;s<=1;s+=2){
    var prev=basePoint+V(s*22,0);
    for(int j=1;j<=12;j++){
     float q=j/12f;
     var tip=basePoint.Lerp(fork,q)+V(s*21*(1-q)*Mathf.Cos(q*9.42f+3*t),0);
     canvas.DrawLine(prev,tip,Alpha(s>0?dawnGold:dawnPearl,a),12-6*q,true);
     prev=tip;
    }
    for(int i=0;i<5;i++){
     float grow=Ease((w+.91f*t-.106f*i)/.77f);
     if(grow<.02f)continue;
     var stem=fork+V(s*(5+14*i),-45+5*i)*grow;
     var joint=fork+V(s*(18+30*i),-97+14*i)*grow;
     var tip=fork+V(s*(26+45*i+36*t),-153+18*i+6*Mathf.Sin(i+w+9*t))*grow;
     canvas.DrawPolyline([fork,stem,joint,tip],Alpha(dawnPearl,a),3.5f,true);
     canvas.DrawPolyline([stem,stem+V(s*33,-17)*grow,joint+V(s*46,3)*grow],Alpha(dawnGold,a),1.6f,true);
     canvas.DrawLine(joint,joint+V(-s*16,-44)*grow,Alpha(dawnPearl,a),1.6f,true);
     canvas.DrawCircle(tip,(3+5*strike)*grow,Alpha(dawnGold,a));
    }
   }
   if(KingdomVeil(key,ready,age)){
    float sweep=1.48f*Ease(t/.33f);
    if(sweep>.002f){
     var c=fork+V(0,82);
     canvas.DrawArc(c,251,-1.571f-sweep,-1.571f+sweep,44,Alpha(dawnSteel,.47f*a),19,true);
     canvas.DrawArc(c,251,-1.571f-sweep,-1.571f+sweep,44,Alpha(dawnPearl,a),3,true);
     for(int s=-1;s<=1;s+=2)DawnGlint(c+V(0,-251).Rotated(s*sweep),a,30);
    }
   }
   DawnGlint(fork,a*(.44f+.56f*strike),86);
  }
 }
}
