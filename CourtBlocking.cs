namespace WhiteHawk;

// All positions are registered to the actual boss floor, including the split
// horizon. No second NCreature, focus region, overlay control or camera tween.
public sealed partial class Motion {
 static readonly bool FifthFirst=true;
 static readonly bool CourtProof=false;
 const float CourtNormal=.86f;
 Motion witness,pressure;
 Node2D ridge;
 int visitor=-1,outgoing=-1,marked=-1;
 double arrival=-50,opening=-50,rising=-50;
 bool entered;
 float OpeningTime=>HawkOptions.播放神之手降临特写?(float)(clock-opening)/CourtNormal:8;
 float TurnTime=>(float)(clock-arrival);
 float RiseTime=>(float)(clock-rising);
 bool AtCouncil=>pressure!=null&&pressure.tree!=null;
 static float Ramp(float v,float a,float b)=>Ease((v-a)/(b-a));
 static float Hold(float v,float a,float b,float c,float d)=>Ramp(v,a,b)*(1-Ramp(v,c,d));
 internal static void ConfirmDefeat(Creature fallen){
  if(fallen is not {IsDead:true}||fallen.Player==null)return;
  BondOwner(fallen)?.HideFallenOrders();
  Try(fallen,h=>{
   // The history listener and AfterDeath can both observe the same receipt.
   if(h.dead>=0)return;
   h.dead=h.clock;h.hurt=h.clock;h.blocked=false;
   h.next=0;h.canvas.QueueRedraw();
   HillTrace($"final recipient hp={fallen.CurrentHp}");
  });
 }
 public static void OnTheHill(Creature hero){
  if(hero?.CombatState==null)return;
  foreach(var actor in hero.CombatState.HittableEnemies){
   if(actor.Monster is not GodHand)continue;
   var badges=ArrivedAtRidge();
   Try(actor,m=>{
    if(m.form!=5)return;
    m.firstBadges??=badges;
    Try(hero,h=>m.BindWitness(h,hero));
   });
  }
 }
 void BindWitness(Motion h,Creature actor){
  if(mirrorOwner==null&&BondOwner(actor) is {} relic)mirrorOwner=new(relic);
  if(witness==h)return;
  witness=h;h.pressure=this;h.next=0;
  if(threads>=0)h.ReadyBrace();
 }
 // The game reparents the defeated boss to its death layer in one
 // frame. Respect both tree signals without losing the room in between.
 void AfterHillExit(){
  if(tree==null){ClearSweep();ReleaseHill();}
  else if(pressure!=null)HillTrace("witness restored in death layer");
 }
 void ReleaseHill(){
  firstBadges=null;
  if(witness!=null&&witness.pressure==this)witness.pressure=null;
  if(pressure!=null&&pressure.witness==this)pressure.witness=null;
  pressure=witness=null;
  if(GodotObject.IsInstanceValid(loom)){
   loom.Draw-=DrawStitches;
   if(!loom.IsQueuedForDeletion())loom.QueueFree();
  }
  loom=null;
  if(GodotObject.IsInstanceValid(ridge)){
   ridge.Draw-=PaintRidge;
   if(!releasedHill&&!ridge.IsQueuedForDeletion())ridge.QueueFree();
   else if(releasedHill&&ridge.IsInsideTree()&&!ridge.IsQueuedForDeletion()){
    // CanvasItem caches RIDs, not managed texture references. Give
    // the surviving room its own reference until it leaves the tree.
    // Without it the last dawn command can turn solid white after GC.
    if(hiltSheet!=null)ridge.SetMeta("_hawk_guards",hiltSheet);
    if(clearRoad!=null)ridge.SetMeta("_hawk_dawn",clearRoad);
    if(backdrop!=null&&(clearRoad==null||DawnLight<1))ridge.SetMeta("_hawk_horizon",backdrop);
   }
  }
  if(entered)HillTrace($"leave released={releasedHill} age={ReleaseAge:F3}");
  DropPlates();ridge=null;backdrop=null;farKeep=null;gripSheet=null;judgement=null;entered=false;
 }
 void StartHill(){
  if(entered||releasedHill)return;
  Node army=body;
  while(army!=null&&army.Name!="EnemyContainer")army=army.GetParent();
  if(army?.GetParent() is not CanvasItem stage)return;
  var allies=stage.GetNodeOrNull<CanvasItem>("AllyContainer");
  judgementImage=new("fifth-stone.png");
  if(!CourtProof){Prepare("Rapier");Prepare("Greatsword");}
  if(!CourtProof)sunImage=new("sword-dawn.png");
  ridge=new Node2D{Name="HillOfSwords"};
  ridge.Draw+=PaintRidge;
  stage.AddChild(ridge);
  loom=new Node2D{Name="HawkTethers",ZIndex=1};
  loom.Draw+=DrawStitches;
  stage.AddChild(loom);
  stage.MoveChild(ridge,Math.Min(army.GetIndex(),allies?.GetIndex()??army.GetIndex()));
  entered=true;
  bool resume=HillResume.Take();
  opening=!resume&&HawkOptions.播放神之手降临特写&&threads<0?clock:-50;
  HillTrace($"enter resume={resume} intro={opening>=0}");
 }
 int peal,dawnTone;
 void HearTheHill(){
  // Play on the existing SFX voices. Staggered entries fall silent well
  // before the mark appears. No callbacks live beyond the combat room.
  float t=OpeningTime;
  if(!releasedHill&&opening>=0&&peal<3){
   float beat=peal switch{0=>.034f,1=>.175f,_=>.343f};
   if(t>=beat){
    if(t<beat+.111f)PlayWave(peal==1?"Greatsword_Plate_3":"Rapier_Plate_1",.113f,-13-peal*4);
    peal++;
   }
  }
  if(!releasedHill||dawnTone>=2)return;
  float at=dawnTone==0?.104f:.326f;
  if(ReleaseAge<at)return;
  if(ReleaseAge<at+.132f)
   PlayWave(dawnTone==0?"Greatsword_Plate_3":"Rapier_Plate_1",.117f,dawnTone==0?-19:-11);
  dawnTone++;
 }
 void HillTick(){
  if(form!=5)return;
  if(!entered)StartHill();
  // Turning the shot off finishes it for this visit. Switching it back
  // on later must not rewind the cast or ring the opening swords again.
  if(opening>=0&&!HawkOptions.播放神之手降临特写)opening=-50;
  if(entered){ReadHand();StepPlates();}
  if(firstBadges!=null&&clock>7)firstBadges=null;
  if(entered&&!CourtProof&&!muted)HearTheHill();
  if(GodotObject.IsInstanceValid(ridge)&&ridge.IsInsideTree()){
   // Align even if the room or the visual parent is being scaled.
   if(!releasedHill)ridge.GlobalTransform=canvas.GlobalTransform;
   if(GodotObject.IsInstanceValid(loom)&&loom.IsInsideTree()){
    loom.GlobalTransform=ridge.GlobalTransform;
    if(threads>0||clock-threadChange<.6||IsDoom&&(AfterDoom<1.36f||enemyAccepting||AfterClash<.45f))loom.QueueRedraw();
   }
   ridge.QueueRedraw();
  }
 }
 public static void FoldOpening(Creature actor)=>Try(actor,m=>{
  if(m.form!=5||m.OpeningTime>=2.68f)return;
  m.opening=m.clock-2.68f*CourtNormal;m.next=0;
 });
 public static void Descend(Creature actor,int id)=>Try(actor,m=>{
  if(m.form!=5)return;
  m.dead=-1;m.outgoing=m.visitor;m.visitor=id;m.arrival=m.clock;m.marked=-1;
  HillTrace($"face={id} opening={m.OpeningTime:F3} hp={actor.CurrentHp}");
  if(id<0){
   m.rising=m.clock;m.opening=-50;
   CouncilClock(actor,0);
  }
  m.next=0;m.canvas.QueueRedraw();
 });
 public static void MarkWitness(Creature actor,int id)=>Try(actor,m=>{if(m.form==5)m.marked=id;});
 Vector2 WitnessFoot(int member=-1){
  if(witness==null||!GodotObject.IsInstanceValid(witness.canvas)||!witness.canvas.IsInsideTree())return V(-960,0);
  var h=witness;
  var f=member>=0&&FieldSlot(h.fieldMask,member)>=0?h.BandHome(member):Vector2.Zero;
  return canvas.ToLocal(h.canvas.ToGlobal(f));
 }
 int HeldReins(int current){
  if(!AtCouncil)return current;
  int brace=PressurePose(0);
  if(brace>=0)return brace==0?1:brace==1?5:7;
  if(ReceivingAid&&reliefReady)return AidTime<.227f?1:AidTime<.58f?2:1;
  float t=pressure.OpeningTime;
  return t switch{<.46f=>current,<.84f=>1,<1.96f=>2,<2.2f=>5,<2.48f=>2,<2.88f=>1,_=>current};
 }

 // Rest, loaded and extended cels have different feet and sleeve widths.
 // Bind the action to them here, and let attacks query these same joints.
 readonly Vector2[] courtPins=new Vector2[4];
 // Only the painted recipient is corrected. Keep the native focus,
 // intent, monster, command and damage text on the shared body.
 Vector2 contactCenter;
 int seatOwner=-2;
 public static Vector2 CourtContact(int member,Vector2 root)=>root+(member switch{
  0=>V(-17,-46),1=>V(-17,-91),2=>V(0,-200),_=>V(-18,-189)
 });
 Vector2 ShowHit(NCreature node){
  if(form<3&&node.Visuals?.Body is Sprite2D sprite&&actors.TryGetValue(sprite,out var m)&&
     m.form==5&&m.entered&&!m.broken&&m.seatOwner==m.visitor&&m.tree!=null&&
     !m.releasedHill&&m.canvas.IsInsideTree()){
   return canvas.ToLocal(m.canvas.ToGlobal(m.contactCenter));
  }
  return canvas.ToLocal(node.VfxSpawnPosition);
 }
 static readonly float[] arrivalAt=[1.57f,1.12f,1.36f,.93f];
 static readonly float[] heights=[124,169,264,368];
 static readonly int[] restCels=[72,75,78,81];
 static readonly Vector2[] bases=[new(-177,-202),new(-160,0),new(201,-1),new(42,-10)];
 // Leave a clear aisle between the two pairs. Staggering by depth
 // preserves a single target but the rider's shadow can now reach the
 // crest without passing behind the active figure. Let only the two
 // banks yield when the hidden fifth seat pulls on them.
 static float VacantLane(float t,float rise){
  float arrival=Hold(t,.44f,1.47f,2.42f,2.93f);
  float rewind=Hold(rise,.04f,.235f,.453f,.894f);
  return Math.Max(arrival,rewind);
 }
 static float Usher(int id,float gap)=>id switch{
  0=>-18-21*gap,1=>-17-26*gap,2=>69+40*gap,3=>24+71*gap,_=>0
 };
 // Only the launched stroke needs the lane. A hovered card or a
 // reflected swing must never push the real enemy back in anticipation.
 public static float SwordApproach(bool held,float reach,float hit){
  if(held)return 0;
  return hit<0?Ramp(reach,.035f,.713f):1-Ramp(hit,.127f,.374f);
 }
 float CrossingSteel(){
  var h=witness;
  if(h==null||!h.OwnGuts||h.main.Style?.Key!=32)return 0;
  return SwordApproach(h.holdAdvance||h.foldBack,h.AttackWind,h.WindTime);
 }
 // The four owners share a single real hit area. Take turns crossing
 // the aisle instead of asking the attacker to aim at a different sprite.
 // A rise clears the seat for the three real stitches. Void already
 // occupies the body's centre and needs only to turn his raised hand.
 public static float SpeakerWeight(int who,int owner,int prior,float age){
  if(who is <0 or >2)return 0;
  if(who==owner){
   float take=who switch{0=>.298f,1=>.397f,_=>.432f};
   return Ramp(age,who==0?0:.05f,take);
  }
  if(who!=prior)return 0;
  return 1-Ramp(age,0,owner<0?.224f:who==2?.363f:.282f);
 }
 public static Vector2 SpeakerSeat(int id,Vector2 home,float granted,float others){
  if(id==3)return home+V(85*others,-21*others);
  if(granted<=0)return home;
  // Approach at different depths. Ubik floats. Conrad uses his
  // grounded palms. Slan pivots forward on a single wing beat.
  Vector2 front=id switch{0=>V(-37,-157),1=>V(-31,-10),_=>V(16,0)};
  float arc=id switch{0=>37,1=>0,_=>68};
  return home.Lerp(front,granted)-V(0,arc*4*granted*(1-granted));
 }
 // Open an air gap around the active silhouette. In particular, a dark
 // hovering eye against Void's sleeve used to read as one long arm.
 public static Vector2 ShoulderRoom(int id,int owner,int prior,float age){
  float wing=SpeakerWeight(2,owner,prior,age);
  if(id==0)return V(-17*wing,-42*wing);
  if(id==1)return V(-54*wing,0);
  if(id==2)return V(63*Math.Max(SpeakerWeight(0,owner,prior,age),SpeakerWeight(1,owner,prior,age)),0);
  return V(46*wing,0);
 }
 float BackRank(int id,float age){
  float rear=0;
  if(id!=3)return rear;
  for(int n=0;n<3;n++){
   float distance=n==2?1:n==1?.98f:.886f;
   rear=Math.Max(rear,distance*SpeakerWeight(n,visitor,outgoing,age));
  }
  return rear;
 }
 void CourtMember(int i,float opacity){
  float t=OpeningTime,age=TurnTime,r=RiseTime;
  bool current=visitor==i,acts=main.Clip!=null&&main.Id==i;
  float stage=Ramp(t,arrivalAt[i]-(FifthFirst?.52f:0),arrivalAt[i]+.54f-(FifthFirst?.52f:0));
  if(stage<=.001f)return;
  float stand=current?Ramp(age,0,.34f):outgoing==i?1-Ramp(age,0,.32f):0;
  float recovery=Hold(r,.032f,.26f,.39f,.86f);
  float struck=current||visitor<0&&i==3?Pulse((float)(clock-hurt)/.205f):0;
  float u=acts?U(main):0,wind=Pulse(u);
  float breath=MathF.Sin((float)clock*(1.47f+i*.32f)+i*2.33f);
  int grip=LoadedGrip(i,acts,u,struck);
  float grant=SpeakerWeight(i,visitor,outgoing,age);
  float retreat=BackRank(i,age);
  var seat=SpeakerSeat(i,bases[i]+V(Usher(i,VacantLane(t,r)),0),grant,retreat);
  seat+=ShoulderRoom(i,visitor,outgoing,age);
  float clearance=GiveTheHand(visitor,outgoing,age,r);
  // The index finger used to coincide with Ubik's eye. Keep its silhouette
  // readable, including on the very first reflected manual attack.
  var foot=seat+(i switch{
   0=>V(-59,-63),1=>V(-39,0),2=>V(39,0),_=>Vector2.Zero
  })*clearance;
  // The stationary eye and the kneeling body must not swallow the
  // attacking face, hands or front boot as the sword crosses the ridge.
  float crossing=i<2&&grant<.01f?CrossingSteel():0;
  if(crossing>0){
   var relief=i==0?bases[i]+V(24,-143):bases[i]+V(105,-5);
   foot=foot.Lerp(relief,crossing);
  }
  float h=heights[i]-22*retreat,turn=0;
  int cel=restCels[i];
  float coverage=stage;
  switch(i){
   case 0:{
    float peer=Hold(t,1.62f,2.09f,2.34f,2.86f);
    foot+=V(72*(1-stage)-36*stand-64*wind+struck*16-8*breath,-8*breath-28*stand+39*recovery-22*peer);
    // The first stay pulls the witness above the far hilt. The drop is
    // tied to release, not an extra character timer or a fifth hit.
    float suspended=threads==3?Ramp(r,.48f,.89f):
     former==3?1-Ramp(TollAge,.08f,.47f):0;
    foot.Y-=64*suspended*(1-clearance);
    turn=.15f*breath-.24f*wind+.2f*struck-.19f*clearance;
    cel=stage<.59f?73:current&&age>.18f?74:72;
    if(acts)cel=u<.26f?73:u<.81f?74:72;
    coverage=1;
    break;
   }
   case 1:{
    float plant=Pulse((t-arrivalAt[1]-.31f+(FifthFirst?.52f:0))/.4f);
    foot+=V(-19*stand-6*wind+11*struck-14*recovery,0);
    h+=1.8f*breath-16*plant-14*struck-16*wind-34*recovery-12*clearance-12*crossing;
    cel=stage<.64f?76:plant>.24f?77:stand>.55f?76:75;
    if(acts)cel=main.Clip.At(u);
    if(struck>.35f)cel=77;
    break;
   }
   case 2:{
    float spread=Hold(stage,.21f,.72f,.8f,1);
    float move=Math.Max(stand,spread);
    foot+=V(-22*stand-47*wind+23*recovery,3*recovery);
    turn=-.025f*breath-.073f*wind+.09f*struck+.073f*clearance-.31f*grant*(1-grant);
    cel=move>.74f?80:move>.14f?79:78;
    if(acts)cel=main.Clip.At(u);
    if(HasClash(2)&&grip<0)cel=80;
    if(struck>.44f)cel=79;
    if(grip>=3||HasClash(2)){
     foot=seat+V(-31,0);
     turn=-.04f*Pulse(AfterClash/.124f);
    }
    break;
   }
   default:{
    foot+=V(10*(1-stage)-27*stand+13*wind,0);
    h+=2.3f*breath-9*struck-28*recovery;
    cel=stage<.65f?81:stand>.72f?83:82;
    if(acts)cel=main.Clip.At(u);
    else if(r<1.64f)cel=r switch{<.18f=>81,<.35f=>82,<.48f=>83,<.59f=>84,<1.03f=>85,<1.31f=>84,_=>86};
    else if(threads>=0)cel=86;
    break;
   }
  }
  var rect=Frames.Regions[cel];
  float ratio=h/rect.Size.Y,w=ratio*rect.Size.X;
  float a=opacity*(main.Clip!=null&&!acts?.78f:1);
  // A rising body starts beyond the crest. Its far hem stays occluded.
  rect.Size=new(rect.Size.X,rect.Size.Y*coverage);
  var dim=V(w,h*coverage);
  var tone=CourtProof?new Color(i switch{0=>"664463",1=>"715466",2=>"514360",_=>"322534"}):new Color("e6ddef");
  if(!CourtProof){
   float key=Math.Max(stand,acts?1:0);
   if(threads>=0)key=i==3?1:.39f;
   float focus=.745f+.255f*key;
   if(t<2.5f)focus=Math.Max(focus,.854f);
   if(threads<0&&visitor>=0&&i!=visitor&&acts==false){
    // The holder of the preceding turn yields the key light to the one
    // who takes its place. No second flash or repeated room entrance.
    float yielding=outgoing==i?Ramp(age,.087f,.35f):1;
    focus=Math.Max(.58f,focus-.115f*yielding);
   }
   tone=new Color("242239").Lerp(Colors.White,focus*Ramp(t+(FifthFirst?.52f:0),arrivalAt[i]-.28f,arrivalAt[i]+.4f));
  }
  if((current||visitor<0&&i==3)&&stage>.76f){
   seatOwner=visitor;contactCenter=CourtContact(i,foot);
  }
  if(i!=0)GroundInk(foot,cel,h,a*stage,false);
  if(coverage>.98f){
   if(i==3&&!acts&&DrawCount(Alpha(tone,a)))return;
   if(DrawMantle(i,foot,turn,age,t,acts,Alpha(tone,a)))return;
   int decree=CurrentDecree(i,t,acts?u:-1,struck);
   if(decree>=0){
    DrawDecree(i,decree,foot,turn,Alpha(tone,a*(i==0?stage:1)));
    return;
   }
  }
  if(grip>=0&&coverage>.98f){DrawGrip(i,grip,foot,turn,Alpha(tone,a));return;}
  canvas.DrawSetTransform(foot,turn);
  canvas.DrawTextureRectRegion(Sheet(cel/9),new Rect2(V(-w*.5f,-dim.Y),dim),rect,Alpha(tone,a*(i==0?stage:1)));
  Noel.Draw(canvas,cel,new Rect2(V(-w*.5f,-dim.Y),dim),a*(i==0?stage:1));
  canvas.DrawSetTransform(Vector2.Zero);
  var joint=i switch{
   0=>cel==74?V(-w*.31f,-h*.29f):V(w*.16f,-h*.26f),
   1=>V(-w*.34f,-h*.11f),
   2=>V(-w*(cel==80?.443f:.315f),-h*(cel==80?.814f:.722f)),
   _=>V(-w*(cel==85?.44f:.24f),-h*.683f)
  };
  courtPins[i]=foot+joint.Rotated(turn);
 }
 void Council(Vector2 p,float alpha){
  int speaker=main.Clip!=null?main.Id:visitor;
  for(int i=3;i>=0;i--)if(i!=speaker)CourtMember(i,alpha);
  if(speaker>=0)CourtMember(speaker,alpha);
  WatchMark();RecoilLash();
  if(HasClash(1)&&main.Clip==null)Breach(courtPins[1],clashPoint);
  if(main.Clip!=null)CouncilStrike(courtPins[main.Id],main.HasAim?main.Aim:p+V(-180,-175),U(main),main.Id);
 }
}
