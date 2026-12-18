namespace WhiteHawk;
public sealed partial class Motion {
 // A shared clasp and a family of parallel folds. Each cut pulls a different
 // hem taut; the perpendicular displacement leaves the axial travel monotone.
 public static Vector2 DawnMantlePoint(Vector2 foot,Vector2 drag,int key,int strand,float t){
  t=Math.Clamp(t,0,1);
  Vector2 clasp=foot+V(-27,key==11?-173:-194);
  float length=drag.Length();
  if(length<.01f)return clasp;
  Vector2 back=-drag/length,cross=back.Orthogonal();
  float flare=key switch{3=>35,11=>-13,28=>19,29=>-22,30=>8,35=>-27,68=>5,89=>31,_=>14};
  float reach=Math.Min(234,69+1.61f*length);
  float run=reach*(strand switch{0=>1,1=>.82f,2=>1.09f,_=>.91f});
  float fold=Pulse(t)*(flare+MathF.Sin(t*6.1f+strand*.53f+key%5)*9);
  float fork=strand switch{0=>-7,1=>21,2=>-24,_=>39};
  return clasp+back*(run*t)+cross*(fold+fork*Ease(t));
 }

 void DawnMantle(Vector2 foot,Vector2 drag,int key,float alpha,bool linked){
  if(!foot.IsFinite()||!drag.IsFinite()||drag.LengthSquared()<1||!(alpha>.002f))return;
  Vector2 cross=(-drag).Normalized().Orthogonal();
  float a=Math.Min(alpha,1);
  for(int j=0;j<(linked?4:3);j++){
   Vector2 prev=DawnMantlePoint(foot,drag,key,j,0);
   float width=0;
   for(int i=1;i<=12;i++){
    float t=i/12f;
    Vector2 p=DawnMantlePoint(foot,drag,key,j,t);
    float w=(j==0?9:5)*Math.Max(0,Pulse(t))*(1.33f-.84f*t);
    if(j<2){
     // Split each strip into triangles, omitting the zero-width faces at its ends.
     Vector2 left=prev+cross*width,right=prev-cross*width;
     Vector2 nextLeft=p+cross*w,nextRight=p-cross*w;
     Color silk=Alpha(j==0?dawnPearl:foilSky,a*(.52f-.29f*t));
     if(i>1)canvas.DrawColoredPolygon([left,right,nextLeft],silk);
     if(i<12)canvas.DrawColoredPolygon([nextLeft,right,nextRight],silk);
     canvas.DrawLine(left,nextLeft,Alpha(dawnPearl,a*(1-.65f*t)),1.38f,true);
    }else{
     Color vane=linked?dawnGold:dawnPearl;
     canvas.DrawLine(prev,p,Alpha(vane,a*.8f*Pulse(t-.04f)),1.12f,true);
     if(i is 6 or 8 or 10){
      Vector2 spur=prev+cross*(j==2?-1:1)*(13-i*.6f);
      canvas.DrawColoredPolygon([prev,spur,p],Alpha(vane,a*.62f));
     }
    }
    prev=p;
    width=w;
   }
  }
 }
}
