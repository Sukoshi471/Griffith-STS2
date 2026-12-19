namespace WhiteHawk;
public sealed partial class Motion {
 // The picture is stationary at its original 472:359 aspect. Only the two
 // torn ink edges travel. Taking both UVs from the final canvas position
 // avoids stretching the portrait at the start and end of a cut.
 public static Vector2 ProofCenter(int key)=>key switch{
  17=>V(37,-462),21=>V(47,-443),50=>V(69,-458),54=>V(42,-453),_=>V(28,-465)
 };
 public static Vector2 ProofRange(int key,float x,float wind,float age){
  x=Math.Clamp(x,0,1);
  float release=Ease((age-.24f)/.29f);
  float pos=key==50?1-x:x;
  float unroll=Ease((wind+.9f*Ease(age/.10f)-.42f*pos)/.56f);
  float close=Ease((release-.27f*pos)/.73f);
  float shred=3*MathF.Sin(x*55+key)+1.8f*MathF.Cos(x*97+2);
  float bevel=key==17?42-14*x:key==21?49+12*x:key==50?56+17*x:74-17*x;
  float height=bevel*(.32f+.68f*Ease(Math.Min(x,1-x)/.13f));
  float upper=-height+shred,lower=height-.75f*shred;
  float filled=Mathf.Lerp(upper,lower,unroll);
  return V(Mathf.Lerp(upper,filled,close),filled);
 }
 void PrintCut(int key,float wind,float age,float a){
  if(a<.012f||age>=.53f)return;
  if(!sceneTextures.TryGetValue(key,out var tex))sceneTextures[key]=tex=Art.Tex("card"+key);
  if(tex==null)return;
  var center=ProofCenter(key);
  float width=key switch{17=>362,21=>414,50=>332,_=>367};
  float slope=key switch{17=>-27,21=>29,50=>-57,_=>-34};
  float mid=key switch{17=>.324f,21=>.496f,50=>.469f,_=>.46f};
  float h=width*359/472;
  var tint=key==50?new Color("993c2d"):key==21?new Color("bd732e"):new Color("738ac6");
  var paper=key==21?new Color("ffdebf"):new Color("fff6ea");
  float peak=Pulse(age/.30f);
  Vector2 Corner(float x)=>center+V(width*(x-.5f),slope*(x-.5f));
  Vector2 Uv(Vector2 p){
   var d=p-center;
   return V(.5f+d.X/width,mid+d.Y/h);
  }
  const int stripes=32;
  var points=new Vector2[4];var uv=new Vector2[4];var colors=new Color[4];
  for(int j=0;j<stripes;j++){
   float x=(float)j/stripes,y=(j+1f)/stripes;
   var b=ProofRange(key,x,wind,age);var c=ProofRange(key,y,wind,age);
   if(Math.Max(b.Y-b.X,c.Y-c.X)<.4f)continue;
   var start=Corner(x);var end=Corner(y);
   points[0]=start+V(0,b.X);points[1]=end+V(0,c.X);
   points[2]=end+V(0,Math.Max(c.Y,c.X+.15f));points[3]=start+V(0,Math.Max(b.Y,b.X+.15f));
   float Op(float u)=>a*Ease(Math.Min(u,1-u)/.10f);
   float oa=Op(x),ob=Op(y);
   for(int i=0;i<4;i++){
    var p=points[i];
    uv[i]=Uv(p);
    colors[i]=Alpha(i<2?paper:paper.Lerp(tint,.18f),i is 0 or 3?oa:ob);
   }
   canvas.DrawPolygon(points,colors,uv,tex);
   float m=(oa+ob)*.5f;
   if(m<.03f)continue;
   var k=points[0];var l=points[1];
   var bottom=points[3];var next=points[2];
   canvas.DrawColoredPolygon([k,l,l-V(0,6),k-V(0,6)],Alpha(PennonInk,m*.87f));
   canvas.DrawColoredPolygon([bottom,next,next+V(0,7),bottom+V(0,7)],Alpha(tint,m*.74f));
   if(j%9!=1)canvas.DrawLine(k,l,Alpha(PennonPearl,m*(.44f+.51f*peak)),1.35f,true);
   if(j%11<8)canvas.DrawLine(bottom,next,Alpha(ironBlack,m*.85f),2,true);
  }
  if(key==21&&age>=0){
   // Torch light follows the column along the skyline, never down to the hand.
   for(int j=0;j<6;j++){
    float v=(age-j*.043f)/.225f;
    if(v<=0||v>=1)continue;
    float x=.174f+j*.117f;
    var p=Corner(x)-V(0,34+10*MathF.Cos(j*2.6f));
    float hot=Pulse(v);
    canvas.DrawColoredPolygon([p+V(-4,4),p+V(-3,-6),p+V(-6,-10-13*hot),p+V(7,-7),p+V(5,5)],Alpha(PennonSun,hot*a));
    canvas.DrawLine(p-V(0,6),p+V(1,6),Alpha(hotSpine,hot*a),2,true);
   }
  }
 }
}
