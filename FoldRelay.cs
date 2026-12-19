namespace WhiteHawk;

public sealed partial class Motion {
 // This is a single fold. It touches the hand and the real contact on
 // frame zero, then closes from the hand inwards. A tall ally, the card
 // in the foreground and the damage number must never hide the same end.
 public static float FoldRelayOpacity(float age)=>age>=0&&age<.139f?
  1-Ease((age-.025f)/.114f):0;
 public static Vector2 FoldRelayPoint(Vector2 source,Vector2 target,int beat,float centre,float u){
  if(u<=0)return source;
  if(u>=1)return target;
  float run=target.X-source.X;
  float x=source.X+run*u;
  if(run<236)return source.Lerp(target,u)-V(0,21*Pulse(u));
  // Take the pressure below the card, in the clear strip above the bars.
  // The first fold curls over the enemy. The second cuts back upwards.
  float entry=Math.Clamp(centre-149-source.X,run*.13f,run*.36f);
  float exit=Math.Clamp(centre+151-source.X,run*.48f,run*.867f);
  float reach=Math.Clamp((x-source.X)/entry,0,1);
  float hand=1-reach*reach*(2-reach);
  float sweep=Math.Clamp((x-source.X-exit)/(run-exit),0,1);
  // Shear the crease diagonally under the card. A straight horizontal
  // join makes the eye follow the UI border instead of the hand.
  float seam=Math.Clamp((x-source.X-entry)/(exit-entry),0,1);
  float fold=1-Math.Abs(2*seam-1);
  float floor=-60+(beat==1?15:-14)*(2*seam-1)+(beat==2?-9:9)*fold;
  float turn=beat switch{0=>.99f,1=>-.84f,_=>1.35f};
  float space=beat==1?Math.Clamp((-target.Y-27)*4,0,220):410;
  float hook=Math.Min(run-exit,space)*turn;
  float y=floor+(source.Y-floor)*hand+(target.Y-floor)*Ease(sweep)
    -hook*sweep*sweep*(1-sweep);
  return V(x,y);
 }
 void FoldRelay(Vector2 source,Vector2 target,int index,float age,bool metal,float weight=1){
  float a=FoldRelayOpacity(age);
  if(clawBare||clawBrush==null||a<.02f||!source.IsFinite()||!target.IsFinite()||
    source.DistanceSquaredTo(target)<84*84)return;
  var local=canvas.GetGlobalTransformWithCanvas().AffineInverse();
  float centre=(local*(canvas.GetViewportRect().Size*.5f)).X;
  float from=.957f*Ease((age-.014f)/.115f);
  var rim=metal?foilSky:index==1?riftRim:riftBlood;
  Vector2 Point(float t)=>FoldRelayPoint(source,target,index,centre,t);
  const int count=32;
  var p=Point(from);
  var last=(Point(from+.004f)-p).Normalized().Orthogonal();
  var dark=Alpha(riftNight,0);
  var lip=Alpha(rim,0);
  for(int j=1;j<=count;j++){
   float s=(float)j/count;
   float t=Mathf.Lerp(from,1,s);
   var q=Point(t);
   var tangent=Point(t+.004f)-Point(t-.004f);
   var n=tangent.Normalized().Orthogonal();
   // The opening is broad at the wrist, ragged through the shadow of
   // the standing allies and widest just before the metal closes it.
   float palm=1-Ease(t/.28f);
   float tip=Ease((t-.565f)/.242f)*(1-Ease((t-.849f)/.151f));
   float tooth=1-Math.Abs(t-.745f)*19;
   float scale=.22f+.83f*palm+1.07f*tip+.47f*Math.Max(0,tooth);
   float width=(index==2?26:21)*scale*(.24f+.76f*a);
   var next=n*width;
   float energy=a*weight;
   float shine=energy*Math.Min(1,.24f+.63f*palm+.9f*tip);
   var shade=Alpha(riftNight,energy*Math.Min(1,.65f+.36f*scale));
   var light=Alpha(rim,shine);
   float h=(j-1f)/count;
   ClawThread(p,q,last,next,h,s,dark,shade);
   float side=index==1?-.42f:.42f;
   var l=p+last*side;
   var r=q+next*side;
   ClawThread(l,r,last*.31f,next*.31f,h,s,lip,light);
   if(t>.653f&&t<.94f&&age<.069f){
    float burn=1-Ease(age/.069f);
    if(t<.754f||t>.79f)canvas.DrawLine(l,r,Alpha(dawnPearl,.85f*shine*burn),1.7f,true);
   }
   p=q;last=next;dark=shade;lip=light;
  }
 }
}
