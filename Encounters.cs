using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Enchantments;
namespace WhiteHawk;
public class SnowHill:CustomEventModel{
 public override string CustomInitialPortraitPath=>Art.Path("snow_duel");
 public override bool IsAllowed(IRunState run)=>run.Players.All(p=>p.Character is Griffith&&!p.Relics.Any(r=>r is HawkFlag));
 public override L Localization=>new EventLoc(HawkText.T("雪原的岔路"),
  new EventPageLoc("INITIAL",HawkText.T("天还没亮，格斯就收拾好了行李。\n「这回，我也想找件自己非做不可的事。」\n他说完，站在雪里等你开口。"),
   new EventOptionLoc("STAY",HawkText.T("举起军旗"),HawkText.T("获得鹰之团军旗。每场战斗首回合额外抽一张牌。")),
   new EventOptionLoc("LEAVE",HawkText.T("记住这一剑"),HawkText.T("选1张剑技，赋予固有和保留")),
   new EventOptionLoc("RELEASE",HawkText.T("松开手"),HawkText.T("从牌组中移除1张牌"))),
  new EventPageLoc("FLAG",HawkText.T("格斯回头望了一眼。\n风把旗吹开了。鹰旗下，昨晚替他送行的人，一个也没走。")),
  new EventPageLoc("SNOW",HawkText.T("「保重，格斯。」\n他背对着你挥了挥手。直到脚印落满新雪，你才回到火边。")));

 // Keep the original STAY / LEAVE history keys. Never overwrite an enchantment.
 public static bool CanRemember(CardModel card)=>card is FalconCard sword&&CrimsonEgg.Sword(sword.Key)
  &&card.Enchantment==null&&ModelDb.Enchantment<RoyallyApproved>().CanEnchant(card);
 public static bool CanForget(CardModel card)=>card.IsRemovable;
 public static string OtherChoice(IEnumerable<CardModel> cards)=>cards.Any(CanRemember)?"LEAVE":cards.Any(CanForget)?"RELEASE":null;
 protected override IReadOnlyList<EventOption> GenerateInitialOptions(){
  var flag=Option(Stay).WithRelic<HawkFlag>(Owner);
  return OtherChoice(Owner.Deck.Cards) switch {
   "LEAVE"=>[flag,Option(Leave,HoverTipFactory.FromEnchantment<RoyallyApproved>(1))],
   "RELEASE"=>[flag,Option(Release)],
   _=>[flag]
  };
 }
 async Task Stay(){
  await RelicCmd.Obtain<HawkFlag>(Owner);
  SetEventFinished(PageDescription("FLAG"));
 }
 void Reselect()=>SetEventState(PageDescription("INITIAL"),GenerateInitialOptions());
 async Task Leave(){
  var prefs=new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt,1){Cancelable=false,RequireManualConfirmation=true};
  var cards=await CardSelectCmd.FromDeckForEnchantment(Owner,ModelDb.Enchantment<RoyallyApproved>(),1,CanRemember,prefs);
  var target=cards.SingleOrDefault();
  if(target==null||!Owner.Deck.Cards.Contains(target)||!CanRemember(target)){Reselect();return;}
  CardCmd.Enchant<RoyallyApproved>(target,1);
  SetEventFinished(PageDescription("SNOW"));
 }
 async Task Release(){
  var prefs=new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt,1){Cancelable=false,RequireManualConfirmation=true};
  var cards=await CardSelectCmd.FromDeckForRemoval(Owner,prefs,CanForget);
  var target=cards.SingleOrDefault();
  if(target==null||!Owner.Deck.Cards.Contains(target)||!CanForget(target)){Reselect();return;}
  await CardPileCmd.RemoveFromDeck(target);
  SetEventFinished(PageDescription("SNOW"));
 }
}
public abstract class Foe:CustomMonsterModel,ILocalizationProvider,ISceneConversions{
 protected abstract int ArtId{get;}
 protected abstract string BossName{get;}
 protected abstract (string name,int hit,int shield)[] Pattern{get;}
 public string LocTable=>"monsters";
 public L Localization=>new MonsterLoc(BossName,Pattern.Select((v,i)=>("MOVE_"+i,v.name)));
 public override int MaxInitialHp=>MinInitialHp;
 void ISceneConversions.RegisterSceneConversions(){}
 public override NCreatureVisuals CreateCustomVisuals()=>Art.Actor(ArtId);
 public override string CustomVisualPath=>(string)HarmonyLib.AccessTools.Property(typeof(MonsterModel),"VisualsPath").GetValue(ModelDb.Monster<MegaCrit.Sts2.Core.Models.Monsters.CeremonialBeast>());
 public override Task AfterDamageReceived(PlayerChoiceContext ctx,Creature target,DamageResult result,ValueProp props,Creature dealer,CardModel source){
  if(target==Creature)Motion.Hurt(target,result);
  if(dealer==Creature)Motion.BossResult(dealer,target,result);
  return Task.CompletedTask;
 }
 protected override MonsterMoveStateMachine GenerateMoveStateMachine(){
  int cycles=0;
  var pattern=Pattern;
  var moves=pattern.Select((entry,i)=>{
   int Hit()=>entry.hit+cycles*(ArtId==3?3:2);
   async Task Perform(IReadOnlyList<Creature> targets){
    if(entry.shield>0)await CreatureCmd.GainBlock(Creature,entry.shield,ValueProp.Move,null,false);
    await Motion.EnemyBeat(Creature,i,targets.FirstOrDefault(),entry.hit>0?Hit():0);
    using var lethal=Motion.ObserveLethal(Creature);
    try{if(entry.hit>0){
     if(targets.Count==1)await DamageCmd.Attack(Hit()).FromMonster(this).WithNoAttackerAnim().Execute(new ThrowingPlayerChoiceContext());
     else await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(),targets,Hit(),ValueProp.Move,Creature);
    }}finally{Motion.EndEnemy(Creature);}
    if(i==pattern.Length-1)cycles++;
   }
   var intents=new List<AbstractIntent>();
   if(entry.hit>0)intents.Add(new SingleAttackIntent(()=>Hit()));
   if(entry.shield>0)intents.Add(new DefendIntent());
   return new MoveState("MOVE_"+i,Perform,intents.ToArray());
  }).ToArray();
  for(int i=0;i<moves.Length;i++)moves[i].FollowUpState=moves[(i+1)%moves.Length];
  return new MonsterMoveStateMachine(moves,moves[0]);
 }
}
public class Zodd:Foe{
 protected override int ArtId=>3;
 protected override string BossName=>HawkText.T("不死的佐德");
 public override int MinInitialHp=>202;
 protected override (string,int,int)[] Pattern=>[(HawkText.T("试探"),11,0),(HawkText.T("兽化"),6,10),(HawkText.T("不死者的咆哮"),23,0)];
}
public class RoseKnight:Foe{
 protected override int ArtId=>4;
 protected override string BossName=>HawkText.T("骷髅骑士");
 public override int MinInitialHp=>296;
 protected override (string,int,int)[] Pattern=>[(HawkText.T("蔷薇之盾"),8,19),(HawkText.T("因果反击"),27,0),(HawkText.T("幽骑"),16,9),(HawkText.T("断界"),32,0)];
}
public partial class GodHand:Foe{
 protected override int ArtId=>5;
 protected override string BossName=>HawkText.T("神之手");
 public override int MinInitialHp=>FirstHp;
 protected override (string,int,int)[] Pattern=>[(HawkText.T("尤比克 · 幻视"),BaseHit[0],0),(HawkText.T("康拉德 · 瘟疫"),BaseHit[1],0),(HawkText.T("斯兰 · 幽界"),BaseHit[2],0),(HawkText.T("波特 · 因果律"),BaseHit[3],0),(HawkText.T("命定之死"),0,0),(HawkText.T("逆流"),0,0),(HawkText.T("逆流"),0,0),(HawkText.T("命定之死"),999,0)];
}
public abstract class EclipseBoss<T>:CustomEncounterModel,ILocalizationProvider where T:Foe{
 protected EclipseBoss(RoomType type=RoomType.Boss):base(type,true){}
 protected abstract string Caption{get;}
 protected abstract string Badge{get;}
 public string LocTable=>"encounters";
 public L Localization=>new EncounterLoc(Caption,HawkText.Locale=="zhs"?"败于"+Caption+"。":HawkText.T("被")+Caption+HawkText.T("拦在了城门之外。"));
 public override string BossNodePath=>"res://Griffith/"+Badge;
 public override string CustomRunHistoryIconPath=>Art.Path(Badge);
 public override string CustomRunHistoryIconOutlinePath=>Art.Path(Badge+"_outline");
 public override IEnumerable<MonsterModel> AllPossibleMonsters=>[ModelDb.Monster<T>()];
 protected override IReadOnlyList<(MonsterModel,string)> GenerateMonsters()=>[(ModelDb.Monster<T>().ToMutable(),null)];
}
public class ZoddGate:EclipseBoss<Zodd>{
 protected override string Caption=>HawkText.T("不死的佐德"); protected override string Badge=>"boss3";
 public override bool IsValidForAct(ActModel a)=>false;
}
public class RoseGate:EclipseBoss<RoseKnight>{
 protected override string Caption=>HawkText.T("骷髅骑士");protected override string Badge=>"boss4";
 public override bool IsValidForAct(ActModel a)=>false;
}
public class AbyssGate:EclipseBoss<GodHand>{
 protected override string Caption=>HawkText.T("神之手");protected override string Badge=>"boss5";
 public override bool IsValidForAct(ActModel a)=>false;
}
