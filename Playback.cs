namespace WhiteHawk;

public enum PlaybackMode { 标准, 演出, 快速 }

public sealed partial class Motion {
 // Every combat timestamp is expressed in actor seconds. Convert to game
 // seconds once, at the two boundaries (process delta and command waits).
 public static float PlaybackRate(PlaybackMode mode)=>mode switch{
  PlaybackMode.演出=>.70f,PlaybackMode.快速=>1.35f,_=>.86f
 };
 static float Rate=>PlaybackRate(HawkOptions.动画速度);
 public const float RevealSpan=1.05f;
 const float ReturnSpan=.16f;
 static Task BeatWait(float actorSeconds){
  float seconds=actorSeconds/Rate;
  return seconds>0?Cmd.CustomScaledWait(seconds,seconds):Task.CompletedTask;
 }
 double HeroUntil(){
  double end=main.Clip==null?clock:main.Start+main.Duration;
  if(form>=3)return end;
  if(talonBeat>0)end=Math.Max(end,talonEnd+QueuedReturnEnd(QueuedAt));
  if(guardBeat>=0&&guardKey==main.CardKey)end=Math.Max(end,guardPulse+.46/guardRate);
  if(raidBeat>=0&&raidKey==main.CardKey)end=Math.Max(end,raidHit+.42/raidSpeed);
  if(siegeBeat>=0&&siegeKey==main.CardKey)end=Math.Max(end,siegeHit+.43/siegeSpeed);
  if(rideBeat>=0&&rideKey==main.CardKey)end=Math.Max(end,rideImpact+.38/rideSpeed);
  if(emberKey!=0&&emberKey==main.CardKey&&!emberPending)end=Math.Max(end,emberPaid+(IsEmber(emberKey)?.54:.58)/emberSpeed);
  return end;
 }
 double ActorUntil(int id){
  if(id<0)return HeroUntil();
  var lane=id is 0 or 7 or 12?chase:SupportTrack(id);
  // A live BeforeDamage callback may itself cause another action. Never
  // wait for its Dispose on that same stack.
  if(lane==chase&&vanguardCue is {Valid:true,complete:false})return clock;
  double end=lane.Clip==null?clock:lane.Start+lane.Duration;
  if(id is >=7 and <=11&&reveals[id-7].Clip!=null)
   end=Math.Max(end,reveals[id-7].Start+reveals[id-7].Duration);
  return end;
 }
 internal static async Task FinishActor(Creature actor,int id=-1){
  if(actor?.Player?.RunState?.Players.Count!=1)return;
  Motion m=null;
  Try(actor,x=>m=x);
  if(m==null)return;
  if(id<0)m.JoinRecovery();
  await m.DrainActor(id);
 }
 async Task DrainActor(int id){
  var m=this;
  // Recheck after each wake (a transformation or a hit can change the end).
  // No unbounded waits on a paused canvas or after room teardown.
  for(int pass=0;pass<6&&m.tree!=null&&!m.broken&&m.dead<0&&!m.ending;pass++){
   double now=m.clock;
   double remaining=m.ActorUntil(id)-now;
   if(!double.IsFinite(remaining)||remaining<=0)return;
   await BeatWait((float)Math.Min(remaining,1.25)+.004f);
   if(m.clock<=now)return;
  }
 }
 internal static async Task EnemyBeat(Creature actor,int id,Creature target,int expected){
  if(target?.Player?.RunState?.Players.Count==1){
   Motion prior=null;
   Try(actor,m=>prior=m);
   if(prior!=null)await prior.DrainActor(-1);
  }
  Enemy(actor,id,target,expected);
  if(target?.Player?.RunState?.Players.Count!=1)return;
  float lead=0;
  Try(actor,m=>{if(m.form>=3&&m.main.Clip!=null)lead=BossContact(m.form,id)*m.main.Duration;});
  if(lead>0)await BeatWait(lead);
 }
}
