using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public sealed class Campaign {
 public static readonly int[] Limits=[6,20,3,2,2];
 public readonly int[] Counts=new int[5];
 public int Forms{get;private set;}
 public int Record(int id,int amount,int team,bool light){
  if(!light||id<7||id>11||(team&(1<<id))==0||amount<=0)return 0;
  int k=id-7;
  Counts[k]=Math.Min(Limits[k],Counts[k]+amount);
  if(Counts[k]<Limits[k]||Changed(id))return 0;
  Forms|=1<<id;return id;
 }
 public bool Changed(int id)=>(Forms&(1<<id))!=0;
}
public partial class CrimsonEgg {
 public Campaign War{get;private set;}=new();
 public bool Light{get;private set;}
 public int Previous{get;private set;}=-1;
 public int Streak{get;private set;}
 public int BladeCount{get;private set;}
 public bool Danced{get;private set;}
 List<int> chain=new();
 bool thrustEcho,firstTrap,firstDrop;
 public bool Link(int key)=>Sword(Previous)&&Previous!=key;
 public static bool Sword(int k)=>k is 0 or 3 or 11 or 28 or 29 or 30 or 31 or 32 or 35 or 37 or 68 or 89;
 public bool Advance(int key,bool attack){
  Streak=attack?Streak+1:0;Previous=key;
  if(!Sword(key)){chain.Clear();return false;}
  BladeCount++;int prior=chain.IndexOf(key);if(prior>=0)chain.RemoveRange(0,prior+1);chain.Add(key);if(chain.Count>3)chain.RemoveAt(0);
  if(chain.Count<3||Danced)return false;
  Danced=true;return true;
 }
 void BeginStrategy(){
  War=new();Light=false;CloseTray();recentTraps=new();names=new();chain=new();waiting=new();registered=new(ReferenceEqualityComparer.Instance);queued=new(ReferenceEqualityComparer.Instance);
 }
 void TurnStrategy(){
  Previous=-1;Streak=BladeCount=0;chain.Clear();Danced=thrustEcho=false;
  firstTrap=firstDrop=true;ClearTraps();
  if(Buff(55)>0&&Owner!=null)Motion.DanceStep(Owner.Creature,0,false);
 }
 void Grow(int id,int amount=1){
  if(!Light||!Has(id)||amount<=0||War.Changed(id))return;
  if(War.Record(id,amount,Team,Light)==0){Refresh();return;}
  NotifyBand(Flight.Names[id]+" → "+Flight.Forms[id-7]+" · "+Flight.Brief[id-7],3600);
  Motion.Ally(Owner.Creature,id,beast:true,changing:true);Refresh();
 }
 public override Task AfterBlockGained(Creature creature,decimal amount,ValueProp props,CardModel source){
  if(active!=null&&creature==Owner.Creature){Grow(8,(int)amount);if(Sworn(1))vowBlock+=Math.Max(0,(int)amount);}
  return Task.CompletedTask;
 }
 public override async Task BeforeSideTurnEnd(PlayerChoiceContext ctx,CombatSide side,IEnumerable<Creature> creatures){
  if(active==null||side!=CombatSide.Player)return;
  ClearTraps();
  if(War.Changed(8)&&Live&&Owner.Creature.Block>=2){
   var foes=Owner.Creature.CombatState.HittableEnemies.ToArray();
   await Motion.ApostleEcho(Owner.Creature,8,foes);
   if(Live)await CreatureCmd.Damage(ctx,foes.Where(x=>x.IsAlive).ToArray(),Math.Floor(Owner.Creature.Block/2m),ValueProp.Unpowered,Owner.Creature);
  }
 }
 async Task BladeTurn(PlayerChoiceContext ctx,CardPlay play,int key,bool attack){
  bool dance=Advance(key,attack);
  if(!dance&&Buff(55)>0)Motion.DanceStep(Owner.Creature,Danced?0:chain.Count,false);
  if(attack)Grow(7);
  if(!Sword(key))return;
  Grow(9);
  if(dance&&Buff(55)>0){
   // Keep the previous guard until the reward finishes. A failed command
   // must release the pose without anticipating an extra step or a draw.
   bool received=false;
   try{
    await PlayerCmd.GainEnergy(1,Owner);
    await CardPileCmd.Draw(ctx,Buff(55),Owner,false);
    received=true;
   }finally{Motion.DanceStep(Owner.Creature,0,received);}
  }
  if(War.Changed(9)&&BladeCount>=3&&!thrustEcho&&attack&&play.Card is FalconCard fc){
   var targets=EchoTargets(fc.TargetType,play.Target,Owner.Creature.CombatState.HittableEnemies);
   if(targets.Length==0)return;
   thrustEcho=true;
   await Motion.ApostleEcho(Owner.Creature,9,targets);
   if(Live&&targets.Any(x=>x.IsAlive))await CreatureCmd.Damage(ctx,targets.Where(x=>x.IsAlive).ToArray(),fc.Amount,ValueProp.Move,Owner.Creature);
  }
 }
 public static Creature[] EchoTargets(TargetType type,Creature target,IEnumerable<Creature> enemies)=>
  type==TargetType.AllEnemies?enemies.Where(e=>e.IsAlive).ToArray():target?.IsAlive==true?[target]:[];
 public string Progress(int id){
  if(!Light||id<7)return "";
  int k=id-7;
  return War.Changed(id)?$" · {Flight.Forms[k]} · {Flight.Brief[k]}":$" · {Flight.Tasks[k]} {War.Counts[k]}/{Campaign.Limits[k]}";
 }
}

