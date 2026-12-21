using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Nodes.Events;
namespace WhiteHawk;

// Keep the event's own BBCode, wrapping, focus targets and hit boxes.
[HarmonyPatch(typeof(NEventLayout),nameof(NEventLayout.SetDescription))]
internal static class EventReading {
 static readonly System.Reflection.MethodInfo adjust=AccessTools.Method(typeof(MegaRichTextLabel),"AdjustFontSize");
 internal static void Fit(EventModel page,MegaRichTextLabel label,bool option){
  if(page is not (BlackSun or SnowHill or SwordHill or HillDawn)||HawkText.Locale!="zhs"||label==null)return;
  label.MaxFontSize=Math.Max(label.MaxFontSize,option?30:27);
  label.MinFontSize=Math.Max(label.MinFontSize,option?25:23);
  label.AutoSizeEnabled=true;
  // Wait for the native container to allocate its final width on page change.
  Callable.From(()=>{
   if(!GodotObject.IsInstanceValid(label)||!label.IsInsideTree()||label.IsQueuedForDeletion())return;
   adjust?.Invoke(label,null);
  }).CallDeferred();
 }
 static void Postfix(EventModel ____event,MegaRichTextLabel ____description)=>Fit(____event,____description,false);
}
[HarmonyPatch(typeof(NEventOptionButton),nameof(NEventOptionButton._Ready))]
internal static class EventOptionReading {
 static void Postfix(NEventOptionButton __instance,MegaRichTextLabel ____label)=>EventReading.Fit(__instance.Event,____label,true);
}
