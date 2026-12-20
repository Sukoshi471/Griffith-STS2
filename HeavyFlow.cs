using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
namespace WhiteHawk;
public sealed partial class Motion {
 // AttackCommand owns the hit count (including X above five). No artificial hit timers.
 int heavyKey,heavyGeneration,heavyBeat,handKey,handStage;
 const float BorrowRun=.24f;
 double lockArmorAt=-60;
 double heavyStart=-60,heavyImpact=-60,handTime=-60;
 bool heavyLive;
 SteelSample heavyHit;
 void HeavyTrace(string phase,SteelSample h,float error=0){
  if(clawTrace)GD.Print($"[WhiteHawk/steel] {phase} card={heavyKey} serial={-heavyGeneration} form={ClawLook} hit={h.beat+1} slot={h.beat} result={h.surface} lost={h.lost} blocked={h.blocked} error={error:F3} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()}");
 }
 // Never infer the outcome from an existing block icon. The unmodified
 // receiver point is retained for later swings and re-targeting.
 public static Vector2 HeavySurface(Vector2 receiver,int absorbed,int lost)=>
  absorbed>0&&lost==0?receiver-V(86,19):receiver;
 Vector2 HeavyMark()=>heavyHit==null?heavyPoint:HeavySurface(heavyPoint,heavyHit.blocked,heavyHit.lost);
 void HeavyPainted(Vector2 contact){
  if(heavyHit is not {Visible:true,painted:false})return;
  heavyHit.painted=true;
  HeavyTrace("painted",heavyHit,contact.DistanceTo(HeavyMark()));
 }
 Vector2 heavyPoint;
 Creature handTarget;
 float heavyLead,heavySpeed=1;
 bool GutsChasing=>chase.Clip!=null&&chase.Id is 0 or 12&&clock>=chase.Start;
 bool ArmorLatch=>(clock-lockArmorAt)*BandTempo<.52&&chase.Clip==null&&!heavyLive;
 bool HeavyDrawing=>heavyLive&&heavyBeat<0||(clock-heavyImpact)*heavySpeed<.30;
 bool HeavyHandVisible=>handKey!=0&&(handStage!=0||(clock-handTime)*BandTempo<.16);
 bool GutsPerforming=>GutsChasing||ArmorLatch||HeavyDrawing&&(heavyKey!=14||heavyBeat>=0||(clock-heavyStart)*heavySpeed>BorrowRun*heavyLead)||GripBody&&handKey!=14;
 bool ZoddPerforming=>GripBody&&handKey==14||HeavyDrawing&&heavyKey==14;
 bool HeavyMoving=>ArmorLatch||HeavyDrawing||HeavyHandVisible;
 public static float HundredGap(int beat)=>beat switch{0=>.161f,1=>.132f,<4=>.108f,<7=>.083f,_=>0};
 public static void HeavyHand(Creature actor,int key,int stage,Creature target)=>Try(actor,m=>m.SetGrip(actor,key,stage,target));
 public static void HeavyOrder(Creature actor,int key)=>Try(actor,m=>{
  bool own=m.acceptedKey==key&&Committed(key,m.handKey,m.handStage);
  float start=own?m.TakeGrip(key!=76):0;
  if(key==76){m.latchFrom=start;m.lockArmorAt=m.clock;m.HeavySound(76,0,true);m.next=0;}
 });
 public static float HeavyPhase(float elapsed,float lead,float since,int beat)=>
  beat<0?.4f*Math.Clamp(elapsed/lead,0,.999f):.4f+.6f*Math.Clamp(since/.30f,0,1);
 public static async Task HeavyStrike(PlayerChoiceContext ctx,Creature actor,Creature target,int key,AttackCommand cmd){
  Motion fx=null;int generation=0;
  Try(actor,m=>{
   if(m.form>=3||m.dead>=0||!m.Point(target,out var aim))return;
   bool ready=m.acceptedKey==key&&Committed(key,m.handKey,m.handStage);
   m.heavyFrom=ready?m.TakeGrip(false):0;
   generation=++m.heavyGeneration;m.heavyKey=key;m.heavyPoint=aim;
   m.heavyStart=m.clock;m.heavyBeat=-1;m.heavyImpact=-60;m.heavyHit=null;
   m.heavySpeed=m.BandTempo;
   m.heavyLead=key==14?(ready?.22f:.265f):(ready?.293f:.353f);
   m.heavyLive=true;m.next=0;fx=m;
   m.HeavySound(key,-1,false);
  });
  if(fx==null){HeavyOrder(actor,key);await cmd.Execute(ctx);return;}
  // Keep the original BeforeDamage cadence independent of the stamped
  // result. A miss still consumes its command slot but produces no cut.
  CombatHistory history=null;
  int tick=-1,armed=-1;
  double scheduled=fx.heavyStart;
  bool Valid()=>fx.heavyGeneration==generation&&fx.tree!=null&&!fx.broken&&fx.dead<0;
  void Receive(DamageResult result){
   if(armed<0||result==null||!ReferenceEquals(result.Receiver,target)||!Valid())return;
   var hit=new SteelSample{beat=armed,at=fx.clock,point=fx.heavyPoint,resolved=true,placed=true,
    blocked=result.BlockedDamage,lost=result.UnblockedDamage,
    surface=ClawResult(result.BlockedDamage,result.UnblockedDamage,result.WasBlockBroken)};
   armed=-1;
   if(fx.Point(target,out var at))hit.point=at;
   fx.HeavyTrace("resolved",hit);
   if(!hit.Visible)return;
   // Uncapped X can produce several results in a single paint interval.
   // Fold those into one contact. Never replay stale hits on later frames.
   bool merge=fx.heavyHit is {painted:false};
   if(merge)fx.HeavyTrace("merged",fx.heavyHit);
   fx.heavyHit=hit;fx.heavyBeat=hit.beat;fx.heavyPoint=hit.point;
   fx.heavyImpact=hit.at;fx.next=0;
   fx.canvas.QueueRedraw();
   if(!merge)fx.HeavySound(key,hit.beat,hit.Metal);
  }
  void Changed(){
   try{
    if(armed>=0&&history.Entries.LastOrDefault() is DamageReceivedEntry e&&
       ReferenceEquals(e.Dealer,actor)&&ReferenceEquals(e.CardSource,cmd.ModelSource))Receive(e.Result);
   }catch(Exception ex){Warn(ex);}
  }
  void Flush(){
   if(armed<0)return;
   try{
    if(Valid()&&cmd.Results.ElementAtOrDefault(armed) is {} list)
     foreach(var result in list)Receive(result);
   }catch(Exception ex){Warn(ex);}
   armed=-1;
  }
  try{
   try{
    history=CombatManager.Instance?.History;
    if(history!=null)history.Changed+=Changed;
   }catch(Exception ex){Warn(ex);}
   await cmd.BeforeDamage(async ()=>{
    Flush();
    if(!Valid())return;
    if(actor.Player?.RunState?.Players.Count==1){
     float left=(tick<0?fx.heavyLead:HundredGap(tick))/fx.heavySpeed-(float)(fx.clock-scheduled);
     if(left>0)await BeatWait(left);
    }
    if(!Valid())return;
    armed=++tick;scheduled=fx.clock;
    try{
     if(fx.heavyBeat<0&&fx.Point(target,out var aim))fx.heavyPoint=aim;
     fx.next=0;fx.canvas.QueueRedraw();
    }catch(Exception ex){Warn(ex);}
   }).Execute(ctx);
  }finally{
   if(history!=null)history.Changed-=Changed;
   Flush();
   if(fx.heavyGeneration==generation)fx.heavyLive=false;
  }
 }
 void HeavyOverlay(){
  if(dead>=0||form>=3)return;
  float latch=(float)(clock-lockArmorAt)*BandTempo;
  if(ArmorLatch){
   float fade=1-Ease((latch-.36f)/.16f);
   float flex=Mathf.Lerp(latchFrom,1,Ease(latch/.15f))*fade;
   var foot=form is 1 or 2?Vector2.Zero:GripHome(0,flex)+V((24+12*latchFrom*(1-Ease(latch/.15f)))*flex,0);
   if(form==0)Draw(latch<.07f?(latchFrom>.57f?110:109):latch<.16f?108:latch<.32f?110:latch<.41f?109:108,foot,248+75*flex,FieldSlot(fieldMask,0)<0?flex:.91f+.09f*flex);
   for(int i=0;i<5;i++){
    float t=(latch-i*.032f)/.21f;
    if(t<0||t>=1)continue;
    var rib=foot+V(0,-195+i*27);
    for(int sign=-1;sign<=1;sign+=2){
     var tip=rib+V(sign*(145*(1-Ease(t)) + 6),0);
     var back=tip+V(sign*(84-5*i),-33);
     canvas.DrawColoredPolygon([tip,back,back+V(0,16),tip+V(sign*23,17)],Alpha(ArmorInk,1-t));
     canvas.DrawLine(tip,back,Alpha(ArmorCinder,1-t),3,true);
    }
   }
   if(latch>.12f&&latch<.34f)IronSparks(foot+V(0,-174),(latch-.12f)/.22f,ArmorCinder,fade,14);
  }
  float since=(float)(clock-heavyImpact)*heavySpeed;
  if(HeavyDrawing&&!ArmorLatch){
   if(heavyHit is {painted:false})since=0;
   float u=HeavyPhase((float)(clock-heavyStart)*heavySpeed,heavyLead,since,heavyBeat);
   HeavyInk(heavyKey,HeavyMark(),u,heavyBeat,heavyBeat<0?(u-.4f)*heavyLead/.4f:since);
  }
  DrawGrip();
 }
}
