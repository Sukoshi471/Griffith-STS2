namespace WhiteHawk;
public sealed partial class Motion {
 // Continue the physical front from the last pre-hit frame. Never draw a
 // second blade for either a ground upheaval or a pressure front.
 public static Vector2 BeastPin(Vector2 aim,int move,bool guard){
  if(move==1)return V(aim.X+(guard?72:24),-21);
  return aim+V(guard?67:13,-18);
 }
 void BeastContact(Vector2 aim,int move,float t,bool guard){
  var pin=BeastPin(aim,move,guard);
  float a=1-Ease((t-.18f)/.82f);
  if(move==1){
   var clay=new Color("915642");var chalk=new Color("f4c085");
   for(int k=0;k<5;k++){
    float q=Math.Clamp(t*1.28f-k*.069f,0,1);
    float spread=guard?23:44;
    var basePin=pin+V(k*17-27,6-Math.Abs(k-2)*4);
    var root=basePin+V((guard?1:-1)*spread*Ease(q),-4);
    var tip=root+V((guard?1:-1)*(14+6*k),-(24+21*(k*7%5))*(.68f+.38f*Pulse(q))*(1-.72f*q));
    var heel=root+V(guard?-21:21,-2);
    var bevel=tip+V(guard?-8:8,11);
    float life=a*(1-.53f*q);
    canvas.DrawColoredPolygon([root,tip,heel],Alpha(ironBlack,life));
    canvas.DrawColoredPolygon([heel,tip,bevel],Alpha(clay,life));
    canvas.DrawLine(heel,tip,Alpha(chalk,life),2.3f,true);
    var stone=tip+V((guard?1:-1)*(16+7*k)*q,-(14+9*k)*Pulse(q));
    canvas.DrawColoredPolygon([stone,stone+V(10,-5),stone+V(6,6)],Alpha(chalk,a*(1-q)));
   }
   return;
  }
  // Turn the leading edge back along the shield or fold it across the
  // shoulder. Its two ends drift at different speeds.
  var smoke=new Color("d6906a");
  for(int side=-1;side<=1;side+=2){
   var prev=pin;var rear=pin;
   for(int j=1;j<=12;j++){
    float k=j/12f;
    float ride=Ease(t)*k;
    var p=pin+V((guard?86:-59)*ride+56*k*k,(side==1?105:-82)*k+side*41*ride);
    var edge=p+V(18*(1-k)*(.76f+.24f*side),-side*8*k);
    float opacity=a*(1-.88f*k);
    if(j==1)canvas.DrawColoredPolygon([prev,p,edge],Alpha(smoke,.72f*opacity));
    else canvas.DrawColoredPolygon([prev,p,edge,rear],Alpha(smoke,.72f*opacity));
    if(j!=9)canvas.DrawLine(prev,p,Alpha(hotSpine,opacity),3.4f,true);
    if(j is 5 or 8 or 11){
     var strip=edge+V((66+5*j)*(.42f+.58f*t),-side*(14+11*t));
     canvas.DrawColoredPolygon([prev,p,strip],Alpha(smoke,.65f*opacity));
    }
    prev=p;rear=edge;
   }
  }
 }
 // Measured in the 380-unit crop. 67 braces against the ground. 68
 // opens the jaw 46 units left and 331 units above the feet.
 void BeastAdvance(Vector2 foot,float phase){
  if(main.Id==0||!main.HasAim||!enemyAccepting||enemyCount>0)return;
  float end=BossContact(3,main.Id);
  float u=(phase-(main.Id==1?.23f:.29f))/(end-(main.Id==1?.23f:.29f));
  if(u<=0||u>=1)return;
  if(main.Id==1){
   var heel=foot+V(-134,-16);
   var mark=V(main.Aim.X+76,heel.Y-5);
   if(heel.X-mark.X<45)return;
   float stride=u*(1.42f-.42f*u);
   var earth=new Color("503932");var chalk=new Color("d4ad81");
   for(int i=0;i<21;i++){
    float q=i/21f;
    float t=(stride-q)*3.54f;
    if(t<0||t>=1)continue;
    float lift=Pulse(MathF.Sqrt(t));
    var basePin=heel.Lerp(mark,q)+V(0,6*(i%3)-9);
    float width=Math.Min((heel.X-mark.X)/19,46);
    var outcrop=basePin+V(-width,-(14+i*5%3*13)*lift);
    var crumb=basePin+V(-width*.41f,-(29+i*17%46)*lift);
    float a=lift*(1-.48f*Ease((stride-.88f)/.12f));
    canvas.DrawColoredPolygon([basePin+V(9,0),basePin+V(-width,3),outcrop],Alpha(ironBlack,a));
    canvas.DrawColoredPolygon([basePin,outcrop,outcrop+V(-6,-4)],Alpha(earth,a));
    canvas.DrawLine(outcrop,basePin,Alpha(chalk,a*.74f),1.9f,true);
    if(i%3!=1)canvas.DrawColoredPolygon([crumb,crumb+V(7,4),crumb+V(11,-2)],Alpha(chalk,a*.85f));
   }
   return;
  }
  var jaw=foot+V(-46,-331);
  var dest=main.Aim+V(69,-18);
  var d=(dest-jaw).Normalized();
  if(d.X>-.4f)return;
  var up=d.Orthogonal();
  var air=new Color("da8558");
  for(int j=0;j<2;j++){
   float v=u-j*.149f;
   if(v<=0)continue;
   var nose=jaw.Lerp(dest,v*(1.18f-.18f*v));
   float pressure=Ease(v*8)*(1-Ease((u-.8f)*5))*(j==0?.95f:.56f);
   float size=22+v*(j==0?113:75);
   // The front is bowed toward the receiver. The wake is wider on
   // the underside, with two sheared strips pulled off toward the jaw.
   Vector2 Fold(float k)=>nose+up*(size*k)-d*(size*.43f*k*k);
   var prev=Fold(-1);var back=prev;
   for(int i=1;i<=22;i++){
    float k=i/11f-1;
    var tip=Fold(k);
    var lip=tip-d*((1-k*k)*(16+4*MathF.Sin(9*k+5*v)));
    float a=(1-.72f*k*k)*pressure;
    if(i==1)canvas.DrawColoredPolygon([prev,tip,lip],Alpha(air,.43f*a));
    else if(i==22)canvas.DrawColoredPolygon([prev,tip,back],Alpha(air,.43f*a));
    else canvas.DrawColoredPolygon([prev,tip,lip,back],Alpha(air,.43f*a));
    if(i is not (4 or 17 or 18))canvas.DrawLine(prev,tip,Alpha(hotSpine,a),j==0?2.6f:1.5f,true);
    if(i is 3 or 15 or 19){
     var tail=lip.Lerp(jaw,.26f+.045f*(i%3));
     canvas.DrawColoredPolygon([tip,prev,tail],Alpha(air,a*.67f));
    }
    prev=tip;back=lip;
   }
  }
 }
}
