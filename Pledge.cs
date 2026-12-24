using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

public partial class CrimsonEgg {
 internal PledgePower Pledge=>IsMutable&&Owner?.Creature?.Powers!=null?Owner.Creature.GetPower<PledgePower>():null;
 internal bool Eligible(int id)=>id>=0&&id<12&&Has(id);
 internal void PledgeChanged(){if(GodotObject.IsInstanceValid(panel)){RefreshSignals();panel.QueueRedraw();}Refresh();}
 internal async Task<int> ChoosePledge(PlayerChoiceContext ctx){
  int[] ids=Enumerable.Range(0,12).Where(Eligible).ToArray();
  if(ids.Length<2||TestMode.IsOn)return ids.FirstOrDefault(-1);
  var rm=RunManager.Instance;
  var sync=rm.PlayerChoiceSynchronizer;
  uint ticket=sync.ReserveChoiceId(Owner);
  await ctx.SignalPlayerChoiceBegun(Owner,PlayerChoiceOptions.None);
  try{
   if(!LocalContext.IsMe(Owner)||rm.NetService.Type==NetGameType.Replay)
    return (await sync.WaitForRemoteChoice(Owner,ticket)).AsIndexOrNull()??-1;
   int id=await PickAlly(ids);
   sync.SyncLocalChoice(Owner,ticket,PlayerChoiceResult.FromIndex(id<0?null:id));
   return id;
  }finally{await ctx.SignalPlayerChoiceEnded();}
 }
 internal int PreviewPledge(int key)=>Pledge is {} p&&Eligible(p.Ally)&&p.Ready(key)?p.Ally:-1;
 internal bool LeadBefore(int key){
  int id=PreviewPledge(key);
  return VanguardActed||id>=0&&(id==Lead(0)||Sworn(0)&&!VowSpent(0));
 }
 internal int PreviewHits(int key)=>FalconCard.AttackBeats(key,LeadBefore(key),Sorties+(PreviewPledge(key)>=0?1:0),1,false);
 internal string BeforeText(int key){
  int id=PreviewPledge(key);
  if(id<0)return null;
  string names=Flight.Names[id];
  if(id!=0&&Sworn(0)&&!VowSpent(0))names+=" → "+Flight.Names[0];
  string text=HawkText.F($"{names}先行动。");
  if(key is 31 or 89)text+=HawkText.F($"若目标存活，本牌攻击{PreviewHits(key)}次。");
  return text;
 }
 // Only OnPlay supplies both the committed native CardPlay and its actual choice context.
 // Reserve the name before an ally can cause a nested draw, echo or auto-play.
 CardModel lockedSword;
 internal bool LostTarget(CardPlay play)=>lockedSword!=null&&ReferenceEquals(lockedSword,play?.Card)&&play.Card.TargetType==TargetType.AnyEnemy&&play.Target!=null&&(!play.Target.IsAlive||Owner.Creature.CombatState?.HittableEnemies.Contains(play.Target)!=true);
 internal async Task BeforeSword(PlayerChoiceContext ctx,CardPlay play,int key){
  if(play.Player!=Owner||play.Card.IsClone||!Live||Pledge is not {} p||!Eligible(p.Ally)||
     (play.Card.TargetType==TargetType.AnyEnemy&&(play.Target?.IsAlive!=true||!Owner.Creature.CombatState.HittableEnemies.Contains(play.Target)))||!p.Reserve(key,play.IsFirstInSeries,play.IsAutoPlay))return;
  lockedSword=play.Card.TargetType==TargetType.AnyEnemy?play.Card:null;
  p.Signal();
  await Rally(ctx,play,p.Ally,true);
  if(!LostTarget(play))lockedSword=null;
  if(Live){await Motion.FinishActor(Owner.Creature);PledgeChanged();}
 }
}
