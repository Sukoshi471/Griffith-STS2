namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color PennonInk=new("152043"), PennonBlue=new("4275b2"), PennonSun=new("ffca78"),
  PennonPearl=new("fff8e4"), PennonRed=new("ab3441");
 public static float BannerOpacity(float wind,float age)=>age<0?Ease(wind/.6f)*(.66f+.34f*Ease((wind-.6f)/.4f)):1-Ease((age-.36f)/.22f);
 public static Vector2 BannerFocus(int key,float wind,float age){
  float r=age<0?Ease(wind):1,t=Ease(age/.58f);
  return key switch{
   5=>V(149,-175-58*r-26*t),
   15=>V(228,-224-103*r-37*t),
   17=>V(110+38*r+24*t,-278-33*r-14*t),
   22=>V(97,-231-78*r-32*t),
   25=>V(138,-183-51*r-40*t),
   42=>V(158,-51-8*r-6*t),
   67=>V(184+37*r+64*t,-218-35*r-26*t),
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
 void BannerScene(int key,float wind,float age,int mask){
  float a=BannerOpacity(wind,age);
  if(a<.01f)return;
  var p=BannerFocus(key,wind,age);
  float t=Ease(age/.58f),kick=Pulse(age/.31f),open=Ease(age/.21f);
  float phase=(float)((clock*4.1)%Math.Tau)+wind*1.7f+5*t;
  var gold=Alpha(PennonSun,a);
  var ivory=Alpha(PennonPearl,a);
  void Wall(Vector2 q,float w,float h){
   canvas.DrawColoredPolygon([q,q+V(w,0),q+V(w,h*.79f),q+V(0,h)],Alpha(PennonInk,a*.75f));
   canvas.DrawLine(q,q+V(w,0),gold,2,true);
   for(int j=0;j<4;j++){
    var s=q+V(j*w*.25f,0);
    canvas.DrawLine(s,s+V(w*.142f,0),Alpha(PennonBlue,a),14,true);
    canvas.DrawLine(s+V(0,-7),s+V(w*.142f,-7),ivory,2,true);
   }
   canvas.DrawLine(q+V(w*.45f,16),q+V(w*.45f,h*.62f),Alpha(PennonSun,.68f*a),4,true);
  }
  switch(key){
   case 5:
    // Portcullis drops its shadow down the causeway as the leaves part.
    float gap=19+21*wind+79*open;
    canvas.DrawColoredPolygon([p+V(-gap,10),p+V(gap,10),p+V(182,-30-p.Y),p+V(-182,-30-p.Y)],Alpha(PennonSun,a*(.16f+.29f*kick)));
    for(int i=-1;i<=1;i+=2){
     Wall(p+V(i*gap-(i<0?86:0),0),86,166);
     var edge=p+V(i*gap,0);
     canvas.DrawPolyline([edge+V(0,155),edge,edge+V(i*43,-46)],ivory,4,true);
     canvas.DrawLine(edge+V(0,155),V(135+204*i,-24),gold,3,true);
    }
    for(int j=-4;j<=4;j++){
     var z=p+V(j*12,-45-54*open);
     canvas.DrawColoredPolygon([z+V(-4,0),z+V(4,0),z+V(0,61-Math.Abs(j)*5)],gold);
    }
    break;
   case 15:
    for(int j=0;j<3;j++){
     var q=p+V(74*j-114,63-j*17);
     Pennon(q,.44f+j*.09f,.12f,phase+j,.62f*a,false,212);
     Wall(q+V(-42,88),77,84);
    }
    Pennon(p,1+.1f*kick,.09f-.14f*open,phase,a,false,231);
    Wall(p+V(-76,177),125,99);
    break;
   case 17:
    if(!sceneTextures.TryGetValue(17,out var eyes))sceneTextures[17]=eyes=Art.Tex("card17");
    if(eyes!=null){
     float w=208+47*open,h=8+35*wind+23*kick;
     var l=p+V(-w,17);var r=p+V(w,-17);
     canvas.DrawPolygon(new Vector2[]{l+V(29,-h),r+V(29,-h),r+V(-29,h),l+V(-29,h)},new Color[]{Alpha(Colors.White,a)},
      new Vector2[]{V(.10f,.33f-h/580),V(.99f,.27f-h/580),V(.90f,.27f+h/580),V(.01f,.33f+h/580)},eyes);
     canvas.DrawLine(l+V(4,-h),r+V(73,-h),ivory,3,true);
     canvas.DrawLine(l+V(-59,h),r+V(7,h),gold,2,true);
     DawnGlint(p+V(w*.5f,-10),kick*a,34);
    }
    break;
   case 22:
    canvas.DrawCircle(p+V(11,37),65+43*open,Alpha(PennonSun,.33f*a));
    for(int j=0;j<13;j++){
     var ray=Vector2.Right.Rotated(-2.9f+j*.227f+.21f*t);
     canvas.DrawLine(p+V(11,37)+ray*59,p+V(11,37)+ray*(84+33*kick+j%3*20),gold,2,true);
    }
    for(int j=-1;j<=1;j++){
     var q=p+V(126*j,46*Math.Abs(j));
     Pennon(q,j==0?1.15f:.76f,.22f*j*(1+open),phase+j*.81f,a,j==0,226);
    }
    break;
   case 25:
    for(int j=0;j<2;j++){
     var color=j==0?PennonBlue:PennonRed;
     var prev=p+V(-239,34);
     for(int n=1;n<=20;n++){
      float f=n/20f;
      var next=p+V(-239+f*429,34-f*(65+67*open)+(j==0?1:-1)*MathF.Sin(f*6.28f-.8f*t)*(28+15*kick));
      float width=3+18*Pulse(f);
      canvas.DrawLine(prev,next,Alpha(color,a),width,true);
      canvas.DrawLine(prev+V(0,-width*.44f),next+V(0,-width*.44f),ivory,1.6f,true);
      prev=next;
     }
    }
    DawnGlint(p+V(-24+55*t,1-33*open),a*kick,46);
    break;
   case 42:
    float tilt=-.74f+.33f*wind+.41f*open+.115f*kick;
    Pennon(p+V(0,-287).Rotated(tilt),1.18f,tilt,phase,a,true,287/1.18f);
    for(int j=-3;j<=3;j++){
     var dir=V(j*.35f,-1).Normalized();
     canvas.DrawLine(p+dir*12,p+dir*(27+Math.Abs(j)*11+kick*39),gold,3,true);
    }
    break;
   case 67:
    Wall(p+V(25,22),103,83);
    for(int j=0;j<2;j++){
     var q=p+V(92*j,0);
     Wall(q,41,122);
     canvas.DrawColoredPolygon([q+V(-5,-9),q+V(22,-73),q+V(48,-9)],Alpha(PennonBlue,a));
     canvas.DrawLine(q+V(22,-73),q+V(48,-9),gold,3,true);
    }
    for(int j=0;j<8;j++){
     var q=p+V(-304+j*30+open*78,181-j*9);
     var dir=V(1,-.91f+.43f*open).Normalized();
     var tip=q+dir*(135-j*6);
     canvas.DrawLine(q,tip,ivory,3,true);
     canvas.DrawColoredPolygon([tip+dir*29,tip+V(2,7),tip-V(2,7)],gold);
     canvas.DrawColoredPolygon([tip,tip+V(-88,19+5*MathF.Sin(phase+j)),tip+V(-15,24)],Alpha(PennonRed,a));
    }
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
