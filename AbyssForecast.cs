namespace WhiteHawk;

public sealed partial class Motion {
 // Eight is a layout constraint only. Larger counts use the complete number.
 public static int AbyssBonusMarks(int extra)=>extra is >0 and <=8?extra:0;
 public static int AbyssBonusDigits(int extra)=>extra>8?extra:0;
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
 void AbyssForecast(Vector2 center,float facing,int energy,int extra,int total,float age,float alpha){
  if(!center.IsFinite()||!float.IsFinite(age)||!float.IsFinite(alpha)||alpha<.003f)return;
  float a=Math.Min(1,alpha);
  
  
  int paid=AbyssPaidMarks(energy),bonus=AbyssBonusMarks(extra);
  float inner=AbyssMark(false,0,age).Length();
  float outer=AbyssMark(true,0,age).Length();
  var red=new Color("ff534d");
  var gold=new Color("ffdb79");
  // A hollow, quiet double ring survives zero cost. It never implies a
  // free strike, including when the whole preview is fading out.
  canvas.DrawCircle(center,inner-2,Alpha(riftNight,.92f*a));
  canvas.DrawArc(center,inner,0,Mathf.Tau,36,Alpha(gripShade,.91f*a),5,true);
  canvas.DrawArc(center,inner,0,Mathf.Tau,36,Alpha(energy>0?gold:gripIron,.51f*a),1.6f,true);
  canvas.DrawArc(center,outer,0,Mathf.Tau,48,Alpha(gripShade,.92f*a),5,true);
  canvas.DrawArc(center,outer,0,Mathf.Tau,48,Alpha(red,(extra>0?.62f:.23f)*a),1.7f,true);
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
   }else if(extra<=8){
    canvas.DrawCircle(root,2.7f,Alpha(gripShade,.93f*a));
    canvas.DrawCircle(root,1.35f,Alpha(red,.37f*a));
   }
   if(j>=paid)continue;
   var mark=center+dir*inner;
   GripLine(mark-cross*4,mark+cross*4,gold,a,3.7f);
   canvas.DrawLine(mark-cross*2,mark+cross*2,Alpha(dawnPearl,a),1.5f,true);
  }
  int digits=AbyssBonusDigits(extra);
  var edgeNumber=center-V(facing*68,0);
  float spread=energy>8&&digits>0?13:0;
  if(energy>8)GripNumber(edgeNumber-V(0,spread),energy,facing,a,gold);
  if(digits>0)GripNumber(edgeNumber+V(facing<0?14:0,spread),digits,facing,a,red,true);
  Color x=energy>0?gold:gripIron;
  // The card's cost stays X. The reticle shows all planned strikes, including zero.
  int gaps=0;
  for(int rest=total/10;rest>0;rest/=10)gaps++;
  float scale=Math.Min(1f,30f/(8+14*gaps));
  GripNumber(center+V(7*gaps*scale,0),total,1,a,total==0?gripIron:dawnPearl,scale:scale);
  var edge=center+V(facing*62,0);
  for(int s=-1;s<=1;s+=2)
   GripLine(edge-V(facing*9,s*9),edge,extra>0?red:x,a*.81f,1.9f);
 }
}
