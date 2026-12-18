using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
namespace WhiteHawk;

internal static class RuleHelp {
 // Select by source rules so grammatical variants and translated aliases share one entry.
 static readonly (string id,string title,string body,string[] terms)[] entries=[
  ("ambush","伏击","从抽牌堆直接进入弃牌堆时，免费触发「伏击」后的效果。每张牌每回合登记一次。默认自动发动，可在伏击区切换手动，回合结束失效。",["伏击"]),
  ("sword","剑技","同一回合连续打出不同名的剑技，触发牌面注明的连携效果。打出非剑技会中断连携。",["剑技","连携"]),
  ("front","先锋","先锋是格斯，献祭后换为佐德。连续打出两张攻击牌可让上阵先锋追击。额外追击不消耗常规行动。",["先锋","追击"]),
  ("team","协同","上阵同伴满足各自条件时协同，每回合各一次。全队指所有上阵同伴。额外行动不消耗常规次数。",["协同","同伴","全队","上阵","后备","就绪","接力"]),
  ("eclipse","蚀","蚀时选择拒绝，保留旧团并解锁同伴誓约。选择献祭，转入费蒙特路线，可招募使徒。",["蚀","誓约","献祭","使徒","解放","费蒙特"]),
  ("warp","扭曲 ×0","消耗一次扭曲，反弹下一次只以你为目标的攻击，包括全部连击。",["扭曲"]),
 ];
 static IEnumerable<(string id,string title,string body,string[] terms)> Match(string rules)=>
  entries.Where(e=>e.terms.Any(term=>rules.Contains(term,StringComparison.Ordinal)));
 internal static L AddTo(L loc,string rules){
  foreach(var e in Match(rules)){
   loc.Add(("rule."+e.id+".title",HawkText.T(e.title).Split('×')[0].Trim()));
   loc.Add(("rule."+e.id+".description",HawkText.T(e.body)));
  }
  return loc;
 }
 internal static IEnumerable<IHoverTip> Tips(string table,string entry,string rules){
  foreach(var e in Match(rules)){
   var key=entry+".rule."+e.id;
   yield return new HoverTip(new LocString(table,key+".title"),new LocString(table,key+".description"),null);
  }
 }
}
