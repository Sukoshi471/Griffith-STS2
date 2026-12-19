using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.TestSupport;
using HarmonyLib;
namespace WhiteHawk;

[Pool(typeof(FalconRelics))]
public partial class CrimsonEgg:CustomRelicModel {
 const string HelpRules="可在商店招募同伴，最多上阵3人。上阵同伴按各自条件协同，每回合各1次。";
 protected virtual string TipRules=>HelpRules;
 protected L EggHelp(L loc){
  loc.Add(("roster.title",HawkText.T("鹰之团")));
  loc.Add(("apostles.title",HawkText.T("新生鹰之团")));
  return RuleHelp.AddTo(loc,TipRules);
 }
 internal string RosterReadout(){
  int front=Lead(0),away=Owned&banished,reserve=Owned&Reserves&~banished;
  string ListNames(int mask)=>mask==0?"—":NamesFor(mask);
  string leader=VanguardOnField?Flight.Names[front]:(away&(1<<front))!=0?"—":ReserveNotice;
  string text=HawkText.T("上阵中")+" "+TeamCount+"/3   "+ListNames(Team)
   +"\n"+HawkText.T("后备")+"   "+ListNames(reserve)
   +"\n"+HawkText.T("先锋")+"   "+leader;
  if(away!=0)text+="\n"+NamesFor(away)+HawkText.T("本战离队");
  return text;
 }
 protected override IEnumerable<IHoverTip> ExtraHoverTips{
  get{
   foreach(var tip in base.ExtraHoverTips)yield return tip;
   // Read the instance at hover time. Replacing a member can leave the counter unchanged.
   if(IsMutable&&Owner!=null)
    yield return new HoverTip(new LocString("relics",Id.Entry+(Dark?".apostles.title":".roster.title")),RosterReadout(),null);
   foreach(var tip in RuleHelp.Tips("relics",Id.Entry,TipRules))yield return tip;
  }
 }
 public override L Localization=>EggHelp(new RelicLoc(HawkText.T("霸王之卵"),CardKeywords.Highlight(HawkText.T(HelpRules)),HawkText.T("它曾从你手中失落，又在此刻回到你身边。")));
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
 bool started;
 int warpCharges;
 Queue<Creature> aimedWarps=new();
 public int WarpCharges=>Dark?warpCharges:0;
 string WarpStatus(){
  if(WarpCharges==0)return HawkText.T("扭曲 ×0");
  return HawkText.F($"扭曲 ×{WarpCharges} → ")+(aimedWarps.TryPeek(out var dest)&&dest.IsAlive?dest.Name:HawkText.T("攻击者"));
 }
 public void ResetBattle(){EndCouncil();NewBattle();started=false;warpCharges=1;aimedWarps=new();warped=null;warpNote=null;panel=null;} public override Task BeforeCombatStart(){ResetBattle();
  if(Practice.Selected is 14 or 15&&!Dark){
   SacrificeBand();Apostles=Practice.Selected==14?(1<<8)|(1<<10):(1<<9)|(1<<11);
  }
  Light=Dark&&(Owner.RunState.CurrentActIndex>=2||Practice.Selected is 14 or 15);ShowBody();Motion.Team(Owner.Creature,Team);if(Defiant)Motion.OnTheHill(Owner.Creature);return Task.CompletedTask;}
 public override Task AfterCombatEnd(CombatRoom room){
  CloseTray();
  ResetBattle();return Task.CompletedTask;
 }
 void ShowBody(){
  if(TestMode.IsOn)return;
  if(Owner.Creature.GetCreatureNode()?.Visuals?.Body is Sprite2D sprite)
   if(Defiant)Motion.Wounded(sprite,Owner.RunState.CurrentActIndex>=2);else Art.Set(sprite,Dark?(Light?2:1):0);
 }
 public string BandReadout(){
  int rank=Flight.Rank(Vanguard+1);
  var lines=new List<string>();
  if(lastMill!=null&&Pending==0)lines.Add(lastMill);
  if(Pending>0)lines.Add(HawkText.T("伏击 ×")+Pending+(Automatic?HawkText.T(" · 自动发动"):HawkText.T(" · 点击发动")));
  for(int i=0;i<12;i++)if(Has(i)){
   string effect=i==0||i==7?Flight.Traits[0]+" · "+HawkText.T("基础 ")+ChaseBase(rank)+"×"+ChaseHits(rank):Flight.Traits[i];
   if(i>=7)effect=(i==7?" "+effect:"")+(Light?Progress(i):HawkText.T(" · 第三幕 · ")+Flight.Requirement(i));
   lines.Add((Used(i)?"○ ":"● ")+Flight.Names[i]+(i<7?" ":"")+effect);
  }
  if(RickertSurvived)lines.Add(HawkText.T("里基特大帝 · 每回合一巴掌"));
  if(!VanguardOnField)lines.Add(ReserveNotice);
  if(VanguardOnField&&Buff(76)>0&&AttackSignals<3)lines.Add(AttackSignals==2?HawkText.T("铠甲 · 下次攻击追击"):HawkText.T("铠甲 · 第三次攻击追击"));if(Dark)lines.Add(HawkText.T("每回合 +1 能量 · ")+WarpStatus());
  if(Dark&&warpNote!=null)lines.Add(warpNote);
  if(Defiant)lines.Add(HawkText.T("接力 ")+Math.Min(manual,3)+"/3"+(Sworn(1)&&!VowSpent(1)?HawkText.T(" · 指挥 ")+Math.Min(vowBlock,15)+"/15":""));
  if(Streak>=1&&CanAct(0))lines.Add(HawkText.T("再打攻击 → 先锋追击"));
  if(Sword(Previous))lines.Add(HawkText.F($"剑技 {chain.Count} 连 · {Duel.Find(Previous).Name}")+(Buff(55)>0&&!Danced&&chain.Count==2?HawkText.T(" · 舞蹈 2/3"):""));
  return string.Join("\n",lines);
 } void Refresh(){
  if(TestMode.IsOn||active==null)return;
  PaintHud();
 }
 bool Space=>Owner.PlayerCombatState.Hand.Cards.Count<CardPile.MaxCardsInHand;
 public static bool CanRetrieve(CardModel c)=>c.Type is CardType.Attack or CardType.Skill;
 public static bool CanWaive(CardModel c)=>!c.EnergyCost.CostsX;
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
  if(firstRound)ShowBody();
  Motion.Team(me,Team,War.Forms,Buff(76)>0);
  if(firstRound&&DawnShield>0&&Route==Road.Defiance){
   var received=await CreatureCmd.GainBlock(me,DawnShield,ValueProp.Move,null,false);
   if(received>0)Motion.OpeningShield(me);
   DawnShield=0;
  }
  int bonus=SacrificeEnergy(firstRound);
  if(bonus>0){
   int prior=Owner.PlayerCombatState.Energy;
   var hand=Owner.Relics.OfType<FifthHand>().FirstOrDefault();
   if(hand!=null)await hand.Grant(bonus);
   else await PlayerCmd.GainEnergy(bonus,Owner);
   Motion.OpeningWing(me,Owner.PlayerCombatState.Energy-prior,firstRound);
  }
  if(!started){
   started=true;

   if(Owner.Relics.Any(x=>x is HawkFlag))await CardPileCmd.Draw(ctx,1,Owner,false);
  }

  if(RickertSurvived){if(!firstRound)Motion.Rebuke(me,Light);await Mill(1,ctx);}
  await BeginCouncil(ctx);
  if(!Live)return;
  await OnOrders(ctx);
  Refresh();
  if(Dark&&firstRound){
   
   var draw=Owner.PlayerCombatState.DrawPile;
   var top=Space?draw.Cards.Take(3+Flight.Rank(Scout)).ToArray():Array.Empty<CardModel>();
   CardModel key=null;
   if(top.Length>0){
    if(top.Length>1)Motion.FanOpen(me,top.Length);
    try{key=await Choose(ctx,top,ModelDb.Card<MiuraDestiny>());}
    finally{if(top.Length>1)Motion.FanClose(me);}
   }
   // First-turn selection closes before Rickert steps in. No wait on the player.
   if(RickertSurvived&&Live)Motion.Rebuke(me,Light);
   if(key!=null&&Space){
    await CardPileCmd.Add(key,PileType.Hand);
    bool waived=CanWaive(key);
    if(waived)key.EnergyCost.SetThisTurnOrUntilPlayed(0);
    if(Owner.PlayerCombatState.Hand.Cards.Contains(key))
     Motion.FanReceive(me,top.Length,Array.FindIndex(top,c=>ReferenceEquals(c,key)),key is FalconCard fc?fc.Key:-1,waived);
   }
   
   
   if(Captain>=3)await CreatureCmd.GainBlock(me,8,ValueProp.Move,null,false);
  }
  if(PendingDiscard)await ResolveDiscard(ctx);
  if(Live){Tray();await DrainTraps(ctx);await CaptainVow(ctx);}
 }
 public void GainWarp(Creature target=null){
  if(!Dark)return;
  warpCharges++;
  if(target!=null)aimedWarps.Enqueue(target);
  Motion.ArmWarp(Owner?.Creature,target);
  Refresh();
 }
 public override Task AfterDamageReceived(PlayerChoiceContext ctx,Creature target,DamageResult result,ValueProp props,Creature dealer,CardModel source){
  if(target==Owner.Creature)Motion.Hurt(target,result);
  return Task.CompletedTask;
 }
 AttackCommand warped;
 string warpNote;
 // FromMonster uses a combat-state target set, even with just one player.
 static readonly System.Reflection.FieldInfo targetSet=AccessTools.Field(typeof(AttackCommand),"_combatState");
 public bool RedirectAttack(AttackCommand command){
  if(WarpCharges<=0||command.Attacker is not {Monster:not null,IsAlive:true} attacker)return false;
  var player=Owner.Creature;
  if(attacker.Side==player.Side||!player.IsAlive||command.IsRandomlyTargeted)return false;
  if(command.SingleTarget!=null){
   if(command.SingleTarget!=player)return false;
  }else{
   if(!command.IsMultiTargeted||targetSet?.GetValue(command) is not MegaCrit.Sts2.Core.Combat.ICombatState state||
      state.PlayerCreatures is not [var only]||only!=player)return false;
  }
  var dest=aimedWarps.TryPeek(out var aim)&&aim.IsAlive&&aim.Side==attacker.Side?aim:attacker;
  if(command.IsMultiTargeted)targetSet.SetValue(command,null);
  AccessTools.Property(typeof(AttackCommand),"SingleTarget").SetValue(command,dest);
  AccessTools.Property(typeof(AttackCommand),"TargetSide").SetValue(command,dest.Side);
  warpCharges--;aimedWarps.TryDequeue(out _);warped=command;
  return true;
 }
 public override Task BeforeAttack(AttackCommand command){
  MirrorAttack(command);
  if(RedirectAttack(command)){
   var dest=command.SingleTarget;
   warpNote=HawkText.T("扭曲 → ")+dest.Name;
   Motion.Impact(command.Attacker,dest,dest.Block>0);
   Motion.Warp(Owner.Creature,dest,command.Attacker);
   Refresh();
  }
  return Task.CompletedTask;
 }
 public static string WarpResult(string name,IEnumerable<DamageResult> results){
  int blocked=0,lost=0;
  foreach(var r in results){blocked+=r.BlockedDamage;lost+=r.UnblockedDamage;}
  return HawkText.F($"扭曲 → {name} · 伤害 {lost}")+(blocked>0?HawkText.F($" · 格挡 {blocked}"):"");
 }
 public override Task AfterAttack(PlayerChoiceContext ctx,AttackCommand command){
  if(warped==command){
   warped=null;
   Motion.WarpResult(Owner.Creature,command.Results.SelectMany(hit=>hit));
   warpNote=HawkText.T("上次")+WarpResult(command.SingleTarget.Name,command.Results.SelectMany(hit=>hit));
   Refresh();
  }
  return Task.CompletedTask;
 }
}
