namespace WhiteHawk;
public sealed partial class Motion {
 const float KnifeRelease=.405f;
 public static float SupportImpact(int id)=>id==1?.48f:.69f;
 internal static Task SupportContact(Creature owner,int id){
  if(owner.Player?.RunState?.Players.Count!=1)return Task.CompletedTask;
  float wait=0;
  Try(owner,m=>{
   var tr=m.SupportTrack(id);
   if(tr.Id==id&&tr.Clip!=null&&m.tree!=null&&!m.broken)
    wait=tr.Duration*SupportImpact(id)-(float)(m.clock-tr.Start);
  });
  return wait>0?BeatWait(wait):Task.CompletedTask;
 }
 // Offsets from the atlas feet to the extended blade and the throwing fingers.
 public static Vector2 BladeTip(float h)=>V(208,-288)*(h/354);
 public static float ThrustAngle(float h,float y){
  // For low thrusts solve from the forward boot, not the crop midpoint.
  var tip=BladeTip(h);
  if(y>tip.Y)tip.X-=78*h/354;
  return Math.Clamp(MathF.Asin(Math.Clamp(y/tip.Length(),-1,1))-tip.Angle(),-.23f,.53f);
 }
 public static Vector2 ThrustFoot(Vector2 aim,float h){
  var root=aim-BladeTip(h).Rotated(ThrustAngle(h,aim.Y));
  return V(root.X,Math.Min(0,root.Y));
 }
 public static Vector2 KnifeHand(float h)=>V(204,-273)*(h/335);
 // Track feet in player space. Only the boss atlas used by allied Zodd faces left.
 static float Station(int id)=>id switch{1=>147,3=>285,8=>196,2 or 10=>142,7=>190,_=>162};
 void AllyPose(int frame,Vector2 foot,float height,float a){
  bool mirror=frame is >=63 and <=68;
  Draw(frame,foot,height,a,true,mirror);
 }

 void DrawReveals(){
  if(!revealing)return;

  foreach(var t in reveals){
   if(t.Clip==null)continue;
   float u=U(t);
   if(u>=0&&u<1)ApostleReveal(t,BandHome(t.Id),u,.97f);
  }
 }
 void Support(Track tr,float lane,float y){
  var c=tr.Clip;float u=U(tr);
  if(u<0||u>1)return;
  int id=tr.Id;
  var aim=tr.HasAim?tr.Aim:V(475,-147);
  var ink=new Color(c.Ink);
  float x=Station(id)+lane;
  if((fieldMask&1)!=0&&id is >=1 and <=6)x=tr==left?317:tr==right?140:x;
  if(tr.HasAim&&id==1){
   var end=ThrustFoot(aim,c.Height);
   x=end.X-78;y=end.Y;
  }
  if(tr.HasAim&&id==2){
   // Throw from the current rank when there is room, even from the back row.
   x=Math.Min(BandHome(id).X+49,aim.X-KnifeHand(c.Height).X-118);
   y=BandHome(id).Y;
  }
  float a=Math.Clamp(Math.Min(u*11,(1-u)*8),0,1);
  int slot=FieldSlot(fieldMask,id);
  bool seated=slot is >=0 and <3;
  var home=StationFoot(slot);
  var p=seated?SupportStride(id,home,V(x,y),u):home.Lerp(V(x,y),Approach(u));
  // Resource actions belong to their owner. A rear rank never crosses the
  // entire formation to deliver energy, a card or a guard.
  if(seated&&id>=3){
   float step=id switch{3=>158,8=>slot==1?-28:20,9=>12,10=>28,11=>slot==2?48:9,_=>24};
   p=SupportStride(id,home,home+V(step,0),u);
  }
  stepping=seated;
  stepId=id;stepFoot=p;stepTime=u;stepInk=a;
  try{SupportAction(tr,p,aim,u,ink,a);}
  finally{stepping=false;}
 }
 void SupportAction(Track tr,Vector2 p,Vector2 aim,float u,Color ink,float a){
  int id=tr.Id;
  var c=tr.Clip;
  if(id is 4 or 5 or 6){
   OldBandSupport(id,p,c.Height,u,ink,a,tr.Sworn,tr.NoUpgrade);
   return;
  }
  if(id==1){
   float hit=SupportImpact(id);
   float drive=tr.HasAim?Ease((u-.29f)/(hit-.29f))*(1-Ease((u-.59f)/.13f)):0;
   var foot=p+V(78*drive,0);
   int index=u<.14f||u>.89f?27:tr.HasAim&&u>=.395f&&u<.67f?29:28;
   float angle=ThrustAngle(c.Height,aim.Y)*drive;
   if(index==29){
    float toe=78*c.Height/354;
    foot.Y=Math.Min(foot.Y,-toe*MathF.Sin(Math.Max(0,angle)));
    GroundInk(V(foot.X+toe*MathF.Cos(angle),0),index,c.Height,a,false,Math.Max(0,-foot.Y-toe*MathF.Sin(angle)));
    canvas.DrawSetTransform(foot,angle);
    try{Draw(index,Vector2.Zero,c.Height,a,false);}
    finally{canvas.DrawSetTransform(Vector2.Zero);}
   }else Draw(index,foot,c.Height,a);
   if(!tr.HasAim){CaptainParry(foot+BladeTip(c.Height),u,ink,a);return;}
   var tip=foot+BladeTip(c.Height).Rotated(angle);
   if(index==29){
    canvas.DrawLine(tip-V(88,-10).Rotated(angle),tip,Alpha(ink,.78f*a),3,true);
    if(u>=hit){
     float v=(u-hit)/.19f;
     if(tip.DistanceTo(aim)>9)SignatureArc(tip.Lerp(aim,.5f),1.4f,tip.DistanceTo(aim)+24,5,16,v,ink,a*(1-v));
     SignatureArc(aim,-1.1f,92,6,-12,v,ink,a*(1-v));
     IronSparks(aim,v,ink,a,8);
    }
   }
   return;
  }
  if(id==3){
   int idx=c.At(u);
   var guard=p+V(GuardShift(idx)-100,0);
   Draw(idx,guard,c.Height*Frames.Regions[idx].Size.Y/502f,a);
   if(u>=.5f){PippinHold(p,ink,(u-.5f)*2,a);GuardLink(p,(u-.5f)*2,ink,a);}
   return;
  }
  if(id==2){
   Draw(u<.14f||u>.87f?30:u<KnifeRelease||!tr.HasAim?31:32,p,c.Height,a);
   if(tr.HasAim)JudoKnife(p+KnifeHand(c.Height),aim,u,ink,a);
   return;
  }
  if(id is >=8 and <=11)ApostleSupport(tr,p,u,a);
 }
 void CaptainParry(Vector2 tip,float u,Color ink,float opacity){
  float t=(u-.37f)/.53f;
  if(t<0||t>=1)return;
  float a=opacity*(1-Ease(t));
  // Two crossing guards with a short gap where the blade deflects the blow.
  var p=tip-V(17,-24);
  SignatureArc(p,-1.19f,124,9,-18,t,ink,a);
  if(t>.13f)SignatureArc(p,.9f,84,4,11,(t-.13f)/.87f,new Color("fff4c8"),a);
  for(int i=0;i<3;i++){
   var hub=p-V(104+i*14,0);
   float sweep=1.27f*Ease((t+.04f)/.33f);
   canvas.DrawArc(hub,111+23*t,-sweep,sweep,24,Alpha(ink,a*(1-.23f*i)),i==0?4:1.5f,true);
  }
  IronSparks(p,t,ink,a,5);
 }
 void GuardLink(Vector2 from,float t,Color ink,float a){
  var start=from+V(18,-145);
  var at=start.Lerp(V(0,-137),Ease(t/.68f))-V(0,72*Pulse(t/.68f));
  var l=at+V(-25,-19);var r=at+V(25,-19);var b=at+V(0,34);
  canvas.DrawColoredPolygon([l,r,at+V(20,11),b,at+V(-20,11)],Alpha(ink,.42f*a));
  canvas.DrawPolyline([l,r,at+V(20,11),b,at+V(-20,11),l],Alpha(Colors.White,a),3,true);
 }
 void PippinHold(Vector2 toes,Color ink,float t,float opacity){
  if(t>=1)return;
  // Use the stationary toes as the pivot, not the animated torso.
  float a=(1-Ease(t))*opacity;
  var front=toes+V(14,0);
  for(int j=0;j<3;j++){
   float v=Ease((t-j*.052f)/.53f);
   if(v<=0)continue;
   var basePoint=front+V(12+j*14,0);
   var shoulder=basePoint+V(32,-159*v);
   var crown=basePoint+V(3,-251*v);
   var color=Alpha(j==0?Colors.White:ink,a*(1-j*.23f));
   canvas.DrawLine(basePoint,shoulder,color,5-j,true);
   canvas.DrawLine(shoulder,crown,color,5-j,true);
  }
  IronSparks(front+V(36,-177),t,ink,a,10);
  for(int j=0;j<7;j++){
   float travel=Ease(t)*(73+j*17);
   var puff=toes+V(18-travel,-Pulse(t)*(8+5*(j%3)));
   canvas.DrawLine(puff,puff+V(12+4*j,0),Alpha(ink,a*.64f),1+j%3,true);
  }
 }
 void JudoKnife(Vector2 hand,Vector2 target,float u,Color ink,float opacity){
  float release=KnifeRelease,contact=SupportImpact(2);
  if(u<release)return;
  var end=target;
  if(u<contact){
   float v=(u-release)/(contact-release);
   var axis=Vector2.Right.Rotated((end-hand).Angle()+Mathf.Tau*v);
   var point=KnifePoint(hand,end,v)-axis*19;
   var normal=axis.Orthogonal();
   var hilt=point-axis*15;
   var tail=hand.Lerp(end,Math.Max(0,v-.31f))-V(0,26*Pulse(Math.Max(0,v-.31f)));
   canvas.DrawLine(tail,point,Alpha(ink,opacity*.64f),2.5f,true);
   canvas.DrawLine(hilt-axis*15,hilt,Alpha(new Color("a47844"),opacity),5,true);
   canvas.DrawColoredPolygon([point+axis*19,hilt+normal*6,hilt-normal*6],Alpha(Colors.White,opacity));
   canvas.DrawLine(point+axis*19,hilt-normal*5,Alpha(ink,opacity),3,true);
  }else{
   float t=(u-contact)/(1-contact);
   IronSparks(end,t,ink,opacity,7);
   SignatureArc(end,-.63f,59,4,7,t,ink,opacity*(1-t));
  }
 }
 public static Vector2 KnifePoint(Vector2 hand,Vector2 target,float v)=>hand.Lerp(target,v)-V(0,26*Pulse(v));
}


