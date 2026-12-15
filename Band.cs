using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.TestSupport;
using HarmonyLib;
namespace WhiteHawk;

[Pool(typeof(FalconRelics))]
public partial class CrimsonEgg:CustomRelicModel {
 public override L Localization=>new RelicLoc("霸王之卵","连续打出2张攻击牌，先锋追击。每回合限1次。商店可招募同伴，最多3人上阵。","它曾从你手中失落，又在此刻回到你身边。");
 public override string PackedIconPath=>Art.Path("egg");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Starter;
 public override RelicModel GetUpgradeReplacement()=>ModelDb.Relic<AwakenedEgg>();
 public int ChaseHits(int rank)=>Flight.Hits(rank,Dark,Buff(76))+(this is AwakenedEgg?1:0);
 [SavedProperty] public int DawnShield{get;set;}
 [SavedProperty] public int Fate {get;set;}
 [SavedProperty] public int Vanguard {get;set;}
 [SavedProperty] public int Captain {get;set;}
 [SavedProperty] public int Scout {get;set;}
 public Road Route=>(Road)Fate;
 public override bool ShowCounter=>true;
 [SavedProperty] public int Recruits{get;set;}
 [SavedProperty] public int Apostles{get;set;}
 public void UpdateTeam()=>InvokeDisplayAmountChanged();
 public override int DisplayAmount=>TeamCount;
 bool guard,started;
 Creature redirect;
 Label panel;
 public void ResetBattle(){NewBattle();guard=started=false;redirect=null;panel=null;} public override Task BeforeCombatStart(){ResetBattle();
  if(Practice.Selected is 14 or 15&&!Dark){
   SacrificeBand();Apostles=Practice.Selected==14?(1<<8)|(1<<10):(1<<9)|(1<<11);
  }
  Light=Dark&&(Owner.RunState.CurrentActIndex>=2||Practice.Selected is 14 or 15);ShowBody();Motion.Team(Owner.Creature,Team);return Task.CompletedTask;}
 public override Task AfterCombatEnd(CombatRoom room){
  if(GodotObject.IsInstanceValid(panel))panel.QueueFree();
  ResetBattle();return Task.CompletedTask;
 }
 void ShowBody(){
  if(TestMode.IsOn)return;
  if(Owner.Creature.GetCreatureNode()?.Visuals?.Body is Sprite2D sprite)
   Art.Set(sprite,Route==Road.Femto?(Light?2:1):0);
 }
 public string BandReadout(){
  int rank=Flight.Rank(Vanguard+1);
  var lines=new List<string>();
  if(lastMill!=null&&Pending==0)lines.Add(lastMill);
  if(Pending>0)lines.Add("伏击 ×"+Pending+" · 点击伏击牌免费发动");
  for(int i=0;i<12;i++)if(Has(i)){
   string effect=i==0||i==7?"基础 "+ChaseBase(rank)+"×"+ChaseHits(rank):Flight.Traits[i];
   if(i>=7)effect=(i==7?" "+effect:"")+(Light?Progress(i):" · 第三幕 · "+Flight.Requirement(i));
   lines.Add((Used(i)?"○ ":"● ")+Flight.Names[i]+(i<7?" ":"")+effect);
  }
  if(Buff(76)>0&&AttackSignals<3)lines.Add(AttackSignals==2?"铠甲 · 下次攻击追击":"铠甲 · 第三次攻击追击");if(Dark)lines.Add("每回合 +1 能量 · "+(guard?"扭曲就绪":"扭曲已用"));
  if(Route==Road.Defiance)lines.Add("接力 "+Math.Min(manual,3)+"/3");
  if(Streak>=1&&CanAct(0))lines.Add("再打攻击 → 先锋追击");
  if(Sword(Previous))lines.Add($"剑技 {chain.Count} 连 · {Duel.Find(Previous).Name}"+(Buff(55)>0&&!Danced&&chain.Count==2?" · 舞蹈 2/3":""));
  return string.Join("\n",lines);
 } void Refresh(){
  if(TestMode.IsOn||active==null)return;
  var node=Owner.Creature.GetCreatureNode();
  if(node==null)return;
  if(!GodotObject.IsInstanceValid(panel)){
   panel=new Label{Position=new(-148,48),Size=new(296,0),HorizontalAlignment=HorizontalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore};
   panel.AddThemeFontSizeOverride("font_size",17);
   panel.AddThemeConstantOverride("outline_size",6);
   panel.AddThemeColorOverride("font_outline_color",Colors.Black);
   node.AddChild(panel);
  }
  panel.Modulate=Route==Road.Femto?new Color("ffb7bd"):new Color("ffe2a4");
  panel.Text=BandReadout();
  panel.AddThemeFontSizeOverride("font_size",panel.GetLineCount()>6?14:17);
 }
 bool Space=>Owner.PlayerCombatState.Hand.Cards.Count<CardPile.MaxCardsInHand;
 public static bool Legal(CardModel c)=>c.Type is CardType.Attack or CardType.Skill &&
  c.TargetType is TargetType.AnyEnemy or TargetType.Self or TargetType.AllEnemies or TargetType.RandomEnemy &&
  !c.EnergyCost.CostsX&&!c.Keywords.Contains(CardKeyword.Unplayable)&&!c.IsClone;
 public async Task<CardModel> Choose(PlayerChoiceContext ctx,IEnumerable<CardModel> source,CardModel prompt,bool optional=false){
  var cards=source.ToArray();
  if(cards.Length==0)return null;
  if(cards.Length==1&&!optional)return cards[0];
  var prefs=new CardSelectorPrefs(prompt.TitleLocString,optional?0:1,1){Cancelable=optional};
  return (await CardSelectCmd.FromSimpleGrid(ctx,cards,Owner,prefs)).FirstOrDefault();
 }
 public int SacrificeEnergy(bool firstRound)=>Dark?1+(firstRound&&Vanguard>=3?1:0):0;
 public override async Task AfterPlayerTurnStart(PlayerChoiceContext ctx,Player player){
  if(player!=Owner)return;
  if(active==null)ResetBattle();
  NewTurn();
  var me=Owner.Creature;
  bool firstRound=!started;
  if(firstRound&&DawnShield>0&&Route==Road.Defiance){
   await CreatureCmd.GainBlock(me,DawnShield,ValueProp.Move,null,false);
   DawnShield=0;
  }
  int bonus=SacrificeEnergy(firstRound);
  if(bonus>0){
   var hand=Owner.Relics.OfType<FifthHand>().FirstOrDefault();
   if(hand!=null)await hand.Grant(bonus);
   else await PlayerCmd.GainEnergy(bonus,Owner);
  }
  if(!started){
   started=true;

   if(Owner.Relics.Any(x=>x is HawkFlag))await CardPileCmd.Draw(ctx,1,Owner,false);
  }

  if(Dark)await Mill(1);
  await OnOrders(ctx);
  guard=Route==Road.Femto;redirect=null;
  Refresh();
  if(guard&&firstRound){
   
   var draw=Owner.PlayerCombatState.DrawPile;
   var key=Space?await Choose(ctx,draw.Cards.Take(3+Flight.Rank(Scout)),ModelDb.Card<MiuraDestiny>()):null;
   if(key!=null&&Space){
    await CardPileCmd.Add(key,PileType.Hand);
    if(!key.EnergyCost.CostsX)key.EnergyCost.SetThisTurnOrUntilPlayed(0);
   }
   
   
   if(Captain>=3)await CreatureCmd.GainBlock(me,8,ValueProp.Move,null,false);
  }
 }
 public void Aim(Creature c){if(Route==Road.Femto){redirect=c;guard=true;Refresh();}}
 public override Task AfterDamageReceived(PlayerChoiceContext ctx,Creature target,DamageResult result,ValueProp props,Creature dealer,CardModel source){
  if(target==Owner.Creature)Motion.Hurt(target,result);
  return Task.CompletedTask;
 }
 public override Task BeforeAttack(AttackCommand command){
  if(guard&&command.SingleTarget==Owner.Creature&&command.Attacker?.Monster!=null){
   var dest=redirect?.IsAlive==true?redirect:command.Attacker;
   // Targeting() rejects a second target. Keep the command's target and side in sync.
   AccessTools.Property(typeof(AttackCommand),"SingleTarget").SetValue(command,dest);
   AccessTools.Property(typeof(AttackCommand),"TargetSide").SetValue(command,dest.Side);
   Motion.Impact(command.Attacker,dest,dest.Block>0);
   Motion.Hero(Owner.Creature,1,dest);
   guard=false;redirect=null;Refresh();
  }
  return Task.CompletedTask;
 }
}
















