using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
namespace WhiteHawk;

// Visuals only. A hand selection for discard/upgrade never starts an NCardPlay.
[HarmonyPatch]
internal static class TalonInput {
 static NCardPlay current;
 static FalconCard instance;
 static Creature actor,aim;
 static int key;
 static bool warned;
 internal static bool Holding(Creature who,int id)=>current!=null&&ReferenceEquals(who,actor)&&id==key;

 static void Show(int stage,Creature target=null){
  try{Motion.HandGesture(actor,key,stage,target,instance);
   var egg=actor.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
   if(key is 5 or 22)egg?.RenewHint(key,stage);
   egg?.SignalHint(instance,false,stage is 1 or 2);}
  catch(Exception ex){
   if(!warned){warned=true;GD.PushWarning("[Griffith] Talon preview: "+ex);}
  }
 }

 // Both drag and shortcut play create a holder before Start. Controller Start can
 // synchronously reject an unplayable card, so begin *before* the native check.
 [HarmonyPrefix,HarmonyPatch(typeof(NMouseCardPlay),nameof(NMouseCardPlay.Start))]
 static void Mouse(NMouseCardPlay __instance)=>Begin(__instance);
 [HarmonyPrefix,HarmonyPatch(typeof(NControllerCardPlay),nameof(NControllerCardPlay.Start))]
 static void Controller(NControllerCardPlay __instance)=>Begin(__instance);
 static void Begin(NCardPlay play){
  if(play.Holder?.CardModel is not {} picked||picked is not FalconCard&&current==null||!LocalContext.IsMine(picked))return;
  if(ReferenceEquals(play,current))return;
  // A replacement play can start before the old holder exits the tree.
  if(current!=null)Finish(current,false);
  if(picked is not FalconCard card)return;
  current=play;instance=card;key=card.Key;actor=card.Owner.Creature;aim=null;
  Show(1);
 }

 static void Aim(NCardPlay play,Creature target){
  if(!ReferenceEquals(play,current)||ReferenceEquals(target,aim))return;
  aim=target;
  Show(target==null?1:2,target);
 }
 [HarmonyPrefix,HarmonyPatch(typeof(NCardPlay),"OnCreatureHover")]
 static void Hover(NCardPlay __instance,NCreature __0)=>Aim(__instance,__0?.Entity);
 [HarmonyPrefix,HarmonyPatch(typeof(NCardPlay),"OnCreatureUnhover")]
 static void Leave(NCardPlay __instance,NCreature __0){
  if(ReferenceEquals(__instance,current)&&ReferenceEquals(__0?.Entity,aim))Aim(__instance,null);
 }
 // A quick release can supply a target without a prior hover notification.
 [HarmonyPrefix,HarmonyPatch(typeof(NCardPlay),"TryPlayCard")]
 static void Confirm(NCardPlay __instance,Creature __0){
  if(__0!=null)Aim(__instance,__0);
 }

 // TryPlayCard calls Cleanup(true) only after TryManualPlay succeeds.
 // Forget this node before Finished listeners run. Its deferred _ExitTree must
 // neither retract a committed strike nor clear a newer card's preview.
 [HarmonyPrefix,HarmonyPatch(typeof(NCardPlay),"Cleanup")]
 static void Finish(NCardPlay __instance,bool __0){
  if(!ReferenceEquals(__instance,current))return;
  current=null;aim=null;
  Show(__0?3:0);
  actor=null;instance=null;
 }
 [HarmonyPrefix,HarmonyPatch(typeof(NCardPlay),nameof(NCardPlay._ExitTree))]
 static void Exit(NCardPlay __instance)=>Finish(__instance,false);
}


