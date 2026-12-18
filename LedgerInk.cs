namespace WhiteHawk;

public sealed partial class Motion {
 // The upper offering cue opens the book. Only pages confirmed by the draw
 // command descend here. A separate clasp can close even if no card fit.
 public static int LedgerPages(int draws)=>Math.Clamp(draws,0,10);
 public static float LedgerFlight(int draws,int index,float age){
  int n=LedgerPages(draws);
  if(index<0||index>=n||!float.IsFinite(age))return -1;
  float delay=index*Math.Min(.091f,.268f/Math.Max(1,n-1));
  return (age-delay)/.45f;
 }
 public static Vector2 LedgerPagePoint(int draws,int index,float phase){
  float t=Math.Clamp(phase,0,1);
  float spread=LedgerPages(draws)>1?((index%3)-1)*5:0;
  return V(-82,-78)+V(-5+18*Ease(t)+spread*Pulse(t),-15+34*t-6*Pulse(t*1.42f));
 }
 public static float LedgerCatch(float age)=>Ease((age-.084f)/.15f)*(1-Ease((age-.49f)/.23f));
 void LedgerInk(int draws,bool corkus,float age){
  if(!(age>=0&&age<.72f))return;
  int n=LedgerPages(draws);
  for(int i=n-1;i>=0;i--){
   float t=LedgerFlight(n,i,age);
   if(t<=0||t>=1)continue;
   float a=Ease(t/.14f)*(1-Ease((t-.71f)/.29f));
   if(a<.005f)continue;
   var p=LedgerPagePoint(n,i,t);
   float turn=-.45f+.74f*Ease(t)+.12f*MathF.Sin(i*2.4f+5*t);
   var across=Vector2.Right.Rotated(turn);
   var down=V(-across.Y,across.X);
   // Bound the curled edge to the sheet. The lettering and illuminated
   // capital turn with the paper, while the crease catches light last.
   float curl=2.3f+3.4f*Pulse(t);
   var x=across*9;
   var y=down*11;
   var top=p-y;
   var lip=top+x-across*curl;
   var corner=top+x+down*curl;
   var baseL=p-x+y;
   var baseR=p+x+y;
   var deep=Alpha(offerCoal,a);
   canvas.DrawColoredPolygon([top-x,lip,corner,baseR,baseL],Alpha(trapPaper,a));
   canvas.DrawPolyline([top-x,lip,corner,baseR,baseL,top-x],deep,1.65f,true);
   canvas.DrawColoredPolygon([lip,corner,lip+down*curl],Alpha(trapGold,a));
   var seal=p-across*4-down*4;
   canvas.DrawCircle(seal,2.8f,Alpha(trapRust,a));
   canvas.DrawCircle(seal,1.25f,Alpha(dawnGold,a));
   for(int j=0;j<3;j++){
    var line=p+down*(1+j*2.7f);
    canvas.DrawLine(line-across*6,line+across*(j==2?2:6),deep,1.2f,true);
   }
   if(t>.33f){
    var wake=top-x+down*4;
    canvas.DrawLine(wake,wake-down*(9*Pulse(t)),Alpha(trapGold,.87f*a),1.5f,true);
   }
  }
  if(!corkus)return;
  float catchLight=LedgerCatch(age);
  float a1=Ease(age/.074f)*(1-Ease((age-.47f)/.25f));
  if(a1<.004f)return;
  float slide=Ease((age-.066f)/.184f);
  // Keep this lane free even when a later action has a separate clock.
  var socket=V(-82,-78)+V(-22,-1);
  var blade=V(-.42f,-.908f);
  var normal=blade.Orthogonal();
  var cap=socket-blade*19;
  var guard=socket+blade*(13-11*slide);
  var gold=Alpha(OldGold,a1);
  // A wrapped hilt slides into a brass throat. No slash or energy icon:
  // this reports participation independently of any energy reward.
  canvas.DrawLine(cap,socket,Alpha(offerCoal,a1),8,true);
  canvas.DrawLine(cap+normal*3,socket+normal*3,gold,1.5f,true);
  canvas.DrawLine(cap-normal*3,socket-normal*3,gold,1.5f,true);
  canvas.DrawLine(socket,guard,Alpha(trapBlue,a1),4,true);
  canvas.DrawLine(guard,guard+blade*9,Alpha(offerCoal,a1),5,true);
  canvas.DrawCircle(guard+blade*10,2.8f,gold);
  canvas.DrawLine(socket-normal*5,socket+normal*5,gold,3,true);
  canvas.DrawLine(guard-normal*9,guard+normal*9,Alpha(trapPaper,a1),2.7f,true);
  if(catchLight>.01f){
   var hinge=socket+normal*5;
   var lever=hinge-normal.Rotated((1-slide)*1.56f)*10;
   canvas.DrawLine(hinge,lever,Alpha(dawnGold,catchLight),3,true);
   canvas.DrawCircle(hinge,2.1f,Alpha(dawnPearl,catchLight));
   DawnGlint(hinge,Math.Max(0,Pulse((age-.239f)/.165f))*.81f,14);
  }
 }
}
