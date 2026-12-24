using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace WhiteHawk;

// No numeric FalconCard key. Neither Ancient belongs to the regular numbered catalogue.
public abstract class HawkAncient : CustomCardModel {
 protected HawkAncient(int cost,CardType type):base(cost,type,CardRarity.Ancient,TargetType.Self){}
 public override bool CanBeGeneratedInCombat=>false;
 public override bool CanBeGeneratedByModifiers=>false;
}

[Pool(typeof(FalconCards))]
public sealed class CityInHand : HawkAncient {
 public CityInHand():base(0,CardType.Skill){}
 public override string CustomPortraitPath=>Art.Path("card_ancient_city");
 public override IEnumerable<CardKeyword> CanonicalKeywords=>[CardKeyword.Exhaust];
 protected override IEnumerable<DynamicVar> CanonicalVars=>[new DynamicVar("HawkValue",2)];
 protected override void OnUpgrade()=>DynamicVars["HawkValue"].UpgradeValueBy(1);
 internal static string Plain=>HawkText.T("从抽牌堆和弃牌堆中共选至多{HawkValue}张牌加入手牌。按选择顺序发动这些牌的伏击。");
 public override L Localization=>new CardLoc(HawkText.T("掌中之城"),
  CardKeywords.Highlight(Plain),
  ("next.title",HawkText.T("第{Pick}张 / 共{Limit}张 · 可提前结束")));
 internal static int Limit(int amount,int held)=>Math.Clamp(CardPile.MaxCardsInHand-held,0,amount);
 internal static IEnumerable<CardModel> Options(IEnumerable<CardModel> draw,IEnumerable<CardModel> discard)=>
  draw.OrderBy(c=>c.Id.Entry,StringComparer.Ordinal).ThenBy(c=>c.CurrentUpgradeLevel)
   .Concat(discard).Distinct<CardModel>(ReferenceEqualityComparer.Instance);
 protected override async Task OnPlay(PlayerChoiceContext ctx,CardPlay play){
  if(Owner.PlayerCombatState is not {} state)return;
  bool Live()=>Owner.PlayerCombatState==state&&Owner.Creature.IsAlive&&Owner.Creature.CombatState?.HittableEnemies.Any()==true;
  var choices=Options(state.DrawPile.Cards,state.DiscardPile.Cards).ToList();
  int limit=Math.Min(choices.Count,Limit(DynamicVars["HawkValue"].IntValue,state.Hand.Cards.Count));
  var chosen=new List<CardModel>();
  // The native grid returns a set. Use one selection per prompt to keep the actual click order.
  while(chosen.Count<limit&&Live()){
   var title=new LocString("cards",Id.Entry+".next.title");
   title.Add("Pick",(decimal)(chosen.Count+1));title.Add("Limit",(decimal)limit);
   var prefs=new CardSelectorPrefs(title,0,1){Cancelable=true,RequireManualConfirmation=true};
   using var badges=CityBadges.Show(Owner,choices);
   var pick=(await CardSelectCmd.FromSimpleGrid(ctx,choices.ToArray(),Owner,prefs)).FirstOrDefault();
   int i=choices.FindIndex(c=>ReferenceEquals(c,pick));
   if(i<0)break;
   choices.RemoveAt(i);chosen.Add(pick);
  }
  var egg=Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  var arrivals=new List<FalconCard>(chosen.Count);
  foreach(var c in chosen){
   if(!Live()||state.Hand.Cards.Count>=CardPile.MaxCardsInHand)break;
   if(c.Owner!=Owner||c.Pile?.Type is not (PileType.Draw or PileType.Discard))continue;
   await CardPileCmd.Add(c,PileType.Hand);
   if(!Live())return;
   if(c is FalconCard fc&&state.Hand.Cards.Any(h=>ReferenceEquals(h,c)))arrivals.Add(fc);
  }
  // Manual mode does not enter DrainTraps, so it needs an explicit tray refresh.
  egg?.RegisterCity(arrivals);
 }
}

[Pool(typeof(FalconCards))]
public sealed class YouAreMine : HawkAncient,ITomeCard {
 public YouAreMine():base(2,CardType.Power){}
 public CharacterModel TomeCharacter=>ModelDb.Character<Griffith>();
 public override string CustomPortraitPath=>Art.Path("card_ancient_pledge");
 internal static string Caption=>HawkText.T("你属于我");
 internal static string Plain=>HawkText.T("选择1名上阵同伴。本场战斗中，每当你手动打出剑技，他先额外行动1次。每个牌名每回合限1次。");
 internal static string Rules=>CardKeywords.Highlight(Plain);
 public override L Localization=>new CardLoc(Caption,Rules);
 protected override void OnUpgrade()=>EnergyCost.UpgradeBy(-1);
 CrimsonEgg Egg=>Owner?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
 protected override bool IsPlayable=>!IsMutable||Owner?.PlayerCombatState==null||
  (Egg?.Team>0&&Owner.Creature.GetPower<PledgePower>()==null);
 protected override async Task OnPlay(PlayerChoiceContext ctx,CardPlay play){
  if(Egg is not {} egg||!IsPlayable)return;
  int ally=await egg.ChoosePledge(ctx);
  if(!egg.Eligible(ally)||!IsPlayable||!Owner.Creature.IsAlive)return;
  var power=await PowerCmd.Apply<PledgePower>(ctx,Owner.Creature,1,Owner.Creature,this);
  if(power!=null){power.Bind(ally);egg.PledgeChanged();}
 }
}

public sealed class PledgePower : CustomPowerModel {
 public override PowerType Type=>PowerType.Buff;
 public override PowerStackType StackType=>PowerStackType.Single;
 public override bool ShouldScaleInMultiplayer=>false;
 public override string CustomPackedIconPath=>Art.Path("power_pledge");
 public override string CustomBigIconPath=>CustomPackedIconPath;
 internal static string Ongoing=>HawkText.T("每种剑技每回合首次手动打出前，所选同伴额外行动1次。");
 public override L Localization=>new PowerLoc(YouAreMine.Caption,Ongoing,Ongoing,[]);
 internal int Ally {get;private set;}=-1;
 HashSet<int> names;
 internal void Signal()=>Flash();
 internal void Bind(int id){Ally=id;names=new();ResetTurn();}
 internal void ResetTurn(){names?.Clear();InvokeDisplayAmountChanged();}
 internal bool Ready(int key)=>names!=null&&CrimsonEgg.Sword(key)&&!names.Contains(key);
 internal bool Reserve(int key,bool first,bool automatic){
  if(!first||automatic||!Ready(key))return false;
  names.Add(key);InvokeDisplayAmountChanged();return true;
 }
 public override int DisplayAmount=>names?.Count??0;
 protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> ExtraHoverTips{
  get{
   foreach(var tip in base.ExtraHoverTips)yield return tip;
   if(Ally>=0)yield return new MegaCrit.Sts2.Core.HoverTips.HoverTip(new LocString("powers",Id.Entry+".title"),
    Flight.Names[Ally]+" · "+(names?.Count??0),null);
  }
 }
}
