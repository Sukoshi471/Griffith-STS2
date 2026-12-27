using BaseLib.Config;
using HarmonyLib;
namespace WhiteHawk;
public sealed class HawkOptions:SimpleModConfig {
 public static bool 启用剑风传奇首领 {get;set;}=true;
 public static bool 播放神之手降临特写 {get;set;}=true;
 // v0.10.12 stored true even for players who never opted in.
 static bool hats;
 public static bool 圣诞帽彩蛋 {
  get=>hats;
  set{if(hats==value)return;hats=value;Noel.Refresh();}
 }
 public static PlaybackMode 动画速度 {get;set;}=PlaybackMode.标准;
 public override void SetupConfigUI(Control parent){
  base.SetupConfigUI(parent);
  void Translate(Node node){
   string Local(string s)=>s.Replace(nameof(圣诞帽彩蛋),HawkText.T(nameof(圣诞帽彩蛋))).Replace(nameof(启用剑风传奇首领),HawkText.T(nameof(启用剑风传奇首领))).Replace(nameof(播放神之手降临特写),HawkText.T(nameof(播放神之手降临特写)));
   if(node is Label l)l.Text=Local(l.Text);
   if(node is RichTextLabel r)r.Text=Local(r.Text);
   if(node is Button b)b.Text=Local(b.Text);
   foreach(var c in node.GetChildren())Translate(c);
  }
  Translate(parent);
 }
 public static void Install(){
  try{
   var options=new HawkOptions();
   ModConfigRegistry.Register("Griffith",options);
   options.Load();
  }catch(Exception ex){GD.PushWarning("[Griffith] settings "+ex.Message);}
 }
}
// Never add models to the shared act pool. Only replace a vanilla roll on a fresh solo map.
[HarmonyPatch(typeof(ActModel),nameof(ActModel.GenerateRooms),new Type[]{typeof(RunState)})]
public static class HawkBossRoll {
 public static bool Eligible(RunState run)=>HawkOptions.启用剑风传奇首领&&run?.Players.Count==1&&run.Players[0].Character is Griffith;
 public static bool Pick(ulong seed,int index,int count){
  unchecked{
   ulong x=seed+0x9E3779B97F4A7C15UL*(ulong)(index+1);
   x=(x^(x>>30))*0xBF58476D1CE4E5B9UL;
   x=(x^(x>>27))*0x94D049BB133111EBUL;
   return (x^(x>>31))%(ulong)(count+1)==0;
  }
 }
 static void Postfix(ActModel __instance,RunState __0){
  var a=__instance;
  if(!Eligible(__0)||a.BossEncounter==null||a.BossEncounter.GetType().Assembly!=typeof(ActModel).Assembly)return;
  int idx=a is Overgrowth or Underdocks?0:a is Hive?1:-1;
  if(idx<0||!Pick(__0.Rng.Seed,idx,a.AllBossEncounters.Count()))return;
  a.SetBossEncounter(idx==0?ModelDb.Encounter<ZoddGate>():ModelDb.Encounter<RoseGate>());
 }
}

