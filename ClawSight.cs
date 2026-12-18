namespace WhiteHawk;

public sealed partial class Motion {
 // Local to the enemy's VFX origin. Keep the vertical lane clear for intent,
 // block and HP, even when a target is smaller than its own combat UI.
 public static Vector2 ClawNotch(int count,int index,float age){
  count=Math.Clamp(count,2,3);
  index=Math.Clamp(index,0,count-1);
  float pull=1-Ease(age/.134f);
  return V(-83-15*pull+(index-(count-1)*.5f)*(17+2*pull),-22+4*pull);
 }
 static readonly Color clawBlack=new("160f20"),clawBlood=new("ff7560"),
  clawLilac=new("a79be6"),clawLinen=new("ffe4b3"),clawMail=new("92badd");

 void ClawSight(Vector2 target,int count,int look,float age,float fade,bool releasing){
  float a=Math.Clamp(fade,0,1);
  if(a<.002f||!target.IsFinite())return;
  count=Math.Clamp(count,2,3);
  age=Math.Max(0,age);
  float open=Ease(age/.134f);
  float retreat=releasing?Ease(1-a):0;
  float breath=MathF.Sin(age*4.4f)*open*(1-retreat);
  float accent=releasing?0:Pulse(age/.25f);
  var color=look switch{1=>clawBlood,2=>dawnGold,3=>clawLinen,4=>clawMail,_=>ice};
  var trim=look switch{1=>clawLilac,2=>dawnPearl,3=>clawMail,4=>gilt,_=>Colors.White};
  var edge=Alpha(color,a);
  var light=Alpha(trim,a);
  var ink=Alpha(clawBlack,.94f*a);

  // Split the silhouette laterally on release. No flash on cancellation.
  for(int side=-1;side<=1;side+=2){
   var root=target+V(side*(39+17*(1-open)+1.4f*breath+21*retreat),1);
   Vector2 Wing(float x,float y)=>root+V(side*x,y*(1-.55f*retreat));
   void Stroke(Vector2 p,Vector2 q,Color c,float w){
    canvas.DrawLine(p,q,ink,w+3,true);
    canvas.DrawLine(p,q,c,w,true);
   }
   var tip=Wing(-6,0);
   var high=Wing(7,-12);
   var low=Wing(10,16);
   canvas.DrawColoredPolygon([tip,high,Wing(4,0),low],ink);
   canvas.DrawPolyline([high,tip,low],edge,2.4f,true);
   float lift=3*breath+7*accent;
   switch(look){
    case 1:{
     // Eclipse: a dark crescent closes around a sliver of red.
     var eye=Wing(19,5);
     float rot=side==1?0:MathF.PI;
     float arc=.94f+.71f*open-.54f*retreat;
     canvas.DrawArc(eye,12,rot-arc,rot+arc,19,ink,7,true);
     canvas.DrawArc(eye,12,rot-arc,rot+arc,19,edge,2,true);
     var hook=Wing(38,19+lift*.57f);
     canvas.DrawColoredPolygon([Wing(17,14),hook,Wing(23,24),Wing(19,21)],ink);
     canvas.DrawLine(Wing(17,14),hook,light,1.6f,true);
     break;
    }
    case 2:{
     // Dawn: a small sun, with long rays that rise after the lock.
     var sun=Wing(19,7);
     canvas.DrawCircle(sun,10,ink);
     canvas.DrawCircle(sun,7,edge);
     canvas.DrawCircle(sun,4,light);
     for(int j=-1;j<=1;j++){
      var dir=V(side,j*.60f).Normalized();
      Stroke(sun+dir*12,sun+dir*(j==0?29+lift*.5f:22+lift*.3f),edge,1.7f);
     }
     break;
    }
    case 3:{
     // Seated: a split shield with cloth threaded over the break.
     var top=Wing(15,-5);
     var corner=Wing(33,-2);
     var point=Wing(23,24+lift*.22f);
     canvas.DrawColoredPolygon([top,corner,Wing(30,14),point,Wing(13,12)],ink);
     canvas.DrawPolyline([Wing(13,12),point,Wing(30,14),corner,top],edge,1.8f,true);
     canvas.DrawPolyline([Wing(25,-3),Wing(21,6),Wing(25,8),Wing(20,15)],light,1.5f,true);
     for(int j=0;j<2;j++)canvas.DrawLine(Wing(14,7+j*5),Wing(32,2+j*5),edge,2.1f,true);
     break;
    }
    case 4:{
     // Mounted: a lance settles, the swallowtail whips behind the socket.
     var socket=Wing(25,10);
     var tail=Wing(48,18-lift*.67f);
     Stroke(Wing(8,1),Wing(40,22-lift*.2f),light,2);
     canvas.DrawColoredPolygon([socket,tail,Wing(39,18),Wing(44,27-lift*.2f),Wing(25,19)],ink);
     canvas.DrawLine(socket,tail,edge,2.7f,true);
     canvas.DrawLine(Wing(25,19),Wing(44,27-lift*.2f),light,1.4f,true);
     break;
    }
    default:{
     // White Hawk: barbs fan open in succession from the short pinion.
     for(int j=0;j<4;j++){
      float spread=Ease((age-j*.021f)/.124f)*(1-retreat);
      var basePt=Wing(8+3*j,12-j*3);
      var feather=Wing(16+3*j+(9+3*j)*spread,25-j*7-lift*.25f);
      var heel=Wing(11+3*j,18-j*3);
      canvas.DrawColoredPolygon([basePt,feather,heel],ink);
      canvas.DrawLine(basePt,feather,j==3?light:edge,2.6f,true);
     }
     break;
    }
   }
  }

  // The marks stay full-size on pickup. Gold means the extra beat; shape
  // and spacing still convey the count without relying on colour vision.
  var drift=V(-24*retreat,5*retreat);
  Vector2 Mark(int i)=>target+ClawNotch(count,i,age)+drift;
  var l=Mark(0);var r=Mark(count-1);
  canvas.DrawColoredPolygon([l+V(-15,12),l+V(-6,-12),r+V(15,-12),r+V(6,12)],Alpha(clawBlack,.84f*a));
  for(int i=0;i<count;i++){
   float shine=releasing?0:Pulse((age-i*.032f)/.16f);
   var p=Mark(i);
   var end=p+V(6,-10);
   var tooth=p+V(-6,10);
   var back=p+V(-3,-4);
   var ridge=p+V(3,2);
   Color fill=i==2?Alpha(gilt,a):edge;
   canvas.DrawColoredPolygon([tooth,back,end,ridge],fill);
   canvas.DrawLine(tooth,end,Alpha(Colors.White,a*(.62f+.38f*shine)),1.65f,true);
   if(shine>.01f)canvas.DrawCircle(end,3.1f*shine,Alpha(Colors.White,a*shine));
  }
 }
}
