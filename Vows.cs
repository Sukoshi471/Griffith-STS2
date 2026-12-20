using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Saves.Runs;
namespace WhiteHawk;
public partial class CrimsonEgg {
 public static string[] VowNames=>HawkText.List("Vows.VowNames",static()=>[HawkText.T("挡在你面前"),HawkText.T("我来指挥"),HawkText.T("还有一把"),HawkText.T("一步不退"),HawkText.T("先活着再说"),HawkText.T("重新锻造"),HawkText.T("等战争结束")]);
 public static string[] Vows=>HawkText.List("Vows.Vows",static()=>[
  HawkText.T("每回合首名其他同伴行动时，格斯额外追击。追击击杀敌人时恢复常规行动。"),
  HawkText.T("每回合累计获得15点格挡时抽2张牌。此时已有两名不同同伴行动，再获得1能量。每回合一次。"),
  HawkText.T("每回合首次伏击额外结算一次牌面效果，不重复触发协同。"),
  HawkText.T("敌方回合结束时，最多保留15点剩余格挡至下回合。"),
  HawkText.T("每回合首次主动弃牌时抽1张。若弃掉攻击牌，该牌本回合下次回手时免费（X费除外）。"),
  HawkText.T("每回合首次消耗非状态、非诅咒的原牌时，将升级且带虚无的复制品放入弃牌堆。复制品不可重铸。"),
  HawkText.T("每回合首次打出3种不同牌名，额外抽2张，并使手中费用最高的非X牌本回合减1费。")]);
 [SavedProperty] public int HillSeen{get;set;}
 [SavedProperty] public int HillWon{get;set;}
 public bool RickertSurvived=>Dark;
 // Only a newly chosen sacrifice can invite a visit. A zero in an
 // older save must never replay the scene, even on the first Light turn.
 [SavedProperty] public int RickertVisit{get;set;}
 public void InviteRickert(ulong seed){
  // Separate salt from encounter choices, no gameplay RNG draws.
  RickertVisit=Dark&&HawkBossRoll.Pick(seed,73,4)?1:0;
 }
 internal bool TakeRickertVisit(){
  bool play=RickertVisit==1&&RickertSurvived;
  RickertVisit=0;
  return play;
 }
 public bool OfferHill(int act,int floor)=>Defiant&&HillSeen==0&&act==3&&floor==3;
 public bool Defiant=>Route==Road.Defiance;
 public bool Sworn(int id)=>Defiant&&id>=0&&id<7&&Has(id);
 int vowsUsed,vowBlock,carry;
 bool awaitingCarry;
 CardModel bargain;
 HashSet<CardModel> forged=new(ReferenceEqualityComparer.Instance);
 public bool ClaimVow(int id){
  if(!Sworn(id)||(vowsUsed&(1<<id))!=0)return false;
  vowsUsed|=1<<id;Motion.Oath(this,id);return true;
 }
 public bool VowSpent(int id)=>(vowsUsed&(1<<id))!=0;
 void StartVows(){vowsUsed=vowBlock=0;bargain=null;}
 void ResetVows(){forged=new(ReferenceEqualityComparer.Instance);carry=0;awaitingCarry=false;}
 public static int Retained(int remaining)=>Math.Clamp(remaining,0,15);
 public override Task AfterSideTurnEndLate(PlayerChoiceContext ctx,CombatSide side,IEnumerable<Creature> creatures){
  if(side==CombatSide.Enemy&&started&&Sworn(3)){
   carry=Retained(Owner.Creature.Block);awaitingCarry=carry>0;
  }
  return Task.CompletedTask;
 }
 public override async Task AfterBlockCleared(Creature creature){
  if(!awaitingCarry||!Sworn(3)||creature!=Owner.Creature)return;
  awaitingCarry=false;
  if(carry>creature.Block)Motion.Oath(this,3);
  await Armor(Math.Max(0,carry-creature.Block));
 }
 public override Task AfterPreventingBlockClear(AbstractModel preventer,Creature creature){
  if(creature==Owner.Creature)awaitingCarry=false;
  return Task.CompletedTask;
 }
 async Task CaptainVow(PlayerChoiceContext ctx){
  if(vowBlock<15||!Live||!ClaimVow(1))return;
  bool energy=Active>=2;
  if(energy)await PlayerCmd.GainEnergy(1,Owner);
  await CardPileCmd.Draw(ctx,2,Owner,false);
 }
 async Task GastonVow(PlayerChoiceContext ctx){
  if(!ClaimVow(6))return;
  await CardPileCmd.Draw(ctx,2,Owner,false);
  var top=Owner.PlayerCombatState.Hand.Cards.Where(c=>!c.EnergyCost.CostsX&&!c.Keywords.Contains(CardKeyword.Unplayable)&&c.EnergyCost.GetResolved()>0)
   .OrderByDescending(c=>c.EnergyCost.GetResolved()).FirstOrDefault();
  if(top!=null)top.EnergyCost.SetThisTurn(top.EnergyCost.GetResolved()-1);
 }
 async Task Forge(CardModel card){
  if(!Sworn(5)||card.Type is CardType.Status or CardType.Curse||card.IsClone||forged.Contains(card)||!Live||!ClaimVow(5))return;
  var copy=Owner.Creature.CombatState.CloneCard(card);
  forged.Add(copy);
  if(copy.IsUpgradable)CardCmd.Upgrade(copy);
  if(!copy.Keywords.Contains(CardKeyword.Ethereal))copy.AddKeyword(CardKeyword.Ethereal);
  await CardPileCmd.AddGeneratedCardToCombat(copy,PileType.Discard,Owner,CardPilePosition.Top);
 }
}

