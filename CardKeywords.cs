using System.Collections.Concurrent;
using System.Text.RegularExpressions;
namespace WhiteHawk;

// Only rich-text card descriptions use this formatter. Tooltips, log lines and exports keep plain text.
internal static class CardKeywords {
 static readonly ConcurrentDictionary<string,Regex> patterns=new();
 static Regex Build(string locale){
  var terms=new List<string>{
   HawkText.T("剑技"),HawkText.T("调兵"),HawkText.T("伏击"),HawkText.T("先锋"),
   HawkText.T("追击"),HawkText.T("协同"),HawkText.T("剑技连携"),
   HawkText.T("扭曲 ×0").Split('×')[0].Trim(),HawkText.T("同伴 ×{0}").Split('×')[0].Trim(),
   HawkText.T("\n誓约 · ").Trim(' ','\n','·'),HawkText.T("献祭"),HawkText.T("蚀")
  };
  terms.AddRange(locale switch {
   "zhs"=>["全队","上阵","后备","就绪","连携","使徒","拒绝献祭","拒绝","接力","解放","费蒙特"],
   "zht"=>["全隊","上陣","後備","就緒","連攜","使徒","拒絕獻祭","拒絕","接力","解放","費蒙特"],
   "eng"=>["Sword Arts","Follow-ups","follows up","ally","Oaths","deployed allies","deployed ally","apostles","refused the sacrifice","Femto"],
   "jpn"=>["剣術","先駆兵","追跡","同盟者","使徒","連携"],
   "kor"=>["사도","연계"],
   _=>[]
  });
  var words=string.Join("|",terms.Where(t=>!string.IsNullOrWhiteSpace(t)).Distinct().OrderByDescending(t=>t.Length).Select(Regex.Escape));
  if(locale is not ("zhs" or "zht" or "jpn" or "kor" or "tha"))
   words=@"(?<!\p{L})(?:"+words+@")(?!\p{L})";
  return new Regex(@"\[gold\].*?\[/gold\]|\{[^{}]*\}|\[[^\]]*\]|(?<term>"+words+")",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 }
 internal static string Highlight(string body)=>patterns.GetOrAdd(HawkText.Locale,Build).Replace(body,
  m=>m.Groups["term"].Success?"[gold]"+m.Value+"[/gold]":m.Value);
}
