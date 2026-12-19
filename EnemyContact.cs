using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
namespace WhiteHawk;
public sealed partial class Motion {
 // The wind-up, actual recipient, and damage can all differ (notably on
 // Warp). One mark per confirmed result, even if the attack clip has
 // already ended. Lifetime is owned by this actor's canvas.
 sealed class EnemyMark {
  public Vector2 pin;
  public int move,serial,index,loss,blocked;
  public ClawSurface kind;
  public double at;
  public bool drawn;
 }
 readonly List<EnemyMark> enemyMarks=new(6);
 int enemyOrder,enemyCount,enemyMove;
 bool enemyAccepting;
 // On a lethal strike combat teardown may skip AfterDamageReceived.
 // Observe the command's damage history only while that command owns
 // the turn. No timer, predicted damage or substitute target.
 sealed class LethalObserver:IDisposable {
  CombatHistory history;
  readonly Creature dealer;
  Creature finalTarget;
  internal LethalObserver(Creature owner){
   dealer=owner;
   try{
    history=CombatManager.Instance?.History;
    if(history!=null)history.Changed+=Observe;
   }catch(Exception e){GD.PushWarning("[WhiteHawk/boss] observer "+e.Message);}
  }
  void Observe(){
   try{
    if(history?.Entries.LastOrDefault() is DamageReceivedEntry receipt&&ReferenceEquals(receipt.Dealer,dealer)&&receipt.Result.WasTargetKilled){
     finalTarget=receipt.Receiver;
     BossResult(dealer,receipt.Receiver,receipt.Result);
    }
   }catch(Exception e){GD.PushWarning("[WhiteHawk/boss] receipt "+e.Message);}
  }
  public void Dispose(){
   try{
    if(history!=null)history.Changed-=Observe;
    // A removed player can miss the relic callback. Once the actual
    // damage command has finished, recheck the final recipient. A
    // buffer, a revive or a deflection must never hide the living team.
    if(dealer.Monster is GodHand&&finalTarget is {IsDead:true})
     ConfirmDefeat(finalTarget);
   }
   catch(Exception e){GD.PushWarning("[WhiteHawk/boss] release "+e.Message);}
   history=null;
  }
 }
 internal static IDisposable ObserveLethal(Creature dealer)=>new LethalObserver(dealer);
 DamageResult lastEnemyResult;
 void ArmEnemy(int id,int expected){
  lastEnemyResult=null;enemyOrder++;enemyCount=0;enemyMove=id;enemyAccepting=expected>0;
 }
 internal static void EndEnemy(Creature dealer)=>Try(dealer,m=>{m.enemyAccepting=false;m.lastEnemyResult=null;});
 void EnemyTrace(EnemyMark h,string phase){
  if(clawTrace)GD.Print($"[WhiteHawk/boss] {phase} card={h.move} serial={h.serial} form={form} hit={h.index+1} result={h.kind} lost={h.loss} blocked={h.blocked} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()}");
 }
 internal static void BossResult(Creature dealer,Creature target,DamageResult result)=>Try(dealer,m=>{
  if(m.form<3||!m.enemyAccepting||m.dead>=0||result==null||ReferenceEquals(result,m.lastEnemyResult))return;
  if(!m.Point(target,out var anchor))return;
  var kind=ClawResult(result.BlockedDamage,result.UnblockedDamage,result.WasBlockBroken);
  if(kind==ClawSurface.Miss)return;
  m.lastEnemyResult=result;
  m.main.Aim=anchor;m.main.HasAim=true;m.main.Metal=result.WasFullyBlocked;
  var hit=new EnemyMark{pin=anchor,move=m.enemyMove,serial=m.enemyOrder,index=m.enemyCount++,
              loss=result.UnblockedDamage,blocked=result.BlockedDamage,kind=kind,at=m.clock};
  if(m.form==5)m.CourtReceipt(hit);
  m.enemyMarks.Add(hit);m.EnemyTrace(hit,"resolved");
  m.next=0;m.canvas.QueueRedraw();
  // Slan and Conrad use short impacts, one per confirmed result.
  if(m.form==5&&hit.move is 1 or 2){
   m.main.Next=2;
   m.SoundCourtHit(hit);
  }else if(hit.index==0){
   m.main.Next=2;
   m.PlayWave(BossCue(m.form,hit.move,m.main.Metal?2:1),0,-9);
  }
 });
 public static float EnemySpan(int model,int move)=>model==5&&move==2?.116f:
    model==4&&move==3?.234f:model==3&&move==2?.265f:.183f;
 void EnemyContacts(){
  for(int i=enemyMarks.Count-1;i>=0;i--){
   var h=enemyMarks[i];
   float t=h.drawn?(float)(clock-h.at)/EnemySpan(form,h.move):0;
   if(t>=1||dead>=0){enemyMarks.RemoveAt(i);continue;}
   var p=h.pin;
   float a=1-Ease(t);
   var ink=new Color(Clips.Bosses[form-3][h.move].Ink);
   if(form==5&&h.move==2)CouncilLash(LashRoot(),p+V(h.loss>0?4:59,(h.index%6-2)*10),h.index,LashLength(t),t,1);
   if(h.blocked>0){
    bool brokenPlate=h.kind==ClawSurface.Break;
    // Remain on the incoming (right) side of the player. A deflected
    // edge runs UP the shield, away from the health and status bars.
    var rim=p+V(51,9);var axis=V(.14f,-1);
    for(int side=-1;side<=1;side+=2){
     float split=side==1&&brokenPlate?Ease(t):0;
     var lip=rim+V(-19*split,-26*split);
     var far=lip+axis.Rotated(-.62f*split)*(side*(48+21*t));
     var metal=V(9,1);
     canvas.DrawColoredPolygon([lip,lip+metal,far+V(15,1),far],Alpha(new Color("315681"),a*.86f));
     canvas.DrawLine(lip+metal,far+V(15,1),Alpha(ice,a),2.8f,true);
    }
    ChipSpray(rim,V(.48f,-.81f),t,ice,.88f,4,h.index,false);
   }
   if(form==3&&h.move is 1 or 2)BeastContact(p,h.move,t,h.loss<=0);
   else if(h.loss>0){
    if(form==5){
     if(h.move==0){
      // Eyelids close over their local pupil, then fall into a dry crease.
      var eye=p+V(0,-7);
      var half=V(46*(1-t),-6);
      var lid=V(0,19*a);
      // A shut lid has no surface. Leave only the dry crease.
      if(lid.Y>.55f&&half.X>1)canvas.DrawColoredPolygon([eye-half,eye-lid,eye+half,eye+lid],Alpha(ironBlack,a));
      canvas.DrawPolyline([eye-half,eye-lid,eye+half],Alpha(ink,a),3,true);
      canvas.DrawLine(eye-lid*.7f,eye+lid*.7f,Alpha(hotSpine,a),2,true);
     }else if(h.move==1){
      var floor=p+V(5,48);
      for(int s=-1;s<=1;s+=2)SignatureArc(floor+V(s*13,-11),s*.92f,38,6,s*12,t,ink,1);
     }else if(h.move==2){
      var offset=V(0,(h.index%6-2)*10);
      SignatureArc(p+offset,h.index%2==0?-.55f:.74f,110,8,18,t,ink,1);
     }else RiftGate(p,116*(1-t),a,t*6,true);
    }else if(form==4){
     if(h.move==3)RiftGate(p,145*(1-t),a,t*6,false);
     else {
      var d=h.move==0?V(-1,-.11f):h.move==1?V(-.83f,.55f):V(-.97f,.21f);
      SignatureArc(p,d.Angle(),h.move==1?158:108,h.move==0?19:9,h.move==1?27:4,t,ink,1);
      ChipSpray(p,d,t,hotSpine,a,4,h.move,false);
     }
    }else{
     const float descent=2.47f;
     SignatureArc(p,descent,131,17,24,t,ink,1);
     ChipSpray(p,Vector2.Right.Rotated(descent),t,ink,a,6,h.move,true);
    }
   }
   if(!h.drawn){h.drawn=true;EnemyTrace(h,"painted");}
  }
 }
}
