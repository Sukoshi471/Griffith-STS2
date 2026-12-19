using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 readonly double[] steelAt=new double[5];
 readonly Vector2[] steelPoint=new Vector2[5];
 readonly bool[] steelPlate=new bool[5];
 int steelRecorded;
 public static float SwordAge(double now,double stamp,int recorded,int index,float fallback)=>
  index<recorded?(float)Math.Max(0,now-stamp):fallback;
 float SteelAge(int index,float fallback)=>SwordAge(clock,steelAt[index],steelRecorded,index,fallback);
 Vector2 SteelPoint(int index,Vector2 fallback)=>index<steelRecorded?steelPoint[index]:fallback;
 bool SteelPlate(int index)=>index<steelRecorded?steelPlate[index]:main.Metal;

 // One slot for every intended recipient. A fan can hit an unguarded enemy,
 // crack a shield and miss a third enemy in the same command. Keep the results
 // separate even though the gesture and its sound happen only once.
 sealed class SteelSample {
  internal Creature target;
  internal int beat,slot,lost,blocked;
  internal double at;
  internal Vector2 point,launch;
  internal ClawSurface surface;
  internal bool resolved,painted,placed,lethal;
  internal bool Visible=>placed&&resolved&&surface!=ClawSurface.Miss;
  internal bool Metal=>surface is ClawSurface.Guard or ClawSurface.Break;
 }
 readonly List<SteelSample> steelSamples=new(5);
 int steelLease=-1;
 bool SteelBound=>steelLease==steelSerial;
 void TraceSteel(string phase,SteelSample sample,float error=0){
  if(!clawTrace)return;
  GD.Print($"[WhiteHawk/steel] {phase} card={main.Style?.Key} serial={steelSerial} form={ClawLook} hit={sample.beat+1} slot={sample.slot} result={sample.surface} lost={sample.lost} blocked={sample.blocked} lethal={sample.lethal} error={error:F3} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()}");
 }
 void SteelPainted(SteelSample sample,float error=0){
  if(sample==null||!sample.Visible||sample.painted)return;
  sample.painted=true;
  TraceSteel("painted",sample,error);
 }
 SteelSample SteelSingle(int beat){
  if(SteelBound)foreach(var s in steelSamples)if(s.beat==beat&&s.Visible)return s;
  return null;
 }
 // The scope is armed at the old BeforeDamage boundary. Resolving an
 // entry never awaits, advances the command, or reschedules the next beat.
 async Task RunSword(PlayerChoiceContext ctx,Creature actor,int key,AttackCommand cmd){
  int serial=steelSerial;
  steelLease=serial;steelSamples.Clear();main.Metal=false;
  steelSync=true;steelNext=0;
  int armed=-1;
  CombatHistory history=null;
  bool Current()=>steelSerial==serial&&tree!=null&&!broken&&main.Clip!=null&&dead<0&&!ending;
  void Prepare(Creature receiver){
   if(receiver==null)return;
   var s=new SteelSample{target=receiver,beat=armed,slot=steelSamples.Count};
   s.placed=Point(receiver,out s.point);
   if(s.placed&&key!=32){main.Aim=s.point;main.HasAim=true;}
   steelSamples.Add(s);
  }
  void Receive(DamageResult result){
   if(result?.Receiver==null||armed<0||!Current())return;
   // HittableEnemies is the UI prediction. The native all-opponents
   // command can still hit a living non-selectable enemy. Only the actual
   // source-matched receipt can add it. Flush may send that receipt twice.
   if(key==32){
    bool known=false;
    foreach(var candidate in steelSamples)
     if(candidate.beat==armed&&ReferenceEquals(candidate.target,result.Receiver)){known=true;break;}
    if(!known)Prepare(result.Receiver);
   }
   foreach(var s in steelSamples){
    if(s.beat!=armed||s.resolved||!ReferenceEquals(s.target,result.Receiver))continue;
    s.resolved=true;s.at=clock;s.lethal=result.WasTargetKilled;
    s.lost=result.UnblockedDamage;s.blocked=result.BlockedDamage;
    s.surface=ClawResult(s.blocked,s.lost,result.WasBlockBroken);
    if(Point(s.target,out var p)){s.placed=true;s.point=p;}
    TraceSteel("resolved",s);
    if(!s.Visible)return;
    bool first=armed>=steelRecorded;
    if(first){
     steelAt[armed]=clock;
     steelPoint[armed]=s.point;
     steelPlate[armed]=s.Metal;
     steelRecorded=armed+1;
     main.Metal=s.Metal;
     if(key!=32){main.Aim=s.point;main.HasAim=true;}
    }
    if(key==32){main.Targets.Add(s.point);ReceiveWind(s);}
    next=0;canvas.QueueRedraw();
    if(first){
     if(key==32&&OwnGuts){
      if(!CourtProof)PlayWave(s.Metal?"Greatsword_Plate_3":"Greatsword_Body_3",.119f,-9);
     }else if(key!=32||!CourtProof)SteelHit(key,armed,s.Metal);
     if(form is 1 or 2)RiftAudio(form+1,armed);
    }
    return;
   }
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
    if(Current()&&cmd.Results.ElementAtOrDefault(armed) is {} results)
     foreach(var result in results)Receive(result);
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
    if(!Current())return;
    int beat=steelNext;
    if(beat>=main.Hits)return;
    float stamp=Contact(main,beat,false)*main.Duration;
    float left=(float)(main.Start+stamp-clock);
    if(left>0)await BeatWait(left);
    if(!Current())return;
    armed=beat;
    steelNext++;main.Next=steelNext;
    main.Start=clock-stamp;
    bladeEnd=main.Start+main.Duration;
    next=0;
    try{
     main.Metal=false;
     if(key==32){
      main.Targets.Clear();
      if(cmd.SingleTarget!=null)Prepare(cmd.SingleTarget);
      else foreach(var enemy in actor.CombatState.HittableEnemies)Prepare(enemy);
      AdjustTargets(actor,cmd.SingleTarget);
     }else Prepare(cmd.SingleTarget);
     canvas.QueueRedraw();
    }catch(Exception ex){Warn(ex);}
   }).Execute(ctx);
  }finally{
   if(history!=null)history.Changed-=Changed;
   Flush();
   if(steelSerial==serial){
    foreach(var sample in steelSamples)sample.target=null;
    FinishSword();
   }
  }
 }
 public static float SwordDuration(Duel style,int actual)=>actual<=0?0:style.Seconds+.115f*(actual-1);
 void FinishSword(){
  steelSync=false;
  if(main.Clip==null||steelNext>=main.Hits)return;
  if(steelNext==0||main.Style==null){main.Clip=null;return;}
  // All contact times in seconds are independent of the planned total.
  // Shorten the combo without re-starting the final hit or its sound.
  main.Hits=main.Next=steelNext;
  main.Duration=SwordDuration(main.Style,steelNext);
  bladeEnd=main.Start+main.Duration;
  next=0;
 }
}
