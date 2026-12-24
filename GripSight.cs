namespace WhiteHawk;

public sealed partial class Motion {
 // Only the flank nearest the player carries information. All coordinates
 // are relative to the target centre, before mirroring for a left-hand foe.
 static readonly Color gripShade=new("170f19"),gripIron=new("bcc2d4"),
  gripRust=new("ff7755"),gripGold=new("ffcd7e");
 public static Vector2 GripFlight(float u,float age){
  float t=Math.Clamp(u,0,1),loose=1-Ease(age/.155f);
  return V(-205+130*t-19*loose,-14+13*t-(55+8*loose)*4*t*(1-t));
 }
 public static int GripMarks(int cuts)=>cuts is >=1 and <=12?cuts:0;
 public static Vector2 GripMark(int cuts,int index,float age){
  int count=GripMarks(cuts);
  if(index<0||index>=count)return Vector2.Zero;
  int row=index/6,n=Math.Min(6,count-6*row),col=index%6;
  float x=col*12+(col/2)*4;
  float width=(n-1)*12+((n-1)/2)*4;
  return V(-124+x-width*.5f-18*(1-Ease(age/.137f)),count>6?row*24-12:0);
 }
 void GripLine(Vector2 p,Vector2 q,Color tint,float a,float width){
  canvas.DrawLine(p,q,Alpha(gripShade,.93f*a),width+3,true);
  canvas.DrawLine(p,q,Alpha(tint,a),width,true);
 }
 // A compact counter replaces rather than truncates oversized rows. The
 // masks use top, upper right, lower right, bottom, lower left, upper left,
 // middle, in that order. No string, font lookup or per-frame arrays.
 static readonly byte[] gripDigits=[63,6,91,79,102,109,125,7,127,111];
 static readonly Vector2[] gripCorners=[new(-4,-8),new(4,-8),new(4,0),
  new(4,8),new(-4,8),new(-4,0),new(-4,-8)];
 void GripCounter(Vector2 anchor,int cuts,float facing,float a){
  var tint=cuts==0?gripIron:gripRust;
  GripNumber(anchor-V(100*facing,0),cuts,facing,a,tint);
 }
 void GripNumber(Vector2 p,int cuts,float facing,float a,Color tint,bool plus=false,float scale=1){
  // Mirror the location but never the order or orientation of digits.
  if(facing<0)for(int rest=cuts/10;rest>0;rest/=10)p.X+=14*scale;
  do{
   int mask=gripDigits[cuts%10];
   for(int j=0;j<7;j++){
    if((mask&(1<<j))==0)continue;
    var start=p+gripCorners[j==6?5:j]*scale;
    var end=p+gripCorners[j==6?2:j+1]*scale;
    GripLine(start,end,tint,a,2*scale);
   }
   cuts/=10;
   p.X-=14*scale;
  }while(cuts>0);
  if(plus){
   GripLine(p-V(4,0),p+V(4,0),tint,a,2);
   GripLine(p-V(0,4),p+V(0,4),tint,a,2);
  }
 }
 void GripSight(int key,Vector2 aim,float age,float alpha,int cuts){
  if(key is not (14 or 58)||!aim.IsFinite()||!float.IsFinite(age)||!float.IsFinite(alpha))return;
  float a=Math.Clamp(alpha,0,1);
  if(a<.003f)return;
  age=Math.Max(0,age);
  float facing=aim.X<0?-1:1;
  Vector2 Map(Vector2 offset)=>aim+V(offset.X*facing,offset.Y);
  float lockIn=Ease(age/.155f);
  if(key==14){
   // A shallow steel hook traces the descending part of Zodd's throw.
   // It ends at the reticle instead of walking through the target.
   for(int i=0;i<12;i++){
    float start=i/12f;
    var p=Map(GripFlight(start,age));
    var q=Map(GripFlight(start+.055f,age));
    GripLine(p,q,gripGold,a*(.34f+.46f*start),1.8f);
   }
   float phase=age*1.26f;
   float glide=phase-MathF.Floor(phase);
   var tip=Map(GripFlight(glide,age));
   var d=(Map(GripFlight(Math.Min(1,glide+.025f),age))-Map(GripFlight(Math.Max(0,glide-.025f),age))).Normalized();
   var basePoint=tip-d*18;
   var hook=basePoint+V(0,7);
   float shine=a*Pulse(glide);
   GripLine(basePoint,tip,dawnPearl,shine,3);
   GripLine(basePoint,hook,gripGold,shine,2);
   var socket=Map(GripFlight(1,age));
   float angle=facing>0?Mathf.Pi:0;
   canvas.DrawArc(socket,13,angle-1.54f,angle+1.54f,15,Alpha(gripShade,a),6,true);
   canvas.DrawArc(socket,13,angle-1.54f,angle+1.54f,15,Alpha(gripGold,a),2,true);
   var nose=socket+V(8*facing,0);
   for(int side=-1;side<=1;side+=2)
    GripLine(nose,socket+V(-3*facing,side*(8+6*(1-lockIn))),dawnPearl,a,2.4f);
   return;
  }
  cuts=Math.Max(0,cuts);
  int count=GripMarks(cuts);
  float approach=-71-18*(1-lockIn);
  var edge=Map(V(approach,0));
  for(int side=-1;side<=1;side+=2){
   var end=edge+V(-11*facing,side*16);
   var near=edge+V(0,side*(cuts==0?8:0));
   GripLine(near,end,cuts==0?gripIron:gripRust,a,2.6f);
  }
  if(count==0){
   GripCounter(aim,cuts,facing,a);
   return;
  }
  // Keep the total clear of both rows, also when the target is on the left.
  var label=Map(V(-94,count>6?-41:-30));
  GripNumber(label+V(cuts>=10?7:0,0),cuts,1,a,dawnPearl);
  // Preserve pairs from the X payment. Only the odd last cut is earned
  // from a previous sortie and gets the different metal.
  for(int i=0;i<count;i++){
   var p=Map(GripMark(cuts,i,age));
   bool bonus=i==count-1&&(count&1)==1;
   float lift=Pulse((age-i*.014f)/.125f);
   var u=V(3.5f*facing,-7.5f-lift*2);
   GripLine(p-u,p+u,bonus?gripGold:gripRust,a,3.2f);
   canvas.DrawLine(p,p+u,Alpha(dawnPearl,a*.93f),1.25f,true);
  }
 }
}
