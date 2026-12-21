namespace WhiteHawk;

public sealed partial class Motion {
 // Drop only the loose edge into a skid when a low blow reaches the floor.
 // The wrist, weapon and registered hit remain at their measured positions.
 public static Vector2 ClawFloorTip(Vector2 p,float width){
  float limit=-width-3;
  if(p.Y<=limit-7)return p;
  float capped=limit-49/(p.Y-limit+14);
  return V(p.X-(p.Y-capped)*.45f,capped);
 }
 // Exact blocks stop on the near side. A broken guard separates at the
 // actual strike and its two lips drift apart along the pressure axis.
 public static Vector2 ClawParryPoint(Vector2 at,Vector2 steel,int side,float u,float age,bool broken){
  float t=Ease(age/.16f);
  float distance=(broken?25:19)*u+6+(broken?22*t:0);
  float back=(broken?12:7)*u*u+(broken?5:14)*t;
  return ClawFloorTip(at+steel.Orthogonal()*(side*distance)-steel*back,4);
 }
 void ClawParry(Vector2 at,Vector2 steel,float age,bool broken){
  float a=1-Ease(age/(broken?.184f:.124f));
  if(a<.005f)return;
  for(int s=-1;s<=1;s+=2){
   Vector2 Point(float u)=>ClawParryPoint(at,steel,s,u,age,broken);
   var inner=Point(0);var lip=Point(.58f);var end=Point(1);
   var n=steel*(s>0?3.8f:2.6f)*a;
   canvas.DrawColoredPolygon([inner,lip+n,lip-n],Alpha(midnight,a*.8f));
   canvas.DrawColoredPolygon([lip+n,end,lip-n],Alpha(midnight,a*.8f));
   canvas.DrawPolyline([inner,lip,end],Alpha(foilSky,.96f*a),2,true);
   if(clawBare)continue;
   ClawBrush(inner,lip,4*a,Alpha(foilIvory,a));
   if(!broken)continue;
   float u=Ease(age/.17f);
   var splinter=ClawFloorTip(lip-steel*(9+17*u)+V(0,8*u*u),7);
   var dir=(lip-inner).Normalized().Rotated(s*u*1.3f);
   canvas.DrawColoredPolygon([splinter-dir*7,splinter+dir*6,splinter+dir.Orthogonal()*3],Alpha(foilIvory,a*.87f));
  }
 }
 void ClawFinish(int i,Vector2 at,float age){
  var kind=clawSurface[i];
  var d=clawStroke[i];
  var n=d.Orthogonal();
  if(kind==ClawSurface.Miss||age<0||age>=.21f)return;
  bool plate=kind is ClawSurface.Guard or ClawSurface.Break;
  if(plate){
   var steel=d;
   if(Silver)steel=ClawReachAxis(clawHits[i],i);
   ClawParry(at,steel,age,kind==ClawSurface.Break);
  }
  if(clawDamage[i].lost<=0)return;
  if(Silver&&!plate)SilverPuncture(at,ClawReachAxis(clawHits[i],i),age,i==2);
  float f=1-Ease(age/(i==2?.176f:.128f));
  float core=1-Ease(age/(i==2?.066f:.048f));
  if(f<.002f)return;
  var ink=form==1?riftNight:clawBlack;
  var hue=form==1?riftBlood:i==2||form==2?foilSun:foilSky;
  float reach=i switch{0=>29,1=>22,_=>25};
  var p=ClawFloorTip(at-d*(reach*(.81f+.35f*f)),14*f);
  var q=ClawFloorTip(at+d*(reach*(1.13f-.26f*f)),14*f);
  if(!clawBare){
   // An ink rim tears open in the direction the tip actually moved.
   ClawBrush(p-n*1.5f,q+n,12*f,Alpha(ink,.93f*f));
   ClawBrush(p,q,(i==2?7:5)*f,Alpha(hue,.95f*f));
   if(i==1)ClawBrush(p+n*5,at+n*2,2*f,Alpha(foilIvory,.76f*f));
  }
  if(core>.002f){
   canvas.DrawLine(ClawFloorTip(at-d*16,2.5f),ClawFloorTip(at+d*12,2.5f),Alpha(ink,core),4.5f,true);
   canvas.DrawLine(ClawFloorTip(at-d*15,2),ClawFloorTip(at+d*11,2),Alpha(foilIvory,core),2.15f,true);
  }
 }
}
