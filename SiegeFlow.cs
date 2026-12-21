using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsSiege(int key)=>key is 19 or 46 or 48 or 57 or 83 or 91;
 public static bool CommandPose(int key)=>key is 14 or 58||IsSiege(key)||IsRaid(key)||IsCharge(key);
 int siegeKey,siegeBeat,siegeCount,siegeSerial,siegeOutcome,signKey,signStage;
 double siegeStart=-80,siegeHit=-80,signAt=-80,resultAt=-80;
 float siegeSpeed=1,duskLift,paidLift;
 Vector2 siegeAim;
 bool siegeLive;
 Creature signActor,signTarget;
 CrimsonEgg signEgg;
 readonly List<Vector2> siegeTargets=new();
 float OutcomeAge=>(float)(clock-resultAt)*siegeSpeed;
 float SiegeAge=>siegeBeat<0?-1:(float)(clock-siegeHit)*siegeSpeed;
 float SiegeWind=>siegeBeat>=0?1:Math.Clamp((float)(clock-siegeStart)*siegeSpeed*1000/Math.Max(1,SiegeLeadMs(siegeKey)),0,1);
 bool abyssHeld;
 bool SiegeVisible=>form<3&&dead<0&&siegeKey!=0&&(siegeLive||siegeBeat>=0&&SiegeAge<.43f);
 bool SignVisible=>signKey!=0&&(signStage switch{0=>clock-signAt<.175,3=>clock-signAt<.58,_=>true});
 bool SiegeMoving=>SiegeVisible||SignVisible||siegeOutcome>0&&OutcomeAge<.43f;
 public static float SiegeGap(int key,int before)=>before<0?SiegeLeadMs(key)*.001f:
  key==58?Math.Max(.105f,.192f-.015f*before):key==57?before switch{0=>.22f,1=>.18f,_=>.24f}:key==83?Math.Max(.06f,.12f-.011f*before):0;
 void SiegeHand(Creature actor,int key,int stage,Creature target){
  if(form>=3||dead>=0)return;
  if(stage==4){
   if(signKey==key){
    if(key==83)duskLift=SignVisible?SignStrength*.52f:0;
    signKey=0;signActor=signTarget=null;signEgg=null;next=0;}
   return;
  }
  if(stage is 0 or 3&&(key!=signKey||signStage==0))return;
  bool fresh=!SignVisible||signStage==0||signKey!=key;
  if(fresh||stage is 0 or 3){
   signFrom=SignVisible&&signKey==key?SignStrength:0;
   signAt=clock;
  }
  signKey=key;signActor=actor;signStage=stage;
  if(stage is 1 or 2)signTarget=target;
  if(fresh){
   signEgg=actor.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
   if(key!=83)SiegeSound(key,-2,false);
  }
  next=0;
 }
 public static void SiegeResult(Creature actor,bool survived)=>Try(actor,m=>{
  if(m.siegeKey!=48||m.siegeBeat<0)return;
  m.siegeOutcome=survived?1:2;m.resultAt=m.clock;m.next=0;
 });
 bool SiegeMark(Creature actor,AttackCommand cmd,int key,out Vector2 point){
  if(key!=91)return Point(cmd.SingleTarget,out point);
  siegeTargets.Clear();
  point=default;
  foreach(var enemy in actor.CombatState.HittableEnemies)
   if(Point(enemy,out var p)){siegeTargets.Add(p);point+=p;}
  if(siegeTargets.Count==0)return false;
  point/=siegeTargets.Count;return true;
 }
 internal static async Task SiegeCommand(PlayerChoiceContext ctx,Creature actor,int key,AttackCommand cmd,int count){
  Motion fx=null;int serial=0;
  Try(actor,m=>{
   if(m.dead>=0||m.form>=3||!m.SiegeMark(actor,cmd,key,out var at))return;
   if(key is 14 or 57 or 58)Warm(7);
   if(key!=91)m.siegeTargets.Clear();
   m.paidLift=key==83&&m.acceptedKey==83?m.duskLift:0;
   m.duskLift=0;
   m.siegeKey=key;m.siegeCount=count;m.siegeBeat=-1;m.siegeOutcome=0;m.siegeAim=at;
   m.siegeStart=m.clock;m.siegeSpeed=m.BandTempo;m.siegeLive=true;
   serial=++m.siegeSerial;m.next=0;fx=m;
   m.SiegeSound(key,-1,false);
  });
  if(fx==null){await cmd.Execute(ctx);return;}
  bool Valid()=>fx.tree!=null&&!fx.broken&&fx.dead<0&&fx.siegeSerial==serial;
  try{
   await fx.FieldOrder(ctx,actor,cmd,key,serial,Valid,async ()=>{
    if(!Valid())return;
    float left=SiegeGap(key,fx.siegeBeat)/fx.siegeSpeed-(float)(fx.clock-(fx.siegeBeat<0?fx.siegeStart:fx.siegeHit));
    if(left>0&&actor.Player?.RunState?.Players.Count==1)await BeatWait(left);
   },(h,first)=>{
     if(first){
      fx.abyssHeld=h.loss==0;
      fx.siegeBeat++;fx.siegeHit=fx.clock;fx.siegeAim=h.point;fx.siegeTargets.Clear();
      fx.SiegeSound(key,fx.siegeBeat,h.blocked>0);
     }
     if(key==91){
      int n=fx.siegeTargets.Count;
      fx.siegeTargets.Add(h.point);fx.siegeAim=(fx.siegeAim*n+h.point)/(n+1);
     }
   });
  }finally{if(fx.siegeSerial==serial)fx.siegeLive=false;}
 }
 public static Vector2 SiegeStep(int key,Vector2 aim,float wind,float age){
  float surge=Ease((wind-(key==48?.72f:.57f))/(key==48?.28f:.43f));
  float back=Ease((age-.071f)/.301f);
  var stop=aim-RapierTip(RaidImpactPose(key,aim.Y));
  stop.Y=Math.Clamp(stop.Y,-147,16);
  return stop*surge*(1-back)-V((key==48?46:23)*Pulse(wind),(key==48?113:14)*Pulse(surge)+36*Pulse(back));
 }
 float signFrom;
 float SignStrength=>ForecastFade(signFrom,(float)(clock-signAt),signStage==0?.175f:.125f,signStage==0);
 bool SiegeBody(Vector2 origin){
  if(form>=3||dead>=0||wounded!=null||ending)return false;
  bool active=SiegeVisible&&main.CardKey==siegeKey;
  if(!active&&(!SignVisible||main.Clip!=null||talonPlaying))return false;
  int key=active?siegeKey:signKey;
  float wind=active?Mathf.Lerp(paidLift,1,SiegeWind):SignStrength*(signStage>=2?.52f:.29f);
  float age=active?SiegeAge:-1;
  if(key is 46 or 48){
   var foot=active?SiegeStep(key,siegeAim,wind,age):origin-V(wind*39,0);
   if(Silver&&TalonLoaded){
    int pose=age<0?(key==48?wind<.26f?10:wind<.58f?13:wind<.88f?14:17:wind<.28f?9:wind<.66f?1:3):
     age<.07f?RaidImpactPose(key,siegeAim.Y):age<.146f?5:age<.26f?6:age<.33f?11:12;
    if(active&&wind>.86f&&age<.07f)FoilWake(foot,.78f,key==48);
    TalonFigure(pose,foot);
   }else Draw(Clips.Heroes[form*3].At(age<0?.49f*wind:.49f+.51f*Ease(age/.35f)),foot,310);
   return true;
  }
  float lift=key switch{19=>51,91=>74,83=>24,_=>0};
  float hold=wind*(1-Ease((age-.08f)/.315f));
  float pulse=Pulse(age/.125f);
  var root=origin+V(13*pulse-11*Pulse(wind),-lift*hold+9*pulse);
  var clip=Clips.Heroes[form*3+2];
  int frame=clip.At(age<0?.48f*wind:.52f+.48f*Ease(age/.39f));
  if(key==19&&form==1&&age<.09f&&wind>.6f)frame=11;
  if(key==91&&form==2&&age<.15f&&wind>.56f)frame=17;
  Draw(frame,root,310,1,lift*hold<24);
  return true;
 }
 public static int SignCount(int key,int burned,bool low)=>key switch{
  14=>1,57=>low?4:2,83=>FalconCard.AbyssBonus(burned),46=>3,48=>1,_=>2
 };
 void SiegePaint(){
  if(dead>=0||form>=3)return;
  if(SiegeVisible||siegeOutcome>0&&OutcomeAge<.43f){
   if(siegeKey is 19 or 83 or 91)DescentInk(siegeKey,siegeAim,siegeTargets,siegeBeat,siegeCount,SiegeWind,SiegeAge);
   else SiegeInk(siegeKey,siegeAim,siegeBeat,siegeCount,SiegeWind,SiegeAge);
  }
  if(!SignVisible||SignStrength<.01f||signKey==19&&form==1)return;
  float a=SignStrength;
  if(signKey==83){DrawDusk(a);return;}
  if(signKey==58){
   if(signStage==2&&Point(signTarget,out var spot)){
    hundredX.Refresh();GripSight(58,spot,(float)(clock-signAt),a,hundredX.Total);
   }
   return;
  }
  var color=new Color(signKey switch{19=>"ad83e8",46=>"9ae7ff",48=>"ff694b",14 or 57=>"e2ab75",_=>"ffe5a5"});
  int count=SignCount(signKey,signEgg?.Burned??0,signActor.CurrentHp*2<=signActor.MaxHp);
  void Seal(Vector2 p){
   var center=V(77,-217).Lerp(p,a);
   float radius=48+26*(1-a)+4*MathF.Sin((float)clock*4);
   for(int i=0;i<count;i++){
    float angle=signKey==48?-1.11f:i*Mathf.Tau/count;
    var dir=Vector2.Right.Rotated(angle);
    var n=dir.Orthogonal();
    var tip=center+dir*radius;
    float length=signKey==48?85:signKey==91?57:22;
    var tail=tip+dir*length;
    canvas.DrawColoredPolygon([tip,tail+n*5,tail+dir*7,tail-n*5],Alpha(color,.91f*a));
    canvas.DrawLine(tip,tail,Alpha(Colors.White,a),1.5f,true);
   }
  }
  if(signKey==91&&signActor.CombatState!=null){
   foreach(var enemy in signActor.CombatState.HittableEnemies)if(Point(enemy,out var spot))Seal(spot);
  }else Seal(Point(signTarget,out var aim)?aim:V(162,-212));
 }
}
