using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsCharge(int key)=>key is 8 or 24 or 45 or 64;
 int musterKey,musterStage,rideKey,rideBeat,rideSerial;
 double musterAt=-60,rideStart=-60,rideImpact=-60;
 Creature musterTarget,musterActor;
 bool riding;
 bool rideStopped;
 float rideSpeed=1;
 Vector2 rideAim;
 readonly List<Vector2> rideTargets=new(),firstRank=new();
 readonly double[] rideStamps=new double[4];
 readonly Vector2[] rideMarks=new Vector2[4];
 bool MusterVisible=>musterKey!=0&&(musterStage!=0?musterStage!=3||clock-musterAt<.5:clock-musterAt<.16);
 bool RideVisible=>riding&&rideBeat<0||(clock-rideImpact)*rideSpeed<.38;
 bool ChargeMoving=>MusterVisible||RideVisible;
 void ChargeHand(Creature actor,int key,int stage,Creature target){
  if(dead>=0||form>=3)return;
  if(stage==4){if(musterKey==key){musterKey=0;musterActor=musterTarget=null;next=0;}return;}
  if((stage==0||stage==3)&&(musterKey!=key||musterStage==0))return;
  bool fresh=!MusterVisible||musterStage==0||musterKey!=key;
  if(fresh||stage==0||stage==3)musterAt=clock;
  musterKey=key;musterStage=stage;musterActor=actor;
  if(stage is 1 or 2)musterTarget=target;
  if(fresh)ChargeSound(key,-2,false);
  next=0;
 }
 public static float RideGap(int key,int beat)=>beat<0?.258f:key==45?.195f:beat==0?.16f:.124f;
 static async Task ChargeCommand(PlayerChoiceContext ctx,Creature actor,int key,AttackCommand cmd,bool more){
  Motion fx=null;int serial=0;
  Try(actor,m=>{
   if(m.form>=3||m.dead>=0)return;
   if(!more||m.rideKey!=key){
    m.rideKey=key;m.rideBeat=-1;m.rideStart=m.clock;m.rideImpact=-60;m.rideSpeed=m.BandTempo;
   }
   m.rideTargets.Clear();
   if(key==45){
    foreach(var enemy in actor.CombatState.HittableEnemies)
     if(m.Point(enemy,out var p))m.rideTargets.Add(p);
    if(m.rideTargets.Count==0)return;
    m.rideTargets.Sort((a,b)=>a.X.CompareTo(b.X));
    m.rideAim=m.rideTargets[0];
    if(!more){m.firstRank.Clear();m.firstRank.AddRange(m.rideTargets);}
   }else if(!m.Point(cmd.SingleTarget,out m.rideAim))return;
   serial=++m.rideSerial;m.riding=true;m.next=0;fx=m;
   if(!more)m.ChargeSound(key,-1,false);
  });
  if(fx==null){await cmd.Execute(ctx);return;}
  bool Valid()=>fx.rideSerial==serial&&fx.tree!=null&&!fx.broken&&fx.dead<0;
  try{
   await fx.FieldOrder(ctx,actor,cmd,key,serial,Valid,async ()=>{
    if(!Valid())return;
    float left=RideGap(key,fx.rideBeat)/fx.rideSpeed-(float)(fx.clock-(fx.rideBeat<0?fx.rideStart:fx.rideImpact));
    if(left>0&&actor.Player?.RunState?.Players.Count==1)await BeatWait(left);
   },(h,first)=>{
     if(first){
      fx.rideStopped=h.loss==0;
      fx.rideBeat++;fx.rideImpact=fx.clock;fx.rideAim=h.point;
      if(key==45){fx.rideTargets.Clear();if(fx.rideBeat==0)fx.firstRank.Clear();}
      fx.ChargeSound(key,fx.rideBeat,h.blocked>0);
     }
     if(key==45){
      fx.rideTargets.Add(h.point);
      fx.rideTargets.Sort((a,b)=>a.X.CompareTo(b.X));
      fx.rideAim=fx.rideTargets[0];
      if(fx.rideBeat==0){fx.firstRank.Clear();fx.firstRank.AddRange(fx.rideTargets);}
     }
     if(fx.rideBeat<4){fx.rideStamps[fx.rideBeat]=fx.clock;fx.rideMarks[fx.rideBeat]=fx.rideAim;}
   });
  }finally{if(fx.rideSerial==serial)fx.riding=false;}
 }
 float RideWind=>rideBeat>=0?1:Math.Clamp((float)(clock-rideStart)*rideSpeed/RideGap(rideKey,-1),0,1);
 float MusterStrength=>Math.Clamp(musterStage==0?1-(float)(clock-musterAt)/.16f:(float)(clock-musterAt)/.14f,0,1);
 bool ChargeBody(Vector2 foot){
  if(form>=3||!ChargeMoving)return false;
  bool active=RideVisible&&main.CardKey==rideKey;
  if(!active&&(main.Clip!=null||!MusterVisible))return false;
  float lift=active?RideWind:MusterStrength*.48f;
  float t=active&&rideBeat>=0?(float)(clock-rideImpact)*rideSpeed:0;
  float thrust=Pulse(t/.27f);
  float phase=lift*.58f+.42f*Ease(t/.31f);
  Draw(Clips.Heroes[form*3+2].At(phase),foot+V(22*thrust-9*Pulse(lift),-4*thrust),310);
  return true;
 }
 void ChargePaint(){
  if(dead>=0||form>=3)return;
  if(RideVisible){
   float age=rideBeat<0?-1:(float)(clock-rideImpact)*rideSpeed;
   if(rideKey is 45 or 64){
    // Let each earlier rider clear the field even when another lance is already making contact.
    for(int i=0;i<rideBeat&&i<4;i++){
     float trail=(float)(clock-rideStamps[i])*rideSpeed;
     if(trail<.38f)CavalryInk(rideKey,rideMarks[i],rideKey==45?firstRank:rideTargets,i,1,trail);
    }
    CavalryInk(rideKey,rideAim,rideTargets,rideBeat,RideWind,age);
   }
   else ChargeInk(rideKey,rideAim,rideBeat,RideWind,age);
  }
  if(!MusterVisible)return;
  float a=MusterStrength;if(a<.01f)return;
  var tint=new Color(musterKey switch{64=>"c4a2ff",45=>"ffc07c",24=>"99caff",_=>"fff1cb"});
  void Mark(Vector2 at,int count){
   for(int j=0;j<count;j++){
    var tip=at-V(38+(1-a)*85+j*21,0);
    foreach(int side in new[]{-1,1}){
     var end=tip+V(-17,side*14);
     canvas.DrawLine(end,tip,Alpha(Colors.Black,.78f*a),7,true);
     canvas.DrawLine(end,tip,Alpha(tint,a),3,true);
    }
   }
  }
  if(musterKey==45&&musterActor?.CombatState!=null){
   foreach(var foe in musterActor.CombatState.HittableEnemies)if(Point(foe,out var p))Mark(p,1);
  }else if(Point(musterTarget,out var lockPoint))Mark(lockPoint,musterKey==64?1+Flight.Count(fieldMask):1);
  for(int i=0;i<12;i++)if(FieldSlot(fieldMask,i)>=0){
   var home=BandHome(i)-V(0,258+16*a);
   canvas.DrawLine(home,home+V(0,55*a),Alpha(tint,.9f*a),3,true);
   var flap=6*MathF.Sin((float)clock*13+i);
   canvas.DrawColoredPolygon([home,home+V(-54*a,9+flap),home+V(0,20)],Alpha(tint,.87f*a));
  }
 }
}
