using MegaCrit.Sts2.Core.CardSelection;
namespace WhiteHawk;
[Pool(typeof(FalconRelics))]
public class HawkFlag:CustomRelicModel{
 public override L Localization=>new RelicLoc("鹰之团军旗","每场战斗首回合额外抽一张牌。","他们看到了你的旗帜。");
 public override string PackedIconPath=>Art.Path("flag");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Event;
}
[Pool(typeof(FalconRelics))]
public class MoonSeal:CustomRelicModel{
 public override L Localization=>new RelicLoc("月下誓约","每回合首次同伴行动后，获得1能量。","黎明之前还会再见。");
 public override string PackedIconPath=>Art.Path("moon");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Uncommon;
}
public abstract partial class FalconCard:CustomCardModel {
 public readonly int Key;
 readonly int low,delta;
 readonly char effect;
 public string Label{get;}
 public string Text{get;}
 protected FalconCard(int id,string label,int cost,CardRarity rarity,int val,int inc,char kind,string text):
 base(cost,kind is 'A' or 'X' or 'M'?CardType.Attack:kind=='P'?CardType.Power:CardType.Skill,rarity,kind is 'A' or 'X'?TargetType.AnyEnemy:kind=='M'?TargetType.AllEnemies:TargetType.Self){
  Key=id;Label=label;low=val;delta=inc;effect=kind;Text=text;
 }
 public override string CustomPortraitPath=>Art.Path("card"+Key);
 protected override bool IsPlayable=>Key is not (26 or 27);
 public override bool GainsBlock=>effect=='B'||Key is 2 or 33;
 public override IEnumerable<CardKeyword> CanonicalKeywords=>Text.EndsWith("消耗。")?[CardKeyword.Exhaust]:[];
 public override L Localization=>new CardLoc(Label,Text);
 protected override IEnumerable<MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar> CanonicalVars=>[new("HawkValue",low)];
 protected override void OnUpgrade()=>DynamicVars["HawkValue"].UpgradeValueBy(delta);
 protected override async Task OnPlay(PlayerChoiceContext ctx,CardPlay play){
  var egg=Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  Motion.Hero(Owner.Creature,Type==CardType.Attack?0:GainsBlock?1:2,play.Target??(Type==CardType.Attack?Owner.Creature.CombatState?.HittableEnemies.FirstOrDefault():null));
  int n=DynamicVars["HawkValue"].IntValue;
  if(effect=='B')await CreatureCmd.GainBlock(Owner.Creature,n,ValueProp.Move,play,false);
  if(effect=='A'&&play.Target!=null)await DamageCmd.Attack(n).FromCard(this,play).Targeting(play.Target).WithNoAttackerAnim().Execute(ctx);
  if(effect=='M')await DamageCmd.Attack(n).FromCard(this,play).TargetingAllOpponents(Owner.Creature.CombatState).WithNoAttackerAnim().Execute(ctx);
  if(Owner.Creature.CombatState?.HittableEnemies.Any()!=true)return;
  if(effect=='D')await CardPileCmd.Draw(ctx,n,Owner,false);
  if(egg==null)return;
  await Tactics(ctx,play,egg,n);
 }
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWingCut:FalconCard {
 protected override HashSet<CardTag> CanonicalTags=>[CardTag.Strike];
 public override string Theme=>"协同";
 public MiuraWingCut():base(0,"鹰击",1,CardRarity.Basic,6,3,'A',"剑技。造成{HawkValue}点伤害。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraGuardLine:FalconCard {
 protected override HashSet<CardTag> CanonicalTags=>[CardTag.Defend];
 public override string Theme=>"防守";
 public MiuraGuardLine():base(1,"列阵",1,CardRarity.Basic,5,3,'B',"获得{HawkValue}点格挡。伏击：获得4点格挡。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraMuster:FalconCard {
 public override string Theme=>"过牌";
 public MiuraMuster():base(2,"集结",1,CardRarity.Basic,5,3,'B',"获得{HawkValue}点格挡。调兵3（牌顶3张进弃牌堆，伏击可点击发动）。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraEclipse:FalconCard {
 public override string Theme=>"先锋";
 public MiuraEclipse():base(3,"出击",1,CardRarity.Basic,7,3,'A',"剑技。造成{HawkValue}点伤害。接不同剑技时获得1能量。伏击：造成6点伤害。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDawn:FalconCard {
 public override string Theme=>"过牌";
 public MiuraDawn():base(4,"远方的城堡",0,CardRarity.Basic,1,1,'D',"抽{HawkValue}张牌。可将一张手牌放到牌顶。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraReturn:FalconCard {
 public override string Theme=>"先锋";
 public MiuraReturn():base(5,"归队",0,CardRarity.Basic,2,1,'S',"调兵{HawkValue}。恢复先锋行动。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraLancer:FalconCard {
 public override string Theme=>"协同";
 public MiuraLancer():base(6,"侧翼突击",1,CardRarity.Common,7,3,'A',"造成{HawkValue}点伤害。已打过技能时施加1易伤。伏击：施加1易伤。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWatchHill:FalconCard {
 public override string Theme=>"防守";
 public MiuraWatchHill():base(7,"山丘守望",1,CardRarity.Common,6,3,'B',"获得{HawkValue}点格挡。调兵2，抽1张。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraFalconCharge:FalconCard {
 public override string Theme=>"协同";
 public MiuraFalconCharge():base(8,"鹰团冲锋",2,CardRarity.Common,10,4,'A',"造成{HawkValue}点伤害。全队额外行动一次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWarCouncil:FalconCard {
 public override string Theme=>"过牌";
 public MiuraWarCouncil():base(9,"篝火议事",0,CardRarity.Common,1,1,'D',"抽{HawkValue}张牌。本回合已有两人行动时获得1能量。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraShieldWall:FalconCard {
 public override string Theme=>"防守";
 public MiuraShieldWall():base(10,"同袍之盾",1,CardRarity.Common,10,4,'B',"获得{HawkValue}点格挡。每名已行动的同伴再提供3点格挡。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraRift:FalconCard {
 public override string Theme=>"协同";
 public MiuraRift():base(11,"裂隙",0,CardRarity.Common,3,2,'A',"剑技。造成{HawkValue}点伤害。接不同剑技时抽1张。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraScout:FalconCard {
 public override string Theme=>"协同";
 public MiuraScout():base(12,"先遣队",1,CardRarity.Uncommon,8,3,'A',"造成{HawkValue}点伤害。调兵3。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraRally:FalconCard {
 public override string Theme=>"防守";
 public MiuraRally():base(13,"驰援",1,CardRarity.Uncommon,7,3,'B',"获得{HawkValue}点格挡。已有同伴行动时抽1张。伏击：首位就绪同伴行动。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraSunBlade:FalconCard {
 public override string Theme=>"协同";
 public MiuraSunBlade():base(14,"破晓",1,CardRarity.Uncommon,6,3,'A',"造成{HawkValue}点伤害。获得1力量。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraPennant:FalconCard {
 public override string Theme=>"先锋";
 public MiuraPennant():base(15,"旗语",0,CardRarity.Uncommon,6,3,'B',"获得{HawkValue}点格挡。先锋额外追击一次。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDream:FalconCard {
 public override string Theme=>"过牌";
 public MiuraDream():base(16,"未尽之梦",1,CardRarity.Rare,3,1,'D',"抽{HawkValue}张牌。获得1能量。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOffering:FalconCard {
 public override string Theme=>"过牌";
 public MiuraOffering():base(17,"唯有你",0,CardRarity.Rare,1,1,'D',"抽{HawkValue}张牌。先锋额外追击。拒绝献祭后获得1能量。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraFalconia:FalconCard {
 public override string Theme=>"防守";
 public MiuraFalconia():base(18,"法尔科尼亚",2,CardRarity.Rare,20,6,'B',"获得{HawkValue}点格挡。全队额外行动一次。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDescent:FalconCard {
 public override string Theme=>"先锋";
 public MiuraDescent():base(19,"黑翼降临",2,CardRarity.Rare,16,6,'A',"造成{HawkValue}点伤害。先锋额外追击一次。费蒙特重置扭曲并指定落点。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraAmbush:FalconCard {
 public override string Theme=>"防守";
 public MiuraAmbush():base(20,"诱敌",0,CardRarity.Common,4,2,'B',"获得{HawkValue}点格挡。调兵2。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraCamp:FalconCard {
 public override string Theme=>"过牌";
 public MiuraCamp():base(21,"夜间行军",1,CardRarity.Common,2,1,'D',"抽{HawkValue}张牌。下回合获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraRelay:FalconCard {
 public override string Theme=>"过牌";
 public MiuraRelay():base(22,"临阵换将",1,CardRarity.Uncommon,2,1,'D',"抽{HawkValue}张牌。重置全队的首次协同。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraDestiny:FalconCard {
 public override string Theme=>"防守";
 public MiuraDestiny():base(23,"命定",1,CardRarity.Uncommon,9,3,'B',"获得{HawkValue}点格挡。将抽牌堆顶三张中的一张加入手牌。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraSiege:FalconCard {
 public override string Theme=>"协同";
 public MiuraSiege():base(24,"易帜",2,CardRarity.Rare,13,5,'A',"造成{HawkValue}点伤害。全队额外行动一次，抽两张牌。消耗。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOath:FalconCard {
 public override string Theme=>"先锋";
 public MiuraOath():base(25,"并肩",1,CardRarity.Uncommon,10,4,'B',"获得{HawkValue}点格挡。若先锋已出手，额外追击一次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraYes:FalconCard {
 public override string Theme=>"协同";
 public MiuraYes():base(26,"蚀 · 献祭",0,CardRarity.Token,0,0,'T',"献出旧团，佐德接替格斯。每回合开始额外获得1点能量，从下一场战斗开始。每轮扭曲首次单体攻击，每战从牌顶选一张免费。献祭后可招募使徒。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraNo:FalconCard {
 public override string Theme=>"协同";
 public MiuraNo():base(27,"蚀 · 拒绝",0,CardRarity.Token,0,0,'T',"保留鹰之团。下一战开局获得20格挡。每回合第三张手打牌让全队额外行动一次。"){}
}






