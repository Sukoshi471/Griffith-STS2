namespace WhiteHawk;
public sealed partial class Motion {
 readonly Vector2[] clawHits=new Vector2[3];
 readonly bool[] clawBlocks=new bool[3];
 readonly int[] clawForms=new int[3];
 // Use the actual painted guard and select a thrust whose vertical reach
 // permits a grounded step. The downward sweep belongs between hits only.
 public static int ClawPose(float y,int beat){
  float h=y+HitLevel(beat);
  int first=beat switch{0=>4,1=>3,_=>2};
  if(h-RapierTip(first).Y is >=-106 and <=8)return first;
  if(h> -101)return 12;
  if(h> -126)return 9;
  if(h> -143)return 2;
  if(h> -248)return 4;
  if(h> -310)return 1;
  return 16;
 }
 public static Vector2 ClawFoot(Vector2 p,int beat){
  var off=RapierTip(ClawPose(p.Y,beat));
  return V(p.X-off.X,Math.Clamp(p.Y+HitLevel(beat)-off.Y,-106,8));
 }
 void FoilWake(Vector2 foot,float amount,bool linked){
  if(amount<=0)return;
  for(int j=0;j<5;j++){
   var p=foot+V(22-17*(j%3),-66-j*27);
   canvas.DrawLine(p-V((49+j*11)*amount,3*j),p,Alpha(j==2?Colors.White:linked?gilt:ice,.43f*amount),j==2?2.4f:1.2f,true);
  }
 }
}
