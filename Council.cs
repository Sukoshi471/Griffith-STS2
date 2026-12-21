using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;

public partial class GodHand {
 public const int FirstHp=430,LastHp=115,Rats=3;
 public static readonly int[] Hits=[1,2,6,1],BaseHit=[19,10,4,43];
 public static string[] Names=>HawkText.List("Council.Names",static()=>[HawkText.T("尤比克"),HawkText.T("康拉德"),HawkText.T("斯兰"),HawkText.T("波特")]);
 public static int Hit(int id,int cycles)=>(BaseHit[id]*(100+cycles*15)+50)/100;
 public bool Last {get;private set;}
 public int Clock {get;private set;}
 public int Face=>Last||moves==null?-1:Array.IndexOf(moves,NextMove);
 MoveState[] moves;
 MoveState pause;
 public override Task AfterDeath(PlayerChoiceContext choiceContext,Creature creature,CardModel source,bool wasRemovalPrevented,float deathAnimLength){
  if(creature==Creature&&Last&&!wasRemovalPrevented&&creature.IsDead)Motion.ReleaseOnDeath(creature);
  return base.AfterDeath(choiceContext,creature,source,wasRemovalPrevented,deathAnimLength);
 }
 public async Task Rise(){
  Last=true;Clock=0;
  await CreatureCmd.SetCurrentHp(Creature,LastHp);
  SetMoveImmediate(pause,true);
  Motion.Descend(Creature,-1);
 }
 protected override MonsterMoveStateMachine GenerateMoveStateMachine(){
  int cycle=0;
  moves=Enumerable.Range(0,4).Select(i=>{
   int Damage()=>Hit(i,cycle);
   async Task Act(IReadOnlyList<Creature> targets){
    if(Last)return;
    int hit=Damage();
    await Motion.EnemyBeat(Creature,i,targets.FirstOrDefault(),hit*Hits[i]);
    using var lethal=Motion.ObserveLethal(Creature);
    try{await DamageCmd.Attack(hit).FromMonster(this).WithHitCount(Hits[i]).WithNoAttackerAnim().Execute(new ThrowingPlayerChoiceContext());}
    finally{Motion.EndEnemy(Creature);}
    if(i==3)cycle++;
   }
   AbstractIntent intent=Hits[i]==1?new SingleAttackIntent(()=>Damage()):new MultiAttackIntent(Damage(),Hits[i]);
   if(Hits[i]>1)AccessTools.Field(typeof(MultiAttackIntent).BaseType,"<DamageCalc>k__BackingField").SetValue(intent,(Func<decimal>)(()=>Damage()));
   return new MoveState("MOVE_"+i,Act,intent);
  }).ToArray();
  for(int i=0;i<4;i++)moves[i].FollowUpState=moves[(i+1)%4];
  async Task Doom(IReadOnlyList<Creature> targets){
   await Motion.EnemyBeat(Creature,3,targets.FirstOrDefault(),999);
   using var lethal=Motion.ObserveLethal(Creature);
   try{await DamageCmd.Attack(999).FromMonster(this).WithNoAttackerAnim().Execute(new ThrowingPlayerChoiceContext());}
   finally{Motion.EndEnemy(Creature);}
  }
  var doom=new MoveState("MOVE_7",Doom,new SingleAttackIntent(999));
  var wait=Enumerable.Range(4,3).Select(i=>new MoveState("MOVE_"+i,_=>Task.CompletedTask,new StunIntent())).ToArray();
  pause=wait[0];wait[0].FollowUpState=wait[1];wait[1].FollowUpState=wait[2];wait[2].FollowUpState=doom;doom.FollowUpState=doom;
  return new MonsterMoveStateMachine(moves.Concat(wait).Append(doom).ToArray(),moves[0]);
 }
 public int Advance()=>++Clock;
}

public sealed class DistantKeep:CustomCardModel {
 public DistantKeep():base(0,CardType.Skill,CardRarity.Token,TargetType.Self,false,false){}
 public override CardPoolModel Pool=>ModelDb.CardPool<FalconCards>();
 public override string CustomPortraitPath=>Art.Path("keep");
 public override L Localization=>new CardLoc(HawkText.T("远方的城堡"),HawkText.T("本场战斗失去神之手标记的同伴。获得2点能量，抽3张牌。"));
 public override IEnumerable<CardKeyword> CanonicalKeywords=>[CardKeyword.Ethereal,CardKeyword.Exhaust];
 protected override async Task OnPlay(PlayerChoiceContext ctx,CardPlay play){
  if(!play.IsAutoPlay&&Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault() is {} e)await e.Accept(ctx);
 }
}
public sealed class MidlandRat:CustomCardModel {
 public MidlandRat():base(-1,CardType.Status,CardRarity.Token,TargetType.None,false,false){}
 public override CardPoolModel Pool=>ModelDb.CardPool<FalconCards>();
 public override string CustomPortraitPath=>Art.Path("vermin");
 public override L Localization=>new CardLoc(HawkText.T("疫鼠"),CardKeywords.Highlight(HawkText.T("回合结束时，若仍在手牌中，将一张疫鼠放入弃牌堆。被调兵时消耗。")),
  ("muster.title",HawkText.T("调兵")),("muster.description",FalconCard.MusterHelp));
 protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> ExtraHoverTips{
  get{
   foreach(var tip in base.ExtraHoverTips)yield return tip;
   yield return new MegaCrit.Sts2.Core.HoverTips.HoverTip(new MegaCrit.Sts2.Core.Localization.LocString("cards",Id.Entry+".muster.title"),FalconCard.MusterHelp,null);
  }
 }
 public override IEnumerable<CardKeyword> CanonicalKeywords=>[CardKeyword.Unplayable];
 protected override bool IsPlayable=>false;
}

public partial class CrimsonEgg {
 GodHand council;
 int banished,offered=-1;
 bool mirror,allyAttack;
 CardPlay reflected;
 int[] survivors=[];
 Label rule;
 string message;
 void EndCouncil(){
  if(GodotObject.IsInstanceValid(rule))rule.QueueFree();
  rule=null;message=null;council=null;banished=0;offered=-1;mirror=allyAttack=false;reflected=null;survivors=[];
 }
 internal bool AssignedRift(CardPlay play)=>reflected!=null&&reflected==play;
 public bool Mirrors=>mirror&&council is {Last:false};
 public override bool ShouldDie(Creature creature)=>creature.Monster is not GodHand {Last:false}||creature.CombatState!=Owner.Creature.CombatState||!Defiant;
 public override async Task AfterPreventingDeath(Creature creature){
  if(creature.Monster is not GodHand {Last:false} boss)return;
  council=boss;mirror=false;offered=-1;
  survivors=Enumerable.Range(0,7).Where(Has).ToArray();
  await boss.Rise();
  Notice(HawkText.T("命定之死　·　下一回合起，三回合内击破第二阶段"));
 }
 void Notice(string text){
  message=text;
  if(TestMode.IsOn||council?.Creature.GetCreatureNode() is not {} node)return;
  if(!GodotObject.IsInstanceValid(rule)){
   rule=new Label{HorizontalAlignment=HorizontalAlignment.Center,Position=new(-300,54),Size=new(600,0),MouseFilter=Control.MouseFilterEnum.Ignore};
   rule.AddThemeFontSizeOverride("font_size",18);
   rule.AddThemeConstantOverride("outline_size",6);
   rule.AddThemeColorOverride("font_outline_color",Colors.Black);
   rule.Modulate=new Color("ffe7bc");node.AddChild(rule);
  }
  rule.AddThemeStyleboxOverride("normal",Ink("160f12ef",Mirrors?"cf5148":"97784c"));
  rule.AutowrapMode=TextServer.AutowrapMode.WordSmart;rule.Text=text;PaintHud();
 }
 // No change to the offered companion or reward. The image exists
 // only while an actual copy remains usable. A manual play owns its
 // departure until Accept, so don't fade it during the card flight.
 void RefreshKeepView(PileType from,PileType? to){
  if(council is not {Last:false,Face:0}||offered<0||!Has(offered)||to==PileType.Play)return;
  if(to==PileType.Hand){
   if(from is PileType.Discard or PileType.Draw or PileType.Exhaust)Motion.OfferedView(council.Creature,offered);
  }else if((from is PileType.Hand or PileType.Play)&&Owner.PlayerCombatState is {} state
           &&!state.Hand.Cards.Any(c=>c is DistantKeep))Motion.LoseView(council.Creature);
 }
 internal void HideFallenOrders(){
  if(GodotObject.IsInstanceValid(panel))panel.Hide();
 }
 public override Task AfterDeath(PlayerChoiceContext ctx,Creature creature,CardModel source,bool wasRemovalPrevented,float deathAnimLength){
  if(!wasRemovalPrevented&&creature==Owner.Creature&&council!=null&&creature.IsDead)
   Motion.ConfirmDefeat(creature);
  return base.AfterDeath(ctx,creature,source,wasRemovalPrevented,deathAnimLength);
 }
 public async Task Accept(PlayerChoiceContext ctx){
  if(offered<0||!Has(offered)||council?.Face!=0)return;
  Motion.AcceptedView(Owner.Creature,offered);
  banished|=1<<offered;Motion.Team(Owner.Creature,Team,War.Forms,Buff(76)>0);Notice(HawkText.T("远方的城堡　·　")+Flight.Names[offered]+HawkText.T("本战离队"));offered=-1;
  await PlayerCmd.GainEnergy(2,Owner);await CardPileCmd.Draw(ctx,3,Owner,false);Refresh();
 }
 async Task Rat(PileType pile){
  var card=Owner.Creature.CombatState.CreateCard<MidlandRat>(Owner);
  await CardPileCmd.AddGeneratedCardToCombat(card,pile,Owner,pile==PileType.Draw?CardPilePosition.Random:CardPilePosition.Bottom);
 }
 async Task BeginCouncil(PlayerChoiceContext ctx){
  var me=Owner.Creature;
  council=me.CombatState?.HittableEnemies.Select(c=>c.Monster).OfType<GodHand>().FirstOrDefault();
  if(council==null||!Defiant){council=null;return;}
  Motion.OnTheHill(me);
  offered=-1;mirror=false;reflected=null;
  var p=Owner.PlayerCombatState;
  if(council.Last){
   int turn=council.Advance();
   Motion.CouncilClock(council.Creature,turn);
   int id=turn<=survivors.Length?survivors[turn-1]:-1;
   string[] help=[HawkText.T("全队重新行动，格斯追击"),HawkText.T("20格挡，1能量"),HawkText.T("发动弃牌堆里的伏击"),HawkText.T("抵挡下一次伤害"),HawkText.T("换掉无法打出的牌"),HawkText.T("取回一张消耗牌并升级，免费"),HawkText.T("抽2张牌，1能量")];
   Notice(HawkText.T("命定之死　·　")+(turn>=3?HawkText.T("本回合结束时发动"):HawkText.T("还剩 ")+(4-turn)+HawkText.T(" 回合"))+(id<0?"":"\n"+Flight.Names[id]+"　"+help[id]));
   if(id>0){
    await Motion.FinishActor(me,id);
    bool eligible=id switch{
     2=>p.DiscardPile.Cards.OfType<FalconCard>().Any(c=>Trap(c.Key)!=null),
     4=>p.Hand.Cards.Any(c=>c.Keywords.Contains(CardKeyword.Unplayable)),
     5=>Space&&p.ExhaustPile.Cards.Any(c=>c is FalconCard&&!c.EnergyCost.CostsX),
     _=>true
    };
    Motion.HoldTheLine(me,id,eligible);
   }
   switch(id){
    case 0:Rearm(true);await Rally(ctx,null,0);break;
    case 1:await Armor(20);await PlayerCmd.GainEnergy(1,Owner);break;
    case 2:foreach(var c in p.DiscardPile.Cards.OfType<FalconCard>().Where(c=>Trap(c.Key)!=null).ToArray())if(Live&&p.DiscardPile.Cards.Contains(c))await Fire(ctx,c);break;
    case 3:await PowerCmd.Apply<BufferPower>(ctx,me,1,me,null);break;
    case 4:var bad=p.Hand.Cards.Where(c=>c.Keywords.Contains(CardKeyword.Unplayable)).ToArray();if(bad.Length>0)await CardCmd.DiscardAndDraw(ctx,bad,bad.Length);break;
    case 5:var old=p.ExhaustPile.Cards.LastOrDefault(c=>c is FalconCard&&!c.EnergyCost.CostsX);if(old!=null&&Space){if(old.IsUpgradable)CardCmd.Upgrade(old);await CardPileCmd.Add(old,PileType.Hand);old.EnergyCost.SetThisTurnOrUntilPlayed(0);}break;
    case 6:await PlayerCmd.GainEnergy(1,Owner);await CardPileCmd.Draw(ctx,2,Owner,false);break;
   }
   return;
  }
  int i=council.Face;if(i<0)return;
  Motion.Descend(council.Creature,i);
  var name=GodHand.Names[i]+HawkText.T("　→　下回合 ")+GodHand.Names[(i+1)%4]+"\n";
  switch(i){
   case 0:
    offered=Enumerable.Range(0,7).Where(Has).DefaultIfEmpty(-1).Last();
    Motion.MarkWitness(council.Creature,offered);
    if(offered>=0&&Space){
     Notice(name+HawkText.T("城堡的代价　·　")+Flight.Names[offered]+(HawkText.Locale=="zhs"?"将离队至战斗结束":HawkText.T("本战离队")));
     await CardPileCmd.AddGeneratedCardToCombat(me.CombatState.CreateCard<DistantKeep>(Owner),PileType.Hand,Owner,CardPilePosition.Bottom);
     if(p.Hand.Cards.Any(card=>card is DistantKeep))Motion.OfferedView(council.Creature,offered);
    }else Notice(name+HawkText.T("城堡已远去"));
    break;
   case 1:Notice(name+HawkText.T("洗入 ")+GodHand.Rats+HawkText.T(" 张疫鼠　·　调兵可清除"));for(int n=0;n<GodHand.Rats;n++)await Rat(PileType.Draw);break;
   case 2:Notice(name+HawkText.T("手打攻击失去1生命，获得2临时力量"));break;
   case 3:mirror=true;Notice(name+HawkText.T("首张手打攻击反弹　·　伏击和同伴安全"));break;
  }
 }
 public override async Task BeforeCardPlayed(CardPlay play){
  if(council!=null&&play.Player==Owner)Motion.FoldOpening(council.Creature);
  if(council==null||council.Last||play.Player!=Owner||play.IsAutoPlay||!play.IsFirstInSeries||play.Card.Type!=CardType.Attack)return;
  if(council.Face==2){
   var ctx=new ThrowingPlayerChoiceContext();
   await CreatureCmd.Damage(ctx,Owner.Creature,1,ValueProp.Unblockable|ValueProp.Unpowered,null);
   // TemporaryStrengthPower is an abstract rule, not a registered power.
   // Use the game's stackable positive effect, which removes the strength
   // on side end. Never modify permanent Strength directly.
   if(Owner.Creature.IsAlive)await PowerCmd.Apply<FlexPotionPower>(ctx,Owner.Creature,2,Owner.Creature,null);
  }
  if(Mirrors){reflected=play;mirror=false;Notice(HawkText.T("波特　→　下回合 尤比克\n裂隙已闭合"));}
 }
 void MirrorAttack(AttackCommand cmd){
  if(allyAttack||reflected==null||cmd.CardPlay!=reflected||cmd.Attacker!=Owner.Creature)return;
  if(cmd.IsMultiTargeted)targetSet.SetValue(cmd,null);
  AccessTools.Property(typeof(AttackCommand),"SingleTarget").SetValue(cmd,Owner.Creature);
  AccessTools.Property(typeof(AttackCommand),"TargetSide").SetValue(cmd,Owner.Creature.Side);
  Motion.BendRow(council?.Creature);
  Motion.Warp(Owner.Creature,Owner.Creature);
 }

 public override async Task BeforeSideTurnEndVeryEarly(PlayerChoiceContext ctx,CombatSide side,IEnumerable<Creature> creatures){
  if(side!=CombatSide.Player||council==null)return;
  Motion.LoseView(council.Creature);
  offered=-1;reflected=null;mirror=false;
  int rats=Owner.PlayerCombatState.Hand.Cards.OfType<MidlandRat>().Count();
  for(int n=0;n<rats;n++)await Rat(PileType.Discard);
 }
}
