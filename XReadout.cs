using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Relics;
namespace WhiteHawk;

public abstract partial class FalconCard {
 // Native descriptions are cached by card ID. Supply only the surrounding
 // text at format time so the game's Damage/Block variable still previews
 // upgrades, enchantments, target modifiers and their respective colours.
 protected override void AddExtraArgsToDescription(LocString description){
  base.AddExtraArgsToDescription(description);
  if(!VariableCost)return;
  var rule=DescriptionRules(false);
  const string amount="{HawkValue}";
  int split=rule.IndexOf(amount,StringComparison.Ordinal);
  if(split<0)return;
  string lead=rule[..split],tail=rule[(split+amount.Length)..];
  if(HandEgg is {} egg){
   var (x,total,bonus)=PreviewX(egg,Owner.Relics.OfType<ChemicalX>().FirstOrDefault());
   if(HawkText.Locale=="zhs"){
    lead=Key==10?$"获得[gold]{total}[/gold]次":$"本次攻击[gold]{total}[/gold]次，每次造成";
    tail=Key switch{
     10 when bonus>0=>$"点格挡。\n本回合已有{bonus}名同伴行动，另获[gold]{WallBonus(bonus)}[/gold]点基础格挡。",
     10=>"点格挡。\n本回合每名行动过的同伴另提供3点格挡。",
     58 when bonus>0=>"点伤害。\n次数为X的两倍，已加上同伴行动的额外1次。",
     58=>"点伤害。\n次数为X的两倍。本回合有同伴行动后，再加1次。",
     _=>"点伤害。\n攻击次数＝X＋本场已消耗的牌数。"
    };
   }else{
    // A language-neutral forecast supplements the intact translated rule.
    string current=Key switch{
     10=>$"×{total}  +{WallBonus(bonus)}",
     58=>$"2 × {x} + {bonus} = {total}",
     _=>$"{x} + {bonus} = {total}"
    };
    lead=$"[gold]{current}[/gold]\n"+lead;
   }
  }
  description.Add("HawkXLead",CardKeywords.Highlight(lead));
  description.Add("HawkXTail",CardKeywords.Highlight(tail));
 }
}
