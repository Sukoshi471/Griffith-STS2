using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public abstract partial class FalconCard {
 public static bool EscapeOpen(int key,CardType? discarded,bool acted,int hand)=>key switch{
  41=>discarded==CardType.Skill,61=>acted,90=>hand>=3,_=>false
 };
 public virtual string Theme=>HawkText.T("指挥");
 async Task Tactics(PlayerChoiceContext ctx,CardPlay play,CrimsonEgg e,int n){
  var me=Owner.Creature;
  var p=Owner.PlayerCombatState;
  bool Space()=>p.Hand.Cards.Count<CardPile.MaxCardsInHand;
  async Task Strength(int value)=>await PowerCmd.Apply<StrengthPower>(ctx,me,value,me,this);
  async Task<CardModel> Choose(IEnumerable<CardModel> list,bool optional=false){
   if(!play.IsAutoPlay)return await e.Choose(ctx,list,this,optional);
   return optional?null:list.FirstOrDefault();
  }
  async Task Draw(int count){
   var cards=await CardPileCmd.Draw(ctx,count,Owner,false);
   if(Key is 36 or 42 or 62 or 69&&cards!=null)Motion.BondDraw(me,cards.Count());
  }
  async Task Energy(int count){
   bool feedback=Key==16||Motion.IsEmber(Key)||Motion.IsBond(Key);
   int before=feedback?p?.Energy??0:0;
   await PlayerCmd.GainEnergy(count,Owner);
   if(feedback&&p!=null&&p.Energy>before)Motion.EmberEnergy(me,Key,Math.Min(count,p.Energy-before));
  }
  async Task ResolveEscape(bool qualified,int lost=0,int received=0){
   int before=p.Energy;
   if(qualified)await Energy(1);
   Motion.EscapeReceipt(me,Key,qualified,p.Energy>before,lost,received);
  }
  async Task NextDraw(int count)=>await PowerCmd.Apply<DrawCardsNextTurnPower>(ctx,me,count,me,this);
  async Task MarchPower<T>(int count,int cue) where T:PowerModel{
   int before=me.GetPowerAmount<T>();
   await PowerCmd.Apply<T>(ctx,me,count,me,this);
   int gained=me.GetPowerAmount<T>()-before;
   if(gained>0)Motion.MarchReceipt(me,cue,gained);
  }
  Task NextEnergy(int count)=>MarchPower<EnergyNextTurnPower>(count,0);
  bool CanHit()=>play.Target?.IsAlive==true&&!e.LostTarget(play);
  async Task Weak(int amount){if(CanHit())await PowerCmd.Apply<WeakPower>(ctx,play.Target,amount,me,this);}
  async Task Vuln(int amount){if(CanHit())await PowerCmd.Apply<VulnerablePower>(ctx,play.Target,amount,me,this);}
  async Task Block(int count)=>await CreatureCmd.GainBlock(me,count,ValueProp.Move,play,false);
  async Task Hit(int dmg,int times){
   if(CanHit())await Motion.BladeCommand(ctx,me,Key,DamageCmd.Attack(dmg).FromCard(this,play).Targeting(play.Target).WithHitCount(times).WithNoAttackerAnim(),Key==64,times);
  }
  async Task<CardModel> Drop(){
   var c=await Choose(p.Hand.Cards);
   if(c!=null)await CardCmd.Discard(ctx,c);
   return c;
  }
  async Task<CardModel> Burn(){
   var c=play.IsAutoPlay?p.Hand.Cards.FirstOrDefault(x=>x.Type is CardType.Status or CardType.Curse):await Choose(p.Hand.Cards);
   if(c!=null)await CardCmd.Exhaust(ctx,c);
   return c;
  }
  async Task PlaceOnTop(CardModel c){
   if(c==null)return;
   await CardPileCmd.Add(c,PileType.Draw,CardPilePosition.Top);
   if(ReferenceEquals(p.DrawPile.Cards.FirstOrDefault(),c))Motion.ChoiceResult(me,0);
  }
  async Task Stack(bool grave=false){
   var c=await Choose((grave?p.DiscardPile:p.Hand).Cards,grave&&Key==49);
   await PlaceOnTop(c);
  }
  async Task Keep(){
   var c=await Choose(p.Hand.Cards);
   if(c==null)return;
   c.GiveSingleTurnRetain();
   if(c.ShouldRetainThisTurn&&p.Hand.Cards.Contains(c))Motion.ChoiceResult(me,1);
  }
  bool Improve(CardModel c){
   int before=c.CurrentUpgradeLevel;
   CardCmd.Upgrade(c);
   return c.CurrentUpgradeLevel>before;
  }
  async Task Smith(){
   var c=await Choose(p.Hand.Cards.Where(x=>x.IsUpgradable));
   if(c!=null&&Improve(c))Motion.ChoiceResult(me,2);
  }
  async Task ScoutTop(int limit,bool free=false){
   var c=await Choose(p.DrawPile.Cards.Take(limit));
   if(c==null||!Space())return;
   await CardPileCmd.Add(c,PileType.Hand);
   bool waive=free&&CrimsonEgg.CanWaive(c);
   if(waive)c.EnergyCost.SetThisTurnOrUntilPlayed(0);
   if(p.Hand.Cards.Contains(c))Motion.ChoiceResult(me,Motion.ChoiceTransfer(waive,false));
  }
  async Task<bool> Fetch(CardType? kind,bool keep,bool free=false,bool optional=false){
   if(!Space())return false;
   // "Up to" allows stopping at any pick. Auto-play still takes the first eligible card.
   var choices=p.DiscardPile.Cards.Where(x=>kind==null?CrimsonEgg.CanRetrieve(x):x.Type==kind);
   var c=await Choose(choices,optional&&!play.IsAutoPlay);
   if(c==null)return false;
   await CardPileCmd.Add(c,PileType.Hand);
   if(!p.Hand.Cards.Contains(c))return false;
   if(keep)c.GiveSingleTurnRetain();
   bool waive=free&&CrimsonEgg.CanWaive(c);
   if(waive)c.EnergyCost.SetThisTurnOrUntilPlayed(0);
   Motion.ChoiceResult(me,Motion.ChoiceTransfer(waive,keep&&c.ShouldRetainThisTurn),source:Key);
   return true;
  }
  switch(Key){
   case 0: {break;}
   case 1: {break;}
   case 2: {await e.Mill(3,ctx);break;}
   case 3: {if(e.Link(Key))await Energy(1);break;}
   case 4: {var c=await Choose(p.Hand.Cards,true);await PlaceOnTop(c);break;}
   case 5: {await e.Mill(n,ctx);e.Rearm();break;}
   case 6: {if(e.Skills>0)await Vuln(Bonus);break;}
   case 7: {await e.Mill(2,ctx);await Draw(Bonus);break;}
   case 8: {await e.All(ctx,play);break;}
   case 9: {if(e.Active>=2)await Energy(1);break;}
   case 11: {int count=e.RiftDraw(Bonus);if(count>0)await Draw(count);break;}
   case 12: {await e.Mill(3,ctx);break;}
   case 13: {if(e.Sorties>0)await Draw(Bonus);break;}
   case 14: {await Strength(2);break;}
   case 15: {await e.BannerRally(ctx,play);break;}
   case 16: {await Energy(1);break;}
   case 17: {await e.BannerRally(ctx,play);if(e.Route==Road.Defiance)await Energy(1);break;}
   case 18: {await e.All(ctx,play);break;}
   case 19: {e.GainWarp(play.Target);await e.Rally(ctx,play,0);break;}
   case 20: {await e.Mill(2,ctx);break;}
   case 21: {await NextEnergy(1);break;}
   case 22: {e.Rearm(true);break;}
   case 23: {await ScoutTop(3);break;}
   case 24: {await e.All(ctx,play);await Draw(Bonus);break;}
   case 25: {if(e.VanguardActed)await e.BannerRally(ctx,play);break;}
   case 26: {break;}
   case 27: {break;}
   case 28: {if(e.Link(Key))await Draw(Bonus);break;}
   case 29: {await Weak(Bonus);break;}
   case 30: {await Draw(Bonus);await Drop();break;}
   case 31: {
    if(CanHit()){
     int hits=AttackBeats(31,e.VanguardActed,0,0,false);
     var strike=DamageCmd.Attack(n).FromCard(this,play).Targeting(play.Target).WithHitCount(hits).WithNoAttackerAnim();
     await Motion.StrikeTalon(ctx,me,play.Target,strike,hits,e.Link(Key));
    }
    break;
   }
   case 32: {if(e.Skills>0)await Draw(Bonus);break;}
   case 33: {await Block(DynamicVars[SecondaryKey].IntValue);break;}
   case 34: {await Drop();await e.Mill(3,ctx);break;}
   case 35: {if(e.Link(Key))await Vuln(Bonus);break;}
   case 36: {if(e.Attacks>0)await Draw(Bonus);break;}
   case 37: {await Stack();break;}
   case 38: {
    int before=e.Burned;
    var c=await Burn();
    var reward=MiuraOrder38.Result(c?.Type,e.Burned>before);
    if(reward==MiuraOrder38.Report.Energy){
     int energy=p.Energy;
     await Energy(1);
     Motion.TombReceipt(me,Motion.TombBranch(true,p.Energy>energy,false));
    }
    else if(reward==MiuraOrder38.Report.Chase){
     int prior=e.Sorties;await e.TombRally(ctx,play);
     if(e.Sorties>prior)Motion.Offering(me,-3);
     else Motion.TombReceipt(me,0);
    }else if(c!=null&&e.Burned>before)Motion.TombReceipt(me,0);
    break;
   }
   case 39: {if(!e.VanguardActed)await MarchPower<ThornsPower>(1,2);break;}
   case 40: {bool ready=e.SupplyReady;await Draw(n);if(ready)await Energy(1);break;}
   case 41: {var c=await Drop();await ResolveEscape(EscapeOpen(Key,c?.Type,false,0));break;}
   case 42: {if(e.Sorties==0)await e.BannerRally(ctx,play);else await Draw(Bonus);break;}
   case 43: {await Keep();await NextDraw(Bonus);break;}
   case 44: {await Smith();break;}
   case 45: {if(e.VanguardActed)await Motion.BladeCommand(ctx,me,Key,DamageCmd.Attack(n).FromCard(this,play).TargetingAllOpponents(me.CombatState).WithNoAttackerAnim(),true);break;}
   case 46: {await Vuln(Bonus);break;}
   case 47: {if(e.Sorties>0)await Energy(1);break;}
   case 48: {bool alive=play.Target.IsAlive;if(alive)await Weak(Bonus);else await Energy(2);Motion.SiegeResult(me,alive);break;}
   case 49: {await Stack(true);await e.Mill(2,ctx);break;}
   case 50: {e.Learn(Key,n);break;}
   case 51: {e.Learn(Key,n);if(e.TeamCount>1)await Strength(Math.Min(2,e.TeamCount-1));break;}
   case 52: {e.Learn(Key,n);await e.Rally(ctx,play,0);break;}
   case 53: {e.Learn(Key,n);break;}
   case 54: {e.Learn(Key,n);break;}
   case 55: {e.Learn(Key,n);break;}
   case 56: {e.Learn(Key,n);break;}
   case 57: {await Hit(n,me.CurrentHp*2<=me.MaxHp?4:2);break;}
   case 59: {await ScoutTop(n,true);break;}
   case 60: {
    int before=e.Burned;
    var c=await Burn();
    bool burned=c!=null&&e.Burned>before;
    var fresh=await CardPileCmd.Draw(ctx,Bonus,Owner,false);
    int count=fresh?.Count()??0;
    Motion.TombReceipt(me,Motion.DungeonBranch(burned,count),count);
    break;
   }
   case 61: {await Drop();await ResolveEscape(EscapeOpen(Key,null,e.VanguardActed,0));break;}
   case 62: {await Strength(n);if(e.Sorties>0)await Draw(Bonus);break;}
   case 63: {for(int i=0;i<n;i++)if(!await Fetch(CardType.Attack,true,optional:true))break;break;}
   case 64: {await Hit(DynamicVars[SecondaryKey].IntValue,e.TeamCount);break;}
   case 65: {await MarchPower<BlurPower>(1,1);break;}
   case 66: {await e.Mill(2,ctx);break;}
   case 67: {await NextDraw(n);await e.BannerRally(ctx,play);break;}
   case 68: {var c=p.DiscardPile.Cards.OfType<FalconCard>().LastOrDefault(x=>x.Key!=Key&&CrimsonEgg.Sword(x.Key));if(e.Link(Key)&&c!=null&&Space())await CardPileCmd.Add(c,PileType.Hand);break;}
   case 69: {if(e.Active>0)await Draw(e.Active*Bonus);break;}
   case 70: {
    var a=await Drop();
    Motion.DanceChoice(me,a,null,true,false);
    CardModel b=null;
    bool paid=false;
    try{
     b=await Drop();
     if(a!=null&&b!=null&&a.Type!=b.Type){
      int before=p.Energy;
      await Energy(2);
      paid=p.Energy>before;
     }
    }finally{Motion.DanceChoice(me,a,b,false,paid);}
    break;
   }
   case 71: {await Hit(n,e.Sorties>0?3:1);break;}
   case 72: {await NextEnergy(n);await Draw(Bonus);break;}
   case 73: {await Fetch(CardType.Attack,true);break;}
   case 74: {if(p.DrawPile.Cards.Count<=3)await Draw(Bonus);else await Stack(true);break;}
   case 75: {await PowerCmd.Apply<ArtifactPower>(ctx,me,1,me,this);await Keep();break;}
   case 76: {await Strength(n);e.Learn(Key,n);break;}
   case 77: {e.Learn(Key,n);break;}
   case 78: {e.Learn(Key,n);break;}
   case 79: {e.Learn(Key,n);break;}
   case 80: {e.Learn(Key,n);break;}
   case 81: {e.Learn(Key,n);break;}
   case 82: {for(int i=0;i<n;i++)if(!await Fetch(null,false,true,optional:true))break;break;}
   case 84: {
    int changed=0;
    foreach(var c in p.Hand.Cards.ToArray())if(c.IsUpgradable&&Improve(c))changed++;
    if(changed>0)Motion.ChoiceResult(me,2,changed);
    break;
   }
   case 85: {await MarchPower<BufferPower>(1,3);await Draw(Bonus);break;}
   case 86: {e.Learn(Key,n);break;}
   case 87: {
    int waived=0,regular=0;
    foreach(var c in await CardPileCmd.Draw(ctx,n,Owner,false)){
     bool free=!c.EnergyCost.CostsX;
     if(free)c.EnergyCost.SetThisTurnOrUntilPlayed(0);
     if(p.Hand.Cards.Contains(c)){if(free)waived++;else regular++;}
    }
    if(regular>0)Motion.ChoiceResult(me,3,regular);
    if(waived>0)Motion.ChoiceResult(me,4,waived);
    break;
   }
   case 88: {await Strength(n);await PowerCmd.Apply<DexterityPower>(ctx,me,n,me,this);if(e.Route!=Road.Hawk)await MarchPower<BufferPower>(1,3);break;}
   case 89: {await Hit(n,AttackBeats(89,e.VanguardActed,e.Sorties,0,false));break;}
   case 90: {
    var hand=p.Hand.Cards.ToArray();
    if(hand.Length>0)await CardCmd.Discard(ctx,hand);
    var fresh=await CardPileCmd.Draw(ctx,n,Owner,false);
    await ResolveEscape(EscapeOpen(Key,null,false,hand.Length),hand.Length,fresh?.Count()??0);
    break;
   }
   case 91: {await Energy(2);if(e.Route==Road.Femto)e.GainWarp();else await e.Rally(ctx,play,0);break;}
   default:throw new InvalidOperationException();
  }
 }
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder28:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder28():base(28,"胜负已分",1,CardRarity.Common,8,3,'A',"剑技。造成{HawkValue}点伤害。接不同剑技时抽{HawkBonus}张。",bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder29:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder29():base(29,"拨开重剑",1,CardRarity.Common,6,3,'A',"剑技。造成{HawkValue}点伤害并施加{HawkBonus}层虚弱。伏击：施加{HawkBonus}层虚弱。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder30:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder30():base(30,"白马过境",0,CardRarity.Common,3,2,'A',"剑技。造成{HawkValue}点伤害。抽{HawkBonus}张牌，再弃1张牌。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder31:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder31():base(31,"鹰爪",1,CardRarity.Common,4,1,'X',"剑技。造成{HawkValue}点伤害两次。若先锋已出手，改为三次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder32:FalconCard {
 public override string Theme=>HawkText.T("群攻");
 public MiuraOrder32():base(32,"剑风",1,CardRarity.Common,7,3,'M',"剑技。对所有敌人造成{HawkValue}点伤害。若已打过技能，抽{HawkBonus}张牌。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder33:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder33():base(33,"断后",1,CardRarity.Common,10,4,'A',"造成{HawkValue}点伤害。获得8点格挡。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder34:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder34():base(34,"佯败",1,CardRarity.Common,6,0,'B',"获得{HawkValue}点格挡。弃1张牌，调兵3。",cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder35:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder35():base(35,"穿插",1,CardRarity.Common,7,3,'A',"剑技。造成{HawkValue}点伤害。接不同剑技时施加{HawkBonus}层易伤。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder36:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder36():base(36,"梦的篝火",1,CardRarity.Common,6,3,'B',"获得{HawkValue}点格挡。本回合打过攻击时抽{HawkBonus}张。伏击：格挡{HawkTrap}。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder37:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder37():base(37,"预判一剑",0,CardRarity.Common,3,2,'B',"剑技。获得{HawkValue}点格挡。将一张手牌放至牌顶。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder38:FalconCard {
 public override string Theme=>HawkText.T("消耗");
 public enum Report { None,Energy,Chase }
 public static Report Result(CardType? kind,bool exhausted)=>!exhausted?Report.None:kind switch{
  CardType.Status or CardType.Curse=>Report.Energy,
  CardType.Attack=>Report.Chase,
  _=>Report.None
 };
 public MiuraOrder38():base(38,"火焰墓碑",1,CardRarity.Common,3,1,'D',"抽{HawkValue}张牌。消耗一张手牌。消耗攻击牌时先锋额外追击一次。消耗状态或诅咒牌时获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder39:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder39():base(39,"城墙之下",1,CardRarity.Common,8,3,'B',"获得{HawkValue}点格挡。若先锋还未出手，获得1层荆棘。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder40:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder40():base(40,"篝火补给",0,CardRarity.Common,1,1,'S',"抽{HawkValue}张牌。若本回合弃过牌，获得1能量。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder41:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder41():base(41,"林间驰援",0,CardRarity.Common,2,1,'D',"抽{HawkValue}张牌。弃一张牌，若弃掉的是技能，获得1能量。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder42:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder42():base(42,"鹰旗不倒",1,CardRarity.Common,9,3,'B',"获得{HawkValue}点格挡。若本回合无人行动，先锋额外追击一次，否则抽{HawkBonus}张牌。",bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder43:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder43():base(43,"拂晓之前",1,CardRarity.Common,10,3,'B',"获得{HawkValue}点格挡。选一张手牌保留一回合，下回合多抽{HawkBonus}张。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder44:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder44():base(44,"铁之义手",1,CardRarity.Common,9,3,'B',"获得{HawkValue}点格挡。本场战斗升级一张未升级的手牌。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder45:FalconCard {
 public override string Theme=>HawkText.T("群攻");
 public MiuraOrder45():base(45,"单骑破阵",2,CardRarity.Common,10,3,'M',"对所有敌人造成{HawkValue}点伤害。若先锋已出手，再攻击全体一次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder46:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder46():base(46,"破壁一击",1,CardRarity.Common,6,3,'A',"造成{HawkValue}点伤害并施加{HawkBonus}层易伤。伏击：对全体造成{HawkTrap}点伤害。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder47:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraOrder47():base(47,"有件事拜托你",1,CardRarity.Common,2,1,'D',"抽{HawkValue}张牌。若已有同伴行动，获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder48:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder48():base(48,"斩将",2,CardRarity.Common,20,5,'A',"造成{HawkValue}点伤害。若击杀，获得两点能量，否则施加{HawkBonus}层虚弱。",bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder49:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder49():base(49,"冬日行军",1,CardRarity.Common,7,3,'B',"获得{HawkValue}点格挡。可将一张弃牌置顶，随后调兵2。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder50:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder50():base(50,"冲锋队长",2,CardRarity.Uncommon,1,1,'P',"每回合每名不同同伴首次行动时抽{HawkValue}张。拒绝献祭后，每回合首次全队行动后获得2点力量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder51:FalconCard {
 public override string Theme=>HawkText.T("成长");
 public MiuraOrder51():base(51,"千人长",1,CardRarity.Uncommon,3,1,'P',"上阵同伴每超过1人，获得1点力量（最多2点）。每回合前两次同伴行动各获得{HawkValue}点格挡。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder52:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder52():base(52,"斩龙剑",1,CardRarity.Uncommon,2,2,'P',"格斯或佐德每段追击伤害增加{HawkValue}。立刻额外追击一次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder53:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder53():base(53,"白鹰的书房",1,CardRarity.Uncommon,1,1,'P',"每回合首次弃牌后，抽{HawkValue}张牌。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder54:FalconCard {
 public override string Theme=>HawkText.T("成长");
 public MiuraOrder54():base(54,"重整架势",1,CardRarity.Uncommon,4,0,'P',"每次洗牌获得{HawkValue}点格挡。",cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder55:FalconCard {
 public override string Theme=>HawkText.T("成长");
 public MiuraOrder55():base(55,"剑尖上的舞蹈",1,CardRarity.Uncommon,1,1,'P',"每回合首次连续打出3种不同剑技时，抽{HawkValue}张并获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder56:FalconCard {
 public override string Theme=>HawkText.T("消耗");
 public MiuraOrder56():base(56,"百炼成钢",1,CardRarity.Uncommon,5,0,'P',"每消耗一张牌，获得{HawkValue}点格挡。",cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder57:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder57():base(57,"不死的佐德",2,CardRarity.Uncommon,12,2,'X',"造成{HawkValue}点伤害两次。若生命不超过一半，改为四次。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder58:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder58():base(58,"百人斩",0,CardRarity.Uncommon,4,1,'X',"造成{HawkValue}点伤害，攻击次数为X的两倍。若本回合有同伴行动，再攻击1次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder59:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder59():base(59,"螺旋石阶",1,CardRarity.Uncommon,5,2,'S',"从抽牌堆顶{HawkValue}张中选一张加入手牌，本回合下次免费（X费除外）。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder60:FalconCard {
 public override string Theme=>HawkText.T("消耗");
 public MiuraOrder60():base(60,"地下牢狱",1,CardRarity.Uncommon,14,5,'B',"获得{HawkValue}点格挡。消耗一张手牌，抽{HawkBonus}张牌。",bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder61:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder61():base(61,"逃离温达姆",1,CardRarity.Uncommon,2,1,'D',"抽{HawkValue}张牌，弃1张牌。若先锋已行动，获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder62:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder62():base(62,"石阶上的约定",0,CardRarity.Uncommon,1,1,'S',"获得{HawkValue}点力量。若本回合有同伴行动，抽{HawkBonus}张牌。",exhaust:true,bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder63:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder63():base(63,"失而复得",1,CardRarity.Uncommon,1,1,'S',"从弃牌堆拿回至多{HawkValue}张攻击牌。保留它们一回合。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder64:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder64():base(64,"紫犀骑士团",2,CardRarity.Uncommon,10,0,'A',"造成{HawkValue}点伤害。每名上阵同伴追加一次4点伤害。",cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder65:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder65():base(65,"法尔科尼亚之门",2,CardRarity.Uncommon,20,0,'B',"获得{HawkValue}点格挡。保留格挡至下回合。",exhaust:true,cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder66:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder66():base(66,"夜幕伏击",1,CardRarity.Uncommon,8,3,'A',"造成{HawkValue}点伤害。调兵2。伏击：造成{HawkTrap}点伤害。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder67:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder67():base(67,"向温达姆进发",0,CardRarity.Uncommon,1,1,'S',"下回合多抽{HawkValue}张牌。先锋额外追击一次。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder68:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder68():base(68,"拔剑相向",1,CardRarity.Uncommon,8,3,'A',"剑技。造成{HawkValue}点伤害。接不同剑技时，拿回最近弃入弃牌堆的另一种剑技。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder69:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder69():base(69,"悬崖下的雨",1,CardRarity.Uncommon,8,3,'B',"获得{HawkValue}点格挡。每有一名已行动的同伴抽{HawkBonus}张牌。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder70:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder70():base(70,"王宫舞会",1,CardRarity.Uncommon,2,1,'D',"抽{HawkValue}张牌。弃两张牌。若两张类型不同，获得2能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder71:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder71():base(71,"飞刀掩护",0,CardRarity.Uncommon,3,1,'X',"造成{HawkValue}点伤害。若本回合已有同伴行动，改为三次。伏击：抽{HawkBonus}张。",bonus:1){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder72:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder72():base(72,"月下驰影",1,CardRarity.Uncommon,1,1,'S',"下回合获得{HawkValue}点能量。抽{HawkBonus}张牌。",exhaust:true,bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder73:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder73():base(73,"炸断石桥",1,CardRarity.Uncommon,7,3,'B',"获得{HawkValue}点格挡。从弃牌堆取回一张攻击并保留。伏击：格挡{HawkTrap}。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder74:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder74():base(74,"双雄突围",1,CardRarity.Uncommon,11,3,'A',"造成{HawkValue}点伤害。若抽牌堆不超过三张，抽{HawkBonus}张牌，否则将一张弃牌放至牌顶。",bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder75:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder75():base(75,"骑士的庇护",1,CardRarity.Uncommon,10,4,'B',"获得{HawkValue}点格挡和1层人工制品。保留一张手牌一回合。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder76:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder76():base(76,"狂战士铠甲",2,CardRarity.Rare,1,0,'P',"获得{HawkValue}力量。先锋追击多打1段，每回合第3张攻击再追击一次。",cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder77:FalconCard {
 public override string Theme=>HawkText.T("成长");
 public MiuraOrder77():base(77,"鹰之团的传说",2,CardRarity.Rare,1,1,'P',"每回合首次同伴行动后获得{HawkValue}能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder78:FalconCard {
 public override string Theme=>HawkText.T("消耗");
 public MiuraOrder78():base(78,"血与骨的道路",1,CardRarity.Rare,1,1,'P',"每回合首次消耗牌时获得{HawkValue}能量与1点力量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder79:FalconCard {
 public override string Theme=>HawkText.T("成长");
 public MiuraOrder79():base(79,"冲出魔窟",1,CardRarity.Rare,1,1,'P',"每回合首次洗牌获得{HawkValue}能量和1力量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder80:FalconCard {
 public override string Theme=>HawkText.T("先锋");
 public MiuraOrder80():base(80,"剑丘重逢",2,CardRarity.Rare,3,0,'P',"每次先锋追击后，获得{HawkValue}点格挡。",cheaper:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder81:FalconCard {
 public override string Theme=>HawkText.T("成长");
 public MiuraOrder81():base(81,"鹰之都",2,CardRarity.Rare,1,1,'P',"每回合开始时获得{HawkValue}点力量和敏捷。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder82:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder82():base(82,"扭转战局",1,CardRarity.Rare,1,1,'S',"从弃牌堆拿回至多{HawkValue}张攻击或技能，本回合下次免费（X费除外）。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder83:FalconCard {
 public override string Theme=>HawkText.T("消耗");
 public MiuraOrder83():base(83,"深渊之手",0,CardRarity.Rare,5,2,'X',"攻击X次，每次造成{HawkValue}点伤害。本场战斗每消耗1张牌，攻击次数+1。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder84:FalconCard {
 public override string Theme=>HawkText.T("过牌");
 public MiuraOrder84():base(84,"霸王的器量",2,CardRarity.Rare,4,1,'D',"抽{HawkValue}张牌。升级所有可升级的手牌。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder85:FalconCard {
 public override string Theme=>HawkText.T("防守");
 public MiuraOrder85():base(85,"千年之光",2,CardRarity.Rare,14,4,'B',"获得{HawkValue}点格挡。获得1层缓冲，抽{HawkBonus}张牌。",exhaust:true,bonus:2){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder86:FalconCard {
 public override string Theme=>HawkText.T("伏击");
 public MiuraOrder86():base(86,"多尔多雷攻略战",1,CardRarity.Rare,1,1,'P',"每回合首次发动伏击时抽{HawkValue}张并获得1能量。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder87:FalconCard {
 public override string Theme=>HawkText.T("选牌");
 public MiuraOrder87():base(87,"离别的清晨",1,CardRarity.Rare,2,1,'S',"抽{HawkValue}张牌。本回合下一次打出这些新牌各免能量（X费除外）。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder88:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder88():base(88,"风之千年王国",2,CardRarity.Rare,2,1,'S',"获得{HawkValue}点力量与敏捷。蚀后再获得1层缓冲。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder89:FalconCard {
 public override string Theme=>HawkText.T("协同");
 public MiuraOrder89():base(89,"独面使徒",2,CardRarity.Rare,10,3,'X',"剑技。造成{HawkValue}点伤害两次。若本回合没有同伴出手，改为三次。"){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder90:FalconCard {
 public override string Theme=>HawkText.T("弃牌");
 public MiuraOrder90():base(90,"最后的赌注",0,CardRarity.Rare,5,2,'S',"弃掉全部手牌，抽{HawkValue}张牌。若弃掉至少三张，获得1能量。",exhaust:true){}
}
[Pool(typeof(FalconCards))]
public sealed class MiuraOrder91:FalconCard {
 public override string Theme=>HawkText.T("群攻");
 public MiuraOrder91():base(91,"天使长的降临",3,CardRarity.Rare,22,6,'M',"对所有敌人造成{HawkValue}点伤害。获得2能量。费蒙特获得1次扭曲，其他路线让先锋额外追击一次。",exhaust:true){}
}

