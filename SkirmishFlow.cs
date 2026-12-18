using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsRaid(int key)=>key is 6 or 12 or 33 or 66 or 71 or 74;
 int scoutKey,scoutStage,raidKey,raidBeat,raidSerial,raidCount;
 double scoutTime=-60,raidStart=-60,raidHit=-60;
 Creature scoutTarget;
 CrimsonEgg scoutEgg;
 Vector2 raidAim;
 bool raidLive;
 float raidSpeed=1;
 readonly double[] knifeHits=new double[3];
 readonly Vector2[] knifeMarks=new Vector2[3];
 bool ScoutVisible=>scoutKey!=0&&(scoutStage switch{0=>clock-scoutTime<.17,3=>clock-scoutTime<.6,_=>true});
 float RaidWind=>raidBeat>=0?1:Math.Clamp((float)(clock-raidStart)*raidSpeed*1000/SkirmishLeadMs(raidKey),0,1);
 float RaidAge=>raidBeat<0?-1:(float)(clock-raidHit)*raidSpeed;
 bool RaidVisible=>dead<0&&form<3&&raidKey!=0&&(raidBeat<0?raidLive:RaidAge<.42f);
 bool RaidMoving=>RaidVisible||ScoutVisible;
 void RaidHand(Creature actor,int key,int stage,Creature target){
  if(dead>=0||form>=3)return;
  if(stage==4){
   if(key==scoutKey){scoutKey=0;scoutTarget=null;scoutEgg=null;next=0;}
   return;
  }
  if(stage is 0 or 3&&(key!=scoutKey||scoutStage==0))return;
  bool fresh=!ScoutVisible||scoutStage==0||scoutKey!=key;
  if(fresh||stage is 0 or 3)scoutTime=clock;
  if(stage is 1 or 2)scoutTarget=target;
  scoutStage=stage;scoutKey=key;next=0;
  if(fresh){
   scoutEgg=actor.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
   SkirmishSound(key,-2,false);
  }
 }
 static async Task RaidCommand(PlayerChoiceContext ctx,Creature actor,int key,AttackCommand cmd,int segments){
  Motion fx=null;int serial=0;
  Try(actor,m=>{
   if(m.dead>=0||m.form>=3||!m.Point(cmd.SingleTarget,out var p))return;
   serial=++m.raidSerial;m.raidKey=key;m.raidBeat=-1;m.raidAim=p;
   m.raidCount=Math.Clamp(segments,1,3);m.raidSpeed=m.BandTempo;
   m.raidStart=m.clock;m.raidLive=true;m.next=0;fx=m;
   m.SkirmishSound(key,-1,false);
  });
  if(fx==null){await cmd.Execute(ctx);return;}
  bool Valid()=>fx.tree!=null&&!fx.broken&&fx.dead<0&&fx.raidSerial==serial;
  try{
   await cmd.BeforeDamage(async ()=>{
    if(!Valid())return;
    bool opening=fx.raidBeat<0;
    float left=(opening?SkirmishLeadMs(key)*.001f:.14f)/fx.raidSpeed-(float)(fx.clock-(opening?fx.raidStart:fx.raidHit));
    if(left>0&&actor.Player?.RunState?.Players.Count==1)await BeatWait(left);
    if(!Valid())return;
    fx.raidBeat++;fx.raidHit=fx.clock;fx.next=0;
    try{
     if(fx.Point(cmd.SingleTarget,out var live))fx.raidAim=live;
     if(fx.raidBeat<3){fx.knifeMarks[fx.raidBeat]=fx.raidAim;fx.knifeHits[fx.raidBeat]=fx.clock;}
     fx.SkirmishSound(key,fx.raidBeat,cmd.SingleTarget?.Block>0);
     fx.canvas.QueueRedraw();
    }catch(Exception ex){Warn(ex);}
   }).Execute(ctx);
  }finally{if(fx.raidSerial==serial)fx.raidLive=false;}
 }
 public static int RaidPose(int key,float wind,float age){
  if(age>=0){
   if(age<.069f)return key switch{33=>3,12=>1,66=>7,74=>2,_=>4};
   if(age<.158f)return key switch{33=>15,12=>2,66=>8,74=>4,_=>5};
   if(age<.255f)return key switch{33=>14,66=>16,_=>6};
   return age<.34f?11:12;
  }
  return key switch{
   33=>wind<.39f?13:wind<.74f?14:15,
   12=>wind<.38f?17:wind<.77f?16:0,
   66=>wind<.47f?14:wind<.84f?16:6,
   74=>wind<.52f?10:wind<.79f?17:0,
   _=>wind<.42f?10:wind<.72f?1:3
  };
 }
 // Keep the point at the target height without burying the boots below the floor.
 public static int RaidImpactPose(int key,float y){
  int preferred=RaidPose(key,1,0);
  float gap=y-RapierTip(preferred).Y;
  if(gap is >=-147 and <=12)return preferred;
  return y switch{> -122=>key is 12 or 66&&y> -100?5:6,> -140=>2,> -294=>4,> -357=>1,_=>7};
 }
 public static Vector2 RaidFoot(int key,Vector2 aim,float wind,float age){
  if(key==71)return V(12*Pulse(age/.19f),0);
  var stop=aim-RapierTip(RaidImpactPose(key,aim.Y));
  stop.Y=Math.Clamp(stop.Y,-147,16);
  float outAt=key switch{33=>.73f,12=>.62f,66=>.76f,74=>.56f,_=>.64f};
  float thrust=Ease((wind-outAt)/(1-outAt));
  float retreat=Ease((age-(key==33?.035f:.075f))/(key==33?.212f:.287f));
  float height=key switch{12=>102,66=>42,74=>12,33=>24,_=>49};
  return stop*thrust*(1-retreat)-V((key==33?53:26)*Pulse(wind),height*Pulse(thrust)+34*Pulse(retreat));
 }
 bool RaidBody(Vector2 origin){
  if(form>=3||dead>=0||ending||wounded!=null)return false;
  bool active=RaidVisible&&main.CardKey==raidKey;
  if(!active&&(!ScoutVisible||main.Clip!=null||talonPlaying))return false;
  int key=active?raidKey:scoutKey;
  float drag=(float)(clock-scoutTime);
  float ready=scoutStage==0?1-Ease(drag/.17f):Ease(drag/.12f);
  float wind=active?RaidWind:ready*(scoutStage>=2?.51f:.31f);
  float age=active?RaidAge:-1;
  var foot=active?RaidFoot(key,raidAim,wind,age):origin-V(14*ready,0);
  if(key==71||!Silver||!TalonLoaded){
   float u=age<0?wind*.5f:.5f+.5f*Ease(age/.32f);
   Draw(Clips.Heroes[form*3+(key==71||form==1?2:0)].At(u),foot,310);
   return true;
  }
  int pose=active?RaidPose(key,wind,age):scoutStage==0?(drag<.085f?11:12):drag<.062f?9:RaidPose(key,wind,-1);
  if(active&&age is >=0 and <.069f)pose=RaidImpactPose(key,raidAim.Y);
  if(active&&wind>.82f&&age<.065f){
   float streak=age<0?Ease((wind-.82f)/.18f):1-Ease(age/.065f);
   FoilWake(foot,streak,false);
   
  }
  TalonFigure(pose,foot);
  return true;
 }
 void RaidBack(){
  if(RaidVisible&&raidKey is 6 or 33 or 74)SkirmishInk(raidKey,raidAim,raidBeat,RaidWind,RaidAge);
 }
 public static int ScoutMarks(int key,int sorties,int skills)=>key switch{
  6=>skills>0?2:1,71=>sorties>0?3:1,12=>3,66 or 74=>2,_=>1
 };
 void RaidFront(){
  if(dead>=0||form>=3)return;
  if(RaidVisible&&raidKey is 12 or 66 or 71){
   if(raidBeat<0)AmbuscadeInk(raidKey,raidAim,-1,RaidWind,-1);
   else {
    for(int j=0;j<=raidBeat&&j<3;j++){
     float age=(float)(clock-knifeHits[j])*raidSpeed;
     if(age<.42f)AmbuscadeInk(raidKey,knifeMarks[j],j,1,age);
    }
    if(raidLive&&raidKey==71&&raidBeat+1<raidCount)
     AmbuscadeInk(71,raidAim,-raidBeat-2,Ease(RaidAge/.14f),-1);
   }
  }
  if(!ScoutVisible)return;
  float t=(float)(clock-scoutTime);
  float a=scoutStage==0?1-Ease(t/.17f):Ease(t/.12f);
  if(a<.01f)return;
  bool locked=Point(scoutTarget,out var p);
  Vector2 start=V(138,-219);
  int count=ScoutMarks(scoutKey,scoutEgg?.Sorties??0,scoutEgg?.Skills??0);
  var tint=new Color(scoutKey switch{6=>"faad72",12=>"aac886",33=>"b6dafa",66=>"b5a3ff",71=>"91e9df",_=>"ffd183"});
  for(int j=0;j<count;j++){
   float offset=j-(count-1)*.5f;
   var rest=start+V(26-17*MathF.Abs(offset),offset*29);
   var tip=locked?rest.Lerp(p+V(-66,offset*34),a):rest;
   var dir=V(1,offset*.32f).Normalized();
   var root=tip-dir*(24+5*MathF.Sin((float)clock*5+j));
   var h=dir.Orthogonal()*4;
   canvas.DrawColoredPolygon([tip,root+h,root-dir*8,root-h],Alpha(tint,.91f*a));
   canvas.DrawLine(root,tip,Alpha(Colors.White,a),1.5f,true);
   if(locked)canvas.DrawArc(tip,17,-1.22f,1.22f,13,Alpha(tint,.69f*a),2,true);
  }
 }
}
