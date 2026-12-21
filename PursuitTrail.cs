using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx;
namespace WhiteHawk;

// The original card and its fade, destination, completion signal and tween
// all stay native. Only the newly created discard ribbon gets a quieter tint.
[HarmonyPatch(typeof(NCardFlyVfx),nameof(NCardFlyVfx.Create),new Type[]{typeof(NCard),typeof(PileType),typeof(bool),typeof(string)})]
internal static class PursuitTrail {
 static readonly System.Reflection.FieldInfo trail=AccessTools.Field(typeof(NCardFlyVfx),"_vfx");
 [HarmonyPostfix]
 static void OnCreate(NCard __0,PileType __1,NCardFlyVfx __result){
  if(__1!=PileType.Discard||__result==null||trail==null||HawkOptions.动画速度!=PlaybackMode.快速)return;
  if(__0?.Model is not FalconCard f||f.Owner?.RunState?.Players.Count!=1)return;
  var state=f.Owner.Creature.CombatState;
  if(state==null||!WindStage.ThinDiscard(f.Key,f.Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault()?.Team??0,true,
      state.HittableEnemies.Any(c=>c.Monster is GodHand)))return;
  // _Ready creates the ribbon as a sibling. Read it once, never scan other
  // card nodes, including other players' trails and concurrently drawn cards.
  var fly=__result;
  fly.Ready+=()=>{
   if(!GodotObject.IsInstanceValid(fly)||trail.GetValue(fly) is not NCardTrailVfx vfx||!GodotObject.IsInstanceValid(vfx))return;
   var tint=vfx.Modulate;
   tint.A*=.16f;
   vfx.Modulate=tint;
   if(System.Environment.GetEnvironmentVariable("WHITEHAWK_VFX_TRACE")=="1")
    GD.Print($"[WhiteHawk/discard] alpha={tint.A:F3} frame={Engine.GetProcessFrames()}");
  };
 }
}
