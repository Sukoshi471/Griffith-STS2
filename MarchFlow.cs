namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsMarch(int key)=>key is 16 or 18 or 21 or 36 or 39 or 65 or 72 or 85 or 88;
 public static bool MarchReady(int key,CrimsonEgg egg)=>egg!=null&&(key switch{
  36 or 39=>egg.Enhanced(key,0),88=>egg.Route!=Road.Hawk,_=>false
 });
 public static int MarchPose(int key,float wind,float age){
  if(age>=.42f)return 12;
  if(age>=.25f)return key is 39 or 65 or 85?17:11;
  if(age>=0)return key switch{16=>10,18=>14,21=>1,36=>9,39=>16,65=>15,72=>3,85=>13,_=>14};
  if(wind<.18f)return 9;
  if(wind<.44f)return key is 39 or 65?15:10;
  return key switch{16 or 36=>11,21 or 72=>1,18 or 85=>13,39 or 65=>17,_=>15};
 }
 public static Vector2 MarchStep(int key,float wind,float age){
  float back=key switch{39 or 65=>-27,72=>-19,21=>13,_=>-7};
  float step=key switch{39=>28,18=>32,65=>9,21=>37,72=>62,85=>-16,_=>0};
  float hold=1-Ease((age-.19f)/.31f);
  float x=Mathf.Lerp(back*wind,step,Ease(age/(key==72?.09f:.17f)));
  float lift=key switch{72=>19*Pulse(age/.23f),21=>7*Pulse(age/.32f),85 or 88=>13*Pulse(age/.48f),_=>0};
  return V(x*hold,-lift);
 }
 void MarchBody(int key,Vector2 origin,float wind,float age){
  var foot=origin+MarchStep(key,wind,age);
  if(Silver&&TalonLoaded)TalonFigure(MarchPose(key,wind,age),foot);
  else Draw(Clips.Heroes[form*3+(key is 18 or 36 or 39 or 65 or 85?1:2)].At(age<0?.48f*wind:.5f+.5f*Ease(age/.4f)),foot,310);
 }
 // Native powers can be blocked or adjusted. Start only on a positive change.
 readonly double[] marchAt=[-90,-90,-90,-90];
 int marchStars;
 double marchLast=-90;
 bool MarchMoving=>clock-marchLast<.68;
 public static void MarchReceipt(Creature actor,int cue,int amount)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||cue<0||cue>3||amount<=0)return;
  m.marchAt[cue]=m.marchLast=m.clock;
  if(cue==0)m.marchStars=Math.Min(2,amount);
  m.next=0;m.MarchSound(-1,cue);
 });
 static readonly Color marchHoney=new("ffce73"),marchAzure=new("9cdbff"),marchRust=new("ee8b66");
 void MarchPaint(){
  if(form>=3||dead>=0||!MarchMoving)return;
  for(int cue=0;cue<4;cue++){
   float age=(float)(clock-marchAt[cue])*BandTempo;
   if(age<0||age>=.68f)continue;
   float a=Ease(age/.063f)*(1-Ease((age-.4f)/.28f));
   float u=Ease(age/.34f);
   if(cue==0){
    // One or two sparks arc up to a crescent, in contrast to immediate energy flying inward.
    var moon=V(119,-308);
    canvas.DrawArc(moon,21,.1f,4.08f,26,Alpha(marchAzure,a),3,true);
    canvas.DrawArc(moon+V(8,-7),16,.97f,3.41f,21,Alpha(marchAzure,a),2,true);
    for(int j=0;j<marchStars;j++){
     float t=Ease((age-j*.08f)/.34f);
     var p=V(54,-152).Lerp(moon+V(22*j-4,-3-12*j),t)+V(71*Pulse(t),0);
     float h=8+7*Pulse(t);
     canvas.DrawColoredPolygon([p-V(0,h),p+V(6,0),p+V(0,h),p-V(6,0)],Alpha(marchHoney,a));
    }
    continue;
   }
   var c=V(7,-151);
   if(cue==3){
    for(int i=0;i<6;i++){
     float start=i*MathF.PI/3-.48f;
     canvas.DrawArc(c,146+34*(1-u),start,start+.94f,18,Alpha(marchAzure,a),2,true);
     canvas.DrawArc(c,143,start,start+.94f*u+.001f,15,Alpha(marchHoney,a),3,true);
    }
    continue;
   }
   for(int i=-3;i<=3;i++){
    var dir=Vector2.Right.Rotated(i*.31f);
    var p=c+dir*(139+22*(1-u));
    var side=dir.Orthogonal()*19;
    if(cue==2){
     if(age<=.024f*Math.Abs(i)+.002f)continue;
     var tip=p+dir*((i%2==0?71:48)*Ease((age-.024f*Math.Abs(i))/.16f));
     canvas.DrawColoredPolygon([p-side*.46f,tip,p+side*.46f],Alpha(marchRust,a));
     canvas.DrawLine(p,tip,Alpha(marchHoney,a),2,true);
    }else{
     var d=dir*(8+5*u);
     canvas.DrawPolyline([p-side-d,p-side+d,p+side+d,p+side-d],Alpha(marchAzure,a),3,true);
     canvas.DrawLine(p-d,p+d,Alpha(marchHoney,a*u),4,true);
    }
   }
  }
 }
}
