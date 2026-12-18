namespace WhiteHawk;

public sealed partial class Motion {
 // A pair of loose hems. Limit the wake even on a retreat across the whole room.
 public static Vector2 FoilThread(Vector2 from,Vector2 foot,float u,int strand,float along){
  u=Math.Clamp(u,0,1);
  float s=Math.Clamp(along,0,1),k=strand==0?0:1;
  Vector2 lag=(from-foot).LimitLength(158);
  float wave=MathF.Sin(6.8f*s-7*u+1.7f*k);
  return foot+V(-49-12*k,-147+28*k)+lag*s+
   V(24*s*u,(wave*(10+4*k)-16)*Pulse(s)+s*u*(24+11*k));
 }

 public static Vector2 FoilFragment(Vector2 from,Vector2 foot,float u,int index){
  int n=Math.Abs(index%5);
  u=Math.Clamp(u,0,1);
  float t=Math.Clamp((u-.065f*n)/(1-.065f*n),0,1);
  Vector2 wind=(foot-from).LimitLength(174);
  return from+V(-48-9*n,-151+11*n)+wind*(.11f*n)+
   V((17-14*n)*t+12*MathF.Sin(5*t+n)*t,(42+7*n)*t*t-(24+5*n)*Pulse(t));
 }

 void FoilReturn(Vector2 from,Vector2 foot,float u,bool linked){
  if(!(u>0&&u<1)||!from.IsFinite()||!foot.IsFinite())return;
  float a=Ease(u/.18f)*(1-Ease((u-.57f)/.43f));
  Color light=linked?foilSun:foilSky;
  for(int j=0;j<2;j++){
   Vector2 prev=FoilThread(from,foot,u,j,0);
   for(int i=1;i<=14;i++){
    float s=i/14f,f=Pulse((i-.5f)/14);
    Vector2 p=FoilThread(from,foot,u,j,s);
    canvas.DrawLine(prev,p,Alpha(j==0?foilIvory:light,(.54f-.14f*j)*a*f),.7f+.74f*f,true);
    prev=p;
   }
  }
  for(int i=0;i<(linked?5:3);i++){
   float t=(u-.065f*i)/(1-.065f*i);
   if(t<=0)continue;
   Vector2 p=FoilFragment(from,foot,u,i);
   Vector2 vein=V(7-i*.62f,0).Rotated(i*1.42f+t*(i%2==0?2.9f:-2));
   Vector2 edge=vein.Orthogonal()*(.19f+.22f*MathF.Abs(MathF.Cos(6*t+i)));
   float b=.83f*Pulse(t);
   canvas.DrawColoredPolygon([p-vein,p+edge,p+vein,p-edge*.58f],Alpha(foilSky,b));
   canvas.DrawLine(p-vein*1.28f,p+vein,Alpha(foilIvory,b),1,true);
   canvas.DrawLine(p-vein*.32f,p+edge,Alpha(light,b),1,true);
  }
 }
}
