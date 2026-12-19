namespace WhiteHawk;
public sealed partial class Motion {
 // The uncut side stays dark. Four narrower cuts break through the opposite edge,
 // all following the same centreline. No frame history or random state.
 static readonly Color ironBlack=new("1b101d"),hotSpine=new("fff0cc");
 public static Vector2 EdgeBand(float along,float bend,float width,float phase){
  float lip=MathF.Sin(MathF.PI*along);
  float bias=1f-.33f*along+.085f*MathF.Sin(along*16+2*phase);
  float nib=(.004f+lip*lip*.47f+lip*.53f)*width*bias;
  return new Vector2(-nib*.62f,nib*(1.11f+.13f*MathF.Sin(along*27f+bend)));
 }
 void SignatureArc(Vector2 p,float angle,float length,float width,float bend,float u,Color ink,float opacity){
  if(u<0||u>=1||opacity<=.001f||width<=0||length<1)return;
  var d=Vector2.Right.Rotated(angle);var n=d.Orthogonal();
  float a=opacity*(1-Ease((u-.13f)/.87f));if(a<.004f)return;
  float lo=-1f+1.46f*Ease(u),hi=.26f+.74f*Ease(u/.32f);
  float size=width*(1f-.7f*u);
  int pieces=width>6?16:10;
  Vector2[] points=new Vector2[2*pieces];
  void Band(float begin,float end,float outer,float inner,Color tint,float strength){
   if(strength*a<.004f)return;
   for(int j=0;j<pieces;j++){
    float v=j/(pieces-1f);
    float f=begin+(end-begin)*v,s=lo+(hi-lo)*f;
    var center=p+d*(s*length)+n*(bend*s*s);
    var span=EdgeBand(f,bend,size,u);
    float h=span.Y-span.X;
    float mid=span.X+h*(outer+inner)*.5f;
    float spread=h*(outer-inner)*.5f;
    if(begin>0||end<1)spread*=.01f+.99f*Pulse(v);
    points[j]=center+n*(mid-spread);
    points[points.Length-j-1]=center+n*(mid+spread);
   }
   canvas.DrawColoredPolygon(points,Alpha(tint,a*strength));
  }
  var tipColor=ink.Lerp(Colors.White,.81f);
  Band(0,1,1.08f,-.08f,ironBlack,.81f);
  Band(.014f,1,.98f,.09f,ink,.84f);
  Band(.04f,.988f,.42f,.12f,tipColor,1-.56f*u);
  if(width>=8){
   Band(.16f,.67f,.94f,.61f,ironBlack,.67f);
   Band(.24f,.55f,1.31f,1.20f,ink,.72f);
   Band(.46f,.91f,-.16f,-.25f,tipColor,.78f);
  }
 }
 // Hot metal travels in the direction of the blow. A few sheared pieces peel
 // opposite it, with different lifetimes. The short bright root never moves.
 void ChipSpray(Vector2 p,Vector2 tangent,float u,Color ink,float opacity,int count,int seed,bool heavy){
  if(u<0||u>=1||opacity<=.001f||tangent.LengthSquared()<.001f)return;
  var d=tangent.Normalized();var n=d.Orthogonal();
  float span=heavy?1f:.65f;
  if(u<.29f){
   float bloom=1-Ease(u/.29f);
   canvas.DrawColoredPolygon([p-d*(49*span),p+n*(8*span),p+d*(39*span),p-n*(4*span)],Alpha(ink,bloom*opacity));
   canvas.DrawColoredPolygon([p-d*(19*span),p+n*(3*span),p+d*(24*span),p-n*(3*span)],Alpha(hotSpine,bloom*opacity));
  }
  int total=Math.Min(heavy?10:6,count);
  for(int j=0;j<total;j++){
   int k=(j+23*Math.Abs(seed%13))%13;
   float age=(u-(k%3)*.021f)/(.58f+(k*7%11)*.042f);
   if(age<0||age>=1)continue;
   float skew=(k*19%29-14)*.058f;
   bool backward=j==2||j==6;
   var v=(backward?-d:d).Rotated(skew+(j==0?.34f:0));
   float life=opacity*(1-Ease((age-.15f)/.85f));
   float reach=(58+k*17%93)*span*(backward?.56f:1);
   float fall=age*age*(46+4*k)*span;
   var tip=p+v*(reach*(age*(1.91f-.91f*age)))+V(0,fall);
   var tail=tip-v*((12+k%5*7)*span*(1-age))-V(0,12*age*(1-age));
   var edge=(tip-tail).Normalized().Orthogonal()*(1.2f+(k%3)*1.1f)*span;
   var mid=tip.Lerp(tail,.34f);
   canvas.DrawColoredPolygon([tip,mid+edge,tail,mid-edge*.48f],Alpha(ironBlack,life*.92f));
   canvas.DrawColoredPolygon([tip,mid+edge,tail],Alpha(j%3==0?hotSpine:ink,life));
  }
 }
 void SteelFragments(Vector2 hit,Vector2 axis,float t,Color tint,int seed,float a)=>
  ChipSpray(hit,axis,t,tint,a,10,seed,true);
 void IronSparks(Vector2 p,float u,Color ink,float opacity,int count)=>
  ChipSpray(p,V(.87f,-.49f),u,ink,opacity,count,count,false);

 void Burst(Vector2 p,Color ink,float t,int kind,int sign=1){
  if(t<=0||t>=1)return;
  float attack=Ease(t/.22f),fall=1-Ease((t-.29f)/.71f);
  if(kind==Clips.Void){
   // A swallowing fold closes from both ends. Its inner edge stays unlit.
   float gap=38*Pulse(t);
   var d=V(.29f,-.957f);var n=d.Orthogonal();
   var high=p+d*(120*attack);var low=p-d*(90*attack);
   canvas.DrawColoredPolygon([high,p+n*gap,low,p-n*gap],Alpha(ironBlack,.89f*fall));
   for(int s=-1;s<=1;s+=2){
    var lip=p+n*(gap*s);
    canvas.DrawColoredPolygon([high,lip,low,p+n*(gap*.79f*s)],Alpha(ink,.78f*fall));
   }
  }else if(kind==Clips.Ward){
   var wall=p+V(60*attack,-12);
   var edge=wall+V(12,-68);
   canvas.DrawColoredPolygon([edge,wall+V(39,0),wall+V(12,67),wall+V(27,-4)],Alpha(ink,.95f*fall));
   canvas.DrawPolyline([edge,wall+V(39,0),wall+V(12,67)],Alpha(Colors.White,.85f*fall),2,true);
  }else if(kind==Clips.Roar){
   for(int k=-1;k<=1;k++)SignatureArc(p+V(76*attack,k*38),k*.49f,76,11,9*k,t,ink,.83f);
  }else if(kind==Clips.Cut||kind==Clips.Thrust){
   bool thrust=kind==Clips.Thrust;
   SignatureArc(p,thrust?-.122f:.69f*sign,thrust?147:170,thrust?5:18,thrust?0:sign*27,t,ink,1);
  }else if(kind==Clips.Signal){
   for(int s=-1;s<=1;s+=2){
    var q=p+V(0,-26*attack);var outer=q+V(s*92*attack,-47*attack);
    canvas.DrawColoredPolygon([q,outer,q+V(s*45*attack,3),q+V(0,15)],Alpha(ink,attack*fall*.8f));
   }
  }else ChipSpray(p,V(1,.3f*sign),t,ink,1,7,3,false);
 }
}
