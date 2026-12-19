using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace WhiteHawk;

public sealed partial class Motion {
 // History records applied damage before the native number and spark. Command.Results
 // arrives later, after the target's hurt animation. No global patch or predicted blocks.
 public enum ClawSurface { Miss, Guard, Break, Wound }
 public static ClawSurface ClawResult(int absorbed,int lost,bool broken){
  if(absorbed>0)return broken||lost>0?ClawSurface.Break:ClawSurface.Guard;
  return lost>0?ClawSurface.Wound:ClawSurface.Miss;
 }
 readonly ClawSurface[] clawSurface=new ClawSurface[3];
 readonly (int blocked,int lost)[] clawDamage=new (int,int)[3];
 readonly bool[] clawDrawn=new bool[3];
 readonly Vector2[] clawStroke=new Vector2[3],clawOrigins=new Vector2[3];
 bool clawLiveRelease;
 // Buffer can hold the attacking command open for the whole status popup.
 // Keep this weight transfer separate from hit count and command scheduling.
 double checkingAt=-90,deniedAt=-90;
 int deniedBeat=-1;
 public static float CheckFoil(float pending,float denied){
  float check=23*Ease((pending-.102f)/.3f);
  if(denied<0)return check;
  float recoil=Ease(denied/.097f);
  return Mathf.Lerp(check,56-22*Ease((denied-.104f)/.233f),recoil);
 }
 bool SlipBody(Vector2 origin){
  bool denied=deniedBeat>=0;
  float wait=(float)(clock-checkingAt);
  if(!denied&&(!talonPlaying||talonBeat!=0||checkingAt<0||wait<=.102f))return false;
  float age=denied?(float)(clock-deniedAt):-1;
  float u=talonPlaying?0:Math.Clamp((float)(clock-talonEnd)/.245f,0,1);
  int beat=denied?deniedBeat:0;
  int pose=denied?6:3;
  var seat=ClawReachFoot(talonPoint,beat);
  float pullback=CheckFoil(wait,age);
  seat.X-=pullback;
  seat=ClawSet(pose,seat,talonPoint,26);
  var foot=FoilHome(seat,u)+origin;
  if(u>.34f&&FoilCrossing(foot.X,FoilFront))pose=13;
  if(u>.78f)pose=fieldMask!=0?0:9;
  var root=foot+RapierRoot(pose);
  var tip=foot+RapierTip(pose);
  bool steer=pose is 3 or 6;
  if(steer){
   // Preserve sword length and keep a visible sliver of air at the point.
   float span=root.DistanceTo(tip);
   // VfxSpawnPosition is the centre, well behind the silhouette.
   // Keep the checked blade clear of it while Buffer is announcing.
   float gap=denied?92+pullback:26+89*Ease((wait-.102f)/.124f);
   var bias=V(Math.Max(0,root.X+span+gap-talonPoint.X),0);
   root-=bias;foot-=bias;
   float pull=age<0?0:Ease(age/.122f)*(1-.72f*Ease((age-.145f)/.25f));
   tip=root+(talonPoint+V(0,74*pull)-root).Normalized()*span;
  }else if(pose==13)tip=foot+ClawReadyPoint(pose,talonPoint.Y,1);
  clawSamples=0;
  GroundInk(V(foot.X,0),90,310,1,false,Math.Max(0,-foot.Y));
  TalonFigure(pose,foot,1,steer||pose==13?tip:null);
  return true;
 }
 int clawReady;
 double clawReadyAt;
 static readonly bool clawBare=string.Equals(System.Environment.GetEnvironmentVariable("WHITEHAWK_VFX_PASS"),"bare",StringComparison.OrdinalIgnoreCase);
 static readonly bool clawTrace=System.Environment.GetEnvironmentVariable("WHITEHAWK_VFX_TRACE")=="1";
 void TraceClaw(string phase,int i=-1){
  if(!clawTrace)return;
  var (absorbed,lost)=i<0?(0,0):clawDamage[i];
  GD.Print($"[WhiteHawk/claw] {phase} serial={foilSerial} hit={i+1}/{talonCount} form={ClawLook} result={(i<0?ClawSurface.Miss:clawSurface[i])} blocked={absorbed} lost={lost} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()} actorMs={(long)(clock*1000)} bare={clawBare}");
 }

 async Task RunClaw(PlayerChoiceContext context,Creature actor,Creature target,AttackCommand command,int serial,int hits){
  bool Active()=>serial==foilSerial&&talonPlaying&&tree!=null&&!broken&&dead<0&&!ending;
  int nextHit=0,pending=-1;
  CombatHistory history=null;
  void Resolve(DamageResult result){
   if(pending<0||result==null||!ReferenceEquals(result.Receiver,target)||!Active())return;
   int i=pending;
   pending=-1;
   int lost=result.UnblockedDamage,absorbed=result.BlockedDamage;
   var surface=ClawResult(absorbed,lost,result.WasBlockBroken);
   clawSurface[i]=surface;
   clawDamage[i]=(absorbed,lost);
   TraceClaw("resolved",i);
   if(surface==ClawSurface.Miss){
    deniedBeat=i;deniedAt=clock;next=0;canvas.QueueRedraw();
    return;
   }
   deniedBeat=-1;checkingAt=-90;
   talonBeat=i+1; impacts[i]=lastBeat=clock;
   clawHits[i]=talonPoint; clawForms[i]=ClawLook;
   talonMetal=absorbed>0;
   CaptureClaw(i);
   next=0; canvas.QueueRedraw();
   if(wounded!=null)WoundClawTone(i,woundHeight>250);
   else TalonSound(3+i);
   if(form is 1 or 2)RiftAudio(form+1,i);
  }
  void Changed(){
   try{
    if(pending>=0&&history.Entries.LastOrDefault() is DamageReceivedEntry e&&
       ReferenceEquals(e.Dealer,actor)&&ReferenceEquals(e.CardSource,command.ModelSource))Resolve(e.Result);
   }catch(Exception ex){Warn(ex);}
  }
  // Non-live history (including a combat-ending blow) may not produce Changed.
  // Use that hit's own completed result once, never another dealer's HP delta.
  void Flush(){
   if(pending<0)return;
   try{
    Resolve(command.Results.ElementAtOrDefault(pending)?.FirstOrDefault(r=>ReferenceEquals(r.Receiver,target)));
   }catch(Exception ex){Warn(ex);}
   pending=-1;
  }
  try{
   try{
    history=CombatManager.Instance?.History;
    if(history!=null)history.Changed+=Changed;
   }catch(Exception ex){Warn(ex);}
   await command.BeforeDamage(async ()=>{
    Flush();
    int i=nextHit++;
    if(!Active()||i>=hits||i>=impacts.Length)return;
    double deadline=Math.Max(talonAt+TalonContact(i,windup),lastBeat+.075);
    float wait=(float)(deadline-clock);
    if(wait>0)await BeatWait(wait);
    if(!Active()||!target.IsAlive)return;
    try{
     if(!Point(target,out var pos))return;
     talonPoint=pos;
     pending=i;
     checkingAt=clock;
     TraceClaw("before",i);
    }catch(Exception ex){Warn(ex);}
   }).Execute(context);
  }finally{
   if(history!=null)history.Changed-=Changed;
   Flush();
   if(serial==foilSerial&&talonPlaying){
    talonPlaying=false;talonEnd=clock;
    bladeEnd=clock;priorBlade=31;
    TraceClaw("end");
   }
  }
 }
}
