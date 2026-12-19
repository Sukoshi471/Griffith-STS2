namespace WhiteHawk;
public sealed partial class Motion {
 // Three stitches on the mantle. The counter is a display of the
 // encounter's own turn number and never ticks on the animation clock.
 static readonly Color stitchBlood=new("b63841"),stitchLight=new("ffce96");
 int threads=-1,former;
 double threadChange=-10;
 public static int Stitches(int turn)=>Math.Clamp(4-Math.Max(turn,1),0,3);
 public static void CouncilClock(Creature actor,int turn)=>Try(actor,m=>{
  if(m.form!=5)return;
  int left=Stitches(turn);
  m.witness?.ReadyBrace();
  if(left==m.threads)return;
  m.former=m.threads;m.threads=left;m.threadChange=m.clock;
  m.next=0;m.canvas.QueueRedraw();
 });
 Node2D loom;
 void DrawStitches(){
  if(tree==null||broken)return;
  try{Seam(Vector2.Zero,1);}catch(Exception ex){Warn(ex);}
 }
 // Keep the final stitch under tension right through the actual Doom
 // receipt. The no-result path unwinds without painting a fake impact.
 public static float KnotAge(int index,bool final,int hits,float sinceHit,float cast,float normal)=>
  !final||index!=0?normal:hits>0?Math.Max(0,sinceHit):Math.Max(0,cast-.74f);

 // The lowest stay wraps the exposed blade below the hilt. Its old
 // path crossed Conrad's eyes during the entire second phase.
 Vector2 StayRoot(int index)=>index==0?HillRoot(0).Lerp(HillHilt(0),.685f):HillHilt(index);
 void WrapSword(int i,Vector2 root,float alpha){
  var d=(root-HillRoot(i)).Normalized();
  var n=d.Orthogonal();
  float k=i==1?1.06f:i==2?.69f:.93f;
  var ring=root-d*(4*k);
  // Two tight turns under the crossguard and an end facing the load.
  for(int j=0;j<2;j++){
   var p=ring-d*(5*k*j);
   var l=p-n*13*k+d*1.5f;var r=p+n*13*k-d*1.5f;
   var b=p-d*3f;
   loom.DrawPolyline([l,b,r],Alpha(ironBlack,.94f*alpha),7*k,true);
   loom.DrawPolyline([l,b,r],Alpha(stitchBlood,alpha),4*k,true);
   loom.DrawLine(l,b,Alpha(stitchLight,alpha*.83f),1.45f*k,true);
  }
 }
 // Place the two holes on different sides of a pulled fold. The nearer
 // edge peels back on release. No stitch survives its own receipt.
 void NeedleBite(int index,Vector2 center,float t,float slack,float a,float flash){
  float force=Ramp(t,.19f,.97f)*(1-slack);
  float side=index==1?1:-1;
  var pin=V(side*(43+4*index),-side*10);
  var b=center+V(6*side*force,0);
  var fold=Alpha(new Color("220f29"),force*a*.88f);
  var edge=Alpha(new Color("bd7691"),force*a*.61f);
  if(force>.07f&&!CourtProof){
   var peak=b+V(-17*side,-20);
   var end=b+V(-9*side,17);
   var pad=b+V(side*16,4);
   loom.DrawPolygon([peak,pad,end],[Alpha(fold,0),fold,Alpha(fold,0)]);
   loom.DrawLine(peak,b,edge,1.8f,true);
  }
  for(int s=-1;s<=1;s+=2){
   var start=center+pin*s;
   var end=start.Lerp(b,t*(1-.8f*slack))+V(0,slack*22);
   var joint=start.Lerp(end,.51f)+V(0,8*(1-force)+5*slack);
   loom.DrawCircle(start,5.43f,Alpha(ironBlack,a*.91f));
   loom.DrawArc(start,5.24f,.19f,2.62f,9,Alpha(stitchLight,a*.72f),1.36f,true);
   loom.DrawPolyline([start,joint,end],Alpha(ironBlack,.97f*a),8,true);
   loom.DrawPolyline([start,joint,end],Alpha(stitchBlood,a),4.92f,true);
   loom.DrawLine(joint-V(0,1.2f),end,Alpha(stitchLight,(.49f+.46f*flash)*a),1.85f,true);
  }
  if(t>.83f&&slack<.16f){
   var join=V(-4,-7)*(1+.34f*flash);
   loom.DrawLine(b-join,b+join,Alpha(ironBlack,a),7,true);
   loom.DrawLine(b-join,b+join,Alpha(stitchLight,a),4,true);
  }
 }
 readonly Vector2[] stitchPath=new Vector2[13];
 void KnotLine(Vector2 root,Vector2 end,float t,float slack,float alpha,float flash,int index){
  float spasm=Pulse(slack);
  var pull=root.Lerp(end,t*(1-slack));
  if(pull.DistanceSquaredTo(root)<12)return;
  float scale=index==0?1.14f:index==2?.76f:.96f;
  float sag=(1-t)*32+28*spasm+2.9f;
  float tremor=MathF.Sin((float)clock*4+index)*(.77f+3.5f*flash);
  float shift=(index+1)*.016f;
  for(int j=0;j<stitchPath.Length;j++){
   float u=j/(float)(stitchPath.Length-1);
   float quake=spasm*(12-2*index)*MathF.Sin((u*2.33f+slack*1.37f+shift)*MathF.PI);
   stitchPath[j]=root.Lerp(pull,u)+V(0,(sag+tremor+quake)*Pulse(u));
  }
  loom.DrawPolyline(stitchPath,Alpha(ironBlack,.94f*alpha),6.78f*scale,true);
  loom.DrawPolyline(stitchPath,Alpha(stitchBlood,alpha),4.48f*scale,true);
  loom.DrawPolyline(stitchPath,Alpha(stitchLight,(.67f+.31f*flash)*alpha),1.63f*scale,true);
  if(CourtProof||flash<.11f)return;
  // A single glint crosses the taut section and dies at the needle.
  float at=Ramp(RiseTime,.523f+.103f*(2-index),.906f+.103f*(2-index));
  int k=Math.Clamp((int)(at*12),0,11);
  loom.DrawLine(stitchPath[k],stitchPath[k+1],Alpha(Colors.White,flash*.85f*alpha),3*scale,true);
 }
 void Seam(Vector2 p,float alpha){
  if(threads<0||alpha<=.01f)return;
  float elapsed=(float)(clock-threadChange);
  for(int i=2;i>=0;i--){
   bool done=i>=threads;
   float age=KnotAge(i,IsDoom,enemyCount,AfterClash,enemyAccepting?0:AfterDoom,elapsed);
   if(done&&(i>=former||age>.38f))continue;
   float t=former<0?Ease((elapsed-.103f*(2-i)-.393f)/.27f):1;
   if(t<=.004f)continue;
   float slack=done?Ease(age/.38f):0;
   var center=p+V(46+Usher(3,VacantLane(OpeningTime,RiseTime))-i*11,-76-i*42);
   float flash=former<0?Pulse((elapsed-.103f*(2-i)-.523f)/.51f):0;
   float a=alpha*(1-slack);
   var root=StayRoot(i);
   float sl=i==1?1:-1;
   var endKnot=center+V(sl*(43+4*i),-sl*10);
   KnotLine(root,endKnot,t,slack,a,flash,i);
   WrapSword(i,root,Math.Min(1,t*3)*a);
   FingerKnot(i,center,a);
   NeedleBite(i,center,t,slack,a,flash);
  }
 }
}
