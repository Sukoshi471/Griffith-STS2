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
   41 or 61=>V(-75,-466),
   60=>V(-120,-460),
   70=>V(-92,-464),
   90=>V(-83,-464),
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
   case 38:HillLight(38,wind,age,a,true);break;
   case 40:SupplyFires(a,t,lit);break;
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
 // A valley of campfires from the actual picture. Keep its silhouette
 // registered. Only a reported positive energy delta may kindle the near fire.
 static readonly RelicPiece watchFires=new(40,V(232,167),
  V(3,161),V(66,126),V(51,139),V(125,90),V(173,50),V(200,1),V(275,1),V(300,81),V(364,114),
  V(408,120),V(382,132),V(471,99),V(439,168),V(471,158),V(452,258),V(350,289),V(385,292),
  V(287,312),V(200,286),V(77,322),V(104,300),V(5,279),V(28,209));
 static Vector2 WatchSite=>V(-80,-466);
 public static float SupplyKindle(int key,float age)=>key!=40||age<=0||age>=.41f?0:Ease(age/.066f)*(1-Ease((age-.17f)/.24f));
 void SupplyFires(float a,float t,bool lit){
  float age=(float)(clock-emberGainAt)*BandTempo;
  float paid=SupplyKindle(emberGainKey,age);
  var p=WatchSite;
  Relief(watchFires,p,.69f,a*(lit?.84f:.55f+.42f*paid));
  // The painted fire line bends down and away to either side of the figure.
  if(paid<.005f)return;
  for(int i=0;i<6;i++){
   float light=Pulse((age-.021f*i)/.20f)*paid;
   if(light<.01f)continue;
   int side=(i&1)==0?-1:1;
   var flame=p+V(side*(111-8*(i/2)),23+20*(i/2));
   float h=6+8*light;
   canvas.DrawColoredPolygon([flame+V(-6,0),flame+V(-1,-h*.42f),flame+V(1,-h),flame+V(4,-h*.31f),flame+V(6,1)],
    Alpha(EmberHoney,a*light));
  }
 }
 public static Vector2 SupplyCinder(float t){
  float u=Ease((t-.095f)/.905f);
  return (WatchSite+V(111,23)).Lerp(V(49,-191),u)+V(89*Pulse(u),-16*Pulse(u));
 }
 // The travelling route is drawn by EscapeInk only after Drop().
 // The preview is a narrow view of the actual place, never a paid cart.
 static readonly RelicPiece clearing=new(41,V(232,159),
  V(1,59),V(98,7),V(123,38),V(226,0),V(298,25),V(461,12),V(435,97),V(471,121),
  V(364,196),V(438,186),V(279,266),V(225,250),V(99,303),V(119,266),V(13,236),V(47,186));
 static readonly RelicPiece escapeBridge=new(61,V(226,169),
  V(1,146),V(99,63),V(164,79),V(284,27),V(264,60),V(453,0),V(415,105),V(468,99),
  V(293,202),V(308,139),V(278,185),V(216,289),V(128,265),V(1,352),V(44,243));
 static readonly RelicPiece cellDoor=new(60,V(205,154),
  V(1,24),V(168,3),V(246,41),V(227,3),V(424,40),V(385,71),V(464,83),V(408,157),
  V(452,141),V(341,251),V(312,213),V(257,322),V(183,284),V(76,323),V(99,273),V(8,199));
 static readonly RelicPiece palace=new(70,V(211,158),
  V(3,86),V(62,7),V(157,36),V(207,2),V(251,22),V(381,4),V(350,34),V(465,26),V(402,128),V(448,114),
  V(382,252),V(354,225),V(332,310),V(223,240),V(129,322),V(31,265),V(74,207),V(12,194));
 static readonly RelicPiece wagerSky=new(90,V(210,187),
  V(14,100),V(68,6),V(181,52),V(141,12),V(389,49),V(436,106),V(388,104),V(453,172),V(448,291),
  V(312,329),V(248,267),V(220,295),V(92,276),V(134,257),V(1,260),V(67,147));
 void ForestColumn(Vector2 p,float a,float t,float phase){
  Relief(clearing,p,.8f,a);
  // Short sweeps across grass, low behind the riders.
  for(int j=0;j<5;j++){
   float pass=(t-j*.057f)/.64f;
   if(pass<=0||pass>=1)continue;
   var tip=p+V(71*j-133+46*pass,34+17*(j%2));
   var light=Alpha(EmberHoney,a*Pulse(pass)*.65f);
   canvas.DrawColoredPolygon([tip,tip-V(48,5),tip-V(22,7)],light);
  }
 }
 void PrisonLock(Vector2 p,float a,float t,float phase){
  Relief(cellDoor,p,.82f,a);
  var bracket=p+V(-130,-65);
  FireTongue(bracket,35,a*.6f,phase,EmberRust);
  // Bars cast on stone only. The lock is kept for the confirmed
  // discard, where the receipt tells us what was released.
  for(int j=0;j<4;j++){
   var basePt=bracket+V(63+j*36,139);
   canvas.DrawLine(basePt,basePt+V(31,-172),Alpha(EmberNight,a*.34f),11,true);
  }
 }
 void WinterBridge(Vector2 p,float a,float t,bool lit){
  Relief(escapeBridge,p,.86f,a);
  for(int i=0;i<17;i++){
   var snow=p+V((i*83)%331-134-51*t,(i*47)%160-103+41*t);
   canvas.DrawLine(snow,snow+V(-6,5),Alpha(lit?EmberHoney:Colors.White,.83f*a),1.8f,true);
  }
 }
 void PalaceDance(Vector2 p,float a,float t,float phase){
  Relief(palace,p,.78f,a);
  for(int j=0;j<3;j++){
   var flame=p+(j==0?V(-91,-53):j==1?V(43,-56):V(139,-73));
   FireTongue(flame,12+j*1.4f,.65f*a,phase+j,EmberHoney);
  }
 }
 void LastSun(Vector2 p,float a,float t,float phase,bool lit){
  Relief(wagerSky,p,.82f,a);
  // Catch the low sun in the water underneath it. The three
  // forecast marks are rendered separately, only on pickup.
  var light=lit?EmberHoney:new Color("ea9a71");
  for(int i=0;i<8;i++){
   var mid=p+V(-44+6*MathF.Sin(phase*3+i),9+i*8);
   float w=7+i*.92f+6*Pulse(t);
   canvas.DrawLine(mid-V(w,0),mid+V(w*.69f,0),Alpha(light,a*(.83f-i*.09f)),2.1f,true);
  }
 }
}
