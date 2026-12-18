namespace WhiteHawk;

public static partial class Camp {
 // Unflipped story/camp0..6 coordinates at a height of 296. The effect node
 // shares its parent's breathing and facing; nothing here rotates the sprite.
 static readonly float[] HearthHalf=[154.7434f,146.2254f,141.9664f,148f,144.8058f,141.9664f,154.7434f];
 static readonly Color HearthInk=new("27191b"),HearthWine=new("6b2934"),HearthGold=new("ffbd68"),
  HearthPearl=new("fff0cb"),HearthSteel=new("8493ae");
 static float HearthEase(float u){u=Math.Clamp(u,0,1);return u*u*(3-2*u);}
 static float HearthBeat(float t,float peak,float width){
  float d=MathF.Abs(t-peak);
  return 1-HearthEase(MathF.Min(d,8-d)/width);
 }
 public static float BandHeat(int id,float t){
  t-=8*MathF.Floor(t/8);
  return id switch{
   0=>HearthBeat(t,1.65f,1.3f)+.62f*HearthBeat(t,5.95f,.94f),
   1=>.48f+.35f*MathF.Sin(t*MathF.Tau/4)+.15f*MathF.Cos(t*MathF.Tau),
   2=>HearthBeat(t,2.38f,.52f)+HearthBeat(t,5.43f,.5f),
   3=>HearthEase((t-.35f)/1.45f)*(1-HearthEase((t-4.9f)/1.53f)),
   4=>.17f+.82f*HearthBeat(t,3.17f,1.4f)+.5f*HearthBeat(t,6.27f,.96f),
   5=>HearthBeat(t,1.1f,.22f)+HearthBeat(t,1.63f,.19f)+HearthBeat(t,4.58f,.22f)+HearthBeat(t,5.18f,.23f),
   6=>HearthEase((t-.5f)/.92f)*(1-HearthEase((t-6.24f)/.74f)),
   _=>0
  };
 }
 static void BandAct(Node2D c,int id,float t){
  if(id<0||id>=HearthHalf.Length)return;
  t-=8*MathF.Floor(t/8);
  float phase=t*MathF.Tau/8,heat=BandHeat(id,t);
  Vector2 P(float x,float y)=>new(x-HearthHalf[id],y-296);
  Vector2 D(float x,float y)=>new(x,y);
  void Glint(Vector2 q,float k){
   if(k<.01f)return;
   var ray=D(6,-2)*k;
   c.DrawLine(q-ray,q+ray,new Color(HearthPearl,k),1.2f,true);
   c.DrawCircle(q,1.45f*k,new Color(HearthPearl,k));
  }
  switch(id){
   case 0:{
    // Loose strips at two different tears; the iron pommel catches the fire.
    for(int j=0;j<3;j++){
     var start=j==0?P(45,144):j==1?P(43,206):P(78,49);
     var old=start;
     for(int n=1;n<=9;n++){
      float u=n/9f;
      float bend=MathF.Sin(phase*4-5*u+j);
      var q=start+D(-(j==2?19:27)-heat*27+6*bend,(j==2?15:48)-heat*12+5*bend)*u;
      float w=(j==2?3:7)*(1.05f-.94f*u);
      c.DrawLine(old,q,HearthWine,w,true);
      c.DrawLine(old+D(w*.42f,0),q+D(w*.42f,0),new Color(HearthInk,.83f),1,true);
      old=q;
     }
    }
    Glint(P(66+9*heat,7-4*heat),heat);
    break;
   }
   case 1:{
    // Two wisps curl away from the face, fed continuously at the mug rim.
    for(int j=0;j<2;j++){
     var last=P(207+j*7,94);
     for(int i=1;i<=13;i++){
      float u=i/13f;
      float sway=MathF.Sin(4*phase-9*u+2*j);
      var q=P(207+j*7+u*(17+11*sway),94-u*(53+20*heat-11*j));
      c.DrawLine(last,q,new Color(HearthPearl,(.26f+.21f*heat)*(1-u)),1.4f+u*3,true);
      last=q;
     }
    }
    Glint(P(202+13*heat,94),.44f+.49f*heat);
    break;
   }
   case 2:{
    // Index finger through the ring. Two quick turns with a quiet pendulum
    // between them. The grip passes behind the curled fingers on the upstroke.
    var ring=P(196,192);
    float angle=.17f*MathF.Sin(phase*3)+MathF.Tau*(HearthEase((t-1.86f)/1.04f)-HearthEase((t-4.93f)/1f));
    var dir=Vector2.Down.Rotated(angle);
    var n=dir.Orthogonal();
    float behind=HearthEase((-dir.Y-.15f)/.7f);
    var grip=ring+dir*(17+12*behind);
    var tip=ring+dir*53;
    c.DrawArc(ring,4,-.3f,3.5f,12,HearthGold,1.5f,true);
    c.DrawLine(ring+dir*(4+23*behind),grip,HearthInk,4,true);
    c.DrawColoredPolygon([grip-n*5,tip,grip+n*5],HearthSteel);
    c.DrawColoredPolygon([grip,tip,grip+n*5],new Color(HearthInk,.71f));
    c.DrawLine(grip-n*5,tip,new Color(HearthPearl,.87f),1.2f,true);
    Glint(tip,heat);
    break;
   }
   case 3:{
    // A moth settles on Pippin's knuckle, folds its wings, then takes off.
    float landing=HearthEase((t-.21f)/1.93f),away=HearthEase((t-4.92f)/1.85f);
    var q=P(105,174)+D(-92+14*MathF.Sin(phase*6),-89+23*MathF.Cos(phase*5))*(1-landing)
      +D(-116,-134+22*MathF.Sin(phase*7))*away;
    float opacity=HearthEase(t/.57f)*(1-HearthEase((t-6.04f)/.6f));
    float beat=1.3f+.6f*MathF.Sin(phase*5);
    float wing=heat*beat+(1-heat)*(5.4f+3.9f*MathF.Sin(phase*61));
    for(int side=-1;side<=1;side+=2){
     var v=D(wing*side,-7);
     c.DrawColoredPolygon([q,q+v,q+D(wing*side*.78f,-1)],new Color(HearthPearl,opacity));
     c.DrawLine(q,q+v,new Color(HearthGold,opacity),1,true);
    }
    c.DrawLine(q,q-D(0,6),new Color(HearthInk,opacity),1.6f,true);
    Glint(P(142+11*heat,107),.36f+.18f*MathF.Cos(phase*4));
    break;
   }
   case 4:{
    // Wine shifts below the rim; the glass and the fingers stay registered.
    float slosh=4.8f*heat*MathF.Sin(phase*8);
    var l=P(215,71+slosh);var r=P(242,71-slosh);
    c.DrawColoredPolygon([l,r,P(240,78),P(234,84),P(222,84),P(217,79)],new Color(HearthWine,.88f));
    var mid=P(229,71+1.5f*heat*MathF.Cos(phase*8));
    c.DrawPolyline([l,mid,r],new Color(HearthGold,.67f),1,true);
    c.DrawLine(P(239,63),P(238,76),new Color(HearthPearl,.4f+.43f*heat),1.4f,true);
    Glint(P(218+19*heat,59),heat);
    break;
   }
   case 5:{
    var end=P(207,126);
    var tool=P(185,112);
    c.DrawLine(tool,end,HearthInk,3,true);
    c.DrawLine(tool-D(0,1),end+D(3,-2)*heat,HearthSteel,1.3f,true);
    Glint(end,heat);
    for(int j=0;j<4;j++){
     float dt=t-(j switch{0=>1.1f,1=>1.63f,2=>4.58f,_=>5.18f});
     if(dt<0||dt>.56f)continue;
     for(int i=0;i<3;i++){
      var speed=D(41+19*i,-51+(j%2)*18-i*16);
      var q=end+speed*dt+D(0,295*dt*dt);
      c.DrawLine(q,q+(speed+D(0,590*dt))*.016f,new Color(HearthGold,1-dt/.56f),1.4f,true);
     }
    }
    break;
   }
   case 6:{
    // A sparrow lands on Gaston's bedroll, hops along its seam and departs.
    float land=HearthEase((t-.42f)/1.12f),fly=HearthEase((t-6.05f)/1.08f);
    float hop=HearthEase((t-3.56f)/.41f);
    float fade=HearthEase((t-.42f)/.47f)*(1-HearthEase((t-6.42f)/.5f));
    if(fade<=.001f)break;
    var q=P(58+24*hop,38-9*MathF.Sin(hop*MathF.PI))-D(53,57)*(1-land)-D(74,61)*fly;
    float wing=(1-heat)*(8+10*MathF.Sin(phase*33));
    var brown=new Color(new Color("714636"),fade);
    var black=new Color(HearthInk,fade);
    c.DrawColoredPolygon([q,q+D(-19,-5),q+D(-9,2)],black);
    c.DrawCircle(q,6.8f,brown);
    c.DrawCircle(q+D(5,-5),4.7f,black);
    c.DrawColoredPolygon([q+D(8,-6),q+D(14,-4),q+D(8,-3)],new Color(HearthGold,fade));
    c.DrawCircle(q+D(6,-6),.95f,new Color(HearthPearl,fade));
    c.DrawColoredPolygon([q+D(3,-2),q+D(-12,-2-wing),q+D(-4,4)],black);
    break;
   }
  }
 }
}
