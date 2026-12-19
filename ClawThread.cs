namespace WhiteHawk;

public sealed partial class Motion {
 // Use one stroke texture across a changing tangent. Repeating the full nib
 // per segment would leave regularly spaced black joints in a bright flight.
 void ClawThread(Vector2 p,Vector2 q,Vector2 widthP,Vector2 widthQ,float from,float to,Color heel,Color toe){
  if(clawBare||clawBrush==null||p.DistanceSquaredTo(q)<.02f)return;
  ReadOnlySpan<Vector2> xy=stackalloc Vector2[4]{p-widthP,q-widthQ,q+widthQ,p+widthP};
  ReadOnlySpan<Vector2> uv=stackalloc Vector2[4]{V(from,0),V(to,0),V(to,1),V(from,1)};
  ReadOnlySpan<Color> ink=stackalloc Color[4]{heel,toe,toe,heel};
  canvas.DrawPrimitive(xy,ink,uv,clawBrush);
 }

 // An answering shaft passes over the wounded leader and the front rank.
 // Its centre of gravity follows one parabola, not a beam from his eye.
 // The apex clears the native played card. The tip stops on the recipient.
 public static Vector2 WoundBolt(Vector2 mark,int beat,bool rider,float t){
  if(t>=1)return mark;
  float u=Math.Max(0,t);
  float span=Math.Clamp(mark.X+(rider?46:18),364,1530);
  float crest=beat switch{0=>.383f,1=>.412f,_=>.402f};
  float rise=Math.Max(86,mark.Y+(beat switch{0=>583,1=>556,_=>609})+(rider?16:0));
  float lift=(u-crest)/(1-crest);
  return mark-V(span*(1-u),rise*(1-lift*lift));
 }
 public static float WoundWake(float age)=>age<0?1:1-Ease((age-.023f)/.097f);
 void ArrowWake(Vector2 mark,int beat,bool rider,float t,float age,Color tint){
  if(clawBare||clawBrush==null)return;
  float live=WoundWake(age);
  if(live<.02f)return;
  float end=t-.016f;
  float start=Math.Max(0,end-(.25f+.51f*live));
  float opacity=live*Ease((end-start)/.32f);
  if(opacity<.02f)return;
  const int steps=15;
  var p=WoundBolt(mark,beat,rider,start);
  var n=(WoundBolt(mark,beat,rider,start+.005f)-p).Normalized().Orthogonal();
  var heel=Alpha(tint,0);
  for(int j=1;j<=steps;j++){
   float u=(float)j/steps;
   float s=Mathf.Lerp(start,end,u);
   var q=WoundBolt(mark,beat,rider,s);
   var normal=(WoundBolt(mark,beat,rider,s+.005f)-q).Normalized().Orthogonal();
   var next=normal*((beat==2?8.4f:6.7f)*(.33f+.67f*live)*(.44f+.56f*u));
   var color=Alpha(tint,opacity*(.23f+.64f*u));
   ClawThread(p,q,n,next,(j-1f)/steps,u,heel,color);
   n=next;p=q;heel=color;
  }
 }
}
