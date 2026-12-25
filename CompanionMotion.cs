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
 // The arm is a separate rigid drawing only on frame 29. The shoulder, cup
 // and blade are registered in that frame's source atlas (829,46)-(1250,400).
 // Pitch the chest gently. Resolve the remaining angle at the shoulder so
 // Casca can reach a low creature without balancing on a floating toe.
 // Find the near shoulder on small targets, not the centre under
 // the native damage number. The mark stays inside the creature's body.
 public static Vector2 CaptainMark(Vector2 point){
  float low=Ease((point.Y+157)/70);
  return point-V(12,24)*low;
 }
 static Vector2 CaptainShoulder(float h)=>V(14.5f,-273)*(h/354);
 static Vector2 CaptainCup(float h)=>V(101.5f,-274)*(h/354);
 static float CaptainPitch(float h,float y)=>Math.Clamp((y-BladeTip(h).Y)/595,-.12f,.235f);
 static float CaptainArm(float h,float y){
  var shoulder=CaptainShoulder(h);
  var radius=BladeTip(h)-shoulder;
  float pitch=CaptainPitch(h,y);
  // The front boot carries the low thrust. High stabs can leave the ground.
  float floor=-78*h/354*MathF.Sin(Math.Max(0,pitch));
  float lift=y-floor-shoulder.Rotated(pitch).Y;
  return Math.Clamp(MathF.Asin(Math.Clamp(lift/radius.Length(),-1,1))-radius.Angle(),-.86f,1.39f);
 }
 public static Vector2 CaptainTip(float h,float y){
  var socket=CaptainShoulder(h);
  return socket.Rotated(CaptainPitch(h,y))+(BladeTip(h)-socket).Rotated(CaptainArm(h,y));
 }
 public static Vector2 CaptainPlant(Vector2 aim,float h)=>aim-CaptainTip(h,aim.Y);
 void CaptainBody(Vector2 foot,float height,float alpha,float pitch,float arm){
  float scale=height/354;
  var source=Sheet(3);
  var basePoint=V(1039.5f,400);
  void Region(int x,int y,int x2,int y2,Vector2 pivot){
   var rect=new Rect2(x,y,x2-x,y2-y);
   canvas.DrawTextureRectRegion(source,new Rect2((rect.Position-pivot)*scale,rect.Size*scale),rect,Alpha(Colors.White,alpha));
  }
  var boot=foot+V(78*scale,0).Rotated(pitch);
  GroundInk(V(boot.X,0),29,height,alpha,false,Math.Max(0,-boot.Y));
  try{
   canvas.DrawSetTransform(foot,pitch);
   Region(829,46,1250,109,basePoint);
   Region(829,109,1067,145,basePoint);
   Region(829,145,1250,400,basePoint);
   Noel.Draw(canvas,29,new Rect2((V(829,46)-basePoint)*scale,V(421,354)*scale),alpha);
   var socket=CaptainShoulder(height);
   canvas.DrawSetTransform(foot+socket.Rotated(pitch),arm);
   Region(1044,109,1250,145,V(1054,127));
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 BandReceipt captainBeat;
 internal static BandReceipt CaptainBeats(Creature owner,int id,Creature victim){
  if(id!=1||victim==null||owner?.Player?.RunState?.Players.Count!=1)return null;
  BandReceipt live=null;
  Try(owner,m=>{
   var lane=m.SupportTrack(id);
   if(lane.Id==id&&lane.Clip!=null&&lane.HasAim)live=m.captainBeat=new BandReceipt(m,owner,id,victim);
  });
  return live;
 }
 void CaptainStrike(Track tr,Vector2 p,Vector2 aim,float u,Color ink,float a){
  float height=tr.Clip.Height;
  if(!tr.HasAim){
   Draw(u<.14f||u>.89f?27:28,p,height,a);
   CaptainParry(p+BladeTip(height),u,ink,a);
   return;
  }
  var result=captainBeat is {Current:true}&&captainBeat.Matches(tr.Start)?captainBeat:null;
  bool struck=result!=null&&result.hit>=0&&result.surface!=ClawSurface.Miss;
  bool fresh=struck&&result.shown!=result.hit;
  float hit=SupportImpact(1);
  float age=result==null?(u-hit)*tr.Duration:result.hit<0&&!result.finished?-1:(float)(clock-result.when);
  if(fresh)age=0;
  bool rebound=result?.surface is ClawSurface.Guard or ClawSurface.Break;
  float release=rebound?.038f:.071f;
  float outPhase=Ease((age-release)/.104f);
  bool loaded=result!=null&&!struck;
  float approach=Ease((u-.296f)/(hit-.296f));
  float drive=approach*(1-outPhase);
  bool extended=(u>=.357f||fresh)&&outPhase<.88f&&u<.77f;
  if(!extended){
   Draw(u<.14f||u>.89f?27:28,p,height,a);
   return;
  }
  // Hold the point just outside the near edge of a low enemy until
  // the command lands. It must not pass through before the damage stamp.
  float shortfall=loaded?Mathf.Lerp(45,75,Ease((aim.Y+161)/57)):0;
  var foot=p+V((78-shortfall)*drive,0);
  if(struck&&age>=0&&age<=release){foot=CaptainPlant(aim,height);drive=1;}
  float pitch=CaptainPitch(height,aim.Y)*drive;
  float arm=CaptainArm(height,aim.Y)*drive;
  var shoulder=CaptainShoulder(height);
  var socket=foot+shoulder.Rotated(pitch);
  var tip=socket+(BladeTip(height)-shoulder).Rotated(arm);
  var cup=socket+(CaptainCup(height)-shoulder).Rotated(arm);
  CaptainBody(foot,height,a,pitch,arm);
  if(!struck||age<0||age>.154f)return;
  result.Painted(tip.DistanceTo(aim),29);
  var axis=(BladeTip(height)-CaptainCup(height)).Rotated(CaptainArm(height,aim.Y)).Normalized();
  if(rebound)ClawParry(aim,axis,age,result.surface==ClawSurface.Break);
  if(clawBare||clawBrush==null)return;
  float force=1-Ease(age/(rebound?.082f:.126f));
  if(force<=.01f)return;
  // Unlike the wide greatsword plane this remains a compressed point thrust.
  ClawBrush(cup,tip,11*force,Alpha(midnight,.88f*force));
  ClawBrush(cup,tip,6*force,Alpha(foilIvory,force));
  if(!result.wound)return;
  var back=aim-axis*(45+23*force);
  var end=aim+axis*(27-13*force);
  ClawBrush(back,end,12*force,Alpha(clawBlack,.93f*force));
  ClawBrush(back,end,6*force,Alpha(ink,force));
  ClawBrush(back.Lerp(aim,.35f),end,3*force,Alpha(foilIvory,force));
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
   aim=CaptainMark(aim);
   var end=CaptainPlant(aim,c.Height);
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
  if(id==1){CaptainStrike(tr,p,aim,u,ink,a);return;}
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
 // The pippin frames are registered on the planted toe. The raised
 // forearm is behind that toe. Nothing should fly to the next ally.
 public static Vector2 PippinBrace(Vector2 toe,float phase)=>toe+V(-86+11*Pulse(phase/.43f),-211-9*Ease(phase/.31f));
 void GuardLink(Vector2 from,float t,Color ink,float a){
  if(t>=.65f)return;
  var wrist=PippinBrace(from,t);
  var axis=V(19,-40);var normal=axis.Normalized().Orthogonal();
  float reflect=Pulse(t/.61f)*a;
  for(int i=0;i<3;i++){
   float u=(t-.064f*i)/.39f;
   if(u<=0||u>=1)continue;
   var root=wrist+axis*(u-.64f)+normal*(7*i-7);
   var x=normal*4;
   var trail=root-axis*.38f;
   canvas.DrawPolygon([trail-x,trail+x,root+x,root-x],
    [Alpha(GuardSlate,0),Alpha(GuardRim,.22f*reflect),Alpha(GuardRim,.9f*reflect),Alpha(ink,.5f*reflect)]);
   canvas.DrawLine(root-x,root+x,Alpha(Colors.White,reflect),1.7f,true);
  }
 }
 void PippinHold(Vector2 toes,Color ink,float t,float opacity){
  if(t<=0||t>=.86f)return;
  // A shoe grinds grit backwards while the native shield and number
  // identify the protected unit. No extra badge travelling across faces.
  var color=new Color("ad9070");
  for(int j=0;j<6;j++){
   float u=(t-.023f*j)/.64f;
   if(u<=0||u>=1)continue;
   float slip=Ease(u);
   var foot=toes+V(-9-4*j-(26+11*j)*slip,1-(5+3*(j%3))*4*u*(1-u));
   var edge=V(3+j%3,-2+5*u);
   float a=opacity*(1-slip)*.78f;
   canvas.DrawColoredPolygon([foot-edge,foot-V(1,2),foot+edge,foot+V(1,2)],Alpha(color,a));
   canvas.DrawLine(foot-edge,foot-V(1,2),Alpha(GuardRim,a),1.15f,true);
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
