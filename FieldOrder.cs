using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 // The last strike may be shielded or lethal. Capture the anchors now,
 // but never announce them until this command actually dealt damage.
 sealed class FieldHit {
  public Vector2 point;
  public int card,serial,beat,slot,loss,blocked;
  public bool drawn;
  public ClawSurface surface;
  public double at;
 }
 readonly List<FieldHit> fieldHits=new(6);
 void TraceField(FieldHit h,string phase){
  if(clawTrace)GD.Print($"[WhiteHawk/steel] {phase} card={h.card} serial={h.serial} form={ClawLook} hit={h.beat+1} slot={h.slot} result={h.surface} lost={h.loss} blocked={h.blocked} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()}");
 }
 async Task FieldOrder(PlayerChoiceContext ctx,Creature actor,AttackCommand cmd,int key,int serial,
                       Func<bool> active,Func<Task> anticipate,Action<FieldHit,bool> respond){
  CombatHistory history=null;
  var candidates=new List<(Creature who,Vector2 pin)>(4);
  int beat=-1;
  bool reacted=false;
  void Prepare(Creature enemy){
   if(enemy!=null&&Point(enemy,out var pin))candidates.Add((enemy,pin));
  }
  void Receive(DamageResult r){
   if(r==null||r.Receiver==null||!active())return;
   for(int slot=0;slot<candidates.Count;slot++){
    var (who,point)=candidates[slot];
    if(!ReferenceEquals(who,r.Receiver))continue;
    candidates[slot]=default;
    var result=ClawResult(r.BlockedDamage,r.UnblockedDamage,r.WasBlockBroken);
    if(result==ClawSurface.Miss)return;
    var h=new FieldHit{point=point,card=key,serial=serial,beat=beat,slot=slot,at=clock,
                        loss=r.UnblockedDamage,blocked=r.BlockedDamage,surface=result};
    fieldHits.Add(h);TraceField(h,"resolved");
    bool first=!reacted;reacted=true;
    respond(h,first);next=0;canvas.QueueRedraw();return;
   }
  }
  void Changed(){
   try{
    if(candidates.Count>0&&history.Entries.LastOrDefault() is DamageReceivedEntry e&&
       ReferenceEquals(e.Dealer,actor)&&ReferenceEquals(e.CardSource,cmd.ModelSource))Receive(e.Result);
   }catch(Exception ex){Warn(ex);}
  }
  void Close(){
   try{
    if(beat>=0&&candidates.Count>0&&active()&&cmd.Results.ElementAtOrDefault(beat) is {} group)
     foreach(var r in group)Receive(r);
   }catch(Exception ex){Warn(ex);}
   candidates.Clear();
  }
  try{
   try{history=CombatManager.Instance?.History;if(history!=null)history.Changed+=Changed;}
   catch(Exception ex){Warn(ex);}
   await cmd.BeforeDamage(async ()=>{
    Close();
    if(!active())return;
    await anticipate();
    if(!active())return;
    reacted=false;beat++;
    try{
     if(key is 45 or 91){foreach(var enemy in actor.CombatState.HittableEnemies)Prepare(enemy);}
     else Prepare(cmd.SingleTarget);
    }catch(Exception ex){Warn(ex);}
   }).Execute(ctx);
  }finally{
   if(history!=null)history.Changed-=Changed;
   Close();
  }
 }
 void FieldDeflection(){
  for(int n=fieldHits.Count-1;n>=0;n--){
   var h=fieldHits[n];
   float time=(float)(clock-h.at)*BandTempo/.183f;
   if(time>=1||dead>=0||form>=3){fieldHits.RemoveAt(n);continue;}
   if(!h.drawn){h.drawn=true;TraceField(h,"painted");}
   if(h.surface==ClawSurface.Wound)continue;
   float a=1-Ease(time);
   var pin=h.point;var axis=V(.18f,.984f);
   // The narrow raised rim holds together on a full stop. Only the
   // fractured upper half slides away on an actual block break.
   bool split=h.surface==ClawSurface.Break;
   for(int side=-1;side<=1;side+=2){
    float slip=split&&side<0?Ease(time):0;
    var basePt=pin+V(33*slip,-26*slip);
    var end=basePt+axis.Rotated(.56f*slip)*(side*(55+19*time));
    var bevel=V(12+5*time,-2);
    canvas.DrawColoredPolygon([basePt,basePt+bevel,end+V(14,0),end],Alpha(new Color("437099"),a*.81f));
    canvas.DrawLine(basePt,end,Alpha(new Color("e2ffff"),a),3.2f,true);
    if(slip>0)canvas.DrawLine(basePt,basePt+bevel,Alpha(arrowGold,a),3,true);
   }
  }
 }
}
