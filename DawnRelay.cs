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
  Vector2 normal=span.Orthogonal()/length;
  if(normal.Y>0)normal=-normal;
  float lift=Ease(age/.165f);
  float bow=index==1?-.84f+.56f*t+.48f*lift:.69f+.44f*lift-.32f*t;
  return source+span*t+normal*(4*t*(1-t)*bow*Math.Min(74,length*.22f));
 }

 void DawnRelay(Vector2 source,Vector2 target,int index,float age,bool metal){
  float a=DawnRelayOpacity(age);
  if(index is not (1 or 2)||a<.002f||!source.IsFinite()||!target.IsFinite())return;
  float length=source.DistanceTo(target);
  if(length<9)return;
  Color rim=metal?foilSky:dawnGold;
  float tail=.77f*(1-a),scale=Math.Min(1,length/126);
  Vector2 Point(float t)=>DawnRelayPoint(source,target,index,age,t);
  Vector2 prev=Point(tail);
  for(int i=1;i<=18;i++){
   float s=i/18f,power=Pulse((i-.5f)/18);
   Vector2 next=Point(tail+(1-tail)*s);
   canvas.DrawLine(prev,next,Alpha(rim,a*power*.49f),1+power*(index==1?3:4),true);
   canvas.DrawLine(prev,next,Alpha(dawnPearl,a*(.52f+.43f*power)),1.25f,true);
   prev=next;
  }
  // The vanes separate from the spine in sequence; keep the strike point clear.
  for(int i=0;i<(index==1?5:7);i++){
   float s=.22f+.087f*i+.13f*(1-a);
   if(s<=tail)continue;
   Vector2 p=Point(s),along=(Point(s+.01f)-Point(s-.01f)).Normalized();
   Vector2 wing=along.Orthogonal();
   if(wing.Y>0)wing=-wing;
   if(index==1&&i%2==0)wing=-wing;
   float width=scale*(1+.43f*(1-a))*(1-i*.072f);
   Vector2 tip=p+width*(wing*(index==1?13:19)-along*(19+i));
   Vector2 knee=p+width*(wing*4-along*11);
   float opacity=a*Ease((s-tail)/.12f);
   canvas.DrawColoredPolygon([p,knee,tip],Alpha(rim,.65f*opacity));
   canvas.DrawLine(p,tip,Alpha(dawnPearl,.84f*opacity),1,true);
  }
 }
}
