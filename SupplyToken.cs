namespace WhiteHawk;

public sealed partial class Motion {
 // Sources are independent. The central hearth is a single Boolean, never
 // a tally of energy; the side marks refer only to what lit it this turn.
 public static int SupplyMarks(int kind)=>kind switch{0=>1,1=>2,2=>3,_=>0};
 public static bool SupplyLit(int kind)=>SupplyMarks(kind)!=0;
 public static Vector2 SupplyAnchor(int look)=>look switch{
  1=>V(195,-373),2=>V(172,-377),3=>V(143,-363),
  4=>V(222,-417),_=>V(171,-365)
 };
 void SupplyToken(int kind,float age,float alpha,int look){
  if(!float.IsFinite(age)||!float.IsFinite(alpha)||alpha<=.003f)return;
  float a=Math.Min(1,alpha);
  float t=Math.Max(0,age);
  int marks=SupplyMarks(kind);
  bool lit=marks!=0;
  var p=SupplyAnchor(look)+V(0,5*(1-Ease(t/.16f)));
  var dark=Alpha(EmberNight,.96f*a);
  var rim=Alpha(lit?EmberHoney:EmberAsh,a);
  var paper=Alpha(dawnPearl,a);
  // Shield the small icon from terrain and the scattered fires in the
  // backdrop. The lower edge remains above the tallest ridge of lights.
  canvas.DrawCircle(p,26,dark);
  canvas.DrawArc(p,24,-2.69f,-.45f,18,rim,1.7f,true);
  canvas.DrawArc(p,24,.45f,2.69f,18,rim,1.7f,true);
  if(lit){
   float breath=MathF.Sin(t*9.4f);
   float lean=3*MathF.Sin(t*6.2f);
   var core=p+V(0,8);
   canvas.DrawCircle(p,17,Alpha(EmberRust,.28f*a));
   canvas.DrawColoredPolygon([core+V(-11,-3),core+V(-10,-14),core+V(-6,-10),
    core+V(lean,-26-2*breath),core+V(6,-12),core+V(10,-17),core+V(12,-5),
    core+V(6,1),core+V(-6,1)],Alpha(EmberRust,a));
   canvas.DrawColoredPolygon([core+V(-7,-3),core+V(lean*.54f,-17+2*breath),
    core+V(7,-3),core+V(2,1),core+V(-3,1)],rim);
   canvas.DrawLine(core,core-V(lean*.3f,8),paper,3,true);
  }else{
   for(int j=-1;j<=1;j++){
    var coal=p+V(j*7,7-3*(1-Math.Abs(j)));
    canvas.DrawLine(coal-V(3,1),coal+V(3,1),rim,3.2f,true);
   }
   for(int j=0;j<2;j++){
    float u=Mathf.PosMod(t*.82f+j*.5f,1);
    var ash=p+V(5*MathF.Sin(6*u),-1-15*u);
    canvas.DrawLine(ash,ash+V(3,-4),Alpha(EmberAsh,.67f*a*Pulse(u)),2,true);
   }
  }
  for(int side=-1;side<=1;side+=2){
   var log=p+V(0,13);
   var half=V(12,side*3);
   canvas.DrawLine(log-half,log+half,rim,3.2f,true);
  }
  float drift=3*(1-Ease(t/.16f));
  // The muster mark is a paired deck with an upward chevron, matching
  // MusterInk. The other mark is one tilted card descending into a tray.
  if((marks&1)!=0){
   var q=p-V(47+drift,0);
   canvas.DrawLine(q+V(10,0),p-V(24,0),rim,2,true);
   var blue=Alpha(trapBlue,a);
   canvas.DrawRect(new Rect2(q+V(-12,-8),V(15,21)),dark);
   canvas.DrawRect(new Rect2(q+V(-12,-8),V(15,21)),blue,false,2);
   canvas.DrawRect(new Rect2(q+V(-6,-13),V(16,22)),dark);
   canvas.DrawRect(new Rect2(q+V(-6,-13),V(16,22)),blue,false,2);
   canvas.DrawLine(q+V(-3,1),q+V(2,-5),paper,2.4f,true);
   canvas.DrawLine(q+V(2,-5),q+V(7,1),paper,2.4f,true);
  }
  if((marks&2)!=0){
   var q=p+V(47+drift,0);
   canvas.DrawLine(p+V(24,0),q-V(8,0),rim,2,true);
   var card=q+V(1,-6+2*MathF.Sin(4*t));
   var x=V(7,2);
   var y=V(-2.5f,9);
   canvas.DrawColoredPolygon([card-x-y,card+x-y,card+x+y,card-x+y],dark);
   canvas.DrawPolyline([card-x-y,card+x-y,card+x+y,card-x+y,card-x-y],rim,2,true);
   canvas.DrawLine(card-V(4,2),card+V(0,3),paper,2,true);
   canvas.DrawLine(card+V(0,3),card+V(5,-2),paper,2,true);
   canvas.DrawPolyline([q+V(-11,8),q+V(-8,13),q+V(8,13),q+V(11,8)],rim,2.5f,true);
  }
 }
}
