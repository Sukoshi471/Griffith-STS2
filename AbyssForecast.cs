namespace WhiteHawk;

public sealed partial class Motion {
 // The inner corona is paid X. The eight outer sockets are the separate
 // exhaust allowance. Their slots do not rotate as the count changes.
 public static int AbyssBonusMarks(int extra)=>Math.Clamp(extra,0,8);
 public static int AbyssPaidMarks(int energy)=>energy is >0 and <=8?energy:0;
 public static Vector2 AbyssOffset(float facing,float age){
  float loose=1-Ease(age/.158f);
  return V((facing<0?1:-1)*(127+16*loose),-7-10*loose);
 }
 public static Vector2 AbyssMark(bool bonus,int index,float age){
  if(index<0||index>=8)return Vector2.Zero;
  float loose=1-Ease(age/.158f);
  float radius=bonus?37+7*loose:21+3*loose;
  return Vector2.Up.Rotated(index*(Mathf.Pi*.25f))*radius;
 }
 void AbyssForecast(Vector2 center,float facing,int energy,int extra,float age,float alpha){
  if(!center.IsFinite()||!float.IsFinite(age)||!float.IsFinite(alpha)||alpha<.003f)return;
  float a=Math.Min(1,alpha);
  
  
  int paid=AbyssPaidMarks(energy),bonus=AbyssBonusMarks(extra);
  float inner=AbyssMark(false,0,age).Length();
  float outer=AbyssMark(true,0,age).Length();
  float breathe=.5f+.5f*MathF.Sin(age*3.7f);
  var red=new Color("ff534d");
  var gold=new Color("ffdb79");
  // A hollow, quiet double ring survives zero cost. It never implies a
  // free strike, including when the whole preview is fading out.
  canvas.DrawCircle(center,inner-2,Alpha(riftNight,.92f*a));
  canvas.DrawArc(center,inner,0,Mathf.Tau,36,Alpha(gripShade,.91f*a),5,true);
  canvas.DrawArc(center,inner,0,Mathf.Tau,36,Alpha(energy>0?gold:gripIron,.51f*a),1.6f,true);
  canvas.DrawArc(center,outer,0,Mathf.Tau,48,Alpha(gripShade,.92f*a),5,true);
  canvas.DrawArc(center,outer,0,Mathf.Tau,48,Alpha(red,(bonus>0?.62f:.23f)*a),1.7f,true);
  for(int j=0;j<8;j++){
   var p=AbyssMark(true,j,age);
   var dir=p/outer;
   var cross=dir.Orthogonal();
   var root=center+p;
   if(j<bonus){
    // Outward thorns are deliberately distinct from the short gold bars.
    float glow=Pulse((age-j*.015f)/.22f);
    var tip=root+dir*(9+3*glow);
    GripLine(root-dir*3,tip,red,a,3.3f);
    canvas.DrawLine(root-cross*4,root+dir*4,Alpha(red,a),2,true);
    canvas.DrawLine(root+cross*4,root+dir*4,Alpha(red,a),2,true);
    canvas.DrawCircle(root,1.65f,Alpha(dawnPearl,a));
   }else{
    canvas.DrawCircle(root,2.7f,Alpha(gripShade,.93f*a));
    canvas.DrawCircle(root,1.35f,Alpha(red,.37f*a));
   }
   if(j>=paid)continue;
   var mark=center+dir*inner;
   GripLine(mark-cross*4,mark+cross*4,gold,a,3.7f);
   canvas.DrawLine(mark-cross*2,mark+cross*2,Alpha(dawnPearl,a),1.5f,true);
  }
  // Suppress the bars above eight rather than displaying a false cap.
  // The compact counter is outside the corona, on the player-facing edge.
  if(energy>8){
   // Reuse the grip counter's segment tables, keeping the X colour so
   // double-digit energy cannot be mistaken for additional exhausted cards.
   var digit=center-V(facing*68,0);
   if(facing<0)for(int n=energy/10;n>0;n/=10)digit.X+=14;
   for(int n=energy;n>0;n/=10){
    int bits=gripDigits[n%10];
    for(int j=0;j<7;j++){
     if((bits&(1<<j))==0)continue;
     GripLine(digit+gripCorners[j==6?5:j],digit+gripCorners[j==6?2:j+1],gold,a,2);
    }
    digit.X-=14;
   }
  }
  Color x=energy>0?gold:gripIron;
  float light=a*(energy>0?.81f+.19f*breathe:.46f);
  for(int s=-1;s<=1;s+=2){
   var d=V(5.5f*s,8);
   canvas.DrawLine(center-d,center+d,Alpha(x,light),2.6f,true);
  }
  var edge=center+V(facing*62,0);
  for(int s=-1;s<=1;s+=2)
   GripLine(edge-V(facing*9,s*9),edge,bonus>0?red:x,a*.81f,1.9f);
 }
}
