using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public partial class CrimsonEgg {
 int[] active;
 int spent,acted,manual;
 bool firstBurn,firstShuffle;
 public int Sorties {get;private set;}
 public int Drops {get;private set;}
 public int Burned {get;private set;}
 public int Skills {get;private set;}
 public int Attacks {get;private set;}
 public bool Dark=>Route==Road.Femto;
 public int Team=>Dark?(128|Apostles):(1|Recruits);
 public int TeamCount=>Flight.Count(Team);
 public int Active=>Flight.Count(acted);
 public bool Has(int id)=>(Team&(1<<id))!=0;
 int Lead(int i)=>i==0&&Dark?7:i;
 public bool Used(int id)=>(spent&(1<<Lead(id)))!=0;
 public void Rearm(bool all=false){spent=all?0:spent&~(1<<Lead(0));Refresh();}
 public void NewTurn(){
  spent=acted=manual=Sorties=Drops=Attacks=Skills=0;
  firstBurn=firstShuffle=true;
 }
 void NewBattle(){active=new int[92];Burned=0;NewTurn();}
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
  if(Buff(55)>0)await CardPileCmd.Draw(ctx,Buff(55),Owner,false);
 }
 public override async Task AfterCardDiscarded(PlayerChoiceContext ctx,CardModel card){
  if(card.Owner!=Owner||active==null)return;
  if(++Drops==1&&Buff(53)>0)await CardPileCmd.Draw(ctx,Buff(53),Owner,false);
  await TryAct(ctx,null,4);await TryAct(ctx,null,11);
 }
 public override async Task AfterCardDrawn(PlayerChoiceContext ctx,CardModel card,bool fromHandDraw){
  if(card.Owner!=Owner||fromHandDraw||active==null||!started)return;
  await TryAct(ctx,null,2);await TryAct(ctx,null,10);
 }
 public override async Task AfterCardExhausted(PlayerChoiceContext ctx,CardModel card,bool causedByEthereal){
  if(card.Owner!=Owner||active==null)return;
  Burned++;
  bool gain=firstBurn;firstBurn=false;
  await Armor(Buff(56));
  if(gain&&Buff(78)>0){await PlayerCmd.GainEnergy(Buff(78),Owner);await Power(ctx,1);}
 }
 public override async Task AfterShuffle(PlayerChoiceContext ctx,Player player){
  if(player!=Owner)return;
  bool gain=firstShuffle;firstShuffle=false;
  await Armor(Buff(54));
  if(Buff(79)>0){
   if(gain)await PlayerCmd.GainEnergy(Buff(79),Owner);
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
 async Task TryAct(PlayerChoiceContext ctx,CardPlay play,int id){
  if(!Used(id)&&Has(id))await Rally(ctx,play,id,false);
 }
 public async Task All(PlayerChoiceContext ctx,CardPlay play){
  for(int i=Dark?7:0;i<(Dark?12:7);i++)if(Has(i))await Rally(ctx,play,i);
 }
 public async Task Rally(PlayerChoiceContext ctx,CardPlay play,int id,bool extra=true){
  id=Lead(id);
  if(!Live||!Take(id,extra))return;
  int index=Sorties;
  switch(id){
   case 0:case 7:{
    if(id==0)Vanguard++;
    int rank=Flight.Rank(Vanguard);
    var enemies=Owner.Creature.CombatState.HittableEnemies;
    var dest=play.Target!=null&&enemies.Contains(play.Target)?play.Target:enemies.First();
    int amount=Flight.Strike(rank,Dark,Buff(52));
    int hits=Flight.Hits(rank,Dark,Buff(76));
    await DamageCmd.Attack(amount).FromCard(play.Card,play).Targeting(dest).WithHitCount(hits).WithNoAttackerAnim().Execute(ctx);
    if(Live)await Armor(Buff(80),play);
    break;
   }
   case 1: Captain++;await Armor(10+3*Flight.Rank(Captain),play);if(Captain>=7)await CardPileCmd.Draw(ctx,1,Owner,false);break;
   case 2: Scout++;await CardPileCmd.Draw(ctx,Scout>=3?2:1,Owner,false);if(Scout>=7)await PlayerCmd.GainEnergy(1,Owner);break;
   case 3: await Armor(10,play);break;
   case 4: await PlayerCmd.GainEnergy(1,Owner);break;
   case 5: await Power(ctx,2);break;
   case 6: await CardPileCmd.Draw(ctx,2,Owner,false);break;
   case 8: await Armor(22,play);break;
   case 9: await Power(ctx,2);break;
   case 10:await CardPileCmd.Draw(ctx,3,Owner,false);break;
   case 11:await PlayerCmd.GainEnergy(2,Owner);break;
  }
  if(!Live)return;
  if(index<=2)await Armor(Buff(51),play);
  if(index==1){
   int energy=Buff(77)+(Owner.Relics.Any(x=>x is MoonSeal)?1:0);
   if(energy>0)await PlayerCmd.GainEnergy(energy,Owner);
   if(Buff(50)>0)await CardPileCmd.Draw(ctx,Buff(50),Owner,false);
  }
  Refresh();
 }
 public override async Task AfterCardPlayed(PlayerChoiceContext ctx,CardPlay play){
  if(play.Player!=Owner||!play.IsLastInSeries||!Live)return;
  if(play.Card.Type==CardType.Skill)Skills++;
  if(play.Card.Type==CardType.Attack){
   Attacks++;
   await TryAct(ctx,play,0);
   if(Attacks==2&&Buff(76)>0)await Rally(ctx,play,0);
   await TryAct(ctx,play,3);await TryAct(ctx,play,9);
  }
  if(play.Card.GainsBlock){
   await TryAct(ctx,play,1);await TryAct(ctx,play,6);await TryAct(ctx,play,8);
  }
  if(Route==Road.Defiance&&!play.IsAutoPlay&&++manual==3)await All(ctx,play);
  Refresh();
 }
}
