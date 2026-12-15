namespace WhiteHawk;
[Pool(typeof(FalconRelics))]
public class CrimsonEgg:CustomRelicModel {
 public override L Localization=>new RelicLoc("霸王之卵","每场以白鹰和2羁绊开始，上限9。白鹰每打出一张本家牌后获得1羁绊。费蒙特每张攻击消耗1羁绊，伤害+5。光之鹰每张本家牌额外获得等同羁绊一半（向上取整）的格挡。","它会回到命定之人的手中。");
 public override string PackedIconPath=>Art.Path("egg");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Starter;
 public override bool ShowCounter=>true;
 public override int DisplayAmount=>Bond;
 public int Bond{get;private set;}
 public int Form{get;private set;}
 public void Change(int n){Bond=Math.Clamp(Bond+n,0,9);InvokeDisplayAmountChanged();}
 public void Shift(int n){
  Form=n;
  if(Owner.Creature.GetCreatureNode()?.Visuals?.Body is Sprite2D body){
   Art.Set(body,n);
   body.Modulate=new Color(2,2,2);body.CreateTween().TweenProperty(body,"modulate",Colors.White,.32);
  }
 }
 public override Task BeforeCombatStart(){Bond=0;Change(Owner.Relics.Any(r=>r is HawkFlag)?4:2);Shift(0);return Task.CompletedTask;}
 public override Task AfterCombatEnd(CombatRoom room){Form=0;Change(-9);return Task.CompletedTask;}
}
[Pool(typeof(FalconRelics))]
public class HawkFlag:CustomRelicModel{
 public override L Localization=>new RelicLoc("鹰之团军旗","霸王之卵改为以4羁绊开始战斗。","风向变了，旗帜依然在。");
 public override string PackedIconPath=>Art.Path("flag");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Event;
}
[Pool(typeof(FalconRelics))]
public class MoonSeal:CustomRelicModel{
 public override L Localization=>new RelicLoc("月下誓约","当你从另一形态变回白鹰时，抽1张牌。","黎明之前还会再见。");
 public override string PackedIconPath=>Art.Path("moon");
 protected override string BigIconPath=>PackedIconPath;
 public override RelicRarity Rarity=>RelicRarity.Uncommon;
}
public abstract class FalconCard:CustomCardModel{
 readonly int id;
 protected FalconCard(int key,int cost,CardRarity rarity,bool atk):base(cost,atk?CardType.Attack:CardType.Skill,rarity,atk?TargetType.AnyEnemy:TargetType.Self){id=key;}
 public override string CustomPortraitPath=>Art.Path("card"+id);
 public override bool GainsBlock=>id is 1 or 4 or 7 or 10 or 13 or 15 or 18;
 public override IEnumerable<CardKeyword> CanonicalKeywords=>id is 3 or 4 or 5 ? [CardKeyword.Retain] : id is 9 or 16 ? [CardKeyword.Exhaust] : [];
 public abstract string Label{get;}
 public abstract string Text{get;}
 public override L Localization=>new CardLoc(Label,Text);
 static readonly int[] low=[6,5,2,8,6,0,7,7,11,3,5,4,9,12,16,3,3,12,14,15];
 static readonly int[] delta=[3,3,1,4,3,1,3,3,4,1,3,2,3,4,6,2,1,6,5,5];
 protected override IEnumerable<MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar> CanonicalVars=>[new("HawkValue",low[id])];
 protected override void OnUpgrade()=>DynamicVars["HawkValue"].UpgradeValueBy(delta[id]);
 protected override async Task OnPlay(PlayerChoiceContext ctx,CardPlay play){
  var egg=Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  int start=egg?.Form??0,bond=egg?.Bond??0,up=IsUpgraded?1:0;
  var r=Flight.Resolve(id,up,start,bond);
  if(egg!=null){
   egg.Change(r.Bond-bond);
   if(start!=r.Form){egg.Shift(r.Form);if(r.Form==0&&Owner.Relics.Any(v=>v is MoonSeal))r.Draw++;}
  }
  if(r.Block>0)await CreatureCmd.GainBlock(Owner.Creature,r.Block,ValueProp.Move,play,false);
  if(r.Damage>0&&play.Target!=null)await DamageCmd.Attack(r.Damage).FromCard(this,play).Targeting(play.Target).WithNoAttackerAnim().Execute(ctx);
  if(r.Energy>0)await PlayerCmd.GainEnergy(r.Energy,Owner);
  if(r.Draw>0)await CardPileCmd.Draw(ctx,r.Draw,Owner,false);
 }
}
[Pool(typeof(FalconCards))]
public sealed class MiuraWingCut:FalconCard{public MiuraWingCut():base(0,1,CardRarity.Basic,true){} public override string Label=>"鹰击";public override string Text=>"造成{HawkValue}点伤害。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraGuardLine:FalconCard{public MiuraGuardLine():base(1,1,CardRarity.Basic,false){} public override string Label=>"列阵";public override string Text=>"获得{HawkValue}点格挡。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraMuster:FalconCard{public MiuraMuster():base(2,1,CardRarity.Basic,false){} public override string Label=>"集结";public override string Text=>"获得{HawkValue}羁绊。抽1张牌。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraEclipse:FalconCard{public MiuraEclipse():base(3,1,CardRarity.Basic,true){} public override string Label=>"蚀";public override string Text=>"切换为费蒙特，造成{HawkValue}点伤害。羁绊足够时另加5。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraDawn:FalconCard{public MiuraDawn():base(4,1,CardRarity.Basic,false){} public override string Label=>"千年之光";public override string Text=>"切换为光之鹰，获得{HawkValue}点格挡，另加形态格挡。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraReturn:FalconCard{public MiuraReturn():base(5,0,CardRarity.Basic,false){} public override string Label=>"归队";public override string Text=>"切换为白鹰。抽1张牌。额外获得{HawkValue}羁绊。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraLancer:FalconCard{public MiuraLancer():base(6,1,CardRarity.Common,true){} public override string Label=>"侧翼突击";public override string Text=>"造成{HawkValue}点伤害。获得1羁绊。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraWatchHill:FalconCard{public MiuraWatchHill():base(7,1,CardRarity.Common,false){} public override string Label=>"山丘守望";public override string Text=>"获得{HawkValue}点格挡。抽1张牌。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraFalconCharge:FalconCard{public MiuraFalconCharge():base(8,2,CardRarity.Common,true){} public override string Label=>"鹰团冲锋";public override string Text=>"造成{HawkValue}点伤害，每有1羁绊再加1。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraWarCouncil:FalconCard{public MiuraWarCouncil():base(9,0,CardRarity.Common,false){} public override string Label=>"篝火议事";public override string Text=>"获得{HawkValue}羁绊和1能量。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraShieldWall:FalconCard{public MiuraShieldWall():base(10,1,CardRarity.Common,false){} public override string Label=>"同袍之盾";public override string Text=>"获得{HawkValue}点格挡，每有1羁绊再加1。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraRift:FalconCard{public MiuraRift():base(11,0,CardRarity.Common,true){} public override string Label=>"裂隙";public override string Text=>"造成{HawkValue}点伤害。费蒙特额外加4。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraScout:FalconCard{public MiuraScout():base(12,1,CardRarity.Uncommon,true){} public override string Label=>"先遣队";public override string Text=>"造成{HawkValue}点伤害。抽1张牌，白鹰改为抽2张。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraRally:FalconCard{public MiuraRally():base(13,2,CardRarity.Uncommon,false){} public override string Label=>"驰援";public override string Text=>"获得{HawkValue}点格挡与2羁绊。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraSunBlade:FalconCard{public MiuraSunBlade():base(14,2,CardRarity.Uncommon,true){} public override string Label=>"破晓";public override string Text=>"造成{HawkValue}点伤害。光之鹰额外加8。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraPennant:FalconCard{public MiuraPennant():base(15,0,CardRarity.Uncommon,false){} public override string Label=>"旗语";public override string Text=>"获得{HawkValue}点格挡和1羁绊。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraDream:FalconCard{public MiuraDream():base(16,1,CardRarity.Rare,false){} public override string Label=>"未尽之梦";public override string Text=>"抽{HawkValue}张牌。获得1能量与2羁绊。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraOffering:FalconCard{public MiuraOffering():base(17,2,CardRarity.Rare,true){} public override string Label=>"献祭";public override string Text=>"耗尽羁绊，造成{HawkValue}点伤害，每耗1点再加3。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraFalconia:FalconCard{public MiuraFalconia():base(18,2,CardRarity.Rare,false){} public override string Label=>"法尔科尼亚";public override string Text=>"切换为光之鹰。获得{HawkValue}点格挡，每有1羁绊再加2。";}
[Pool(typeof(FalconCards))]
public sealed class MiuraDescent:FalconCard{public MiuraDescent():base(19,2,CardRarity.Rare,true){} public override string Label=>"黑翼降临";public override string Text=>"切换为费蒙特，获得3羁绊，造成{HawkValue}点伤害。";}

