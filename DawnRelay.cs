namespace WhiteHawk;

public sealed partial class Motion {
 public static float DawnRelayOpacity(float age)=>age>=0&&age<.165f?1-Ease(age/.165f):0;

 // The returning edge scoops upward. The last pass takes a higher arc.
 public static Vector2 DawnRelayPoint(Vector2 source,Vector2 target,int index,float age,float t){
  if(t<=0)return source;
  if(t>=1)return target;
  Vector2 span=target-source;
  float length=span.Length();
  if(length<.01f)return source;
  if(index==2){
   // Pose 17 finishes up and right. Continue that tangent past the
   // steel before folding the light down the near side of the number.
   float curl=Ease(age/.165f);
   float lead=Math.Min(74,length*.46f);
   var shoulder=V(lead,-lead);
   var bend=V(span.X*(.236f+.07f*curl),.27f*span.Y);
   float v=1-t;
   return source+(shoulder*(3*v*v)+bend*(3*v*t)+span*(t*t))*t;
  }
  Vector2 normal=span.Orthogonal()/length;
  if(normal.Y>0)normal=-normal;
  float lift=Ease(age/.165f);
  float bow=-.84f+.56f*t+.48f*lift;
  return source+span*t+normal*(4*t*(1-t)*bow*Math.Min(74,length*.22f));
 }

 void DawnPinion(Vector2 source,Vector2 target,float age,float a,Color rim){
  if(clawBare||clawBrush==null)return;
  float size=Math.Clamp(source.DistanceTo(target)/245,.34f,1);
  float pull=1-a;
  float tail=.045f+.71f*pull;
  Vector2 Point(float t)=>DawnRelayPoint(source,target,2,age,t);
  // Burnish the end of the real blade, then leave air before the gold.
  // A narrow white line touching the tip reads as a second, bent blade.
  float spark=1-Ease(age/.067f);
  if(spark>.01f)ClawBrush(source+V(-9,9),source+V(3,-3),5*spark,Alpha(rim,spark));
  var p=Point(tail);
  var prev=Vector2.Zero;
  var wash=Alpha(rim,0);
  var pearl=Alpha(dawnPearl,0);
  const int steps=19;
  for(int i=1;i<=steps;i++){
   float s=(float)i/steps,t=Mathf.Lerp(tail,1,s);
   var q=Point(t);
   var dir=(Point(t+.006f)-Point(t-.006f)).Normalized();
   var side=V(-dir.Y,dir.X);
   float rise=Pulse(MathF.Pow(s,.73f));
   var next=side*((2+22*Math.Max(0,rise))*size*(1-.68f*pull));
   var gold=Alpha(rim,a*(.56f+.42f*rise));
   var lit=Alpha(dawnPearl,a*(.22f+.73f*rise));
   float h=(i-1f)/steps;
   ClawThread(p,q,prev,next,h,s,wash,gold);
   ClawThread(p-prev*.29f,q-next*.29f,prev*.17f,next*.17f,h,s,pearl,lit);
   p=q;prev=next;wash=gold;pearl=lit;
  }
  // Four unequal inner barbs fray from the lit surface. Leave the
  // last quarter bare so native damage and guard symbols stay legible.
  for(int i=0;i<4;i++){
   float t=.405f+.101f*i+.053f*pull;
   float power=a*Ease((t-tail)/.16f);
   if(power<.02f)continue;
   var heel=Point(t);
   var dir=(Point(t+.008f)-Point(t-.008f)).Normalized();
   var side=V(-dir.Y,dir.X);
   float width=i switch{0=>17,1=>32,2=>40,_=>26};
   var tip=heel+(side-dir*(.88f-.09f*i))*(size*width*(1+.23f*pull));
   var n=(tip-heel).Normalized().Orthogonal()*size;
   ClawQuad(heel-n*9,tip-n,tip+n,heel+n*9,Alpha(rim,.87f*power),Alpha(dawnPearl,.46f*power));
   ClawBrush(heel-n*2,tip,2.1f*size,Alpha(dawnPearl,.86f*power));
  }
 }

 void DawnRelay(Vector2 source,Vector2 target,int index,float age,bool metal){
  float a=DawnRelayOpacity(age);
  if(index is not (1 or 2)||a<.002f||!source.IsFinite()||!target.IsFinite())return;
  float length=source.DistanceTo(target);
  if(length<9)return;
  Color rim=metal?foilSky:dawnGold;
  if(index==2){DawnPinion(source,target,age,a,rim);return;}
  float tail=.77f*(1-a),scale=Math.Min(1,length/126);
  Vector2 Point(float t)=>DawnRelayPoint(source,target,index,age,t);
  Vector2 prev=Point(tail);
  for(int i=1;i<=18;i++){
   float s=i/18f,power=Pulse((i-.5f)/18);
   Vector2 next=Point(tail+(1-tail)*s);
   canvas.DrawLine(prev,next,Alpha(rim,a*power*.49f),1+power*3,true);
   canvas.DrawLine(prev,next,Alpha(dawnPearl,a*(.52f+.43f*power)),1.25f,true);
   prev=next;
  }
  // The vanes separate from the spine in sequence; keep the strike point clear.
  for(int i=0;i<5;i++){
   float s=.22f+.087f*i+.13f*(1-a);
   if(s<=tail)continue;
   Vector2 p=Point(s),along=(Point(s+.01f)-Point(s-.01f)).Normalized();
   Vector2 wing=along.Orthogonal();
   if(wing.Y>0)wing=-wing;
   if(i%2==0)wing=-wing;
   float width=scale*(1+.43f*(1-a))*(1-i*.072f);
   Vector2 tip=p+width*(wing*13-along*(19+i));
   Vector2 knee=p+width*(wing*4-along*11);
   float opacity=a*Ease((s-tail)/.12f);
   canvas.DrawColoredPolygon([p,knee,tip],Alpha(rim,.65f*opacity));
   canvas.DrawLine(p,tip,Alpha(dawnPearl,.84f*opacity),1,true);
  }
 }
}
