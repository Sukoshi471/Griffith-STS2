using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
namespace WhiteHawk;

// The relic owns every trigger. A power on this row is a readout only, just like Warp.
// Amount counts resolutions. HawkTotal is their accumulated magnitude (including upgrades).
public abstract class HawkAbilityCounter:CustomPowerModel {
 protected abstract FalconCard Source {get;}
 internal int CardKey=>Source.Key;
 public override PowerType Type=>PowerType.Buff;
 public override PowerStackType StackType=>PowerStackType.Counter;
 public override bool ShouldReceiveCombatHooks=>false;
 public override bool ShouldScaleInMultiplayer=>false;
 public override bool ShouldPlayVfx=>false;
 public override string CustomPackedIconPath=>Art.Path("power_"+CardKey);
 public override string CustomBigIconPath=>CustomPackedIconPath;
 protected override IEnumerable<DynamicVar> CanonicalVars=>[new DynamicVar("HawkTotal",0)];

 // In particular, do not repeat the immediate rally or the one-off Strength gain.
 // Armor enables a boolean bonus, even when more than one copy has resolved.
 public override L Localization {
  get {
   var card=Source;
   string ongoing=card.Key switch {
    51=>HawkText.T("每回合前两次同伴行动，各获得{HawkTotal}点格挡。"),
    52=>HawkText.T("格斯或佐德的每段追击伤害增加{HawkTotal}。"),
    76=>HawkText.T("先锋追击多打1段，每回合第3张攻击额外追击1次。这两项效果不叠加。"),
    _=>card.Text.Replace("{HawkValue}","{HawkTotal}")
   };
   if(card.Key==53)ongoing+="\n"+HawkText.T("主动弃牌或将牌从抽牌堆直接移入弃牌堆（含调兵）均可触发。正常出牌、消耗和洗牌不算。");
   string live=HawkText.T("共{Amount}层")+"\n"+ongoing;
   return new PowerLoc(card.Label,ongoing.Replace("{HawkTotal}","X"),live,[]);
  }
 }
 internal static HawkAbilityCounter Template(int key)=>key switch {
  50=>ModelDb.Power<HawkCaptainCounter>(),
  51=>ModelDb.Power<HawkCommanderCounter>(),
  52=>ModelDb.Power<HawkDragonSlayerCounter>(),
  53=>ModelDb.Power<HawkStudyCounter>(),
  54=>ModelDb.Power<HawkRegroupCounter>(),
  55=>ModelDb.Power<HawkSwordDanceCounter>(),
  56=>ModelDb.Power<HawkTemperingCounter>(),
  76=>ModelDb.Power<HawkBerserkerArmorCounter>(),
  77=>ModelDb.Power<HawkLegendCounter>(),
  78=>ModelDb.Power<HawkBloodAndBoneCounter>(),
  79=>ModelDb.Power<HawkEscapeCounter>(),
  80=>ModelDb.Power<HawkHillCounter>(),
  81=>ModelDb.Power<HawkCapitalCounter>(),
  86=>ModelDb.Power<HawkSiegeCounter>(),
  _=>null
 };
}

// A distinct native model ID per card keeps different powers in separate slots.
public sealed class HawkCaptainCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder50>();}
public sealed class HawkCommanderCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder51>();}
public sealed class HawkDragonSlayerCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder52>();}
public sealed class HawkStudyCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder53>();}
public sealed class HawkRegroupCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder54>();}
public sealed class HawkSwordDanceCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder55>();}
public sealed class HawkTemperingCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder56>();}
public sealed class HawkBerserkerArmorCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder76>();}
public sealed class HawkLegendCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder77>();}
public sealed class HawkBloodAndBoneCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder78>();}
public sealed class HawkEscapeCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder79>();}
public sealed class HawkHillCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder80>();}
public sealed class HawkCapitalCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder81>();}
public sealed class HawkSiegeCounter:HawkAbilityCounter {protected override FalconCard Source=>ModelDb.Card<MiuraOrder86>();}

public partial class CrimsonEgg {
 void SyncAbility(int id){
  if(!IsMutable||Owner?.Creature is not {Powers:not null} me)return;
  var (layers,total)=active[id];
  if(layers<=0)return;
  var icon=me.Powers.OfType<HawkAbilityCounter>().FirstOrDefault(p=>p.CardKey==id);
  if(icon==null){
   var template=HawkAbilityCounter.Template(id);
   if(template==null)return;
   var created=template.ToMutable(0);
   created.DynamicVars["HawkTotal"].BaseValue=total;
   created.ApplyInternal(me,layers,true);
  }else{
   icon.DynamicVars["HawkTotal"].BaseValue=total;
   if(icon.Amount!=layers)icon.SetAmount(layers,true);
  }
 }
 void ClearAbilityCounters(){
  if(!IsMutable||Owner?.Creature?.Powers is not {} powers)return;
  foreach(var icon in powers.OfType<HawkAbilityCounter>().ToArray())icon.RemoveInternal();
 }
}
