using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
namespace WhiteHawk;

// The card's native flight, queue and pile ownership stay untouched.
// The displayed play pile card used to cover both hands through impact.
// Offset its destination in its own container (not the actor's viewport).
[HarmonyPatch(typeof(PileTypeExtensions),nameof(PileTypeExtensions.GetTargetPosition))]
internal static class WindStage {
 internal static bool ThinDiscard(int key,int team,bool fast,bool council)=>
  fast&&!council&&(team&1)!=0&&key is 0 or 18 or 31;
 // In the opening formation the native play pile sits across the two swords.
 // Leave the relic strip and the path between the actors clear. A second ally
 // occupies the left lane, so keep the normal layout in larger formations.
 internal static bool LeftLane(int key,int team,bool queue,bool single,bool council)=>
  (key is 0 or 18 or 31)&&team==1&&!queue&&single&&!council;
 // In a wider party, use the strip above the approach. The rear rank
 // owns the left edge, and the opponent can start at screen centre.
 internal static bool Overhead(int key,int team,bool queue,bool single,bool council)=>
  key is 0 or 18 or 31 && (team&((1<<0)|(1<<7)))!=0 && !queue && !council && !(team==1&&single);
 [HarmonyPostfix]
 static void Stage(PileType __0,object __1,ref Vector2 __result){
  if(__0!=PileType.Play||__1 is not NCard card)return;
  var model=card.Model;
  // The engine stacks future cards to the left of the play anchor.
  // Give them a single lane even when the next skill will go elsewhere.
  bool queue=card.GetParent() is NCardPlayQueue;
  if(model is not (FalconCard or DistantKeep))return;
  if(model.Owner?.RunState?.Players.Count!=1||card.GetParent() is not Control tray||tray.Size.Y<700)return;
  var scene=model.Owner.Creature.CombatState;
  if(scene==null)return;
  bool single=!scene.HittableEnemies.Skip(1).Any();
  bool council=scene.HittableEnemies.Any(c=>c.Monster is GodHand);
  int team=model.Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault()?.Team??0;
  bool clear=model is FalconCard move&&LeftLane(move.Key,team,queue,single,council);
  bool above=model is FalconCard sword&&Overhead(sword.Key,team,queue,single,council);
  if(!clear&&!above&&!queue&&model is FalconCard f&&f.Key is not (5 or 11 or 17 or 31 or 32 or 50 or 54 or 55 or 81))return;
  var center=__result+card.Size*.5f;
  if(center.Y<tray.Size.Y*.32f||center.Y>tray.Size.Y*.65f)return;
  // The rift is adjacent to the right wing. Leave the entire span
  // between the player's chest and the crooked blade visible.
  float x=clear?.128f:council?.148f:single?.456f:.649f;
  // Let the exhaust plume from an extra pursuit or muster disperse
  // above the approach, never between the returning swordsman's hands.
  if(model is FalconCard {Key:5 or 17})x=.258f;
  // The marked companion is the final occupied seat. Give a two-person
  // party the opposite corner, clear of the disappearing rear guard.
  if(model is DistantKeep&&model.Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault() is {TeamCount:2})x=.48f;
  if(queue)x=.649f;
  var end=new Vector2(tray.Size.X*x,Math.Max((clear?168:96)+card.Size.Y*.5f,tray.Size.Y*(clear?.32f:.26f)));
  if(above)end=new Vector2(tray.Size.X*.338f,Math.Max(110+card.Size.Y*.5f,tray.Size.Y*.25f));
  __result=end-card.Size*.5f;
 }
}
