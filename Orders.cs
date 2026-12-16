using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public partial class CrimsonEgg {
 int[] active;
 int spent,acted,manual;
 bool firstBurn,firstShuffle,chargeUsed;
 public int Sorties {get;private set;}
 public int Drops {get;private set;}
 public int Burned {get;private set;}
 public int Skills {get;private set;}
 public int Attacks {get;private set;}
 public int AttackSignals {get;private set;}
 public bool Dark=>Route==Road.Femto;
 HashSet<string> names=new();
 public int TeamCount=>Flight.Count(Team);
 public int Active=>Flight.Count(acted);
 public bool Has(int id)=>(Team&(1<<id))!=0;
 int Lead(int i)=>i==0&&Dark?7:i;
 // Extra actions count for card conditions even when the normal action is still available.
 public bool VanguardActed=>(acted&(1<<Lead(0)))!=0;
 public bool Used(int id)=>(spent&(1<<Lead(id)))!=0;
 public void Rearm(bool all=false){spent=all?0:spent&~(1<<Lead(0));Refresh();}
 public void NewTurn(){
  spent=acted=manual=Sorties=Drops=Attacks=AttackSignals=Skills=0;
  chargeUsed=false;StartVows();firstBurn=firstShuffle=true;names.Clear();TurnStrategy();
 }
 void NewBattle(){ResetVows();active=new int[92];Burned=0;BeginStrategy();NewTurn();}
 int ChaseBase(int rank)=>Flight.ChaseDamage(rank,Dark,Buff(52),ChaseHits(rank),Owner?.Creature?.Powers.OfType<StrengthPower>().FirstOrDefault()?.Amount??0);
 int Buff(int id)=>active?[id]??0;
 public void Learn(int id,int n){active[id]+=n;Refresh();}
 async Task Armor(int n,CardPlay play=null){
  if(n>0&&Owner.Creature.IsAlive)await CreatureCmd.GainBlock(Owner.Creature,n,ValueProp.Move,play,false);
 }
 async Task Power(PlayerChoiceContext ctx,int n){
  if(n>0)await PowerCmd.Apply<StrengthPower>(ctx,Owner.Creature,n,Owner.Creature,null);
 }
 async Task OnOrders(PlayerChoiceContext ctx){
  await Power(ctx,Buff(81));
  if(Buff(81)>0)await PowerCmd.Apply<DexterityPower>(ctx,Owner.Creature,Buff(81),Owner.Creature,null);

 }
 public override async Task AfterCardDiscarded(PlayerChoiceContext ctx,CardModel card){
  if(card.Owner!=Owner||active==null)return;
  bool reward=ClaimVow(4);
  if(reward&&card.Type==CardType.Attack&&!card.EnergyCost.CostsX)bargain=card;
  if(reward)await CardPileCmd.Draw(ctx,1,Owner,false);
  if(++Drops==1&&Buff(53)>0)await CardPileCmd.Draw(ctx,Buff(53),Owner,false);
  Grow(11);
  await TryAct(ctx,null,4);await TryAct(ctx,null,11);
  if(firstDrop&&War.Changed(11)&&card.Type==CardType.Attack&&Live&&Owner.PlayerCombatState.DiscardPile.Cards.Contains(card)){
   firstDrop=false;await CardCmd.AutoPlay(ctx,card,Owner.Creature.CombatState.HittableEnemies.First());
  }
 }
 public override async Task AfterCardDrawn(PlayerChoiceContext ctx,CardModel card,bool fromHandDraw){
  if(card.Owner!=Owner||fromHandDraw||active==null||!started)return;
  int before=Pending;
  await TryAct(ctx,null,10);
  if(Pending>before)QueueAutomatic();
 }
 public override async Task AfterCardExhausted(PlayerChoiceContext ctx,CardModel card,bool causedByEthereal){
  if(card.Owner!=Owner||active==null)return;
  Burned++;
  bool gain=firstBurn;firstBurn=false;
  await Armor(Buff(56));
  await Forge(card);
  if(gain&&Buff(78)>0){await PlayerCmd.GainEnergy(Buff(78),Owner);await Power(ctx,1);}
 }
 public override async Task AfterShuffle(PlayerChoiceContext ctx,Player player){
  if(player!=Owner)return;
  bool gain=firstShuffle;firstShuffle=false;
  await Armor(Buff(54));
  if(Buff(79)>0){
   if(!gain)return;await PlayerCmd.GainEnergy(Buff(79),Owner);
   await Power(ctx,1);
  }
 }
 bool Live=>Owner.Creature.IsAlive&&Owner.Creature.CombatState?.HittableEnemies.Any()==true;
 public bool Take(int id,bool extra){
  id=Lead(id);
  if(!Has(id)||(!extra&&Used(id)))return false;
  if(!extra)spent|=1<<id;
  acted|=1<<id;Sorties++;
  return true;
 }
 public bool CanAct(int id)=>Has(Lead(id))&&!Used(id);
 async Task TryAct(PlayerChoiceContext ctx,CardPlay play,int id){
  if(CanAct(id))await Rally(ctx,play,id,false);
 }
 public async Task All(PlayerChoiceContext ctx,CardPlay play){
  for(int i=Dark?7:0;i<(Dark?12:7);i++)if(Has(i))await Rally(ctx,play,i);
  if(Live&&Defiant&&Buff(50)>0&&!chargeUsed){chargeUsed=true;await Power(ctx,2);}
 }
 public async Task Rally(PlayerChoiceContext ctx,CardPlay play,int id,bool extra=true){
  id=Lead(id);
  bool fresh=(acted&(1<<id))==0;
  if(!Live||!Take(id,extra))return;
  int index=Sorties;
  if(id!=0&&id!=7){
   var target=play?.Target;
   if(target==null||!Owner.Creature.CombatState.HittableEnemies.Contains(target))target=null;
   Motion.Ally(Owner.Creature,id,target,beast:War.Changed(id));
  }
  switch(id){
   case 0:case 7:{
    if(id==0)Vanguard++;
    int rank=Flight.Rank(Vanguard);
    var enemies=Owner.Creature.CombatState.HittableEnemies;
    var dest=play?.Target!=null&&enemies.Contains(play.Target)?play.Target:enemies.First();
    int amount=ChaseBase(rank);
    int hits=ChaseHits(rank);
    Motion.Ally(Owner.Creature,id==0&&Buff(76)>0?12:id,dest,hits,War.Changed(id));
    bool area=id==7&&War.Changed(7);
    var targets=area?enemies.ToArray():new[]{dest};
    if(play!=null){
     var cmd=DamageCmd.Attack(amount).FromCard(play.Card,play);
     if(area)cmd.TargetingAllOpponents(Owner.Creature.CombatState);else cmd.Targeting(dest);
     allyAttack=true;
     try{await cmd.WithHitCount(hits).WithNoAttackerAnim().Execute(ctx);}finally{allyAttack=false;}
    }else for(int h=0;h<hits&&Live;h++)
      await CreatureCmd.Damage(ctx,targets.Where(t=>t.IsAlive).ToArray(),amount,ValueProp.Move,Owner.Creature);
    if((area||Sworn(0))&&targets.Any(t=>!t.IsAlive))Rearm();
    if(Live)await Armor(Buff(80),play);
    break;
   }
   case 1: Captain++;await Armor(5+Flight.Rank(Captain),play);break;
   case 2: Scout++;await CardPileCmd.Draw(ctx,Scout>=3?2:1,Owner,false);var top=Owner.PlayerCombatState.Hand.Cards.FirstOrDefault();if(top!=null)await CardPileCmd.Add(top,PileType.Draw,CardPilePosition.Top);break;
   case 3: await Armor(4,play);break;
   case 4: await PlayerCmd.GainEnergy(1,Owner);break;
   case 5: var smith=Owner.PlayerCombatState.Hand.Cards.FirstOrDefault(x=>x.IsUpgradable);if(smith!=null)CardCmd.Upgrade(smith);break;
   case 6: await CardPileCmd.Draw(ctx,1,Owner,false);break;
   case 8: await Armor(8,play);break;
   case 9: await Power(ctx,1);break;
   case 10:await Mill(2);break;
   case 11:await PlayerCmd.GainEnergy(1,Owner);break;
  }
  if(!Live)return;
  if(id!=0&&ClaimVow(0))await Rally(ctx,play,0);
  if(!Live)return;
  if(id!=3)await TryAct(ctx,play,3);
  if(fresh&&Buff(50)>0)await CardPileCmd.Draw(ctx,Buff(50),Owner,false);
  if(index<=2)await Armor(Buff(51),play);
  if(index==1){
   int energy=Buff(77)+(Owner.Relics.Any(x=>x is MoonSeal)?1:0);
   if(energy>0)await PlayerCmd.GainEnergy(energy,Owner);

  }
  Refresh();
 }
 [Flags] public enum Signal { None=0, Chase=1, Armor=2, Guard=4, Lance=8, Banner=16, Scout=32 }
 // Only the companion counters see ambushes. They do not consume hand combos or manual card plays.
 public Signal Signals(CardModel card,bool ambush,bool commit){
  int key=card is FalconCard fc?fc.Key:-1;
  bool attack=card.Type==CardType.Attack;
  string name=card.Id.ToString();
  int distinct=names.Count+(names.Contains(name)?0:1);
  int streak=Streak+(ambush&&attack?1:0);
  int total=AttackSignals+(attack?1:0);
  if(commit){names.Add(name);Streak=streak;AttackSignals=total;}
  Signal result=ambush?Signal.Scout:Signal.None;
  if(distinct>=3)result|=Signal.Banner;
  if(Sword(key))result|=Signal.Lance;
  if(attack&&streak>=2)result|=Signal.Chase;
  if(attack&&total==3&&Buff(76)>0)result|=Signal.Armor;
  if(ambush?key is 1 or 36 or 73:card.GainsBlock)result|=Signal.Guard;
  return result;
 }
 async Task Respond(PlayerChoiceContext ctx,CardPlay play,CardModel card){
  var flags=Signals(card,play==null,true);
  if(flags.HasFlag(Signal.Banner)){await TryAct(ctx,play,6);if(Live)await GastonVow(ctx);}
  if(flags.HasFlag(Signal.Lance))await TryAct(ctx,play,9);
  if(flags.HasFlag(Signal.Chase))await TryAct(ctx,play,0);
  if(flags.HasFlag(Signal.Armor))await Rally(ctx,play,0);
  if(flags.HasFlag(Signal.Guard)){await TryAct(ctx,play,1);await TryAct(ctx,play,8);}
  if(flags.HasFlag(Signal.Scout))await TryAct(ctx,null,2);
 }
 public override async Task AfterCardPlayed(PlayerChoiceContext ctx,CardPlay play){
  if(reflected==play)reflected=null;
  if(play.Player!=Owner||!play.IsLastInSeries||!Live)return;
  int key=play.Card is FalconCard fc?fc.Key:-1;
  await BladeTurn(ctx,play,key,play.Card.Type==CardType.Attack);
  if(!Live)return;
  if(play.Card.Type==CardType.Skill)Skills++;
  if(play.Card.Type==CardType.Power)await TryAct(ctx,play,5);
  if(play.Card.Type==CardType.Attack)Attacks++;
  await Respond(ctx,play,play.Card);
  if(Route==Road.Defiance&&!play.IsAutoPlay&&++manual==3)await All(ctx,play);
  if(Live)await DrainTraps(ctx);
  if(Live)await CaptainVow(ctx);
  Refresh();
 }
}
