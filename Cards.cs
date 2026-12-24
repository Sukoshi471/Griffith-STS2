using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.CardSelection;
namespace WhiteHawk;
[Pool(typeof(FalconRelics))]
public class HawkFlag:CustomRelicModel{
 const string HelpRules="每场战斗首回合额外抽一张牌。";
 protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> ExtraHoverTips=>base.ExtraHoverTips.Concat(RuleHelp.Tips("relics",Id.Entry,HelpRules));
 public override L Localization=>RuleHelp.AddTo(new RelicLoc(HawkText.T("鹰之团军旗"),CardKeywords.Highlight(HawkText.T(HelpRules)),HawkText.T("他们看到了你的旗帜。")),HelpRules);
 public override string PackedIconPath=>Art.Path("flag");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Event;
}
[Pool(typeof(FalconRelics))]
public class MoonSeal:CustomRelicModel{
 const string HelpRules="每回合首次同伴行动后，获得1能量。";
 protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> ExtraHoverTips=>base.ExtraHoverTips.Concat(RuleHelp.Tips("relics",Id.Entry,HelpRules));
 public override L Localization=>RuleHelp.AddTo(new RelicLoc(HawkText.T("月下誓约"),CardKeywords.Highlight(HawkText.T(HelpRules)),HawkText.T("黎明之前还会再见。")),HelpRules);
 public override string PackedIconPath=>Art.Path("moon");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Uncommon;
}
public abstract partial class FalconCard:CustomCardModel {
 public readonly int Key;
 readonly int low,delta,bonus;
 public string ValueKey=>Type==CardType.Attack?"Damage":effect=='B'?"Block":"HawkValue";
 // Commands take the base number. Native damage/block hooks apply enchantments once.
 public int Amount=>DynamicVars[ValueKey].IntValue;
 public bool VariableCost=>Key is 10 or 58 or 83;
 protected override bool HasEnergyCostX=>VariableCost;
 public static int HundredBonus(int sorties)=>sorties>0?1:0;
 public static int WallBonus(int allies)=>3*Math.Clamp(allies,0,int.MaxValue/3);
 public static int AbyssBonus(int burned)=>Math.Max(0,burned);
 internal static string AbyssHint(int burned){
  int n=AbyssBonus(burned);
  return HawkText.F($"本场已消耗{n}张牌，额外攻击{n}次。");
 }
 public int Repetitions(int x,int sorties,int burned)=>Key switch{
  10=>x,58=>2*x+HundredBonus(sorties),83=>x+AbyssBonus(burned),_=>0
 };
 public int Bonus=>bonus==0?0:DynamicVars["HawkBonus"].IntValue;
 // The ambush tray also renders cards outside the hand. Use an isolated native
 // preview so stale targeting, combat buffs and the order of UI refreshes can't
 // change the printed numbers or overwrite the hand's current preview.
 int Printed(string key){
  var value=DynamicVars[key];
  if(Enchantment==null||value is not (DamageVar or BlockVar))return value.IntValue;
  var copy=value.Clone();
  copy.UpdateCardPreview(this,CardPreviewMode.Normal,null,false);
  return (int)copy.PreviewValue;
 }
 // DamageVar supplies its base value. The source is this card, never the one
 // that milled it. A free ambush has no CardPlay and doesn't count as a play.
 internal Task DealAmbushDamage(PlayerChoiceContext ctx,Creature enemy){
  var hit=(DamageVar)DynamicVars["HawkTrap"];
  var me=Owner.Creature;
  return Key==46
   ?CreatureCmd.Damage(ctx,me.CombatState.HittableEnemies.ToArray(),hit,me,this,null)
   :CreatureCmd.Damage(ctx,enemy,hit,me,this,null);
 }
 public int TrapAmount=>CrimsonEgg.TrapBase(Key)>0?Printed("HawkTrap"):Key is 6 or 13 or 29 or 71?Bonus:0;
 public string ResolvedText=>WithSecondary(Text,Key is 33 or 64?Printed(SecondaryKey).ToString():"")
  .Replace("{HawkValue}",Printed(ValueKey).ToString()).Replace("{HawkBonus}",Bonus.ToString()).Replace("{HawkTrap}",TrapAmount.ToString());
 readonly char effect;
 readonly string sourceLabel; public virtual string Label=>HawkText.T(sourceLabel);
 readonly string rules;
 readonly bool exhaust,cheaper;
 bool Muster=>rules.Contains("调兵");
 // Offline catalogs include the keyword. The game appends it automatically.
 // The game caches one localization per card. Its native show formatter handles
 // the upgrade preview, while the offline catalog reads the actual upgrade state.
 string DescriptionRules(bool template){
  if(Key==27)return SideBySide.Result;
  string text=HawkText.T(rules);
  if(template&&VariableCost&&text.Contains("{HawkValue}"))return "{HawkXLead}{HawkValue}{HawkXTail}";
  if(Key!=11)return text;
  string link=HawkText.T("接在另一种剑技后，抽1张牌。");
  string upgrade=HawkText.T("若连续打出3种不同剑技，改为抽{HawkBonus}张。");
  return text+"\n"+link+(template?"{IfUpgraded:show:"+upgrade+"}":IsUpgraded?upgrade:"");
 }
 public string Text=>DescriptionRules(false)+(exhaust?HawkText.T("消耗。"):"");
 protected FalconCard(int id,string label,int cost,CardRarity rarity,int val,int inc,char kind,string text,bool exhaust=false,int bonus=0,bool cheaper=false):
 base(cost,kind is 'A' or 'X' or 'M'?CardType.Attack:kind=='P'?CardType.Power:CardType.Skill,rarity,kind is 'A' or 'X'?TargetType.AnyEnemy:kind=='M'?TargetType.AllEnemies:TargetType.Self){
  Key=id;sourceLabel=label;low=val;delta=inc;effect=kind;rules=text;this.exhaust=exhaust;this.bonus=bonus;this.cheaper=cheaper;
 }
 public override string CustomPortraitPath=>Art.Path("card"+Key);
 protected override bool IsPlayable=>Key is not (26 or 27);
 public override bool GainsBlock=>effect=='B'||Key is 2 or 33;
 public override IEnumerable<CardKeyword> CanonicalKeywords=>exhaust?[CardKeyword.Exhaust]:[];
 internal static string MusterHelp=>HawkText.T("将抽牌堆顶指定数量的牌移入弃牌堆，不足时不洗牌。伏击默认按顺序免费发动，可触发同伴协同。点击伏击区切换手动，可单选或全部发动，回合结束失效。");
 // Keep the original localization keys for the two fixed secondary amounts.
 string SecondaryKey=>Key==33?"Block":"HawkCharge";
 int SecondaryBase=>Key==33?8:4;
 string WithSecondary(string text,string value)=>Key is 33 or 64?text.Replace(SecondaryBase.ToString(),value):text;
 string BodyText=>WithSecondary(DescriptionRules(true),"{"+SecondaryKey+"}").Replace("{HawkValue}","{"+ValueKey+"}");
 public override L Localization{
  get{
   L extra=new();
   if(Type==CardType.Attack)extra.Add(("mirror.title",HawkText.T("因果逆转")));
   if(Muster){extra.Add(("muster.title",HawkText.T("调兵")));extra.Add(("muster.description",MusterHelp));}
   if(Key is 40 or 53){extra.Add(("supply.title",Label));extra.Add(("supply.description",HawkText.T("主动弃牌或将牌从抽牌堆直接移入弃牌堆（含调兵）均可触发。正常出牌、消耗和洗牌不算。")));}
   if(Key is 5 or 22)extra.Add(("reset.title",HawkText.T("恢复协同")));
   if(HintCard)extra.Add(("link.title",Key==31?HawkText.T("鹰爪"):CrimsonEgg.Sword(Key)?HawkText.T("剑技连携"):HawkText.T("条件已满足")));
   if(Key is 0 or 1){
    string tag=Key==0?HawkText.T("打击"):HawkText.T("防御");
    extra.Add(("basic.title",HawkText.T("基础")+tag));
    extra.Add(("basic.description",HawkText.F($"视为「{tag}」，可享受对应的卡牌、遗物和事件效果。")));
   }
   return new CardLoc(Label,CardKeywords.Highlight(BodyText),RuleHelp.AddTo(extra,rules).ToArray());
  }
 }
 protected override IEnumerable<IHoverTip> ExtraHoverTips{
  get{
   foreach(var tip in base.ExtraHoverTips)yield return tip;
   if(Type==CardType.Attack&&HandEgg?.Mirrors==true)
    yield return new HoverTip(new LocString("cards",Id.Entry+".mirror.title"),HawkText.T("现在手动打出这张牌，攻击将转向自己。伏击与同伴行动不受影响。"),null);
   if(Key==83&&HandEgg is {} abyss)
    yield return new HoverTip(new LocString("cards",Id.Entry+".title"),AbyssHint(abyss.Burned),null);
   if(Key is 5 or 22){
    var egg=HandEgg;
    yield return new HoverTip(new LocString("cards",Id.Entry+".reset.title"),CrimsonEgg.ResetRule+(egg==null?"":"\n"+egg.ResetPreview(Key==22)),null);
   }
   if(Key is not (5 or 22)&&HintCard&&HandHint() is string hint)
    yield return new HoverTip(new LocString("cards",Id.Entry+".link.title"),hint,null);
   if(Key is 40 or 53)yield return new HoverTip(new LocString("cards",Id.Entry+".supply.title"),new LocString("cards",Id.Entry+".supply.description"),null);
   if(Key is 0 or 1)yield return new HoverTip(new LocString("cards",Id.Entry+".basic.title"),new LocString("cards",Id.Entry+".basic.description"),null);
   foreach(var tip in RuleHelp.Tips("cards",Id.Entry,rules))yield return tip;
   if(Muster)yield return new HoverTip(new LocString("cards",Id.Entry+".muster.title"),new LocString("cards",Id.Entry+".muster.description"),null);
  }
 }
 protected override IEnumerable<MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar> CanonicalVars{
  get{
   if(Type==CardType.Attack)yield return new DamageVar(low,effect=='M'?ValueProp.Move|ValueProp.IsAoe:ValueProp.Move);
   else if(effect=='B')yield return new BlockVar(low,ValueProp.Move);
   else yield return new("HawkValue",low);
   if(Key==33)yield return new BlockVar(SecondaryBase,ValueProp.Move);
   if(Key==64)yield return new DamageVar(SecondaryKey,SecondaryBase,ValueProp.Move);
   int trap=CrimsonEgg.TrapBase(Key);
   if(trap>0){
    if(Key is 3 or 46 or 66)yield return new DamageVar("HawkTrap",trap,Key==46?ValueProp.Move|ValueProp.IsAoe:ValueProp.Move);
    else yield return new BlockVar("HawkTrap",trap,ValueProp.Move);
   }
   if(bonus>0)yield return new("HawkBonus",bonus);
  }
 }
 protected override void OnUpgrade(){
  if(cheaper)EnergyCost.UpgradeBy(-1);
  if(delta!=0)DynamicVars[ValueKey].UpgradeValueBy(delta);
  if(CrimsonEgg.TrapBase(Key)>0)DynamicVars["HawkTrap"].UpgradeValueBy(Key==46?2:3);
  if(bonus>0)DynamicVars["HawkBonus"].UpgradeValueBy(1);
 }
 public static int AttackBeats(int key,bool acted,int sorties,int allies,bool wounded)=>key switch{
  31=>acted?3:2,45=>acted?2:1,57=>wounded?4:2,64=>1+allies,
  71=>sorties>0?3:1,89=>sorties==0?3:2,_=>1
 };
 protected override async Task OnPlay(PlayerChoiceContext ctx,CardPlay play){
  var egg=Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  int repeats=VariableCost?Repetitions(ResolveEnergyXValue(),egg?.Sorties??0,egg?.Burned??0):0;
  await Motion.FinishActor(Owner.Creature);
  if(egg!=null&&CrimsonEgg.Sword(Key)){
   await egg.BeforeSword(ctx,play,Key);
   if(!Owner.Creature.IsAlive||Owner.Creature.CombatState?.HittableEnemies.Any()!=true)return;
   if(egg.LostTarget(play)){
    // Draw, discard and energy still resolve on a surviving battlefield.
    await Tactics(ctx,play,egg,Amount);
    return;
   }
  }
  Motion.OrderAccepted(Owner.Creature,Key,this,play);
  bool apostleStrike=Motion.ApostleStrike(Key,egg?.Dark==true);
  if(Key==76||Key==58&&!apostleStrike&&repeats==0)Motion.HeavyOrder(Owner.Creature,Key);
  if(VariableCost&&Motion.EmptyOrder(Key,repeats,egg?.Active??0))Motion.EmptyRelease(Owner.Creature,Key);
  else if(Key!=31)
   Motion.Hero(Owner.Creature,Motion.CommandPose(Key)?2:Type==CardType.Attack?0:GainsBlock?1:2,play.Target??(Type==CardType.Attack?Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault():null),Key,Motion.CommandPose(Key)?1:VariableCost&&Type==CardType.Attack?repeats:AttackBeats(Key,egg?.VanguardActed==true,egg?.Sorties??0,egg?.TeamCount??0,Owner.Creature.CurrentHp*2<=Owner.Creature.MaxHp));
  if(Key==32&&egg?.AssignedRift(play)==true)Motion.ShortAdvance(Owner.Creature);
  int n=Amount;
  if(Motion.IsScene(Key))await Motion.EmberPlay(Owner.Creature,Key);
  if(VariableCost){
   if(Key==10){
    for(int i=0;i<repeats;i++)await Motion.GuardBlock(Owner.Creature,play,Key,n,i,false);
    if(egg?.Active>0)await Motion.GuardBlock(Owner.Creature,play,Key,WallBonus(egg.Active),repeats,true);
   }else if(repeats>0&&play.Target?.IsAlive==true){
    var multi=DamageCmd.Attack(n).FromCard(this,play).Targeting(play.Target).WithHitCount(repeats).WithNoAttackerAnim();
    if(apostleStrike)await Motion.SiegeCommand(ctx,Owner.Creature,Key,multi,repeats);
    else if(Key==58)await Motion.HeavyStrike(ctx,Owner.Creature,play.Target,Key,multi);
    else if(Key==83)await Motion.BladeCommand(ctx,Owner.Creature,Key,multi,segments:repeats);
    else await multi.Execute(ctx);
   }
   return;
  }
  if(effect=='B'){
   if(Motion.IsGuard(Key))await Motion.GuardBlock(Owner.Creature,play,Key,n,0,false);
   else if(Key==37)await Motion.ReadBladeGuard(Owner.Creature,play,n);
   else await CreatureCmd.GainBlock(Owner.Creature,n,ValueProp.Move,play,false);
  }
  if(Key==14&&play.Target!=null){
   var hit=DamageCmd.Attack(n).FromCard(this,play).Targeting(play.Target).WithNoAttackerAnim();
   if(apostleStrike)await Motion.SiegeCommand(ctx,Owner.Creature,Key,hit,1);
   else await Motion.HeavyStrike(ctx,Owner.Creature,play.Target,Key,hit);
  }
  else if(effect=='A'&&play.Target!=null)await Motion.BladeCommand(ctx,Owner.Creature,Key,DamageCmd.Attack(n).FromCard(this,play).Targeting(play.Target).WithNoAttackerAnim());
  if(effect=='M')await Motion.BladeCommand(ctx,Owner.Creature,Key,DamageCmd.Attack(n).FromCard(this,play).TargetingAllOpponents(Owner.Creature.CombatState).WithNoAttackerAnim());
  if(Owner.Creature.CombatState?.HittableEnemies.Any()!=true)return;
  if(effect=='D')await CardPileCmd.Draw(ctx,n,Owner,false);
  if(egg==null)return;
  await Tactics(ctx,play,egg,n);
 }
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWingCut:FalconCard {
 protected override HashSet<CardTag> CanonicalTags=>[CardTag.Strike];
 public override string Theme=>HawkText.T("协同");
 public MiuraWingCut():base(0,"鹰击",1,CardRarity.Basic,6,3,'A',"剑技。造成{HawkValue}点伤害。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraGuardLine:FalconCard {
 protected override HashSet<CardTag> CanonicalTags=>[CardTag.Defend];
 public override string Theme=>HawkText.T("防守");
 public MiuraGuardLine():base(1,"列阵",1,CardRarity.Basic,5,3,'B',"获得{HawkValue}点格挡。伏击：获得{HawkTrap}点格挡。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraMuster:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraMuster():base(2,"骑阵",1,CardRarity.Basic,5,3,'B',"获得{HawkValue}点格挡。调兵3。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraEclipse:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraEclipse():base(3,"出击",1,CardRarity.Basic,7,3,'A',"剑技。造成{HawkValue}点伤害。接不同剑技时获得1能量。伏击：造成{HawkTrap}点伤害。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDawn:FalconCard,ITranscendenceCard {
 public CardModel GetTranscendenceTransformedCard()=>ModelDb.Card<CityInHand>();
 public override string Theme=>HawkText.T("过牌");
 public MiuraDawn():base(4,"远方的城堡",0,CardRarity.Basic,1,1,'D',"抽{HawkValue}张牌。可将一张手牌放到牌顶。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraReturn:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraReturn():base(5,"归队",0,CardRarity.Basic,2,1,'S',"调兵{HawkValue}。恢复先锋行动。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraLancer:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraLancer():base(6,"侧翼突击",1,CardRarity.Common,7,3,'A',"造成{HawkValue}点伤害。已打过技能时施加{HawkBonus}层易伤。伏击：施加{HawkBonus}层易伤。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWatchHill:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraWatchHill():base(7,"山丘守望",1,CardRarity.Common,6,3,'B',"获得{HawkValue}点格挡。调兵2，抽{HawkBonus}张。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraFalconCharge:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraFalconCharge():base(8,"鹰团冲锋",2,CardRarity.Common,10,4,'A',"造成{HawkValue}点伤害。全队额外行动一次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWarCouncil:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraWarCouncil():base(9,"篝火议事",0,CardRarity.Common,1,1,'D',"抽{HawkValue}张牌。本回合已有两人行动时获得1能量。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraShieldWall:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraShieldWall():base(10,"同袍之盾",0,CardRarity.Common,7,2,'B',"获得X次{HawkValue}点格挡。每名已行动的同伴另提供3点格挡。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraRift:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraRift():base(11,"剑下空隙",0,CardRarity.Common,3,2,'A',"剑技。造成{HawkValue}点伤害。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraScout:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraScout():base(12,"林间奇袭",1,CardRarity.Uncommon,8,3,'A',"造成{HawkValue}点伤害。调兵3。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraRally:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraRally():base(13,"这里交给我",1,CardRarity.Uncommon,7,3,'B',"获得{HawkValue}点格挡。已有同伴行动时抽{HawkBonus}张。伏击：至多{HawkBonus}名就绪同伴依次行动。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraSunBlade:FalconCard {
 // Keep the same card ID, cost, enchantment and upgrade across the Eclipse.
 bool Joined=>IsMutable&&Owner?.Relics?.OfType<CrimsonEgg>().Any(e=>e.Dark)==true;
 public override string Label=>Joined?HawkText.T("佐德破阵"):base.Label;
 public override string Title=>Joined?Label+(IsUpgraded?"+":""):base.Title;
 static AtlasTexture charge;
 public override Texture2D CustomPortrait{
  get{
   if(!Joined)return null;
   if(GodotObject.IsInstanceValid(charge))return charge;
   var art=Art.Tex("card57");
   if(art==null)return null;
   // The upper 4:3 inset isolates Zodd's face above the old duel.
   float h=art.GetHeight()*.61f,w=h*4/3;
   return charge=new AtlasTexture{Atlas=art,Region=new Rect2((art.GetWidth()-w)*.5f,0,w,h),FilterClip=true};
  }
 }
 public override string Theme=>HawkText.T("协同");
 public MiuraSunBlade():base(14,"佐德借刀",1,CardRarity.Uncommon,6,0,'A',"造成{HawkValue}点伤害。获得2点力量。",exhaust:true,cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraPennant:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraPennant():base(15,"城头鹰旗",0,CardRarity.Uncommon,6,3,'B',"获得{HawkValue}点格挡。先锋额外追击一次。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDream:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraDream():base(16,"未尽之梦",1,CardRarity.Rare,3,1,'D',"抽{HawkValue}张牌。获得1能量。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOffering:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraOffering():base(17,"唯有你",0,CardRarity.Rare,1,1,'D',"抽{HawkValue}张牌。先锋额外追击。拒绝献祭后获得1能量。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraFalconia:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraFalconia():base(18,"法尔科尼亚",2,CardRarity.Rare,20,6,'B',"获得{HawkValue}点格挡。全队额外行动一次。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDescent:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraDescent():base(19,"黑翼降临",2,CardRarity.Rare,16,6,'A',"造成{HawkValue}点伤害。先锋额外追击一次。费蒙特获得1次扭曲，优先转向该目标。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraAmbush:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraAmbush():base(20,"诱敌",0,CardRarity.Common,4,2,'B',"获得{HawkValue}点格挡。调兵2。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraCamp:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraCamp():base(21,"夜间行军",1,CardRarity.Common,2,1,'D',"抽{HawkValue}张牌。下回合获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraRelay:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraRelay():base(22,"白鹰旗下",1,CardRarity.Uncommon,2,1,'D',"抽{HawkValue}张牌。恢复全队的常规协同次数。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDestiny:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraDestiny():base(23,"命定",1,CardRarity.Uncommon,9,3,'B',"获得{HawkValue}点格挡。将抽牌堆顶三张中的一张加入手牌。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraSiege:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraSiege():base(24,"鹰旗总攻",2,CardRarity.Rare,13,5,'A',"造成{HawkValue}点伤害。全队额外行动一次，抽{HawkBonus}张牌。",exhaust:true,bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOath:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOath():base(25,"并肩",1,CardRarity.Uncommon,10,4,'B',"获得{HawkValue}点格挡。若先锋已出手，额外追击一次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraYes:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraYes():base(26,"蚀 · 献祭",0,CardRarity.Token,0,0,'T',"献出旧团。里基特幸存，佐德接替格斯。每回合开始额外获得1点能量，从下一场战斗开始。每战获得1次扭曲，反弹一次单体攻击。每战从牌顶选一张免费。献祭后可招募使徒。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraNo:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraNo():base(27,"蚀 · 拒绝",0,CardRarity.Token,0,0,'T',SideBySide.Keep+SideBySide.Relay){}
}
