namespace WhiteHawk;

public sealed partial class Motion {
 static readonly Vector2 tombOrigin=new(100,-250);
 static readonly Color tombInk=new("161321"),tombWall=new("483d48"),tombMist=new("9aafd0"),
  tombRose=new("e34e2c"),tombAmber=new("ffb446"),tombWhite=new("fff1bc");
 public static float TombOpacity(float age)=>age<=0||age>=.8f?0:Ease(age/.055f)*(1-Ease((age-.58f)/.22f));
 public static float TombSplit(int branch,float age)=>branch==2?27*Ease((age-.172f)/.224f):0;
 public static Vector2 TombSpiral(float t){
  t=Math.Clamp(t,0,1);
  float radius=30*(1-Ease((t-.58f)/.42f));
  return tombOrigin+V(radius*MathF.Cos(t*4*Mathf.Pi),29-69*t+5*MathF.Sin(t*4*Mathf.Pi));
 }
 public static Vector2 TombWing(float age){
  float f=Ease((age-.205f)/.485f);
  return tombOrigin+V(-9+24*f,13-46*f-9*Pulse(f));
 }
 void TombInk(int branch,float age){
  if(branch is <0 or >2||!float.IsFinite(age))return;
  float a=TombOpacity(age);
  if(a<.002f)return;
  float rise=Ease(age/.145f);
  float split=TombSplit(branch,age);
  float heat=branch==1?Ease((age-.12f)/.34f):0;
  var rim=Alpha(branch==0?tombMist:branch==1?tombAmber:tombWhite,a);
  var ink=Alpha(tombInk,a);
  var basePt=tombOrigin+V(0,32);
  // The helix passes behind the stone on alternate half turns.
  void Coil(bool front){
   if(branch!=1)return;
   float head=Math.Clamp((age-.055f)/.486f,0,1);
   if(head<=0)return;
   for(int j=1;j<=40;j++){
    float t=j/40f;
    float trail=head-t;
    if(trail<0||trail>.57f||((j-1)/10%2==0)!=front)continue;
    var l=TombSpiral(t-.025f);var r=TombSpiral(t);
    float bright=a*(1-trail/.57f);
    canvas.DrawLine(l,r,Alpha(tombRose,bright*.74f),7,true);
    canvas.DrawLine(l,r,Alpha(tombWhite,bright),2.4f,true);
   }
   if(front&&MathF.Sin(4*Mathf.Pi*head)>=-.001f){
    var tip=TombSpiral(head);
    canvas.DrawCircle(tip,6,Alpha(tombAmber,.54f*a));
    canvas.DrawCircle(tip,2.6f,Alpha(tombWhite,a));
   }
  }
  Coil(false);
  // Jagged interlocking slabs echo the arched gate of the burning fortress.
  for(int side=-1;side<=1;side+=2){
   float tilt=side*split*.008f;
   Vector2 Stone(float x,float y)=>basePt+V(side*x, -y*rise).Rotated(tilt)+V(side*split*.61f,0);
   var lip=Stone(21,0);
   var ledge=Stone(21,43);
   var crown=Stone(0,63);
   var a1=Stone(15,55);var a2=Stone(8,59);
   var seam=Stone(0,0);
   var fault1=Stone(-side*4,21);
   var fault2=Stone(side*4,28);
   var fault3=Stone(-side*3,42);
   canvas.DrawColoredPolygon([seam,lip,ledge,a1,a2,crown,fault3,fault2,fault1],Alpha(side<0?tombInk:tombWall,a));
   canvas.DrawPolyline([lip,ledge,a1,a2,crown],rim,2,true);
   canvas.DrawPolyline([Stone(12,1),Stone(12,27),Stone(8,34),Stone(0,38)],ink,5,true);
   canvas.DrawPolyline([Stone(12,1),Stone(12,27),Stone(8,34),Stone(0,38)],rim,1.2f,true);
   for(int j=0;j<3;j++){
    var q=Stone(16,9+j*12);
    canvas.DrawLine(q-V(3,0),q+V(3,0),Alpha(tombMist,a*.5f),1,true);
   }
   if(branch==2&&split>.01f){
    canvas.DrawPolyline([seam,fault1,fault2,fault3,crown],Alpha(tombAmber,a*(1-split/37)),2,true);
   }
   canvas.DrawLine(seam,Stone(27,0),ink,6,true);
   canvas.DrawLine(seam,Stone(27,0),rim,1.4f,true);
  }
  if(branch==0){
   // Inert ash sinks. There is no flame, reward glint or chasing falcon.
   for(int j=0;j<12;j++){
    float t=(age-j*.021f)/.53f;
    if(t<=0||t>=1)continue;
    var q=tombOrigin+V((j%2==0?1:-1)*(6+j*2+9*t)+3*MathF.Sin(t*8+j),-22+56*t*t);
    var d=Vector2.Right.Rotated(j*2+t*6)*3;
    canvas.DrawLine(q-d,q+d,Alpha(tombMist,a*Pulse(t)),1.8f,true);
   }
  }else if(branch==1){
   Coil(true);
   if(heat>.02f)FireTongue(tombOrigin+V(0,21),34*heat,a,age,tombRose);
   var peak=TombSpiral(1);
   DawnGlint(peak,a*Pulse((age-.494f)/.283f),21);
  }else{
   float show=Ease((age-.184f)/.103f);
   if(show<=.01f)return;
   var p=TombWing(age);
   float beat=Pulse((age-.213f)/.287f)-.57f*Pulse((age-.5f)/.279f);
   float alpha=show*a;
   for(int s=-1;s<=1;s+=2){
    Vector2 F(float x,float y)=>p+V(s*x*show,y);
    var tip=F(36+5*beat,-4-15*beat);
    var elbow=F(15,-10-5*beat);
    var shoulder=F(2,-4);
    var heel=F(12,7);
    canvas.DrawColoredPolygon([shoulder,elbow,tip,heel,F(2,4)],Alpha(tombInk,alpha));
    canvas.DrawPolyline([shoulder,elbow,tip],Alpha(tombWhite,alpha),2,true);
    for(int j=0;j<3;j++){
     var end=tip.Lerp(heel,.27f*j)+V(0,5+j);
     canvas.DrawLine(heel,end,Alpha(tombInk,alpha),3.4f,true);
    }
   }
   canvas.DrawColoredPolygon([p+V(-5,-5),p+V(1,-13),p+V(9,-8),p+V(4,-7),p+V(0,14)],Alpha(tombInk,alpha));
   canvas.DrawLine(p+V(1,-13),p+V(9,-8),Alpha(tombWhite,alpha),1.5f,true);
  }
 }
}
