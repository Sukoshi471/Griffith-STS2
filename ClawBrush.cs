namespace WhiteHawk;

public sealed partial class Motion {
 // A single 48 KiB two-channel nib, shared by all attacks. Left to right runs
 // along a steel edge, top to bottom runs across its deposited wash. The
 // filaments are fixed in brush space, so ink doesn't boil between frames.
 static Texture2D clawBrush;
 static void WarmClawBrush(){
  if(clawBare||clawBrush!=null)return;
  const int w=256,h=48;
  var texels=new byte[w*h*4];
  for(int j=0;j<h;j++){
   float v=2f*j/(h-1)-1;
   float bristle=.50f+.31f*MathF.Sin(j*11.31f)+.19f*MathF.Cos(j*4.07f);
   for(int i=0;i<w;i++){
    float u=(float)i/(w-1);
    float wav=v+.026f*MathF.Sin(u*13+v*3)+.053f*MathF.Sin(u*6);
    float nib=.72f*MathF.Sqrt(Math.Max(0,4*u*(1-u)))*(1.18f-.47f*u);
    float tooth=.07f*MathF.Sin(34*u+v*3)+.053f*MathF.Sin(61*u+v*27);
    float edge=Math.Abs(wav+.045f*tooth);
    float core=1-Ease((edge-.14f)/.56f);
    float dry=Ease((nib+tooth+.22f*(bristle-.5f)-edge)/.13f);
    float wet=Ease((nib*.72f-edge)/.065f);
    float pigment=Math.Max(wet,dry*(.16f+.84f*bristle));
    float alpha=pigment*Ease(u/.055f)*(1-Ease((u-.86f)/.14f));
    float gray=.27f+.73f*core;
    int k=(j*w+i)*4;
    texels[k]=texels[k+1]=texels[k+2]=(byte)(255*gray);
    texels[k+3]=(byte)(255*alpha);
   }
  }
  using var image=Image.CreateFromData(w,h,false,Image.Format.Rgba8,texels);
  clawBrush=ImageTexture.CreateFromImage(image);
 }
 // Godot copies the spans into its draw list. No per-frame texture, mesh or node.
 void ClawQuad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color front,Color back,float top=0,float bottom=1){
  ReadOnlySpan<Vector2> p=stackalloc Vector2[4]{a,b,c,d};
  ReadOnlySpan<Vector2> uv=stackalloc Vector2[4]{V(0,top),V(1,top),V(1,bottom),V(0,bottom)};
  ReadOnlySpan<Color> tint=stackalloc Color[4]{front,front,back,back};
  canvas.DrawPrimitive(p,tint,uv,clawBrush);
 }
 void ClawBrush(Vector2 a,Vector2 b,float width,Color pigment){
  if(width<.18f||pigment.A<.008f||a.DistanceSquaredTo(b)<.3f)return;
  var n=(b-a).Normalized().Orthogonal()*width;
  ClawQuad(a-n,b-n,b+n,a+n,pigment,pigment);
 }
 struct ClawEdge {
  internal Vector2 Root,Tip;
  internal double Time;
 }
 readonly ClawEdge[] clawHistory=new ClawEdge[12];
 int clawSamples;
 public static float ClawWash(float age,int beat){
  float span=beat==2?.112f:.088f;
  return age<0||age>=span?0:1-Ease(age/span);
 }
 public static Vector2 ClawDirection(Vector2 root,Vector2 tip,Vector2 previousTip,int beat){
  var steel=(tip-root).Normalized();
  var motion=tip-previousTip;
  if(beat<=0||motion.LengthSquared()<25||!motion.IsFinite())return steel;
  var path=motion.Normalized();
  return (path+steel*.39f).Normalized();
 }
 // A pair of measured cup/point samples spans a sector, not a screen-space
 // fan. Interpolate the wrist linearly and steel by angle, keeping its length.
 // Short, broken pinions form along the outer third of the swept edge.
 public static float ClawEdgeWeight(float path,int beat){
  // Only the leading pair can catch ivory. The previous approach would
  // otherwise leave a second blade-shaped edge at the height of the face.
  if(path<.5f)return 1;
  return .34f*(1-Ease(path/(beat==2?148:101)));
 }
 void ClawSector(ClawEdge now,ClawEdge prev,float blend,float life,float alpha,int beat,Color color,bool leading){
  var blade=now.Tip-now.Root;
  var old=prev.Tip-prev.Root;
  int count=beat==0?2:6;
  var tip=now.Tip;
  var inner=now.Root.Lerp(tip,.24f+.32f*(1-life));
  float v=.46f;
  for(int k=1;k<=count;k++){
   float u=(float)k/count;
   var wrist=now.Root.Lerp(prev.Root,blend*u);
   var nextTip=wrist+blade.Slerp(old,blend*u);
   var nextInner=wrist.Lerp(nextTip,.24f+.32f*(1-life)+.19f*u);
   var front=Alpha(leading&&k==1?foilIvory:color,alpha*(1-.67f*(k-1)/count));
   var back=Alpha(color,alpha*(1-.67f*u));
   float vv=.46f+.39f*u;
   ClawQuad(inner,tip,nextTip,nextInner,front,back,v,vv);
   // Do not outline the complete tip path. Two broad broken marks
   // inside the sector leave air at its outer rim and at the enemy.
   if(beat!=0&&k is 2 or 4){
    float bristle=k==2?.71f:.58f;
    var a=inner.Lerp(tip,bristle);
    var b=nextInner.Lerp(nextTip,bristle-.07f);
    ClawBrush(a,b,(beat==2?12:9)*life,Alpha(midnight,.53f*alpha*(1-u)));
   }
   inner=nextInner;tip=nextTip;v=vv;
  }
 }
 // A raking highlight stays wholly within the measured blade. It leaves
 // before the hand withdraws, including on fully blocked strikes.
 void ClawBurnish(Vector2 wrist,Vector2 tip,int beat,float age){
  float a=ClawWash(age,beat);
  if(clawBare||a<.01f)return;
  var dir=tip-wrist;
  var n=dir.Normalized().Orthogonal();
  var heel=wrist+dir*.09f;
  var pigment=beat==2?foilSun:foilSky;
  ClawBrush(heel-n*2,tip,18*a,Alpha(midnight,.93f*a));
  ClawBrush(heel,tip,12*a,Alpha(pigment,a));
  ClawBrush(heel+n*4,tip,6*a,Alpha(foilIvory,a));
  canvas.DrawLine(heel+n*1.9f,tip,Alpha(Colors.White,a),2.5f,true);
 }
 void ClawSweep(Vector2 root,Vector2 tip,int beat,bool striking,bool live){
  if(clawBare)return;
  ref var head=ref clawHistory[clawSamples%clawHistory.Length];
  head.Root=root;head.Tip=tip;head.Time=clock;
  if(striking&&clawSamples>0){
   var prior=clawHistory[(clawSamples-1)%clawHistory.Length];
   if(clock-prior.Time<.11)clawStroke[beat]=ClawDirection(root,tip,prior.Tip,beat);
  }
  clawSamples++;
  if(!live||clawSamples<2)return;
  // Paint the swept *outer* steel, limited to the final portion of a long lunge.
  // A thrust reads mostly axially. Later cuts open a taper between successive edges.
  float path=0;
  var color=beat==2?foilSun:foilSky;
  for(int k=1;k<Math.Min(clawSamples,clawHistory.Length);k++){
   var now=clawHistory[(clawSamples-k)%clawHistory.Length];
   var prev=clawHistory[(clawSamples-k-1)%clawHistory.Length];
   float life=ClawWash((float)(clock-now.Time),beat);
   if(life<=.005f||now.Time-prev.Time>.10)break;
   float span=now.Tip.DistanceTo(prev.Tip);
   if(span<.5f)continue;
   float length=Math.Min(span,(beat==2?210:151)-path);
   if(length<.5f)break;
   float blend=length/span;
   var t=now.Tip.Lerp(prev.Tip,blend);
   // One-axis collapse keeps the leading tip glued to the weapon.
   var inner=now.Root.Lerp(now.Tip,.31f+.29f*(1-life));
   float alpha=life*ClawEdgeWeight(path,beat)*Math.Min(1,span/23);
   if(alpha<.005f&&path>100)break;
   if(Math.Abs((now.Tip-inner).Normalized().Cross(now.Tip-t))>2){
    ClawSector(now,prev,blend,life,alpha,beat,color,path<.5f);
   }
   if(beat==0){
    // The opening thrust alone leaves an axial streak.
    ClawBrush(t,now.Tip,12*life,Alpha(midnight,.74f*alpha));
    ClawBrush(t,now.Tip,6*life,Alpha(color,.73f*alpha));
   }
   path+=length;
  }
 }
}
