namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color PennonInk=new("152043"), PennonBlue=new("4275b2"), PennonSun=new("ffca78"),
  PennonPearl=new("fff8e4"), PennonRed=new("ab3441");
 public static float BannerOpacity(float wind,float age)=>age<0?Ease(wind/.6f)*(.66f+.34f*Ease((wind-.6f)/.4f)):1-Ease((age-.36f)/.22f);
 public static Vector2 BannerFocus(int key,float wind,float age){
  float r=age<0?Ease(wind):1,t=Ease(age/.58f);
  return key switch{
   5=>V(-125,-444-20*r),
   15=>V(31,-456-34*r-16*t),
   17=>V(110+38*r+24*t,-278-33*r-14*t),
   22=>V(-87,-506-27*r-16*t),
   25=>V(-122,-465-12*r),
   42=>V(-77,-346-7*r),
   67=>V(-180,-436-10*r-11*t),
   _=>Vector2.Zero
  };
 }
 // The hoist is fixed. The same traveller is used for hems and the embroidery,
 // so the falcon folds into the trough of the silk instead of sliding over it.
 public static Vector2 BannerSilk(float x,float y,float phase){
  float wave=phase-7*x;
  return V(-178*x+5*x*y*MathF.Cos(wave),88*y+x*(22*MathF.Sin(wave)+9*MathF.Cos(2*wave+y)-16));
 }
 void Pennon(Vector2 top,float size,float angle,float phase,float a,bool white,float length=265){
  if(a<.01f)return;
  var silk=white?PennonPearl:PennonBlue;
  var thread=Alpha(white?PennonInk:PennonPearl,a);
  canvas.DrawSetTransform(top,angle,V(size,size));
  try{
   canvas.DrawLine(V(0,-8),V(0,length),Alpha(PennonInk,a),7,true);
   canvas.DrawLine(V(2,-8),V(2,length),Alpha(PennonSun,a),2,true);
   canvas.DrawColoredPolygon([V(0,-29),V(6,-7),V(0,2),V(-6,-7)],Alpha(PennonSun,a));
   Vector2 F(float x,float y)=>BannerSilk(x,y,phase);
   for(int j=0;j<16;j++){
    float x=j/16f,z=x+.0625f;
    var c=silk.Lerp(PennonInk,.18f+.17f*MathF.Cos(phase-x*7));
    canvas.DrawColoredPolygon([F(x,0),F(z,0),F(z,1),F(x,1)],Alpha(c,a));
    canvas.DrawLine(F(x,0),F(z,0),Alpha(PennonPearl,a),2,true);
    canvas.DrawLine(F(x,.94f),F(z,.94f),Alpha(PennonSun,a),2,true);
   }
   for(int side=-1;side<=1;side+=2){
    for(int i=0;i<6;i++){
     float dx=side*(.058f+.033f*i);
     canvas.DrawColoredPolygon([F(.47f+dx,.64f-i*.033f),F(.47f+dx*1.53f,.37f-i*.057f),F(.47f+dx+.042f*side,.58f-i*.033f)],thread);
    }
    canvas.DrawPolyline([F(.47f,.68f),F(.47f+side*.14f,.58f),F(.47f+side*.245f,.39f)],thread,5,true);
   }
   canvas.DrawColoredPolygon([F(.47f,.2f),F(.50f,.65f),F(.47f,.86f),F(.44f,.65f)],thread);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 // Paint the panel behind the pennant, keeping the player's centre
 // clear for the native warning cloud and strength/energy indicators.
 static readonly RelicPiece heldLine=new(15,V(234,176),
  V(4,26),V(91,0),V(135,42),V(155,27),V(149,105),V(257,2),V(381,66),V(463,21),
  V(422,157),V(468,133),V(423,289),V(255,331),V(276,293),V(128,344),V(11,234),V(27,207));
 static readonly RelicPiece comrades=new(25,V(233,160),
  V(1,202),V(106,136),V(118,52),V(162,8),V(239,11),V(276,64),V(338,27),V(410,33),
  V(466,102),V(434,216),V(460,257),V(367,329),V(317,281),V(209,327),V(38,304),V(71,251),V(0,284));
 static readonly RelicPiece commandRide=new(67,V(215,154),
  V(3,130),V(77,107),V(61,67),V(134,60),V(179,1),V(343,0),V(367,62),V(446,13),V(421,126),
  V(315,191),V(412,243),V(326,288),V(91,220),V(132,210),V(8,184));
 // Show the blade on the shoulder only when the vanguard in this panel
 // is genuinely returning. The pennon alone is neutral muster feedback.
 static readonly RelicPiece returning=new(5,V(214,105),
  V(12,49),V(83,15),V(119,29),V(140,0),V(225,0),V(283,5),V(301,50),V(365,91),V(344,148),
  V(397,181),V(302,168),V(322,207),V(179,180),V(132,221),V(147,166),V(49,183),V(91,125),V(43,137));
 static readonly RelicPiece standardBearers=new(22,V(244,77),
  V(2,18),V(82,1),V(235,6),V(305,20),V(351,2),V(466,4),V(435,63),V(466,53),V(424,130),
  V(302,159),V(269,121),V(238,150),V(192,99),V(156,88),V(98,96),V(36,142),V(43,104),V(3,126));
 public static bool ReturningCaptain(int mask,bool armored)=>(mask&1)!=0&&!armored;
 void BannerScene(int key,float wind,float age,int mask){
  float a=BannerOpacity(wind,age);
  if(a<.01f)return;
  var p=BannerFocus(key,wind,age);
  float t=Ease(age/.58f),kick=Pulse(age/.31f),open=Ease(age/.21f);
  float phase=(float)((clock*4.1)%Math.Tau)+wind*1.7f+5*t;
  var gold=Alpha(PennonSun,a);
  switch(key){
   case 5:{
    bool captain=ReturningCaptain(mask,fieldArmor);
    if(captain){
     Relief(returning,p,.78f,a);
     // Catch light travels from the guard along the shoulder steel.
     float flash=Pulse(age/.27f);
     if(flash>.01f){
      var edge=p+V(-39+35*open,-49+5*open);
      canvas.DrawLine(edge-V(17,2),edge,Alpha(PennonPearl,a*flash),2.3f,true);
     }
    }else{
     Pennon(p+V(67,-51),.83f,-.35f+.36f*open,phase,a,false,168);
    }
    break;
   }
   case 15:
    Relief(heldLine,p+V(-117,17),.71f,a);
    Pennon(p+V(43,-78),.73f+.03f*kick,.12f-.17f*open,phase,a,false,223);
    break;
   case 17:
    PrintCut(key,age<0?wind:1,age,a);
    break;
   case 22:
    // A single moving field standard. The actual reset marks are per slot.
    Relief(standardBearers,p+V(9,33),.92f,a);
    Pennon(p+V(-48,-42),.63f,-.17f-.18f*open,phase,a,true,222);
    break;
   case 25:{
    Relief(comrades,p,.78f,a);
    // One short rim under the arm that takes the other's weight.
    float carry=Pulse(age/.38f);
    var arm=p+V(21+56*open,-22-14*open);
    if(carry>0)canvas.DrawLine(arm-V(38,-9),arm,Alpha(PennonPearl,carry*a),2.4f,true);
    break;
   }
   case 42:
    float tilt=-.74f+.33f*wind+.41f*open+.115f*kick;
    Pennon(p+V(0,-202).Rotated(tilt),1.13f,tilt,phase,a,true,202/1.13f);
    // A single stitch along the grounded heel, never a fan of light.
    var hem=p+V(0,-2);
    canvas.DrawColoredPolygon([hem+V(-33,2),hem-V(1,4*kick+1),hem+V(19,2)],Alpha(PennonSun,a*kick));
    break;
   case 67:
    Relief(commandRide,p,.83f,a);
    Pennon(p+V(-81,-67),.56f,-.28f+.11f*open,phase,a,false,274);
    break;
  }
  if(key is 5 or 22)return;
  // Only indicate the potential recipients. Actual rearm and attacks belong to combat.
  for(int id=0;id<12;id++){
   if((mask&fieldMask&(1<<id))==0)continue;
   var q=BandHome(id)+V(0,-249);
   for(int side=-1;side<=1;side+=2){
    var d=V(side*(25+wind*12),-16);
    canvas.DrawLine(q,q+d,Alpha(PennonPearl,a*.81f),3,true);
    canvas.DrawLine(q+d,q+d+V(side*12,-11),gold,2,true);
   }
  }
 }
}
