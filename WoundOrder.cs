namespace WhiteHawk;
public sealed partial class Motion {
 Creature woundOwner;
 int woundKey=-1,woundStage,woundRelease;
 double woundAt=-60;
 Vector2 woundMark;
 bool woundLocked;
 bool WoundMoving=>wounded!=null&&dead<0&&(woundStage!=0||clock-woundAt<.23||clock-talonEnd<.32);
 void ResetWoundOrder(){
  woundOwner=null;woundKey=-1;woundStage=woundRelease=0;woundAt=-60;woundLocked=false;
 }
 void WoundHand(Creature actor,int key,int stage,Creature target){
  if(wounded==null||dead>=0)return;
  if(stage==4){
   if(key==woundKey)ResetWoundOrder();
  }else if(stage==0){
   if(woundStage==0||key!=woundKey)return;
   woundRelease=WoundReady(woundStage,(float)(clock-woundAt),woundKey);
   woundStage=0;woundAt=clock;woundLocked=false;
  }else{
   if(stage==3&&(woundKey!=key||woundStage==0))return;
   // Leaving a target while still holding the card lowers the chin one step.
   if(woundKey!=key||woundStage!=stage)woundAt=clock-(stage==1&&woundStage==2&&woundKey==key?.13:0);
   woundOwner=actor;woundKey=key;woundStage=stage;
   woundLocked=stage==2&&Point(target,out woundMark);
  }
  next=0;canvas.QueueRedraw();
 }
 static bool WoundGuard(int key)=>key is 1 or 2 or 7 or 10 or 13 or 15 or 18 or 20 or 23 or 25 or 34 or 36 or 37 or 39 or 42 or 43 or 44 or 49 or 60 or 65 or 69 or 73 or 75 or 85;
 static int WoundReady(int stage,float age,int key){
  if(stage==3)return WoundGuard(key)?5:3;
  if(stage==2)return age<.06f?2:3;
  if(age<.056f)return 0;
  if(WoundGuard(key))return age<.13f?1:5;
  return age<.125f?1:2;
 }
 // Eye centres in source pixels. Register each glint to its own drawing,
 // including the rider's rearward shift when the horse lifts a foreleg.
 static readonly Vector2[] seatedEyes=[new(1321,68),new(1321,68),new(362,582)];
 static readonly Vector2[] riderEyes=[new(1345,87),new(1345,87),new(264,601)];
 // The hand issues a single order for the entire group, before a shaft
 // clears the back rank. No separate rear or arm lift for each receipt.
 public static bool WoundSalvo(float sinceFirst,float sinceLast)=>
  sinceFirst>=-.17f&&sinceLast<.075f;
 bool WoundOrder(Vector2 root){
  if(!talonPlaying&&StrokePlaying&&(OwnGuts||foldBack||form==0))return false;
  if(!talonPlaying&&FreeToAnswer(HawkSlot)&&line[HawkSlot].Beat!=OrderBeat.None)return false;
  float age=(float)(clock-woundAt);
  if(woundStage!=0&&FoilExpired(woundStage,age,TalonInput.Holding(woundOwner,woundKey))){
   ResetWoundOrder();
   age=(float)(clock-woundAt);
  }
  bool mounted=woundHeight>250;
  float hit=(float)(clock-hurt),exit=talonPlaying?0:(float)(clock-talonEnd);
  bool claw=talonPlaying||(exit<.32f&&main.Clip==null);
  bool issuing=claw||main.Clip!=null&&main.Id==0&&SteelBound&&main.CardKey!=37;
  bool preview=woundStage!=0||age<.23f;
  if(!preview&&!claw&&main.Clip==null&&hit>=.42f)return false;
  var sheet=RebirthSheet(mounted?3:2);
  if(sheet==null)return false;
  int pose;
  float light=0,wind=0;
  var ink=new Color("abdcef");
  var brass=new Color("efc576");
  if(claw){
   // Reactions may colour the eye, never restart the body's gesture.
   float since=(float)(clock-(talonBeat>0&&talonBeat<=impacts.Length?impacts[talonBeat-1]:lastBeat));
   float kick=talonBeat==0?0:1-Ease(since/.14f);
   pose=WoundSalvo((float)(clock-talonAt),exit)?4:exit<.155f?2:exit<.25f?5:0;
   if(talonBeat>=3)ink=brass;
   light=(.34f+.66f*kick)*(1-Ease(exit/.17f));
   wind=kick;
  }else if(main.Clip!=null){
   int key=main.CardKey;
   float u=Math.Clamp(U(main),0,1);
   if(main.Id==0){
    pose=WoundPose(clock,0,u,Contact(main,0,false),1,false,0);
    for(int i=0;i<main.Hits;i++){
     float delta=(u-Contact(main,i,false))*main.Duration;
     if(delta<(SteelBound?-.152f:-.105f)||delta>.17f)continue;
     wind=Math.Max(wind,1-Ease(Math.Abs(delta)/.11f));
     if(SteelBound){WoundSteel(key,i,delta);continue;}
     if(main.Targets.Count>0){
      foreach(var mark in main.Targets)WoundVolley(mark,key,i,delta);
     }else if(main.HasAim)WoundVolley(main.Aim,key,i,delta);
    }
    if(issuing&&main.Hits>0){
     float first=(u-Contact(main,0,false))*main.Duration;
     float last=(u-Contact(main,main.Hits-1,false))*main.Duration;
     if(WoundSalvo(first,last))pose=4;
     else if(pose==4)pose=3;
    }else if(wind>.64f)pose=4;
    light=Math.Max(wind,.36f*Pulse(u));
   }else if(main.Id==1){
    pose=WoundPose(clock,1,u,.5f,1,false,0);
    if(!IsGuard(key)&&!IsScene(key))WoundRanks(root,mounted,u,key,ink);
   }else{
    bool charge=IsScene(key)||CommandPose(key)||key is 76 or 22 or 67;
    ink=brass;
    pose=charge?u switch{<.18f=>2,<.33f=>3,<.6f=>4,<.76f=>3,<.89f=>5,_=>0}
      :WoundPose(clock,2,u,.5f,1,false,0);
    light=Pulse(u);wind=charge?Pulse(u):0;
    if(!charge)WoundPennants(root,mounted,u,key,ink);
   }
  }else if(woundStage!=0){
   pose=WoundReady(woundStage,age,woundKey);
   light=Ease(age/.1f)*(woundStage==1?.38f:.78f);
   if(woundLocked&&woundMark.X<0)light*=.5f;
   if(woundStage==3)ink=brass;
  }else{
   pose=age<.055f?woundRelease:age<.115f&&woundRelease==3?2:age<.174f&&woundRelease!=0?1:0;
   light=.4f*(1-Ease(age/.105f));
  }
  if(issuing){
   // The seat and both boots are registered on the same atlas baseline.
   // Keep it still. The drawing already leans forward at the waist.
   wind=0;
   light*=.39f;
  }
  if(hit<.42f){
   pose=WoundPose(clock,-1,0,.5f,hit,blocked,0);
   light=blocked?.65f*(1-Ease(hit/.17f)):0;
   wind=blocked?0:Pulse(hit/.23f);
  }
  var r=WoundRect(mounted,pose);
  float scale=woundHeight/(mounted?410:400);
  var src=new Rect2(r[0],r[1],r[2],r[3]);
  // The rising mount steps back in depth, pivoting about the dark
  // rear shoe at atlas (160,1002). Keep the bright eye on the drawing.
  bool rein=issuing&&mounted&&pose==4&&fieldMask!=0&&hit>=.42f;
  var hoof=V(160,1002);
  var hinge=root+(hoof-V(r[4],r[5]))*scale;
  var seat=rein?hinge:root;
  var joint=rein?hoof:V(r[4],r[5]);
  float pitch=rein?.09f:0;
  if(rein)scale*=.90f;
  var dst=new Rect2(V(r[0],r[1])*scale-joint*scale,src.Size*scale);
  try{
   canvas.DrawSetTransform(seat,pitch);
   canvas.DrawTextureRectRegion(sheet,dst,src);
   Noel.Draw(canvas,Noel.Reborn+(mounted?18:12)+woundCels[pose],dst);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
  if(pose is >=2 and <=4&&light>.01f){
   var p=seat+(((mounted?riderEyes:seatedEyes)[pose-2]-joint)*scale).Rotated(pitch);
   var axis=woundLocked&&preview&&!claw&&main.Clip==null?(woundMark-p).Normalized():V(1,-.15f);
   canvas.DrawCircle(p,9,Alpha(ink,.21f*light));
   if(!issuing||hit<.42f)canvas.DrawLine(p-axis*7,p+axis*(7+20*light),Alpha(ink,light),2,true);
   canvas.DrawCircle(p,2.3f,Alpha(Colors.White,light));
  }
  if(wind>.02f){
   for(int i=0;i<4;i++){
    var p=root-V((mounted?108:51)+i*8,woundHeight*.71f-22*i);
    var d=V(42+44*wind,5-i*4);
    canvas.DrawColoredPolygon([p,p-d,p-d*.52f+V(0,3)],Alpha(new Color("e9dfc7"),wind*.75f));
   }
  }
  if(mounted&&pose==5&&hit<.17f&&!blocked){
   // The extended front hoof skids on impact while the rider folds forward.
   for(int j=0;j<6;j++){
    float t=(hit-.085f)/.085f;
    if(t<=0||t>=1)break;
    var p=root+V(168+(21+j*9)*t,-(8+j*4)*Pulse(t));
    canvas.DrawLine(p,p+V(7+j,-2),Alpha(brass,1-t),2,true);
   }
  }
  return true;
 }
 void WoundVolley(Vector2 mark,int key,int i,float age){
  // A volley from off screen answers the command. No sword in the prisoner's hands.
  bool knife=key is 6 or 12 or 71;
  var dir=V(1,knife?(i%2==0?-.21f:.21f):.44f+.14f*(i%3)).Normalized();
  var normal=dir.Orthogonal();
  var tint=main.Metal?new Color("99daff"):new Color("efc181");
  if(age<0){
   float u=1+age/.105f;
   var tip=mark-dir*(1-u)*(knife?340:515);
   var shaft=tip-dir*(knife?37:80);
   canvas.DrawLine(shaft,tip,Alpha(tint,u),3,true);
   canvas.DrawLine(shaft-dir*78,shaft,Alpha(Colors.White,.4f*u),1,true);
   canvas.DrawColoredPolygon([tip,tip-dir*21+normal*5,tip-dir*18-normal*5],Alpha(Colors.White,u));
  }else{
   float t=age/.17f;
   var deflect=V(-.7f*dir.X,-.81f);
   ChipSpray(mark,main.Metal?deflect:dir,t,tint,1,knife?3:5,i,false);
  }
 }
 void WoundRanks(Vector2 root,bool mounted,float u,int key,Color tint){
  int count=key is 10 or 65 or 75?3:2;
  for(int i=0;i<count;i++){
   float t=(u-.07f*i)/.8f;
   if(t<=0||t>=1)continue;
   var p=root+V((mounted?172:93)+27*i,-5-121*Ease(t/.32f));
   var n=V(24,0);
   var peak=p-V(0,82);
   canvas.DrawColoredPolygon([peak,p+n,p+V(0,64),p-n],Alpha(tint,.26f*Pulse(t)));
   canvas.DrawPolyline([p-n,peak,p+n,p+V(0,64),p-n],Alpha(tint,Pulse(t)),2,true);
  }
 }
 void WoundPennants(Vector2 root,bool mounted,float u,int key,Color ink){
  int count=key is >=50 and <=56 or >=77 and <=81 or 86?3:1;
  for(int i=0;i<count;i++){
   float t=(u-.065f*i)/.87f;
   if(t<=0||t>=1)continue;
   var p=root-V((mounted?144:78)+24*i,(woundHeight-33*i)*Ease(t/.37f));
   var tail=p+V(-90,19*Pulse(t));
   canvas.DrawLine(p,V(p.X,0),Alpha(ink,Pulse(t)),2,true);
   canvas.DrawColoredPolygon([p,tail,p+V(0,34)],Alpha(new Color("91352d"),Pulse(t)));
   canvas.DrawLine(p,tail,Alpha(ink,Pulse(t)),2,true);
  }
 }
}
