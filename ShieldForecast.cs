namespace WhiteHawk;

public sealed partial class Motion {
 // A rank is always exact. Zero and overflow use the numeral display instead
 // of an extra shield or a truncated rank. The lower crest is one payment.
 public static int ShieldForecastCount(int repeats)=>repeats is >=1 and <=6?repeats:0;
 public static int ShieldForecastBonus(int active)=>FalconCard.WallBonus(active);
 public static Vector2 ShieldForecastPin(int repeats,int index,float age){
  int n=ShieldForecastCount(repeats);
  if(index<0||index>=n)return Vector2.Zero;
  float side=index-(n-1)*.5f;
  float lift=1-Ease((age-.016f*index)/.127f);
  return V(251+side*(39+4*lift),-348+2.2f*side*side+12*lift);
 }
 void ShieldForecast(int repeats,int active,float age,float alpha){
  if(!float.IsFinite(age)||!float.IsFinite(alpha))return;
  float a=Math.Clamp(alpha,0,1);
  if(a<.003f)return;
  age=Math.Max(age,0);
  repeats=Math.Max(0,repeats);
  active=Math.Max(0,active);
  int n=ShieldForecastCount(repeats);
  static int DigitSpan(int value){
   int places=1;
   for(int rest=value/10;rest>0;rest/=10)places++;
   return 14*(places-1);
  }
  void Multiply(Vector2 p,int value,Color tint){
   GripLine(p-V(5,5),p+V(5,5),tint,a,2);
   GripLine(p+V(-5,5),p+V(5,-5),tint,a,2);
   // GripCounter places its least significant digit 100 px left of anchor.
   GripCounter(p+V(118+DigitSpan(value),0),value,1,a);
  }
  if(n==0){
   var p=V(229-DigitSpan(repeats)*.5f,-341+9*(1-Ease(age/.14f)));
   if(repeats==0){
    // Never suggest a paid block at X=0, even when the companion row is lit.
    for(int side=-1;side<=1;side+=2){
     var corner=p+V(14*side,-10);
     var rim=p+V(12*side,6);
     var stroke=Alpha(GuardRim,.74f*a);
     canvas.DrawPolyline([p+V(side*4,-15),corner,rim,p+V(4*side,14)],Alpha(GuardSlate,a),5,true);
     canvas.DrawPolyline([p+V(side*4,-15),corner,rim,p+V(4*side,14)],stroke,2,true);
    }
   }else KitePlate(p,.31f,GuardRim,a,0,false);
   Multiply(p+V(34,0),repeats,GuardRim);
  }else{
   // Let the individual shields settle in succession. None are hidden while
   // the cursor is moving: the count is already readable on the first frame.
   for(int i=0;i<n;i++){
    var p=ShieldForecastPin(repeats,i,age);
    float lean=i-(n-1)*.5f;
    float wind=1-Ease((age-.016f*i)/.127f);
    KitePlate(p,.29f,GuardRim,a,.049f*lean-.12f*wind,false);
    var crest=p+V(lean,-17);
    float phase=(age-.093f*i)*.55f;
    var shine=a*Pulse((phase-MathF.Floor(phase))/.19f);
    if(shine>.01f)canvas.DrawLine(crest-V(6,0),crest+V(6,0),Alpha(Colors.White,shine),2,true);
   }
  }
  // A row of shield illustrations alone is hard to count during a drag.
  // At zero or above six the existing compact form already has a number.
  if(n!=0)Multiply(V(241,-393),repeats,GuardRim);
  if(ShieldForecastBonus(active)==0)return;
  // Joined wing, separate +3 marks. Three marked companions do not trigger
  // three separate block events. A changed roster can exceed three over a turn.
  bool compact=active>3;
  int marks=compact?1:active;
  float width=compact?84+DigitSpan(active):marks*41;
  var root=V(246-width*.5f,-282+10*(1-Ease(age/.18f)));
  var end=root+V(width+16,0);
  canvas.DrawColoredPolygon([root+V(0,-16),end-V(0,16),end+V(11,0),end+V(0,16),root+V(0,16)],Alpha(GuardSlate,.88f*a));
  canvas.DrawPolyline([root+V(0,-16),end-V(0,16),end+V(11,0),end+V(0,16),root+V(0,16)],Alpha(GuardBrass,a),1.6f,true);
  KitePlate(root,.33f,GuardBrass,a,0,false);
  for(int i=0;i<marks;i++){
   var p=root+V(31+41*i,0);
   GripLine(p-V(5,0),p+V(5,0),GuardBrass,a,2.1f);
   GripLine(p-V(0,5),p+V(0,5),GuardBrass,a,2.1f);
   var d=p+V(15,0);
   canvas.DrawPolyline([d-V(5,8),d+V(4,-8),d+V(4,8),d+V(-5,8)],Alpha(GuardBrass,a),2.6f,true);
   canvas.DrawLine(d-V(4,0),d+V(4,0),Alpha(GuardBrass,a),2.6f,true);
  }
  if(compact)Multiply(root+V(65,0),active,GuardBrass);
 }
}
