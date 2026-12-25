using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;

// All animation clocks run on Godot's process signal, independently of the command queue.
public sealed partial class Motion {
 static readonly ConditionalWeakTable<Sprite2D,Motion> actors=new();
 static readonly Texture2D[] cache=new Texture2D[Frames.Sheets.Length];
 static bool logged;
 static void Warn(Exception ex){if(!logged){logged=true;GD.PushWarning("[Griffith] animation fallback "+ex);}}
 static Texture2D Sheet(int index)=>cache[index]??=Art.Tex("anim_"+Frames.Sheets[index]);
 readonly Sprite2D body;
 readonly Node2D canvas;
 SceneTree tree;
 int form;
 bool broken;
 double clock;
 double hurt=-10,dead=-10;
 bool blocked;
 sealed class Track {
  public Clip Clip;public Duel Style;public readonly List<Vector2> Targets=new();
  public bool FromReveal;
  public int CardKey=-1;public bool Sworn,NoUpgrade;
  public int Id,Hits,Next,Milled;public string Tag;public bool Metal;
  public double Start;
  public float Duration;
  public Vector2 Aim;
  public bool HasAim;
 }
 readonly Track main=new(),chase=new(),left=new(),right=new(),rear=new();
 Motion(Sprite2D b,int id){
  body=b;form=id;
  if(id==5)PrimeHill();
  canvas=new Node2D{Name="HawkMotion",ZIndex=1};
  canvas.TreeEntered+=Start;
  canvas.TreeExiting+=Stop;
  canvas.Draw+=Paint;
  b.AddChild(canvas);
 }
 public static void Mount(Sprite2D b,int id){
  if(TestMode.IsOn)return;
  try{actors.Add(b,new Motion(b,id));}catch(Exception ex){Warn(ex);}
 }
 public static void Form(Sprite2D b,int id){
  if(actors.TryGetValue(b,out var prior)){prior.spacing=default;prior.checkRoomAt=-1;}
  if(actors.TryGetValue(b,out var m)){m.ClearLine(false);m.ResetStroke();m.ClearStudy();m.form=id;m.slapStart=-20;m.guardDawnAt=-90;m.foilSerial++;m.steelSerial++;m.steelRecorded=0;m.steelSync=false;m.talonBeat=0;m.DropFoil();m.ClearWarp();m.clawSeen=false;m.clawEchoAt=m.clawReleaseAt=-40;m.intent=0;m.intentAt=m.lastBeat=m.talonEnd=m.bladeEnd=-30;m.talonPlaying=false;m.wounded=null;m.ending=false;m.canvas.Position=new(0,b.Texture.GetHeight()*.5f);m.canvas.Scale=Vector2.One/b.Scale.X;m.main.Clip=null;m.dead=-10;}
 }
 // SkinChanger constructs a real NCreatureVisuals inside its selection preview.
 // Bind the alternate artwork before the combat canvas subscribes to any frames.
 Texture2D priorBody;
 Material priorMaterial;
 Vector2 priorPos,priorScale;
 bool InSelection(){
  for(Node n=body.GetParent();n!=null;n=n.GetParent()){
   if(n is MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectScreen ||
      n.GetType().FullName=="STS2SkinChanger.Ui.CharacterModelPreviewPanel")return true;
  }
  return false;
 }
 void Start(){
  try{
   if(form==0 && InSelection()){
    var image=Art.Tex("duel");
    var shader=GD.Load<Shader>("res://Griffith/duel.gdshader");
    if(image!=null&&shader!=null){
     priorBody=body.Texture;priorMaterial=body.Material;
     priorPos=body.Position;priorScale=body.Scale;
     body.Texture=image;
     Noel.Dress(body,Noel.Selection);
     body.Position=new(0,-149);body.Scale=Vector2.One*(298f/image.GetHeight());
     body.Material=new ShaderMaterial{Shader=shader};
     body.SelfModulate=Colors.White;canvas.Visible=false;
     return;
    }
   }
   canvas.Visible=true;
   tree=canvas.GetTree();
   tree.ProcessFrame+=Step;
   // The parent retains the original bounds, hit testing and the game's transforms.
   canvas.Position=new(0,body.Texture.GetHeight()*.5f);
   canvas.Scale=Vector2.One/body.Scale.X;
   spacing=default;
   // The death layer reparents this very canvas. Its plates are already
   // present. Starting new decodes for cards that cannot be played would
   // also force uploads just after the last hit.
   if(form<3&&pressure!=null&&dead>=0){
    body.SelfModulate=Colors.Transparent;
    canvas.QueueRedraw();
    return;
   }
   if(form<3){PrepareLine();ReadyWind();WarmTalon();Prepare("Rapier");Prepare("Falcon");Prepare("Rift");Warm(heroSheets);PreparePalm();}
   else if(form==3)Warm(7);
   else if(form==4)Warm(16,17);
   else Warm(8,9);
   if(form>=3)PrepareBoss(form);
   body.SelfModulate=Colors.Transparent;
   canvas.QueueRedraw();
  }catch(Exception ex){Fail(ex);}
 }
 static void Warm(params int[] ids){foreach(int i in ids)if(Sheet(i)==null)throw new Exception(Frames.Sheets[i]);}
 public static void Team(Creature owner,int mask,int forms=0,bool armor=false){
  Try(owner,m=>{
   m.fieldOwner=owner;
   if(m.fieldMask!=mask||m.knownForms!=forms){m.ReadyReplies(mask,forms);m.LoadLane(mask);m.PrimeRecovery(mask);}
   m.knownForms=forms;m.fieldArmor=armor&&m.form==0;if(m.fieldArmor)m.ReadyIron();m.next=0;
   m.checkRoomAt=-1;
   if(m.fieldMask==mask)return;
   m.fieldMask=mask;
   if((mask&1)!=0){m.LoadSweep(armor);Warm(2,12,20);Prepare("Greatsword");Prepare("Berserker");}
   if((mask&128)!=0)Warm(7);
   for(int i=7;i<=11;i++)if((mask&(1<<i))!=0)PrepareAlly(i);
   if((mask&1792)!=0)Warm(14);if((mask&2048)!=0)Warm(15);
   if((mask&6)!=0)Warm(3);
   if((mask&8)!=0){Warm(18);Prepare("Greatsword");}
   if((mask&112)!=0)Warm(4);
   if((mask&896)!=0)Warm(5);
   if((mask&3200)!=0)Warm(6);
  });
 }
 void Stop(){
  ResetPetOffsets();
  RestoreEnemy();
  ClearLine(true);ClearStudy();
  if(GodotObject.IsInstanceValid(tree))tree.ProcessFrame-=Step;
  // Both parties can be reparented by the native death layer. Preserve
  // the link and the loaded brace cels through that signal pair.
  if((entered||pressure!=null)&&!broken){
   if(pressure!=null)HillTrace("witness leaving");
   Callable.From(AfterHillExit).CallDeferred();
  }else{
   ClearSweep();
   if(pressure!=null||ridge!=null)ReleaseHill();
   else if(form==5)DropPlates();
  }
  tree=null;
  if(priorBody!=null&&GodotObject.IsInstanceValid(body)){
   body.Texture=priorBody;body.Material=priorMaterial;body.Position=priorPos;body.Scale=priorScale;
   Noel.Dress(body,-1);
   priorBody=null;priorMaterial=null;
  }
 }
 void Fail(Exception ex){broken=true;Stop();body.SelfModulate=Colors.White;canvas.Visible=false;Warn(ex);}
 static void Try(Creature actor,Action<Motion> action){
  if(TestMode.IsOn||actor==null)return;
  try{
   if(actor.GetCreatureNode()?.Visuals?.Body is Sprite2D b&&actors.TryGetValue(b,out var m)&&!m.broken&&m.tree!=null){
    try{action(m);}catch(Exception ex){m.Fail(ex);}
   }
  }catch(Exception ex){Warn(ex);}
 }
 public static void Hero(Creature actor,int kind,Creature to,int key=-1,int hits=1)=>Try(actor,m=>{
  if(key==76&&m.form==0){m.fieldArmor=true;m.ReadyIron();}
  m.StoreStep(key);m.main.CardKey=key;
  if(m.form<3)m.Play(m.main,Clips.Heroes[3*m.form+kind],kind,to,hits,Duel.Find(key));
  if(key==32&&m.form<3&&actor.CombatState!=null){
   // Native M attacks consider all living opponents. Some cannot
   // be selected manually. This only aims the body. Never show a hit
   // until RunSword has the matching DamageResult.
   foreach(var enemy in actor.CombatState.Enemies){
    if(enemy.IsAlive&&enemy.GetCreatureNode() is NCreature target&&target.IsInsideTree()){
     var at=m.ShowHit(target);
     if(m.OnStage(at))m.main.Targets.Add(at);
    }
   }
   m.StageStroke(actor);
  }
 });
 public static void Enemy(Creature actor,int id,Creature to,int expected)=>Try(actor,m=>{
  if(m.form<3)return;
  if(m.form==5){FoldOpening(actor);m.CourtSwing(id);}
  m.Play(m.main,Clips.Bosses[m.form-3][id],id,to);
  m.ArmEnemy(id,expected);
  if(m.form==5&&m.threads>0&&id==3)CouncilClock(actor,4);
  m.main.Metal=expected>0&&to!=null&&to.Block>=expected;
 });

 // Each simultaneous transformation owns its own clock, including teams without Zodd.
 readonly Track[] reveals=[new(),new(),new(),new(),new()];
 bool revealing;
 void Reveal(int id){
  var t=reveals[id-7];
  Play(t,Clips.Ascended[id-7],id,null);
  t.Duration=RevealSpan;t.Tag=null;
  foreach(var lane in new[]{left,right,rear,chase}){
   if(lane.Id!=id||lane.Clip==null)continue;
   if(lane==chase&&vanguardCue is {Valid:true,complete:false})continue;
   t.Start=Math.Max(t.Start,lane.Start+lane.Duration);
  }
  revealing=true;
  next=0;
 }
 void RevealTick(Track t){
  if(t.Clip==null||clock<t.Start)return;
  if(t.Next==0){
   t.Next=1;knownForms|=1<<t.Id;
   PlayWave(ApostleTag(t.Id,true,true),0,-15);
   RevealSound(t.Id);
  }
  Expire(t);

 }
 public static void Ally(Creature owner,int id,Creature to=null,int hits=1,bool beast=false,bool changing=false,bool sworn=false,bool noUpgrade=false)=>Try(owner,m=>{
  if(id is >=7 and <=11)PrepareAlly(id);
  if(changing&&id is >=7 and <=11){m.Reveal(id);return;}
  if(id is >=3 and <=6 or >=8 and <=11)to=null;
  var channel=id is 0 or 7 or 12?m.chase:m.SupportTrack(id);
  m.Play(channel,beast?Clips.Ascended[id-7]:Clips.Allies[id],id,to,hits);
  if(id==7&&beast)m.ZoddTargets(owner);
  if(id==10)channel.Milled=0;
  channel.Sworn=sworn;channel.NoUpgrade=noUpgrade;
  if(id is >=1 and <=6){channel.Start=m.clock;m.next=0;m.BandSound(id,sworn);}
  if(id is >=7 and <=11){
   var reveal=m.reveals[id-7];
   if(reveal.Clip!=null){
    channel.Start=Math.Max(m.clock,reveal.Start+reveal.Duration);
    channel.FromReveal=true;
   }
   channel.Tag=ApostleTag(id,beast,false);
  }
 });
 public static void Hurt(Creature actor,DamageResult r)=>Try(actor,m=>{
  m.blocked=r.WasFullyBlocked;m.hurt=m.clock;
  if(r.WasTargetKilled&&actor.IsDead)m.dead=m.clock;
 });
 void Play(Track tr,Clip clip,int id,Creature to,int hits=1,Duel style=null){
  if(dead>=0)return;
  if(tr==chase&&id is 0 or 12)BeginGutsChase();
  tr.Style=style;
  tr.FromReveal=false;tr.Clip=clip;tr.Id=id;tr.Hits=Math.Clamp(hits,1,5);
  tr.Duration=(style?.Seconds??(tr==chase&&id==12?LionRig.Duration:clip.Seconds))+(tr.Hits-1)*.115f;
  if(tr==left||tr==right||tr==rear)tr.Duration=SupportSeconds(tr.Duration,false);
  tr.Start=clock;
  if(tr==main&&form<3){PrepareSword(style);ChainSword(style);}
  tr.Targets.Clear();tr.HasAim=false;tr.Metal=to!=null&&to.Block>0;tr.Next=0;
  tr.Tag=tr==chase?id==7?"Zodd":id==12?"Berserker":"Greatsword":
   tr==main&&form<3&&id==0?form==0?"Rapier":form==1?"Rift":"Falcon":null;
  if(to!=null&&to.GetCreatureNode() is NCreature node&&node.IsInsideTree()){
   tr.Aim=ShowHit(node);
   tr.HasAim=OnStage(tr.Aim);
  }
  canvas.QueueRedraw();
 }
 float U(Track t)=>BladeClock(t,(float)((clock-t.Start)/t.Duration));
 void Expire(Track t){if(t.Clip!=null&&U(t)>=1)t.Clip=null;}
 double next;
 void Step(){
  try{
   RespectScreens();
   if(!canvas.CanProcess())return;
   // A combat pause can leave the tree and UI running. Both witnesses
   // of the hill use its clock, including the sword array and the tethers.
   if((form==5||AtCouncil)&&MegaCrit.Sts2.Core.Combat.CombatManager.Instance.IsPaused)return;
   double delta=canvas.GetProcessDeltaTime()*Rate;
   clock+=delta;PalmTick(delta);HillTick();StepLine();StepWind();StudyTick();
   if(clock<next)return;
   TalonTick();
   Sound(main);Sound(chase);Sound(left);Sound(right);Sound(rear);Expire(main);Expire(chase);Expire(left);Expire(right);Expire(rear);
   if(revealing){revealing=false;foreach(var t in reveals){RevealTick(t);revealing|=t.Clip!=null;}}
   bool moving=ReceivingAid||PowerMoving||StrokePlaying||EdgeReady||lineBusy||clock-threadChange<1.08||enemyMarks.Count>0||clock-lastSortie<.38||ReadBladeMoving||ClawMoving||OmenMoving||CrestMoving||MarchMoving||BondMoving||ChoiceMoving||EmberMoving||GuardMoving||SiegeMoving||RaidMoving||ChargeMoving||EchoMoving||OathMoving||WoundMoving||HeavyMoving||TalonMoving||Leaving||form==5||(AtCouncil&&pressure.OpeningTime<3)||UnderStone||PalmOnStage||WarpMoving||revealing||main.Clip!=null||chase.Clip!=null||left.Clip!=null||right.Clip!=null||rear.Clip!=null||clock-hurt<.43||dead>=0;
   if(!moving||!spacing.Fitted){
    try{CheckFieldRoom();}catch(Exception ex){checkRoomAt=clock+1;Warn(ex);}
   }
   next=clock+(moving?0:.09);
   canvas.QueueRedraw();
  }catch(Exception ex){Fail(ex);}
 }
 static float Pulse(float x)=>MathF.Sin(MathF.PI*Math.Clamp(x,0,1));
 static Vector2 V(float x,float y)=>new(x,y);
 static Color Alpha(Color c,float a)=>new(c,Math.Clamp(a,0,1));
 void Draw(int idx,Vector2 foot,float height,float alpha=1,bool shade=true,bool mirror=false){
  if(Frames.Retired(idx)){GD.PushWarning($"[WhiteHawk] Retired motion frame {idx}");return;}
  int hawk=HawkPose(idx);
  if(hawk>=0){DrawHawk(hawk,foot,height,alpha,shade,mirror);return;}
  if((idx is >=9 and <=17 or >=93 and <=98 or >=102 and <=107)&&DrawReborn(idx,foot,height,alpha,shade,mirror))return;
  if(stepping && StepActor(idx,foot,height,alpha,shade,mirror))return;
  idx=ArmorCel(idx);
  if(idx is >=144 and <162){DrawKnight(idx,foot,alpha,shade);return;}
  var rect=Frames.Regions[idx];
  float ratio=FigureScale(idx,height);
  var size=rect.Size*ratio;
  if(shade){
   if(stepping&&StepFrame(stepId,idx)){
    float y=BandHome(stepId).Y;
    GroundInk(V(foot.X,y),idx,height,alpha,mirror,Math.Max(0,y-foot.Y));
   }else GroundInk(foot,idx,height,alpha,mirror);
  }
  if(mirror)canvas.DrawSetTransform(V(foot.X*2,0),0,V(-1,1));
  canvas.DrawTextureRectRegion(Sheet(idx/9),new Rect2(foot-V(size.X*.5f,size.Y),size),rect,Alpha(Colors.White,alpha));
  Noel.Draw(canvas,idx,new Rect2(foot-V(size.X*.5f,size.Y),size),alpha);
  if(mirror)canvas.DrawSetTransform(Vector2.Zero);
 }
 void RestFigure(int idle,Vector2 origin,float opacity){
  if(!Silver){Draw(idle,origin,form<3?310:380,opacity);return;}
  if(!TalonLoaded)WarmTalon();
  GroundInk(origin,idle,310,opacity);
  float cycle=(float)clock*2.35f;
  canvas.DrawSetTransform(origin,.005f*MathF.Sin(cycle));
  try{TalonFigure(0,Vector2.Zero,opacity);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 void Paint(){
  try{
   if(broken)return;
   float time=(float)clock;
   float recoil=Pulse((float)(clock-hurt)/.21f);
   float fall=dead<0?0:Math.Clamp((float)(clock-dead)/.43f,0,1);
   var origin=V((form<3?-1:1)*recoil*(blocked?5:20),0);
   int idle=Clips.Idle[form][(int)(time*2.5f)%4];
   ReadBladePaint(false);ClawBackdrop();OmenPaint(false);EmberBackdrop();
   if(guardKey!=1||!GuardVisible)GuardBackdrop();
   StudyBackdrop();WaitingBand(fall);SortieFeet();
   if(guardKey==1&&GuardVisible)GuardBackdrop();
   if(dead<0)RaidBack();
   if(wounded!=null)DrawWounded(origin,fall);
   else if(form==5)Council(Vector2.Zero,1-fall);
   else if(ending)LastPose(origin,(float)(clock-dead));else if(dead>=0&&form<3)Draw(99+form*3+Math.Min(2,(int)(fall*3)),origin,310);
   else if(PalmReady)SlapReceiver(origin);
   else if((talonPlaying||talonBeat>0&&clock-talonEnd<.28)&&DrawTalonBody(origin)){}
   else if(DirectWind(origin)||SiegeBody(origin)||RaidBody(origin)||ChargeBody(origin)||OrderLeader(origin)||StudyBody(origin)||EmberBody(origin)||GuardBody(origin)||DrawTalonBody(origin)){}
   else if(main.Clip!=null&&dead<0)ActionPose(origin);
   else if(recoil>.24f&&form==4)Draw(blocked?154:155,origin,380);
   else if(recoil>.24f&&form<3)Draw(blocked?Clips.Heroes[form*3+1].Keys[1]:99+form*3,origin,310);
   else RestFigure(idle,origin,1-fall);
   if(dead<0){
    if(rear.Clip!=null)Support(rear,SupportOffset(rear,2),4);
    if(left.Clip!=null)Support(left,SupportOffset(left,0),10);
    if(right.Clip!=null)Support(right,SupportOffset(right,1),16);
    DrawReveals();PaintWind();DrawWarp();
   }
   if(chase.Clip!=null&&clock>=chase.Start)Follow();
   OmenPaint(true);ReadBladePaint(true);DrawSlap();TalonInk();HeavyOverlay();ChargePaint();RaidFront();SiegePaint();FieldDeflection();EchoInk();OathPaint();MusterPaint();OfferingPaint();ChoicePaint();BondPaint();MarchPaint();CrestPaint();
   if(form>=3)EnemyContacts();
   if(recoil>0)Burst(origin+V(0,-145),blocked?new Color("82dcff"):new Color("ffb994"),(float)(clock-hurt)/.21f,blocked?Clips.Ward:Clips.Strike);
  }catch(Exception ex){Fail(ex);}
 }
 void ActionPose(Vector2 p){
  if(form==4){KnightAction(p);return;}
  if(main.Style!=null){SwordPose(p,main.Style);return;}var c=main.Clip;float u=U(main);float k=Pulse(u);
  float dir=form<3?1:-1;
  float distance=main.HasAim?Math.Clamp(Math.Abs(main.Aim.X)-137,0,1900/StageZoom):100;
  bool dash=form<3?main.Id==0&&form!=1:c.Fx is Clips.Cut or Clips.Thrust;
  float shift=dash?distance*(1-MathF.Pow(1-Math.Clamp((u-.13f)/.33f,0,1),3))*Math.Clamp((1-u)/.25f,0,1):k*16;
  var foot=p+V(dir*shift,0);
  int idx=c.At(u);
  if(dash&&u>.24f&&u<.74f)Draw(idx,foot-V(dir*46,0),c.Height,.16f,false);
  Draw(idx,foot,c.Height);
  if(form==3)BeastAdvance(foot,u);
  if(form>=3)return;
  if(u<.25f||IsGuard(main.CardKey)||IsScene(main.CardKey))return;
  var center=foot+V(dir*65,-140);
  if(main.HasAim&&c.Fx is Clips.Cut or Clips.Thrust or Clips.Void)center=main.Aim;
  if(main.Id==0&&main.Hits>1){
   for(int i=0;i<main.Hits;i++){
    float age=(u-Contact(main,i,false))*main.Duration;
    if(age>=0&&age<.14f)Burst(center+V(0,i%2==0?-9:9),new Color(c.Ink),age/.14f,c.Fx);
   }
  }else Burst(center,new Color(c.Ink),(u-.25f)/.75f,c.Fx);
 }

 // Front boot tips in local atlas pixels. Keep the planted boot fixed as the hips drop.
 public static readonly int[] GuardToes=[168,335,380,370,477,420];
 public static float GuardShift(int idx){
  int i=idx-162;
  return 100f-(GuardToes[i]-Frames.Regions[idx].Size.X*.5f)*Clips.Allies[3].Height/502f-(i==0?94:i==1?28:0);
 }
 void Follow(){if(chase.Id==12){BerserkStrike();return;}
  if(chase.Id is 0 or 7){VanguardSignature();return;}
  var c=chase.Clip;float u=U(chase);
  float reach=chase.HasAim?Math.Clamp(chase.Aim.X-120,50,1900/StageZoom):220;
  float x=Mathf.Lerp(55,reach,1-MathF.Pow(1-Math.Min(1,u/.34f),3));
  var foot=V(x,12);
  float a=Math.Min(1,Math.Min(u*14,(1-u)*9));
  bool transformed=c==Clips.Ascended[0];
  int frame=transformed?c.At(u):Clips.Chase(chase.Id,chase.Hits,u);
  Draw(frame,foot-V(32,0),c.Height,a*.19f,false,transformed);
  Draw(frame,foot,c.Height,a,true,transformed);
  for(int i=0;i<chase.Hits;i++){
   float t=(u-.17f)*chase.Hits/.72f-i;
   if(t>=.24f&&t<=1.34f)Burst(chase.HasAim?chase.Aim:foot+V(130,-132),new Color(c.Ink),(t-.24f)/1.1f,Clips.Cut,i%2==0?1:-1);
  }
 }
}
