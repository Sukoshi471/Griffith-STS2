using Pets=MegaCrit.Sts2.Core.Models.Monsters;
namespace WhiteHawk;

public sealed partial class Motion {
 // Native foot companions are drawn after their owner. Keep their ordering,
 // including the map/deck cover, instead of raising the entire Hawk canvas.
 public static int PetDepth(int depth,bool present,bool striking=false)=>present&&!striking?0:depth;
 bool InFrontOfEnemies=>form<3&&(main.Clip!=null||chase.Clip!=null||left.Clip!=null||
  right.Clip!=null||rear.Clip!=null||GutsPerforming||ZoddPerforming||StrokePlaying);
 bool NativePetsPresent(){
  if(form>=3||fieldOwner?.CombatState==null)return false;
  var pets=fieldOwner.Pets;
  for(int i=0;i<pets.Count;i++){
   var pet=pets[i];
   if(pet.PetOwner==fieldOwner.Player&&pet.IsAlive&&pet.CombatState==fieldOwner.CombatState)return true;
  }
  return false;
 }

 // An Osty revived after Wuppy entered can occupy Wuppy's existing
 // rectangle. A second bird can also be placed over the revived HP bar.
 // Only separate these concrete local pairs. Move the attached creature
 // as a unit so the native hitbox, state and effects stay together.
 public static float ClearPetBars(float x0,float x1,float bottom,float left,float right,float top,float pad)=>
  x1<=left||x0>=right?0:Math.Min(0,top-pad-bottom);
 sealed class PetOffset {
  NCreature node;
  CanvasItem parent;
  Vector2 before,after;
  bool Owned()=>GodotObject.IsInstanceValid(node)&&node.IsInsideTree()&&
   node.GetParent()==parent&&node.Position.DistanceTo(after)<.05f;
  public void Release(){
   if(Owned())node.Position=before;
   node=null;parent=null;
  }
  public Vector2 Original(NCreature current,Transform2D local){
   if(node==null)return default;
   if(current!=node||!Owned()){Release();return default;}
   return (local*parent.GetGlobalTransformWithCanvas()).BasisXform(after-before);
  }
  public void Place(NCreature current,Transform2D local,Vector2 offset){
   if(offset.LengthSquared()<1||!offset.IsFinite()){Release();return;}
   var host=current.GetParent() as CanvasItem;
   if(current.TopLevel||ParentScale(local,host)<=0||!Attached(current,current.Visuals)||
      !Attached(current,current.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar")))return;
   var tr=local*host.GetGlobalTransformWithCanvas();
   if(Math.Abs(tr.Determinant())<.0001f)return;
   if(node==null){node=current;parent=host;before=after=current.Position;}
   var wanted=before+tr.AffineInverse().BasisXform(offset);
   if(after.DistanceTo(wanted)<1)return;
   current.Position=wanted;after=current.Position;
  }
 }
 readonly PetOffset floatingPet=new(),footPet=new();
 void ResetPetOffsets(){floatingPet.Release();footPet.Release();}
 void SeparatePets(Transform2D local){
  if(fieldOwner.CombatState?.Players.Count!=1||fieldOwner.Pets.Count<2){ResetPetOffsets();return;}
  NCreature hand=null,flyer=null,bird=null;
  foreach(var pet in fieldOwner.Pets){
   if(pet.PetOwner!=fieldOwner.Player||pet.CombatState!=fieldOwner.CombatState||!pet.IsAlive)continue;
   if(pet.IsAttacking)return;
   var n=pet.GetCreatureNode();
   if(!GodotObject.IsInstanceValid(n)||!n.IsInsideTree()||!n.IsVisibleInTree()||!Attached(n,n.Hitbox))continue;
   switch(pet.Monster){
    case Pets.Osty:hand=n;break;
    case Pets.Wuppy:flyer=n;break;
    case Pets.ByrdineMonster:bird=n;break;
   }
  }
  if(hand==null){ResetPetOffsets();return;}
  var obstacle=Box(local,hand.Hitbox);
  if(obstacle.Size.X<=0)return;
  if(flyer==null)floatingPet.Release();
  else {
   var box=Box(local,flyer.Hitbox);
   box.Position-=floatingPet.Original(flyer,local);
   float dy=ClearPetBars(box.Position.X,box.End.X,box.End.Y,obstacle.Position.X,obstacle.End.X,obstacle.Position.Y,64);
   floatingPet.Place(flyer,local,V(0,dy));
  }
  var rail=hand.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar")?.GetNodeOrNull<NHealthBar>("%HealthBar")?.HpBarContainer;
  if(bird==null||!Attached(hand,rail)||!rail.IsVisibleInTree())footPet.Release();
  else {
   var box=Box(local,bird.Hitbox);
   box.Position-=footPet.Original(bird,local);
   var hp=Box(local,rail);
   float dx=hp.Size.X>0&&box.Intersects(hp)?Math.Min(0,-12-box.End.X):0;
   footPet.Place(bird,local,V(dx,0));
  }
 }

 // Interactive companions in front of the player need a lane of their own.
 // Read native geometry in unscaled stage space. A revived Osty can retain
 // DeathAnimationTask even though it is alive, visible and targetable again.
 Vector2 PetLane(Transform2D local){
  float lo=float.PositiveInfinity,hi=0;
  foreach(var pet in fieldOwner.Pets){
   if(pet.PetOwner!=fieldOwner.Player||!pet.IsAlive||pet.CombatState!=fieldOwner.CombatState)continue;
   if(pet.IsAttacking)return V(float.NaN,0);
   if(pet.Monster?.IsInteractable!=true)continue;
   var n=pet.GetCreatureNode();
   if(!GodotObject.IsInstanceValid(n)||!n.IsInsideTree()||!n.IsVisibleInTree()||
      !Attached(n,n.Hitbox))continue;
   var box=Box(local,n.Hitbox);
   if(Attached(n,n.Visuals?.Bounds))box=box.Merge(Box(local,n.Visuals.Bounds));
   // Wuppy moves above the line when Osty joins. Don't spend its width twice.
   if(box.Size.X<=0||box.GetCenter().X<=0||box.End.Y < -310)continue;
   var display=n.GetNodeOrNull<NCreatureStateDisplay>("%HealthBar");
   var bar=display?.GetNodeOrNull<NHealthBar>("%HealthBar")?.HpBarContainer;
   if(Attached(n,bar)&&bar.IsVisibleInTree()){
    var rect=Box(local,bar);
    if(rect.Size.X>0)box=box.Merge(rect);
   }
   lo=Math.Min(lo,box.Position.X);hi=Math.Max(hi,box.End.X);
  }
  return hi>0?V(MathF.Floor(StableEdge(lo)),MathF.Ceiling(StableEdge(hi))):default;
 }

 // A single native interval splits the stage into the owner's group and
 // a possible group beyond the pet. At most 3^3 assignments. Solve each
 // exactly with the same 54-unit pan, screen margin and spacing as FitField.
 public static FieldLayout WithPetRoom(FieldLayout original,int mask,int forms,bool armor,int look,
                                       float left,float edge,Vector2 lane){
  int count=Flight.Count(mask);
  if(!original.Fitted||count is <1 or >3||!lane.IsFinite()||lane.Y<=lane.X||
     lane.Y<=0||lane.X>=edge||!float.IsFinite(left)||!float.IsFinite(edge))return original;
  Span<float> radius=stackalloc float[3];
  for(int id=0;id<12;id++){
   int slot=FieldSlot(mask,id);
   if(slot>=0)radius[slot]=RestRadius(id,slot,(forms&(1<<id))!=0,armor);
  }
  var hero=LeaderRoom(look);
  float near=Math.Min(edge-34,lane.X-12),far=lane.Y+12;
  bool clear=original.Offset+hero.Y*original.Zoom<=near;
  for(int i=0;i<count;i++){
   float x=original.Offset+original.Foot(i).X*original.Zoom,r=radius[i]*original.Zoom;
   if(x+r>near&&x-r<far)clear=false;
  }
  if(clear)return original;

  float room=left-10,span=edge-34-far;
  float best=float.NegativeInfinity;
  FieldLayout result=original;
  int all=(1<<count)-1;
  Span<Vector2> feet=stackalloc Vector2[3];
  for(int back=0;back<=all;back++){
   for(int ahead=0;ahead<=all;ahead++){
    if((back&ahead)!=0)continue;
    float l=hero.X,r=hero.Y,outer=0;
    for(int i=0;i<count;i++){
     float w=2*radius[i]+16;
     if((back&(1<<i))!=0)l+=w;
     else if((ahead&(1<<i))!=0)outer+=w;
     else r+=w;
    }
    float zoom=Math.Min(original.Zoom,Math.Min((room+near)/(l+r),Math.Min((room+54)/l,(near+54)/r)));
    if(outer>0)zoom=Math.Min(zoom,span/(outer-16));
    if(!(zoom>0))continue;
    float offset=Math.Max(zoom*l-room,Math.Min(0,near-zoom*r));
    // Prefer the usual vanguard in front, rear support behind the player.
    float score=zoom-((back&1)!=0?.038f:0)-(count>1&&(back&2)==0?.015f:0);
    if(score<=best)continue;
    best=score;
    float a=hero.X,b=hero.Y,c=(far-offset)/zoom;
    feet.Clear();
    for(int i=count-1;i>=0;i--){
     float w=radius[i],x;
     if((back&(1<<i))!=0){x=-a-16-w;a+=16+2*w;}
     else if((ahead&(1<<i))!=0){x=c+w;c+=16+2*w;}
     else{x=b+16+w;b+=16+2*w;}
     feet[i]=V(x,original.Foot(i).Y);
    }
    result=new(zoom,offset,feet[0],feet[1],feet[2]);
   }
  }
  // Tight encounters can leave less than one silhouette beyond the pet.
  // Keep the front two on the floor. Only the support line steps upstage,
  // drawn behind them by WaitingBand. Do not reduce every figure to fit
  // a fifth unit in one row. Use the one-row plan whenever it reads well.
  if(count<2||result.Zoom>=Math.Min(.70f,original.Zoom*.95f))return result;
  float width=2*radius[1]+(count==3?16+2*radius[2]:0);
  float size=Math.Min(Math.Min(original.Zoom,.78f),(room+near)/width);
  if(size<=result.Zoom)return result;
  float floor=hero.X+16+2*radius[0];
  float behind=Math.Min(size,Math.Min((room+near)/(floor+hero.Y),Math.Min((room+54)/floor,(near+54)/hero.Y)));
  float beyond=Math.Min(size,Math.Min(span/(2*radius[0]),(near+54)/hero.Y));
  bool forward=beyond>=behind-.055f;
  float scale=forward?beyond:behind;
  if(scale<=result.Zoom+.04f)return result;
  float pan=Math.Max(scale*(forward?hero.X:floor)-room,Math.Min(0,near-scale*hero.Y));
  float x0=forward?far/scale+radius[0]-pan/scale:-hero.X-16-radius[0];
  // When the giant cannot use the opening, a narrower support still may.
  // Keep the archer's head clear of the horns if both must stay behind.
  bool wingBeyond=count==3&&!forward&&span>=2*radius[2]*scale;
  bool stacked=count==3&&!wingBeyond;
  float x1=stacked?(-room-pan)/scale+radius[1]:(near-pan)/scale-radius[1];
  var wing=count!=3?default:wingBeyond?V((far-pan)/scale+radius[2],-9):
   V(x1+radius[1]+16+radius[2],-180);
  float rise=stacked&&!forward&&(forms&128)!=0?335:190;
  return new(scale,pan,V(x0,0),V(x1,-rise),wing);
 }
}
