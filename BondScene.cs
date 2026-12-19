namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color bondNight=new("10192c"),bondAsh=new("36475e"),bondMist=new("a3c2dd"),
  bondRed=new("842c2d"),bondEmber=new("ff934d"),bondLight=new("ffe2a1"),bondIvory=new("fff6df");
 public static bool BondReady(int key,int mask){
  int n=System.Numerics.BitOperations.PopCount((uint)(mask&0xfff));
  return key switch{9=>n>=2,47 or 62 or 69=>n>0,_=>false};
 }
 public static float BondOpacity(float wind,float age)=>age<0?
  Ease(wind/.54f)*(.57f+.43f*Ease((wind-.6f)/.4f)):1-Ease((age-.32f)/.26f);
 void BondScene(int key,float wind,float age,int mask){
  float a=BondOpacity(wind,age);
  if(a<.005f)return;
  float t=Math.Max(0,age);
  float rise=age<0?Math.Clamp(wind,0,1):1;
  bool ready=BondReady(key,mask);
  float answer=ready?Pulse(t/.58f):0;
  // Hold the scene while choosing a target. Fire, rain and hanging ribbons
  // continue moving even when the player's hand has stopped.
  float time=(float)(clock%1000);
  switch(key){
   case 9:BondCamp(time,rise,a,answer);break;
   case 47:BondRequest(time,rise,t,a,answer);break;
   case 62:BondStairs(time,rise,t,a,answer);break;
   case 69:BondRain(time,rise,t,a,answer);break;
   default:return;
  }
  // One mark per person, not one per attack or reward. Never replay the
  // support pose here: actors remain owned by their own motion tracks.
  for(int id=0;id<12;id++){
   if((mask&(1<<id))==0)continue;
   int slot=FieldSlot(fieldMask,id);
   if(slot<0)slot=FieldSlot(mask,id);
   if(slot>=3)continue;
   var from=StationFoot(slot)-V(0,239+12*slot);
   var end=key switch{9=>BondPin(9,V(45+slot*9,238)),47=>BondPin(47,V(251+slot*14,219)),
     62=>BondPin(62,V(218+slot*16,321)),_=>BondPin(69,V(45+slot*9,280))};
   float join=Ease((t-.024f*slot)/.28f);
   var tint=new Color(Clips.Allies[id].Ink);
   float light=a*(ready?1:.68f);
   var p=from.Lerp(end,join)-V(0,80*Pulse(join));
   if(join>.005f&&join<.995f){
    float back=Math.Max(0,join-.14f);
    var tail=from.Lerp(end,back)-V(0,80*Pulse(back));
    canvas.DrawLine(tail,p,Alpha(tint,light),2.3f,true);
   }
   float w=light*(1-Ease((join-.82f)/.18f));
   if(w>.002f)canvas.DrawLine(p,p+V(-3,7),Alpha(bondIvory,w),2.6f,true);
  }
 }
 // One contour per actual memory. All pins are in the illustration's own
 // 472 x 359 coordinates. No horizontal motion of the paper during a hold.
 static readonly RelicPiece evening=new(9,V(208,192),
  V(1,152),V(70,48),V(133,81),V(196,3),V(271,15),V(312,62),V(411,38),V(389,96),V(465,81),
  V(414,284),V(429,311),V(327,300),V(249,340),V(115,318),V(92,346),V(3,300));
 static readonly RelicPiece steps=new(62,V(234,173),
  V(39,192),V(165,148),V(117,80),V(178,94),V(193,1),V(279,0),V(317,93),V(436,74),V(332,185),
  V(407,239),V(321,271),V(358,307),V(265,358),V(82,334),V(145,319),V(48,310),V(106,253));
 static readonly RelicPiece requestEyes=new(47,V(187,151),
  V(23,136),V(66,84),V(90,100),V(116,57),V(214,67),V(336,12),V(316,61),V(391,39),V(336,139),
  V(347,161),V(282,189),V(126,233),V(137,211),V(30,235),V(61,190));
 static readonly RelicPiece rainShelter=new(69,V(213,165),
  V(0,43),V(91,1),V(72,33),V(196,9),V(275,45),V(367,22),V(331,57),V(463,48),V(419,213),
  V(462,191),V(386,299),V(287,319),V(178,295),V(163,343),V(34,326),V(1,244),V(35,188),V(9,170));
 static Vector2 BondPin(int key,Vector2 p)=>key switch{
   9=>V(3,-465)+(p-V(208,192))*.96f,
   47=>V(7,-483)+(p-V(187,151))*.99f,
   62=>V(-181,-468)+(p-V(234,173))*.87f,
   _=>V(-4,-463)+(p-V(213,165))*.98f
 };
 void BondCamp(float time,float rise,float a,float answer){
  var p=BondPin(9,V(208,192));
  Relief(evening,p,.96f,a);
  // The hearth is left of the seated men. Keep the hotter path below
  // their faces. No shower of sparks during drag.
  for(int i=0;i<4;i++){
   float tilt=MathF.Sin(time*5.6f+1.42f*i);
   var coal=BondPin(9,V(23+9*i,251-6*i));
   float reach=(9+tilt*3+19*answer)*rise;
   var tip=coal+V(tilt*3+reach*.3f,-reach);
   canvas.DrawColoredPolygon([coal-V(4,0),tip,coal+V(6,-1)],Alpha(bondEmber,a*(.42f+.4f*answer)));
   canvas.DrawLine(coal,coal.Lerp(tip,.55f),Alpha(bondIvory,a*.92f),2,true);
  }
  if(answer>.01f){
   var l=BondPin(9,V(179,179));var h=BondPin(9,V(193,205));
   canvas.DrawLine(l,l.Lerp(h,answer),Alpha(bondLight,answer*a),2,true);
  }
 }
 void BondRequest(float time,float rise,float t,float a,float answer){
  // The young commander's eyes first. A single line catches his gaze
  // only on assent. It follows the lower eyelid, never across the face.
  Relief(requestEyes,BondPin(47,V(187,151)),.99f,a);
  if(answer>.001f){
   for(int i=0;i<2;i++){
    var p=BondPin(47,i==0?V(172,158):V(279,136));
    canvas.DrawLine(p,p+V(3,-2),Alpha(bondIvory,a*answer),2,true);
   }
  }
 }
 void BondStairs(float time,float rise,float t,float a,float answer){
  Relief(steps,BondPin(62,V(234,173)),.87f,a);
  if(answer<.01f)return;
  for(int k=0;k<4;k++){
   float f=(t-.048f*k)/.213f;
   if(f<=0||f>=1)continue;
   var y=BondPin(62,V(231,342-16*k));
   float w=41-3*k;
   float start=Ease((f-.39f)/.61f),stop=Ease(f/.61f);
   var lo=y+V(-w+2*w*start,0);var hi=y+V(-w+2*w*stop,0);
   canvas.DrawLine(lo,hi,Alpha(bondEmber,a*Pulse(f)*.56f),6,true);
   canvas.DrawLine(lo,hi,Alpha(bondIvory,a*Pulse(f)),2,true);
  }
 }
 void BondRain(float time,float rise,float t,float a,float answer){
  Relief(rainShelter,BondPin(69,V(213,165)),.98f,a);
  // Below the projecting rock shelf, not one drop enters the dry wedge.
  for(int i=0;i<41;i++){
   float u=(time*(.89f+(i%4)*.16f)+i*.384f)%1;
   float x=(i*71)%317+117-49*u,y=54+212*u;
   if(x<156&&y>146)continue;
   var p=BondPin(69,V(x,y));
   canvas.DrawLine(p,p+V(-4,14+7*rise),Alpha(bondMist,a*.84f*Pulse(u)),i%5==0?1.8f:1,true);
  }
  if(answer<=.001f)return;
  var basePt=BondPin(69,V(54,278));
  canvas.DrawLine(basePt-V(13,1),basePt+V(10,-3),Alpha(bondEmber,a*answer*.44f),5,true);
  canvas.DrawLine(basePt,basePt-V(3,9*answer),Alpha(bondLight,a*answer),3,true);
 }
}
