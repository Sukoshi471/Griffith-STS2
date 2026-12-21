using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace WhiteHawk;
public sealed partial class Motion {
 // Horizontal units relative to the unmodified player pivot.
 // Only spend the opening up to the SECOND enemy. Never push a chain.
 public static float EnemyShift(int mask,int forms,bool armor,int look,float left,
                                float firstLeft,float firstRight,float nextLeft){
  if(Flight.Count(mask)<2||!float.IsFinite(firstLeft)||!float.IsFinite(firstRight)||
     !float.IsFinite(nextLeft)||firstLeft<100||firstRight<=firstLeft)return 0;
  int budget=(int)MathF.Floor(Math.Min(380,nextLeft-firstRight-56));
  if(budget<=0)return 0;
  float Size(int dx)=>FitField(mask,forms,armor,look,left,firstLeft+dx).Zoom;
  float start=Size(0);
  if(start<=0||start>=.82f)return 0;
  float target=Math.Min(.82f,Size(budget));
  if(target-start<.025f)return 0;
  int low=0,high=budget;
  while(low+1<high){
   int mid=(low+high)/2;
   if(Size(mid)>=target)high=mid;else low=mid;
  }
  return high;
 }

 // Position is parent-local. Retain the native position, never add a second
 // offset to the first, and relinquish ownership on a native reposition.
 NCreature shiftedEnemy;
 CanvasItem shiftParent;
 float nativeX,appliedX;
 bool OwnsShift()=>GodotObject.IsInstanceValid(shiftedEnemy)&&shiftedEnemy.IsInsideTree()&&
  shiftedEnemy.GetParent()==shiftParent&&Math.Abs(shiftedEnemy.Position.X-appliedX)<.05f;
 void RestoreEnemy(){
  try{
   if(OwnsShift())shiftedEnemy.Position=V(nativeX,shiftedEnemy.Position.Y);
  }catch(Exception ex){Warn(ex);}
  finally{shiftedEnemy=null;shiftParent=null;}
 }

 // Don't move detached UI, independently parented targets, or a container
 // whose children are relaid out by Godot. The actual creature owns all
 // target geometry and VFX anchors. Leave the authored encounter slots alone.
 static bool Attached(NCreature root,CanvasItem item){
  if(!GodotObject.IsInstanceValid(item))return false;
  for(Node n=item;n!=root;n=n.GetParent()){
   if(n==null||n is CanvasItem c&&c.TopLevel)return false;
  }
  return true;
 }
 static Rect2 Box(Transform2D local,Control control){
  if(!GodotObject.IsInstanceValid(control)||!control.IsInsideTree()||control.Size.X<=0)return default;
  return (local*control.GetGlobalTransformWithCanvas())*new Rect2(Vector2.Zero,control.Size);
 }
 static float ParentScale(Transform2D local,CanvasItem parent){
  if(!GodotObject.IsInstanceValid(parent)||parent is Container||!parent.IsInsideTree())return 0;
  var axis=(local*parent.GetGlobalTransformWithCanvas()).X;
  return axis.IsFinite()&&axis.X>.01f&&Math.Abs(axis.Y)<.001f?axis.X:0;
 }
 // Inverse canvas transforms at 125% can put an integer boundary one
 // float below the previous frame. Snap only subpixel roundoff.
 static float StableEdge(float x)=>Math.Abs(x-MathF.Round(x))<.002f?MathF.Round(x):x;

 float MeasureEnemyGap(ICombatState state,Transform2D local,float roomLeft,int look){
  // A dying unit can still occupy its original slot. Let its removal finish.
  if(NCombatRoom.Instance?.RemovingCreatureNodes.Any()==true)return float.NaN;
  if(shiftedEnemy!=null&&!OwnsShift()){shiftedEnemy=null;shiftParent=null;}
  NCreature first=null;
  float front=float.PositiveInfinity,end=0,second=float.PositiveInfinity,firstShield=0;
  bool shared=state.Players.Count==1;
  foreach(var enemy in state.Enemies){
   if(!enemy.IsAlive)continue;
   var node=enemy.GetCreatureNode();
   if(!GodotObject.IsInstanceValid(node)||!node.IsInsideTree()||!node.IsVisibleInTree()){
    shared=false;continue;
   }
   if(enemy.IsAttacking||node.IsPlayingDeathAnimation)return float.NaN;
   float centre=(local*node.GetGlobalTransformWithCanvas()).Origin.X;
   if(!float.IsFinite(centre)||centre<=0){shared=false;continue;}
   var hit=Attached(node,node.Hitbox)?Box(local,node.Hitbox):default;
   var paint=Attached(node,node.Visuals?.Bounds)?Box(local,node.Visuals.Bounds):default;
   var display=node.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar");
   var hp=display?.GetNodeOrNull<NHealthBar>("%HealthBar")?.HpBarContainer;
   var bar=Attached(node,hp)?Box(local,hp):default;
   if(hit.Size.X<=0||paint.Size.X<=0||!Attached(node,display)||hp!=null&&bar.Size.X<=0)
    shared=false;
   // In the first few frames the HP bar may still be opening. Reserve
   // space for a block badge even when this enemy has no block yet.
   float lo=EnemyBoundary(centre,hit.Size.X>0?hit.Position.X:centre,paint.Size.X>0?paint.Position.X:centre);
   float hi=Math.Max(centre+186,Math.Max(hit.End.X,paint.End.X));
   if(bar.Size.X>0){
    lo=Math.Min(lo,bar.Position.X);
    hi=Math.Max(hi,bar.End.X);
   }
   float correction=node==shiftedEnemy?(appliedX-nativeX)*ParentScale(local,shiftParent):0;
   lo=StableEdge(lo-correction);hi=StableEdge(hi-correction);
   // For a small neighbour use its own footprint, including the shield.
   float neighbour=bar.Size.X>0&&hit.Size.X>0&&paint.Size.X>0
    ?StableEdge(Math.Min(bar.Position.X-28,Math.Min(hit.Position.X,paint.Position.X))-correction):lo;
   if(first==null||lo<front){
    if(first!=null)second=Math.Min(second,firstShield);
    first=node;front=lo;end=hi;firstShield=neighbour;
   }else second=Math.Min(second,neighbour);
  }
  if(first==null){RestoreEnemy();return float.NaN;}
  if(shiftedEnemy!=null&&shiftedEnemy!=first)RestoreEnemy();
  var parent=first.GetParent() as CanvasItem;
  float axis=ParentScale(local,parent);
  // When the neighbour dies, the opening is still there. Keep the
  // existing allowance without ever starting a push in a solo encounter.
  if(shiftedEnemy==first&&float.IsPositiveInfinity(second)&&axis>0)
   second=MathF.Ceiling(end)+56+MathF.Round((appliedX-nativeX)*axis);
  float shift=shared&&axis>0&&!first.TopLevel&&Attached(first,first.Hitbox)&&
   Attached(first,first.Visuals)&&Attached(first,first.IntentContainer)&&
   Attached(first,first.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar"))
   ?EnemyShift(fieldMask,RoomForms(fieldMask,knownForms,look),fieldArmor,look,roomLeft,MathF.Floor(front),
                MathF.Ceiling(end),MathF.Floor(second)):0;
  if(shift<=0){RestoreEnemy();return front;}
  if(shiftedEnemy==null){
   shiftedEnemy=first;shiftParent=parent;
   nativeX=appliedX=first.Position.X;
  }
  float wanted=nativeX+shift/axis;
  if(Math.Abs(appliedX-wanted)*axis>=1.5f){
   first.Position=V(wanted,first.Position.Y);
   appliedX=first.Position.X;
  }
  return front+(appliedX-nativeX)*axis;
 }
}
