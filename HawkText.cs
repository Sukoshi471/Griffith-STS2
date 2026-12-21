using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Collections.Concurrent;
using MegaCrit.Sts2.Core.Localization;
namespace WhiteHawk;
public static partial class HawkText {
 [ThreadStatic] internal static string Preview=null;
 public static string Locale {
  get{
   string code=Preview??LocManager.Instance?.Language;
   if(string.IsNullOrEmpty(code)||code=="zhs")return "zhs";
   return Packed.ContainsKey(code)?code:"eng";
  }
 }
 static readonly ConcurrentDictionary<string,Dictionary<string,string>> cache=new();
 static readonly ConcurrentDictionary<(string,string),string[]> lists=new();
 static Dictionary<string,string> Read(string code){
  using var input=new MemoryStream(Convert.FromBase64String(Packed[code]));
  using var stream=new GZipStream(input,CompressionMode.Decompress);
  return JsonSerializer.Deserialize<Dictionary<string,string>>(stream);
 }
 public static string T(string source){
  if(source==null)return null;
  var code=Locale;
  var table=cache.GetOrAdd(code,Read);
  if(code=="zhs")return table.GetValueOrDefault(source,source);
  return table.TryGetValue(source,out var value)?value:cache.GetOrAdd("eng",Read).GetValueOrDefault(source,source);
 }
 public static string F(FormattableString pattern)=>string.Format(T(pattern.Format),pattern.GetArguments());
 public static string[] List(string name,Func<string[]> create)=>lists.GetOrAdd((Locale,name),_=>create());
}
