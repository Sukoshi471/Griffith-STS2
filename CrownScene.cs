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
   // The charge vents upwards between keystones. The leading edge
   // breaks into chips carried by the moving stones, not a circular flash.
   for(int i=-3;i<=3;i++){
    float f=Ease((t-.007f*Math.Abs(i))/.126f);
    if(f<.015f)continue;
    var crack=blast+V(11*i,5);
    var dust=crack+V((14*i-9)*f,-(97-15*Math.Abs(i)+9*MathF.Sin(i*4))*f+36*t);
    var r=V(7+5*f,0);
    var ash=new Color("9e715f");
    canvas.DrawPolygon([crack-r,crack+r,dust+r*1.34f,dust-r*.52f],
     [Alpha(crownSun,a*flare),Alpha(crownFlame,a*.88f*flare),Alpha(ash,0),Alpha(ash,a*.13f*flare)]);
    canvas.DrawLine(crack-r,crack+r,Alpha(crownSnow,a*flare),3.4f,true);
   }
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
 // A mounted silhouette catches the light of the painted moon. It
 // stays above the squad, leaving the actual shield to the game.
 static readonly RelicPiece moonHill=new(75,V(361,54),
  V(327,14),V(385,4),V(461,37),V(439,98),V(466,82),V(407,202),V(418,163),V(336,181),V(323,124),V(317,80));
 static float MountedScale(int frame)=>frame switch{156=>.695f,157=>.879f,158=>.758f,_=>throw new ArgumentOutOfRangeException(nameof(frame))};
 void MountedPrint(int frame,Vector2 foot,Color ink,bool right){
  var rect=Frames.Regions[frame];
  var size=rect.Size*MountedScale(frame);
  if(right)canvas.DrawSetTransform(V(foot.X*2,0),0,V(-1,1));
  try{canvas.DrawTextureRectRegion(Sheet(frame/9),new Rect2(foot-V(size.X/2,size.Y),size),rect,ink);Noel.Draw(canvas,frame,new Rect2(foot-V(size.X/2,size.Y),size),ink.A);}
  finally{if(right)canvas.DrawSetTransform(Vector2.Zero);}
 }
 void CrownRider(float w,float age,float a){
  float t=Math.Max(0,age);
  var moon=V(18,-515);
  Relief(moonHill,moon,1.21f,a);
  int frame=CrownKnightFrame(w,age);
  float rush=Ease((w-.54f)/.46f);
  var foot=V(-138+63*rush+24*Ease(t/.104f),-347-14*Pulse(rush)-10*Pulse(t/.108f));
  if(frame==156)foot.X-=26;
  MountedPrint(frame,foot,Alpha(crownSnow,a*.955f),false);
 }
 static readonly RelicPiece retreat=new(82,V(236,181),
  V(11,43),V(53,8),V(190,1),V(251,20),V(337,5),V(323,49),V(411,7),V(402,48),V(468,17),
  V(432,157),V(461,131),V(347,332),V(302,309),V(216,354),V(238,299),V(138,347),V(100,281),V(22,292),V(63,226),V(12,186));
 void CrownReversal(float w,float t,float a){
  // The read runs back down the steel claws to the palm, in the
  // direction of retrieval. Actual cards return via the pile command.
  var p=V(-40,-464);
  const float scale=.77f;
  Relief(retreat,p,scale,a);
  Vector2 Pin(float x,float y)=>p+V(x-236,y-181)*scale;
  for(int i=0;i<4;i++){
   float travel=(t-i*.045f)/.29f;
   if(travel<=0||travel>=1)continue;
   var start=i switch{0=>Pin(436,65),1=>Pin(389,44),2=>Pin(339,23),_=>Pin(290,44)};
   var grip=Pin(341-i*27,207+i*11);
   var tip=start.Lerp(grip,Ease(travel));
   var tail=start.Lerp(grip,Ease((travel-.28f)/.72f));
   if(tip.DistanceSquaredTo(tail)<1)continue;
   float light=a*Pulse(travel);
   canvas.DrawLine(tip,tail,Alpha(new Color("9066bb"),light),4,true);
   canvas.DrawLine(tip,tail,Alpha(crownSnow,light),1.47f,true);
  }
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
  var ruby=new Color("d32d29");
  // Each half-link catches reflection on the inward edge. The only peak
  // on the gem follows its swinging convex side.
  var neck=gem-direction*36;
  for(int side=-1;side<=1;side+=2){
   var anchor=link+V(46*side,-16);
   var along=(neck-anchor).Normalized();
   var across=along.Orthogonal();
   for(int i=0;i<8;i++){
    var pos=anchor.Lerp(neck,(i+.5f)/8);
    float gleam=Pulse((t-.027f*i)/.23f);
    canvas.DrawLine(pos-2*along+across,pos+2*along+across,Alpha(crownSnow,a*(.32f+.68f*gleam)),1.2f,true);
   }
  }
  if(crownEgg==null)return;
  const float size=97;
  canvas.DrawSetTransform(gem,angle);
  try{
   canvas.DrawTextureRect(crownEgg,new Rect2(-size/2,-size/2,size,size),false,Alpha(Colors.White,a));
   if(shine>.005f){
    float drift=Ease(t/.52f);
    var start=V(-7-11*drift,-31+36*drift);
    var mid=start+V(-5+6*drift,9);
    canvas.DrawPolyline([start,mid,mid+V(2,10)],Alpha(ruby,a*.63f*shine),5,true);
    canvas.DrawLine(start,mid,Alpha(crownSun,a*shine),1.8f,true);
   }
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 static readonly RelicPiece snowLine=new(87,V(236,184),
  V(1,160),V(97,105),V(62,92),V(122,56),V(157,77),V(179,11),V(260,31),V(352,3),V(316,41),
  V(448,22),V(395,80),V(470,86),V(435,217),V(471,188),V(466,341),V(313,320),V(340,349),V(217,312),
  V(150,339),V(132,308),V(22,354),V(1,276),V(34,228),V(1,240));
 void CrownFarewell(float w,float t,float a){
  var center=V(0,-466);
  const float size=.92f;
  Relief(snowLine,center,size,a);
  Vector2 Pin(float x,float y)=>center+(V(x,y)-V(236,184))*size;
  // One reflection traverses the steel toward the morning sun. Only
  // after it reaches the edge do the two windswept snow paths diverge.
  var hilt=Pin(350,179);var tip=Pin(275,71);
  float lead=Ease(t/.226f);var lit=hilt.Lerp(tip,lead);
  var tail=hilt.Lerp(tip,Ease((t-.075f)/.189f));
  if(lit.DistanceSquaredTo(tail)>1){
   canvas.DrawLine(tail,lit,Alpha(crownSun,a*.73f),4,true);
   canvas.DrawLine(tail+V(1,0),lit,Alpha(crownSnow,a),1.5f,true);
  }
  if(t<.197f)return;
  for(int i=0;i<13;i++){
   float u=(t-.197f-i%4*.019f)/.263f;
   if(u<=0||u>=1)continue;
   int side=i%2==0?1:-1;
   var flake=Pin(side<0?81:397,264+7*(i%6))+V(side*(43+i)*u,u*(48*u-53-i*2));
   canvas.DrawLine(flake,flake-V(6*side,6*u-4),Alpha(crownSnow,a*Pulse(u)),1.5f,true);
  }
 }
}
