namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color FlankScarlet=new("cb4435"),FlankIvory=new("fff2c8"),RearSky=new("9ccee1"),RearShade=new("182636");
 // A real sortie always takes priority over a card cameo. Never borrow a
 // fighter from the reserve or call FieldActive recursively while drawing it.
 public static int SkirmishPartner(int mask,bool busy)=>busy?-1:(mask&1)!=0?0:(mask&128)!=0?7:-1;
 int AvailablePartner()=>SkirmishPartner(fieldMask,chase.Clip!=null||GutsPerforming||ZoddPerforming||reveals[0].Clip!=null);
 bool SkirmishPartnerActive(int id)=>id is 0 or 7&&raidKey==74&&RaidVisible&&dead<0&&form<3&&id==AvailablePartner();
 public static int SkirmishFrame(int id,bool changed,float wind,float age){
  if(id is not (0 or 7))return -1;
  if(age<0){
   if(id==0)return changed?wind<.28f?108:wind<.61f?109:wind<.9f?110:111:
     wind<.28f?18:wind<.61f?19:wind<.9f?20:21;
   return changed?wind<.33f?66:wind<.72f?67:63:wind<.29f?45:wind<.58f?60:61;
  }
  if(id==0)return changed?age<.048f?112:age<.132f?113:age<.23f?114:age<.33f?116:108:
    age<.048f?22:age<.132f?23:age<.23f?24:age<.33f?26:18;
  return changed?age<.09f?64:age<.19f?65:age<.31f?68:66:
    age<.059f?46:age<.142f?47:age<.31f?62:45;
 }
 // Opposed trails cross at the hit, not when the command reaches full windup.
 public static Vector2 SkirmishPin(Vector2 aim,int side,float wind,float age){
  var axis=V(.831f,.556f*side);
  if(age<0){
   float t=1-Ease(wind);
   return aim-axis*(21+321*t)+V(0,side*81*Pulse(t));
  }
  float pass=Ease(age/.216f);
  return aim+axis*(173*pass)+V(0,side*22*pass);
 }
 void SkirmishInk(int key,Vector2 aim,int beat,float wind,float age){
  float since=beat<0?-1:Math.Max(age,0);
  switch(key){
   case 6:FlankCross(aim,wind,since);break;
   case 33:HoldRear(aim,wind,since);break;
   case 74:BreakThrough(aim,wind,since);break;
  }
 }
 void FlankCross(Vector2 aim,float wind,float age){
  float fade=age<0?Ease(wind/.34f):1-Ease(age/.26f);
  if(fade<.008f)return;
  for(int side=-1;side<=1;side+=2){
   Color tint=side==1?FlankScarlet:FlankIvory;
   var point=SkirmishPin(aim,side,wind,age);
   var axis=V(.831f,side*.556f);
   var n=axis.Orthogonal();
   // Separate red and ivory cloak tails, split into two unequal streamers.
   for(int j=0;j<2;j++){
    var prev=point;
    for(int i=1;i<=9;i++){
     float f=i/9f;
     float wave=MathF.Sin(f*5.6f+wind*3.6f+Math.Max(0,age)*13);
     var next=point-axis*((194+j*53)*f)+n*(side*f*(wave*22+27*j));
     float width=(.08f+Pulse(f))*(j==0?14:5);
     canvas.DrawLine(prev,next,Alpha(RearShade,.79f*fade),width+3,true);
     canvas.DrawLine(prev,next,Alpha(tint,fade),width,true);
     prev=next;
    }
   }
   canvas.DrawLine(point-axis*78,point,Alpha(Colors.White,fade),2,true);
   if(age>=0)SignatureArc(aim,side*.59f,159,side==1?15:8,side*22,age/.18f,tint,fade);
  }
  if(age>=0)IronSparks(aim,age/.19f,FlankIvory,fade,11);
 }
 void HoldRear(Vector2 aim,float wind,float age){
  if(age<0){
   // A moonlit line of steel gathering behind the withdrawing column.
   for(int i=0;i<4;i++){
    float t=Ease((wind-.095f*i)/.67f);
    if(t<=0)continue;
    var head=aim+V(132+28*i,-40-14*i);
    var end=head+V(38,-78-8*i)*t;
    canvas.DrawLine(head,end,Alpha(RearShade,t),6,true);
    canvas.DrawLine(head,end,Alpha(RearSky,t),2,true);
   }
   return;
  }
  float fade=1-Ease((age-.28f)/.14f);
  SignatureArc(aim,.17f,180,17,-24,age/.162f,RearSky,fade);
  IronSparks(aim,age/.152f,FlankIvory,fade,9);
  // A single eight-plate guard closes from top and bottom as the hero returns.
  var pivot=aim.Lerp(V(117,-147),Ease(age/.26f));
  for(int j=0;j<8;j++){
   float delay=Math.Min(j,7-j)*.013f;
   float lockIn=Ease((age-.035f-delay)/.142f);
   if(lockIn<.015f)continue;
   float theta=(j-3.5f)*.257f;
   var dir=Vector2.Right.Rotated(theta);
   var tangent=dir.Orthogonal();
   var edge=pivot+dir*(138+49*(1-lockIn));
   var rear=edge-dir*(13+48*lockIn);
   float a=fade*lockIn;
   canvas.DrawColoredPolygon([rear-tangent*9,edge-tangent*17,edge+tangent*17,rear+tangent*9],Alpha(RearShade,.76f*a));
   canvas.DrawLine(edge-tangent*17,edge+tangent*17,Alpha(RearSky,a),5,true);
   canvas.DrawLine(rear,edge,Alpha(RearSky,.67f*a),2,true);
   canvas.DrawCircle(edge-dir*13,2.7f,Alpha(FlankIvory,a));
   if((j&1)==1){
    float t=(age-.206f-delay)/.14f;
    if(t<=-1||t>=1)continue;
    var tip=edge+V(1,-.35f)*(t<0?-t*122:t*56);
    var shaft=V(72,-25).Rotated(t>0?t*1.63f:0);
    canvas.DrawLine(tip,tip+shaft,Alpha(RearShade,a),5,true);
    canvas.DrawLine(tip,tip+shaft,Alpha(FlankIvory,a),1.6f,true);
    if(t>=0)IronSparks(edge,t,RearSky,a,4);
   }
  }
 }
 void BreakThrough(Vector2 aim,float wind,float age){
  int id=AvailablePartner();
  bool transformed=id==0?fieldArmor:id==7&&(knownForms&128)!=0;
  var hue=id==7?new Color("ff9062"):transformed?ArmorCinder:FlankScarlet;
  if(id>=0){
   var home=BandHome(id);
   float progress=age<0?Ease((wind-.08f)/.92f):1;
   float back=age<0?0:Ease((age-.146f)/.264f);
   float travel=progress*(1-back);
   var landing=aim+V(id==0?-139:-123,66);
   var foot=home.Lerp(landing,travel)-V(0,93*Pulse(progress)+45*Pulse(back));
   if(age>=0)foot.X+=43*Pulse(age/.198f);
   float height=Mathf.Lerp(id==0?248:225,id==0?272:287,travel);
   int frame=SkirmishFrame(id,transformed,wind,age);
   if(travel>.14f&&age<.059f)Draw(frame,foot-V(49,0),height,.17f*travel,false,id==7&&transformed);
   AllyPose(frame,foot,height,.91f+.09f*travel);
  }else if(age<0){
   // No free partner: show the weight and path of the second weapon alone.
   var tip=SkirmishPin(aim,1,wind,age);
   var axis=Vector2.Right.Rotated(.59f-.84f*(1-wind));
   var n=axis.Orthogonal();
   var guard=tip-axis*137;
   float a=Ease(wind/.35f);
   canvas.DrawColoredPolygon([tip,tip-axis*29+n*14,guard+n*12,guard-n*12,tip-axis*29-n*14],Alpha(RearShade,.89f*a));
   canvas.DrawLine(guard-n*12,tip-axis*29-n*14,Alpha(FlankIvory,a),3,true);
   canvas.DrawLine(guard,guard-axis*47,Alpha(hue,a),7,true);
  }
  if(age<0||age>=.225f)return;
  float t=age/.225f;
  SignatureArc(aim,.89f,197,26,-43,t,hue,1);
  SignatureArc(aim,-.26f,173,7,21,t,FlankIvory,1);
  SteelFragments(aim,V(.63f,.78f),t,FlankIvory,74,1);
  // Opening ranks part either side of one hit. No invented draw count:
  // the draw-versus-recover branch is resolved later by the card command.
  for(int side=-1;side<=1;side+=2){
   var gap=aim+V(141*Ease(t)*side,16+44*t);
   var shaft=Vector2.Right.Rotated(-1.46f+side*.68f*t);
   for(int j=0;j<3;j++){
    var start=gap+V(25*j*side,61+j*9);
    var end=start+shaft*(145-14*j);
    canvas.DrawLine(start,end,Alpha(RearShade,1-t),6,true);
    canvas.DrawLine(end-shaft*28,end,Alpha(FlankIvory,1-t),3,true);
   }
  }
 }
}
