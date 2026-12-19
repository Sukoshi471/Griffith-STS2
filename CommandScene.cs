namespace WhiteHawk;
public sealed partial class Motion {
 // Anchor a single print above the squad. Highlights ride the original
 // painted steel. The broad blade in 52 belongs to the man below it.
 static readonly RelicPiece captainPrint=new(51,V(232,169),
  V(14,78),V(57,21),V(126,34),V(203,1),V(286,2),V(249,42),V(327,28),V(372,42),V(407,2),V(468,2),
  V(452,97),V(385,119),V(469,116),V(407,183),V(289,194),V(358,263),V(310,255),V(352,343),V(145,352),V(24,276),V(38,196),V(3,207));
 static readonly RelicPiece slayerPrint=new(52,V(229,175),
  V(0,108),V(52,67),V(35,42),V(108,0),V(167,1),V(291,33),V(381,14),V(354,64),V(465,41),V(403,117),V(432,127),
  V(370,205),V(449,187),V(358,271),V(393,277),V(318,350),V(137,356),V(39,309),V(99,241),V(29,227),V(100,169));
 static readonly RelicPiece libraryPrint=new(53,V(234,161),
  V(3,91),V(64,62),V(40,26),V(127,43),V(205,3),V(273,31),V(347,1),V(373,22),V(415,7),
  V(444,111),V(468,97),V(405,246),V(345,224),V(311,314),V(236,269),V(195,295),V(86,251),V(3,287),V(15,216));
 static readonly RelicPiece bladeDuel=new(55,V(231,175),
  V(5,73),V(45,0),V(186,4),V(245,50),V(314,16),V(303,37),V(417,4),V(378,91),V(458,37),V(421,167),
  V(466,145),V(428,237),V(470,289),V(453,338),V(302,312),V(215,324),V(103,322),V(1,357),V(3,256),V(33,200),V(8,216));
 public static float CommandOpacity(float wind,float age)=>MarchOpacity(wind,age);
 public static float CommandSwordAngle(float wind,float age){
  float draw=Ease((wind-.35f)/.65f);
  return .18f-.53f*draw-.13f*Ease(age/.10f)+2.82f*Ease((age-.10f)/.11f)-.10f*Ease((age-.29f)/.22f);
 }
 void CommandScene(int key,float wind,float age){
  float a=CommandOpacity(wind,age);
  if(a<.01f)return;
  float draw=Ease(wind),kick=Pulse(age/.28f);
  // Native Strength rises over the player's centreline. Keep the face
  // to its left, so that the pointing arm directs us to the gain.
  Vector2 p=V(key==51?-147:-4,-474);
  const float z=.83f;
  // Deliberately leave the shoulder, intent and relic strip clear.
  Vector2 Pin(float x,float y)=>p+(V(x,y)-V(231,175))*z;
  void Edge(Vector2 from,Vector2 to,float t,Color pigment,float breadth){
   if(t<=0||t>=1)return;
   var tail=from.Lerp(to,Ease((t-.32f)/.68f));var head=from.Lerp(to,Ease(t/.68f));
   float weight=a*Pulse(t);
   if(head.DistanceSquaredTo(tail)<.6f)return;
   canvas.DrawLine(tail,head,Alpha(pigment,weight*.57f),breadth,true);
   canvas.DrawLine(tail.Lerp(head,.22f),head,Alpha(dawnPearl,weight),1.6f,true);
  }
  switch(key){
   case 50:case 54:
    PrintCut(key,age<0?wind:1,age,a);
    break;
   case 51:{
    Relief(captainPrint,Pin(232,169),z,a);
    Edge(Pin(204,148),Pin(336,73),age/.19f,dawnSteel,6);
    Edge(Pin(346,83),Pin(421,14),(age-.124f)/.22f,dawnGold,4);
    break;
   }
   case 52:{
    Relief(slayerPrint,Pin(229,175),z,a);
    float load=CommandSwordAngle(wind,.10f);
    float arc=age<.10f?0:(CommandSwordAngle(wind,age)-load)/2.82f;
    // The bright edge rolls towards the grip with the weight of the swing.
    Edge(Pin(126,18),Pin(249,231),arc,dawnGold,9);
    Edge(Pin(277,226),Pin(181,24),(age-.186f)/.211f,dawnSteel,5);
    break;
   }
   case 53:{
    Relief(libraryPrint,Pin(234,161),z,a);
    // Page turns around the fixed spine in the illuminated book.
    if(age>=0&&age<.41f){
     float u=Ease(age/.41f);
     var spine=Pin(266,119);var basePt=Pin(243,153);
     var corner=Pin(294,129).Lerp(Pin(233,107),u)-V(0,27*Pulse(u));
     var outer=corner+basePt-spine;
     if(Math.Abs((corner-spine).Cross(basePt-spine))>23){
      canvas.DrawColoredPolygon([spine,corner,outer,basePt],Alpha(new Color("f3d299"),a*Pulse(u)));
      for(int i=1;i<5;i++){
       var q=spine.Lerp(basePt,i/5f);var off=corner-spine;
       canvas.DrawLine(q+off*.1f,q+off*.8f,Alpha(PennonInk,.57f*a*Pulse(u)),1,true);
      }
     }
    }
    for(int j=0;j<3;j++){
     var wick=Pin(362+j*15,j==1?44:55);
     canvas.DrawLine(wick,wick-V(2,5+4*kick+MathF.Sin((float)clock*6+j)),Alpha(dawnGold,a*.77f),2,true);
    }
    break;
   }
   case 55:{
    Relief(bladeDuel,p,z,a);
    Edge(Pin(259,261),Pin(146,282),age/.20f,dawnSteel,8);
    Edge(Pin(145,283),Pin(47,320),(age-.118f)/.131f,dawnGold,6);
    Edge(Pin(46,320),Pin(5,344),(age-.199f)/.14f,dawnSteel,5);
    if(age>.075f&&age<.336f){
     var h=Pin(150,279);float w=Pulse((age-.075f)/.261f);
     canvas.DrawLine(h-V(w*9,-3*w),h+V(13*w,-3*w),Alpha(dawnPearl,w*a),3,true);
    }
    if(age>.21f){
     Edge(Pin(116,97),Pin(199,134),(age-.21f)/.104f,dawnPearl,4);
     Edge(Pin(199,134),Pin(288,70),(age-.284f)/.12f,dawnPearl,4);
    }
    break;
   }
   case 56:{
    p=V(25,-394-35*draw);
    Relief(shout,p,.87f,a);
    var jaw=p+V(-72,71);
    Edge(jaw,jaw+V(66,-44),age/.28f,PennonSun,6);
    break;
   }
  }
 }
}
