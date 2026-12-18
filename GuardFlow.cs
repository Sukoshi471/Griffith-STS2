namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsGuard(int key)=>key is 1 or 2 or 7 or 10 or 13 or 20 or 34 or 49;
 int guardKey,guardBeat,guardSerial,shieldKey,shieldStage,millMoved,millArmed,trapLane;
 double guardAt=-80,guardPulse=-80,shieldAt=-80,millAt=-80,lastTrap=-80;
 float guardRate=1;
 bool guardPending;
 readonly double[] shieldHits=[-80,-80,-80,-80];
 float releaseLift;
 int releaseKey;
 double releaseAt=-80;
 sealed class TrapFlash {
  public double Start=-80;
  public int Key;
  public bool Echo;
  public readonly List<Vector2> Points=new();
 }
 readonly TrapFlash[] trapSlots=[new(),new(),new(),new(),new(),new()];
 bool ShieldHeld=>shieldKey!=0&&(shieldStage switch{0=>clock-shieldAt<.16,3=>clock-shieldAt<.55,_=>true});
 float GuardAge=>(float)(clock-guardPulse)*guardRate;
 bool GuardVisible=>guardKey!=0&&(guardPending||guardBeat>=0&&GuardAge<.46f);
 bool GuardMoving=>TrapHoverMoving||ShieldHeld||GuardVisible||clock-millAt<.55||clock-lastTrap<.45;
 float GuardWind=>guardBeat>=0?1:Mathf.Lerp(releaseLift,1,Math.Clamp((float)(clock-guardAt)*guardRate*1000/Math.Max(1,GuardLeadMs(guardKey)),0,1));
 float shieldFrom;
 float ShieldLift=>ForecastFade(shieldFrom,(float)(clock-shieldAt),shieldStage==0?.16f:.155f,shieldStage==0);
 void GuardHand(int key,int stage){
  if(form>=3||dead>=0)return;
  if(stage==4){
   if(shieldKey==key){releaseAt=clock;releaseKey=key;releaseLift=shieldStage==0?0:ShieldLift*.56f;shieldKey=0;next=0;}
   return;
  }
  if(stage is 0 or 3&&(key!=shieldKey||shieldStage==0))return;
  bool start=!ShieldHeld||shieldKey!=key||shieldStage==0;
  if(start||stage is 0 or 3){
   shieldFrom=ShieldHeld&&shieldKey==key?ShieldLift:0;
   shieldAt=clock;
  }
  if(start&&key!=10)GuardSound(key,-2);
  shieldKey=key;shieldStage=stage;next=0;
 }
 public static float GuardGap(int key,int step)=>step==0?GuardLeadMs(key)*.001f:step<5?.096f:0;
 // Preserve native block modifiers and X repetitions. Only a positive native
 // result closes the shield. The visual clock never pays for another block.
 public static async Task GuardBlock(Creature actor,CardPlay play,int key,int amount,int step,bool ally){
  Motion fx=null;int serial=0;
  Try(actor,m=>{
   if(m.dead>=0||m.form>=3)return;
   if(step==0||m.guardKey!=key){
    m.guardKey=key;m.guardBeat=-1;m.guardPulse=-80;m.guardRate=m.BandTempo;
    Array.Fill(m.shieldHits,-80d);
    if(m.releaseKey!=key||m.clock-m.releaseAt>.08)m.releaseLift=0;
    m.releaseKey=0;m.guardAt=m.clock;m.guardSerial++;m.GuardSound(key,-1);
   }
   m.guardPending=true;m.next=0;serial=m.guardSerial;fx=m;
  });
  try{
   if(fx!=null&&actor.Player?.RunState?.Players.Count==1){
    float gap=GuardGap(key,step)/fx.guardRate;
    float left=gap-(float)(fx.clock-(step==0?fx.guardAt:fx.guardPulse));
    if(left>0)await BeatWait(left);
   }
   var gained=await CreatureCmd.GainBlock(actor,amount,ValueProp.Move,play,false);
   if(gained<=0||fx==null)return;
   Try(actor,m=>{
    if(m!=fx||m.guardSerial!=serial||m.dead>=0)return;
    int slot=GuardSlot(++m.guardBeat,ally);
    m.shieldHits[slot]=m.guardPulse=m.clock;
    m.GuardSound(key,ally?1:0);m.next=0;
   });
  }finally{if(fx!=null&&fx.guardSerial==serial)fx.guardPending=false;}
 }
 public static void MusterResult(Creature actor,int moved,int armed)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3)return;
  m.millAt=m.clock;m.millMoved=moved;m.millArmed=Math.Clamp(armed,0,moved);
  m.next=0;if(moved>0)m.GuardSound(-1,m.millArmed>0?3:2);
 });
 public static int TrapFocus(int key)=>key switch{46=>2,3 or 6 or 29 or 66=>1,1 or 13 or 36 or 71 or 73=>0,_=>-1};
 public static void FireTrap(Creature actor,Creature target,int key,bool echo=false)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||TrapFocus(key)<0)return;
  var flash=m.trapSlots[m.trapLane];
  m.trapLane=(m.trapLane+1)%m.trapSlots.Length;
  flash.Key=key;flash.Echo=echo;
  m.CaptureTrap(flash.Points,actor,target,key);
  flash.Start=m.lastTrap=m.clock;m.next=0;
  if(echo)m.TrapVoice(key,4);else m.GuardSound(key,4);
 });
 public static int GuardPose(int key,float wind,float age){
  if(age>=0){
   if(age>.34f)return 12;
   if(age>.235f)return 11;
   if(age>.12f)return key switch{20 or 34=>17,7 or 49=>13,13=>10,_=>15};
   return key switch{1 or 10=>16,2 or 13=>14,7 or 49=>13,20=>17,_=>15};
  }
  if(wind<.18f)return 9;
  if(wind<.44f)return 10;
  return key switch{7 or 13=>13,20 or 34=>wind<.7f?15:16,49=>11,2=>14,_=>wind<.72f?13:15};
 }
 bool GuardBody(Vector2 origin){
  if(dead>=0||wounded!=null||form>=3||ending||talonPlaying)return false;
  bool active=GuardVisible&&main.CardKey==guardKey;
  if(!active){
   if(main.Clip!=null)return false;
   if(!ShieldHeld){
    float t=(float)(clock-lastTrap)/.28f;
    if(t>=1||intent!=0||MusterVisible||ScoutVisible||SignVisible||HeavyHandVisible)return false;
    Draw(Clips.Heroes[form*3+2].At(t),origin+V(9*Pulse(t),0),310);return true;
   }
  }
  int key=active?guardKey:shieldKey;
  float wind=active?GuardWind:ShieldLift*.56f;
  float age=active&&guardBeat>=0?GuardAge:-1;
  float press=wind*(1-Ease((age-.085f)/.31f));
  float drift=key switch{20 or 34=>-36,2 or 13=>27,7 or 49=>-9,_=>7};
  var foot=origin+V(drift*press-13*Pulse(age/.14f),0);
  if(Silver&&TalonLoaded)TalonFigure(GuardPose(key,wind,age),foot);
  else Draw(Clips.Heroes[form*3+1].At(age<0?.49f*wind:.5f+.5f*Ease(age/.36f)),foot,310);
  return true;
 }
 void GuardBackdrop(){
  if(form>=3||dead>=0)return;
  if(GuardVisible){
   if(guardBeat<0)GuardInk(guardKey,-1,GuardWind,-1,false);
   for(int slot=0;slot<shieldHits.Length;slot++){
    float age=(float)(clock-shieldHits[slot])*guardRate;
    if(age<.46f)GuardInk(guardKey,slot,1,age,slot==3);
   }
  }else if(ShieldHeld&&ShieldLift>.01f)GuardInk(shieldKey,-1,ShieldLift*.56f,-1,false);
 }
 void MusterPaint(){
  if(form>=3||dead>=0)return;
  DrawWall();TrapCursorPaint();
  float age=(float)(clock-millAt)*BandTempo;
  if(age<.55f)MusterInk(millMoved,millArmed,age);
  if(clock-lastTrap>=.45)return;
  for(int i=0;i<trapSlots.Length;i++){
   int lane=(trapLane+i)%trapSlots.Length;
   var flash=trapSlots[lane];
   float since=(float)(clock-flash.Start)*BandTempo;
   if(since<.45f)foreach(var p in flash.Points){
    TrapInk(flash.Key,p,lane%3,since);
    if(flash.Echo)TrapEchoInk(flash.Key,p,lane%3,since);
   }
  }
 }
}
