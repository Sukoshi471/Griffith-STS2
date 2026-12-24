namespace WhiteHawk;

public sealed partial class Motion {
 // Dimensions here are in unzoomed stage units. Fit the whole party around
 // the player's feet. Enemy placement is handled separately, in RoomGap.
 public readonly record struct FieldLayout(float Zoom,float Offset,Vector2 Lead,Vector2 Rear,Vector2 Wing){
  public bool Fitted=>Zoom>0;
  public Vector2 Foot(int slot)=>slot switch {0=>Lead,1=>Rear,_=>Wing};
 }
 FieldLayout spacing;
 float settledLeft,settledWidth;
 Creature fieldOwner;
 double checkRoomAt=-1;
 float StageZoom=>spacing.Fitted?spacing.Zoom:1;
 bool OnStage(Vector2 p)=>p.IsFinite()&&p.Length()*StageZoom<2600;
 static float FigureScale(int idx,float h)=>h/(idx switch {
  >=18 and <=26 or >=108 and <=116=>370,>=99 and <=107=>385,1 or 13=>355,
  >=63 and <=68=>365,
  >=45 and <=50=>352,_=>Frames.Regions[idx].Size.Y
 });
 public static float EnemyBoundary(float centre,float hit,float paint)=>
  Math.Min(centre-186,Math.Min(hit,paint));
 // Rest silhouettes about the foot pivot. Include the sword, lower cape
 // and the full horse cell. Both wounded branches use a different pivot.
 public static Vector2 LeaderRoom(int look)=>look switch {
  1=>V(156,55),2=>V(170,56),3=>V(138,138),4=>V(200,200),_=>V(146,104)
 };
 static float RestRadius(int id,int slot,bool released,bool armor){
  int idx=WaitingPose(id,released,armor);
  return .5f*Frames.Regions[idx].Size.X*FigureScale(idx,ParkHeight(id,idx,slot));
 }
 // Reserve the wider of the two silhouettes independently per seat.
 // Rakshas actually gets narrower when he rises. Do not change knownForms.
 public static int RoomForms(int mask,int forms,int look){
  if(look!=2||(mask&0xf80)==0)return forms;
  int result=0;
  for(int id=7;id<=11;id++){
   int slot=FieldSlot(mask,id);
   if(slot>=0&&RestRadius(id,slot,true,false)>RestRadius(id,slot,false,false))
    result|=1<<id;
  }
  return result;
 }
 public static float StableLeft(float prior,float current,float oldWidth,float width)=>
  prior>0&&oldWidth==width&&Math.Abs(prior-current)<=12?prior:current;
 public static FieldLayout FitField(int mask,int forms,bool armor,int look,float left,float edge){
  int count=Flight.Count(mask);
  if(count is <1 or >3||left<=16||edge<=40||!float.IsFinite(left)||!float.IsFinite(edge))return default;
  Span<float> w=stackalloc float[3];
  Span<Vector2> old=stackalloc Vector2[3];
  w.Clear();old.Clear();
  for(int id=0;id<12;id++){
   int slot=FieldSlot(mask,id);
   if(slot<0)continue;
   w[slot]=RestRadius(id,slot,(forms&(1<<id))!=0,armor);
   old[slot]=FieldPosition(slot)+BaselineShift(slot,mask,forms,armor,look==4);
  }
  Vector2 player=LeaderRoom(look);
  float roomL=left-10,roomR=edge-34;
  const float gap=16;
  // The third companion may remain on the right or take a free lane
  // beyond the rear companion. Compare both without stacking any bodies.
  FieldLayout Arrange(bool wingLeft,float r0,float r1,float r2,Vector2 a,Vector2 b,Vector2 c){
   float first=player.Y+gap+r0;
   float back=player.X+gap+r1;
   float last=wingLeft?back+r1+gap+r2:first+r0+gap+r2;
   float extentL=wingLeft?last+r2:count>=2?back+r1:player.X;
   float extentR=count==3&&!wingLeft?last+r2:first+r0;
   // A small lateral pan inside the player's own health bar lets the
   // wider half of the group borrow otherwise unused floor. Use zero
   // whenever the centered layout can achieve the same size.
   const float pan=54;
   float zoom=Math.Min(1,Math.Min((roomL+roomR)/(extentL+extentR),
                     Math.Min((roomL+pan)/extentL,(roomR+pan)/extentR)));
   float offset=Math.Max(zoom*extentL-roomL,Math.Min(0,roomR-zoom*extentR));
   float maxR=(roomR-offset)/zoom,maxL=(roomL+offset)/zoom;
   // Keep existing stations where possible. Reserve space for the next
   // member first so that clamping the outermost one cannot cover a face.
   float limitR=maxR-r0-(count==3&&!wingLeft?gap+2*r2:0);
   float limitL=maxL-r1-(wingLeft?gap+2*r2:0);
   a.X=Math.Max(first,Math.Min(a.X,limitR));
   if(count>=2)b.X=-Math.Max(back,Math.Min(-b.X,limitL));
   if(count==3)c.X=wingLeft?b.X-r1-gap-r2:
    Math.Max(a.X+r0+gap+r2,Math.Min(c.X,maxR-r2));
   // If a crowded party has two people in front of the commander, keep
   // the vanguard closest to the enemy. Exchange the intervals, not just
   // the centres: the axe and cloak have different widths.
   if(count==3&&!wingLeft&&zoom<1&&(mask&129)!=0)
    (a.X,c.X)=(c.X+r2-r0,a.X+r2-r0);
   return new(zoom,offset,a,b,c);
  }
  var regular=Arrange(false,w[0],w[1],w[2],old[0],old[1],old[2]);
  if(count<3||regular.Zoom>=1)return regular;
  var leftWing=Arrange(true,w[0],w[1],w[2],old[0],old[1],old[2]);
  return leftWing.Zoom>regular.Zoom+.015f?leftWing:regular;
 }
 // Measure from the original player pivot, even on the second frame.
 // Otherwise the fitting pass would read back its own scale and pan.
 public static Transform2D FieldCamera(Transform2D tr,FieldLayout current){
  if(current.Fitted){
   tr.X/=current.Zoom;tr.Y/=current.Zoom;
   tr.Origin-=tr.X*current.Offset;
  }
  return tr;
 }
 void CheckFieldRoom(){
  if(form>=3||dead>=0||fieldOwner==null||clock<checkRoomAt)return;
  // Never change coordinate systems under an in-flight sword, locked
  // target, queued ally or a transformation that is still being shown.
  if(NTargetManager.Instance?.IsInSelection==true||intent!=0||talonPlaying||main.Clip!=null||chase.Clip!=null||left.Clip!=null||
     right.Clip!=null||rear.Clip!=null||revealing||StrokePlaying||lineBusy)return;
  checkRoomAt=clock+.18;
  var state=fieldOwner.CombatState;
  if(state==null||state.Enemies.Count==0){ResetPetOffsets();RestoreEnemy();return;}
  var tr=FieldCamera(canvas.GetGlobalTransformWithCanvas(),spacing);
  if(Math.Abs(tr.Determinant())<.0001f)return;
  var local=tr.AffineInverse();
  float roomLeft=-(local*canvas.GetViewportRect().Position).X;
  if(!float.IsFinite(roomLeft)||roomLeft<100)return;
  // Camera shake translates both teams. Never spend those pixels twice.
  float width=canvas.GetViewportRect().Size.X;
  roomLeft=settledLeft=StableLeft(settledLeft,roomLeft,settledWidth,width);
  settledWidth=width;
  SeparatePets(local);
  if(fieldMask==0){RestoreEnemy();if(spacing.Fitted)SetFieldLayout(default);return;}
  int look=wounded==null?form:woundHeight>250?4:3;
  var lane=PetLane(local);
  if(!lane.IsFinite())return;
  float roomRight=MeasureEnemyGap(state,local,MathF.Floor(roomLeft),look);
  if(!float.IsFinite(roomRight)||roomRight<100)return;
  var plan=StagedField(fieldMask,knownForms,fieldArmor,look,MathF.Floor(roomLeft),
                       MathF.Floor(roomRight),shiftedEnemy!=null);
  if(!plan.Fitted)return;
  if(lane.Y>0){
   int forms=RoomForms(fieldMask,knownForms,look);
   plan=WithPetRoom(plan,fieldMask,forms,fieldArmor,look,MathF.Floor(roomLeft),MathF.Floor(roomRight),lane);
  }
  if(spacing.Fitted&&Math.Abs(plan.Zoom-spacing.Zoom)<.003f&&Math.Abs(plan.Offset-spacing.Offset)<1&&
     plan.Lead.DistanceTo(spacing.Lead)<2&&plan.Rear.DistanceTo(spacing.Rear)<2&&
     plan.Wing.DistanceTo(spacing.Wing)<2)return;
  SetFieldLayout(plan);
 }
 public static FieldLayout StagedField(int mask,int forms,bool armor,int look,float left,float edge,bool moved){
  if(moved&&look==2){
   var full=FitField(mask,RoomForms(mask,forms,look),armor,look,left,edge);
   // Avoid needlessly shrinking a party in a corridor too narrow to reserve.
   if(full.Zoom>=.75f)return full;
  }
  return FitField(mask,forms,armor,look,left,edge);
 }
 void SetFieldLayout(FieldLayout plan){
  spacing=plan;
  canvas.Position=V(plan.Offset/body.Scale.X,canvas.Position.Y);
  canvas.Scale=Vector2.One*(StageZoom/body.Scale.X);
 }
}
