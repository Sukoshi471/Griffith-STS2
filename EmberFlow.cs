namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsEmber(int key)=>key is 38 or 40 or 41 or 60 or 61 or 70 or 90;
 public static bool EmberForecast(int key,bool supplied,bool acted,int others)=>key switch{
  40=>supplied,61=>acted,90=>others>=3,_=>false
 };
 static bool EmberReady(Creature actor,int key,bool held){
  var egg=actor.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  int cards=actor.Player?.PlayerCombatState?.Hand.Cards.Count??0;
  return EmberForecast(key,egg?.SupplyReady==true,egg?.VanguardActed==true,cards-(held?1:0));
 }
 int emberGainKey,emberKey,wickKey,wickStage,emberGeneration,emberGain,offeringNext;
 float emberSpeed=1,releaseHeat;
 double wickAt=-80,emberStart=-80,emberPaid=-80,emberGainAt=-80,lastOffer=-80;
 bool wickReady,emberReady,emberPending;
 readonly double[] offeringTimes=[-80,-80,-80];
 readonly int[] offeringKinds=new int[3];
 bool WickVisible=>wickKey!=0&&(wickStage switch{0=>clock-wickAt<.16,3=>clock-wickAt<.55,_=>true});
 float wickCancel;
 public static float SceneHeat(int stage,float elapsed,float atCancel)=>stage switch{
  0=>atCancel*(1-Ease(elapsed/.16f)),3=>.6f,_=>.6f*Ease(elapsed/.14f)
 };
 float WickHeat=>SceneHeat(wickStage,(float)(clock-wickAt),wickCancel);
 float EmberAge=>emberPending?-1:(float)(clock-emberPaid)*emberSpeed;
 float EmberWind=>emberPending?Mathf.Lerp(releaseHeat,1,Math.Clamp((float)(clock-emberStart)*emberSpeed*1000/Math.Max(1,SceneLead(emberKey)),0,1)):1;
 bool EmberVisible=>emberKey!=0&&(emberPending||EmberAge<(IsEmber(emberKey)?.54f:.58f));
 bool EmberMoving=>TombMoving||EscapeMoving||awaitPartner||clock-maskAt<.84||clock-pageAt<.72||clock-claspAt<.72||clock-lastSupply<.57||EmberVisible||WickVisible||clock-lastOffer<.46||clock-emberGainAt<.51;
 void EmberHand(Creature actor,int key,int stage){
  if(dead>=0||form>=3)return;
  if(stage==4){
   if(key==40&&wickKey==40)supplyHeld=null;
   if(wickKey==key){releaseHeat=wickStage==0?0:WickHeat;wickKey=0;next=0;}
   else releaseHeat=0;
   return;
  }
  if(stage is 0 or 3&&(key!=wickKey||wickStage==0))return;
  bool start=!WickVisible||wickStage==0||wickKey!=key;
  if(start)ArmStudy(key);
  if(start&&key==90)wagerMarks=WagerMarks(actor.Player?.PlayerCombatState?.Hand.Cards.Count??0,true);
  if(key==40)SupplyHand(actor,stage,start);
  else if(start)supplyHeld=null;
  if(stage==0)wickCancel=WickHeat;
  if(start||stage is 0 or 3)wickAt=clock;
  wickKey=key;wickStage=stage;next=0;
  if(start){heldBond=IsBond(key)||IsMarch(key)?BondOwner(actor):null;wickReady=IsEmber(key)&&EmberReady(actor,key,true);SceneSound(key,-2);}
 }
 public static async Task EmberPlay(Creature actor,int key){
  Motion fx=null;int serial=0;
  Try(actor,m=>{
   if(m.form>=3||m.dead>=0)return;
   if(m.acceptedKey!=key)m.releaseHeat=0;
   m.bondSnapshot=IsBond(key)?BondOwner(actor)?.BondMask(key)??0:0;
   m.emberReady=IsMarch(key)?MarchReady(key,BondOwner(actor)):IsEmber(key)&&EmberReady(actor,key,false);
   m.emberSpeed=m.BandTempo;m.emberStart=m.clock;m.emberPending=true;m.emberKey=key;m.Drill(key);m.OpenStudy(key);
   serial=++m.emberGeneration;m.next=0;fx=m;m.SceneSound(key,-1);
  });
  if(fx==null)return;
  try{
   if(actor.Player?.RunState?.Players.Count==1){
    float lead=SceneLead(key)*.001f/fx.emberSpeed;
    await BeatWait(lead);
   }
  }finally{
   if(fx.emberGeneration==serial){fx.emberPending=false;fx.emberPaid=fx.clock;fx.next=0;}
  }
 }
 // Reward time is independent of the original play: a hand choice can stay open indefinitely.
 public static void EmberEnergy(Creature actor,int key,int amount)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||amount<=0)return;
  m.emberGainKey=key;m.emberGain=Math.Min(amount,2);m.emberGainAt=m.clock;m.next=0;if(IsBond(key)||key==16)m.BondSound(-1,4);else if(key!=70&&EscapeSpan(key)==0)m.EmberSound(key,0);
 });
 public static void Offering(Creature actor,int kind)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3)return;
  // A whole-hand discard can emit several callbacks in one frame. Coalesce
  // identical signs without suppressing a book, armour or first-burn reward.
  for(int i=0;i<3;i++)if(m.offeringKinds[i]==kind&&m.clock-m.offeringTimes[i]<.065)return;
  int lane=m.offeringNext;
  m.offeringTimes[lane]=m.lastOffer=m.clock;m.offeringKinds[lane]=kind;
  m.offeringNext=(lane+1)%3;m.next=0;m.EmberSound(kind,1);
 });
 public static int EmberPose(int key,float wind,float age){
  if(age>=.34f)return 12;
  if(age>=.21f)return key is 38 or 60?17:11;
  if(age>=0)return key switch{38=>14,40=>9,41=>10,60=>16,61=>17,70=>13,_=>15};
  if(wind<.24f)return 9;
  if(wind<.52f)return key is 60 or 61?15:10;
  return key switch{38 or 70=>13,60=>16,61=>17,90=>14,_=>11};
 }
 bool EmberBody(Vector2 origin){
  if(form>=3||dead>=0||wounded!=null||ending||talonPlaying)return false;
  bool active=EmberVisible&&main.CardKey==emberKey;
  if(!active&&(!WickVisible||main.Clip!=null))return false;
  float wind=active?EmberWind:WickHeat,age=active?EmberAge:-1;
  int key=active?emberKey:wickKey;
  if(key is 50 or 54 or 55 or 81)return false;
  float move=wind*(1-Ease((age-.08f)/.34f));
  float step=key switch{41 or 44 or 73=>38,61 or 82=>-43,70 or 84=>27,90 or 59=>-28,_=>-9};
  var foot=origin+V(step*move,key==70?-13*Pulse(age/.34f):0);
  if(IsCrest(key)){CrestBody(key,origin,wind,age);return true;}
  if(IsMarch(key)){MarchBody(key,origin,wind,age);return true;}
  if(IsBond(key)){BondBody(key,origin,wind,age);return true;}
  if(Silver&&TalonLoaded)TalonFigure(IsChoice(key)?ChoicePose(key,wind,age):EmberPose(key,wind,age),foot);
  else Draw(Clips.Heroes[form*3+(key is 23 or 43 or 44 or 60 or 73 or 75?1:2)].At(age<0?.48f*wind:.5f+.5f*Ease(age/.37f)),foot,310);
  return true;
 }
 void EmberBackdrop(){
  if(form>=3||dead>=0)return;
  if(wickKey==40&&WickVisible&&supplyHeld!=null){supplyKind=supplyHeld.SupplySource;wickReady=supplyKind>=0;}
  if(EmberVisible)SceneInk(emberKey,EmberWind,EmberAge,emberReady);
  else if(WickVisible&&WickHeat>.01f)SceneInk(wickKey,WickHeat,-1,IsMarch(wickKey)?MarchReady(wickKey,heldBond):wickReady);
 }
 public static Vector2 EmberSpark(int index,float t){
  float u=Ease(t);
  return V(172+index*49,-136-index*21).Lerp(V(26,-184),u)+V(0,-(88+index*35)*Pulse(u));
 }
 void OfferingPaint(){
  if(form>=3||dead>=0)return;
  PaintSupplies();
  EscapePaint();
  PaintTomb();
  WagerForecast();
  PaintBallroom();
  float speed=BandTempo;
  for(int i=0;i<3;i++){
   float age=(float)(clock-offeringTimes[i])*speed;
   if(age<.46f)OfferingInk(offeringKinds[i],i,age);
  }
  for(int i=0;i<emberGain;i++){
   float t=((float)(clock-emberGainAt)*speed-.094f*i)/.41f;
   if(t<=0||t>=1)continue;
   Vector2 At(float q)=>emberGainKey==40?SupplyCinder(q):EmberSpark(i,q);
   var p=At(t);
   float a=Pulse(t);
   var gold=Alpha(new Color("ffca55"),a);
   canvas.DrawLine(At(t-.1f),p,gold,3,true);
   canvas.DrawCircle(p,14,Alpha(new Color("ad4a12"),a*.84f));
   canvas.DrawArc(p,14,0,Mathf.Tau,23,gold,2,true);
   canvas.DrawColoredPolygon([p+V(6,-13),p+V(-8,1),p+V(-1,1),p+V(-5,12),p+V(8,-2),p+V(2,-2)],Alpha(Colors.White,a));
  }
 }
}
