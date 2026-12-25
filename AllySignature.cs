using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
namespace WhiteHawk;
public sealed partial class Motion {
 // The animation clock belongs to the actor. A nested follow-up supersedes this
 // lease, so late damage callbacks cannot make a different actor strike.
 // A vanguard/captain receives a single, real wound record per armed beat.
 // An interrupted order simply relinquishes this listener. No predicted spark.
 internal sealed class BandReceipt:IDisposable {
  readonly Motion m;
  Creature dealer,target;
  readonly int id;
  readonly Track lane;
  readonly double launch;
  CombatHistory history;
  internal int pending=-1,hit=-1,shown=-1;
  internal double when;
  internal ClawSurface surface;
  internal bool wound,finished;
  internal bool Matches(double start)=>start==launch;
  internal bool Current=>lane.Clip!=null&&lane.Id==id&&lane.Start==launch&&m.tree!=null&&!m.broken&&m.dead<0&&!m.ending;
  internal BandReceipt(Motion motion,Creature owner,int member,Creature victim){
   m=motion;dealer=owner;target=victim;id=member;lane=id==0?m.chase:m.SupportTrack(id);
   launch=lane.Start;
   try{
    history=CombatManager.Instance?.History;
    if(history!=null)history.Changed+=Changed;
   }catch(Exception ex){Warn(ex);}
  }
  internal void Arm(int beat=0){
   pending=beat;
   Trace("before");
  }
  internal void Painted(float error,int pose){
   if(shown==hit||hit<0)return;
   shown=hit;Trace("painted",error,pose);
  }
  void Trace(string phase,float error=0,int pose=-1){
   if(clawTrace)GD.Print($"[WhiteHawk/band] {phase} member={id} hit={(phase=="before"?pending:hit)+1} surface={surface} error={error:F3} pose={pose} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()}");
  }
  void Changed(){
   try{
    if(pending<0||!Current||history?.Entries.LastOrDefault() is not DamageReceivedEntry e||
       !ReferenceEquals(e.Dealer,dealer)||!ReferenceEquals(e.Result?.Receiver,target))return;
    hit=pending;pending=-1;when=m.clock;
    wound=e.Result.UnblockedDamage>0;
    surface=ClawResult(e.Result.BlockedDamage,e.Result.UnblockedDamage,e.Result.WasBlockBroken);
    if(m.Point(target,out var p))lane.Aim=p;
    lane.Metal=surface is ClawSurface.Guard or ClawSurface.Break;
    Trace("resolved");
    if(id==0&&surface!=ClawSurface.Miss&&m.vanguardCue?.receipt==this)m.vanguardCue.BladeTone();
    if(id==1&&m.captainBeat==this&&surface!=ClawSurface.Miss)
     m.PlayWave(lane.Metal?"Rapier_Plate_1":"Rapier_Body_1",.12f,-12);
    m.next=0;m.canvas.QueueRedraw();
   }catch(Exception ex){Warn(ex);}
  }
  public void Dispose(){
   if(finished)return;
   finished=true;
   if(history!=null)history.Changed-=Changed;
   history=null;
   dealer=target=null;
   if(hit<0)when=m.clock;
  }
 }
 VanguardCue vanguardCue;
 const float GutsWindup=.35f;
 public static float BandWindup(int id)=>id switch{0=>GutsWindup,12=>ArmorWindup,7=>.225f,_=>.10f};
 public static float BandBeatGap(int id,int beat)=>id switch{
  0=>beat==1?.201f:.172f,12=>beat==1?.192f:.165f,7=>beat==1?.18f:.154f,_=>0
 };
 internal sealed class VanguardCue:IDisposable {
  readonly Motion m;
  readonly string sound;
  readonly double launch;
  internal readonly float speed;
  internal int count;
  internal double firstHit,last;
  internal readonly double[] cuts;
  internal bool complete,dragonSword,tombStrike;
  internal readonly BandReceipt receipt;
  internal VanguardCue(Motion motion,Creature owner,Creature victim){
   m=motion;
   var t=m.chase;launch=t.Start;sound=t.Tag;
   speed=m.BandTempo;
   if(t.Id is 0 or 12)cuts=new double[t.Hits];
   if(t.Id==0&&victim!=null&&t.HasAim)receipt=new BandReceipt(m,owner,t.Id,victim);
   t.Tag=null;
   t.Duration=4; // bounded while waiting for game effects, released by Dispose
   m.vanguardCue=this;m.next=0;
   m.HeelTone(t.Id,t.Clip==Clips.Ascended[0]);
  }
  internal bool Valid=>m.vanguardCue==this&&m.chase.Tag==null&&m.chase.Start==launch&&m.chase.Clip!=null&&m.tree!=null&&!m.broken;
  double airAt=-1;
  internal void Air(){
   if(airAt<0||complete||!Valid||m.dead>=0||m.ending)return;
   double left=airAt-m.clock;
   if(left>.125)return;
   airAt=-1;
   if(left>.015)m.Foley(count%2==0?2:0,count==0?-16:-19);
  }
  internal async Task Hit(){
   if(!Valid)return;
   float interval=count==0?BandWindup(m.chase.Id):BandBeatGap(m.chase.Id,count);
   float rest=interval/speed-(float)(m.clock-(count==0?launch:last));
   if(rest>0){
    if(m.chase.Id is 0 or 12)airAt=m.clock+rest;
    try{await BeatWait(rest);}finally{airAt=-1;}
   }
   if(!Valid)return;
   last=m.clock;
   if(count==0)firstHit=last;
   if(cuts!=null&&count<cuts.Length)cuts[count]=last;
   count++;
   if(count==1&&tombStrike)m.TombStamp(TombBranch(true,false,true));
   if(count==1&&dragonSword)m.StampCrest(52);
   if(receipt!=null)receipt.Arm(count-1);
   else BladeTone();
   m.next=0;
  }
  internal void BladeTone(){
   int variant=count>=m.chase.Hits?3:(count-1)%2+1;
   if(m.chase.Id==0&&sound=="Greatsword")m.GutsContact(count-1,m.chase.Metal,count>=m.chase.Hits);
   else if(m.chase.Id==12)m.ArmorHitSound(count-1,m.chase.Metal);
   else if(sound!=null&&!muted)m.PlayWave(sound.StartsWith("Apostle")?sound:sound+(m.chase.Metal?"_Plate_":"_Body_")+variant,.12f,sound.StartsWith("Apostle")?-13:-10);
   m.next=0;
  }
  public void Dispose(){
   receipt?.Dispose();
   if(!Valid||complete)return;
   complete=true;
   if(count==0){m.chase.Clip=null;m.vanguardCue=null;return;}
   m.chase.Duration=(float)(Math.Max(m.clock,last+(cuts==null?.14:.222)/speed)-launch)+ReturnSpan/speed;
  }
 }
 internal static VanguardCue VanguardBeats(Creature owner,int id,Creature victim=null){
  if(id is not (0 or 7 or 12)||owner?.Player?.RunState?.Players.Count!=1)return null;
  VanguardCue cue=null;
  Try(owner,m=>{
   // The first windup includes any remaining transformation time.
   if(m.chase.Id==id&&m.chase.Clip!=null&&m.chase.Tag!=null)
    cue=new VanguardCue(m,owner,victim);
  });
  return cue;
 }
 void ZoddTargets(Creature owner){
  if(owner.CombatState==null)return;
  foreach(var foe in owner.CombatState.HittableEnemies){
   if(foe.GetCreatureNode() is not NCreature node||!node.IsInsideTree())continue;
   var p=ShowHit(node);
   if(OnStage(p))chase.Targets.Add(p);
  }
 }
 // Measure each swing from actual contact. Each pose below belongs to the
 // original fighter's sheet; the two halves of a combo have different silhouettes.
 public static int VanguardPose(int id,bool beast,int index,float age,bool last){
  bool back=(index&1)!=0;
  if(beast)return age switch{<-.06f=>65,<0=>64,<.07f=>back?65:64,<.14f=>68,_=>last?66:67};
  if(id==7)return age switch{<-.07f=>60,<0=>back?61:45,<.054f=>back?47:46,<.12f=>back?62:47,_=>last?62:back?45:61};
  return age switch{<-.206f=>18,<-.116f=>19,<-.029f=>20,<0=>21,
   <.046f=>back?25:22,<.101f=>back?21:23,_=>last?26:back?20:24};
 }
 void VanguardSignature(){
  var tr=chase;var c=tr.Clip;
  bool beast=c==Clips.Ascended[0],zodd=tr.Id==7;
  float elapsed=(float)(clock-tr.Start);
  if(elapsed<0)return;
  float age,entry;int index;
  var cue=vanguardCue;
  bool sync=cue!=null&&cue.Valid;
  float tempo=sync?cue.speed:BandTempo;
  if(sync){
   float lead=BandWindup(tr.Id);
   index=Math.Max(0,cue.count-1);
   age=cue.count>0?(float)(clock-cue.last)*tempo:Math.Min(-.001f,elapsed*tempo-lead);
   entry=cue.count>0?1:Math.Min(.999f,elapsed*tempo/lead);
  }else{
   float first=Contact(tr,0,true)*tr.Duration;
   float spacing=.72f*tr.Duration/tr.Hits;
   index=Math.Clamp((int)MathF.Floor((elapsed-first)/spacing),0,tr.Hits-1);
   age=elapsed-first-index*spacing;entry=Math.Clamp(elapsed/first,0,1);
  }
  bool last=index>=tr.Hits-1||(sync&&cue.complete);
  float opacity=1;
  // Leave room for the final contact on short unsynchronised tracks.
  float returnTime=sync?ReturnSpan/tempo:Math.Min(ReturnSpan/tempo,
   .83f*tr.Duration*(1-Contact(tr,tr.Hits-1,true)));
  float retreat=!sync||cue.complete?Ease((elapsed-tr.Duration)/Math.Max(.001f,returnTime)+1):0;
  var aim=tr.HasAim?tr.Aim:V(480,-154);
  var ink=new Color(c.Ink);
  if(!zodd){
   var receipt=sync?cue.receipt:null;
   if(receipt!=null){
    // Stay loaded until the actual result arrives. A rejected attack has no cut.
    if(receipt.hit<0)age=Math.Min(-.001f,age);
    else{
     index=receipt.hit;
     age=(float)(clock-receipt.when)*tempo;
    }
   }
   GutsCut(aim,index,age,entry,last,retreat,tr.Metal,ink,receipt);
   return;
  }
  float landing=aim.X-(beast?159f*518/365:190f*407/352);
  float floor=Math.Clamp(aim.Y+(beast?170:155),-95,12);
  float slide=(index%2==0?1:-1)*VanguardCarry(7,age,tr.Metal);
  var start=BandHome(7);
  var foot=VanguardFoot(7,beast,start,BandHome(7),V(landing,floor),entry,retreat)+V(slide*(1-retreat),0);
  foot+=BeastRecoil(beast,index,age,last,tr.Metal)*(1-retreat);
  float lean=BeastTilt(beast,index,age,last,tr.Metal)*(1-retreat);
  float landingAge=sync&&cue.count>0?(float)(clock-cue.firstHit)*tempo:index==0?age:1;
  HeelInk(V(landing,floor),7,beast,entry,landingAge,retreat,tr.Metal);
  int frame=VanguardStepPose(7,beast,index,age,entry,retreat,last);
  float height=VanguardStepHeight(7,beast,tr.FromReveal?1:entry,retreat);
  if(entry>.12f&&entry<1){
   float trail=opacity*Pulse((entry-.12f)/.88f);
   var tail=foot-V(38+45*entry,0);
   Draw(frame,tail,height,trail*.2f,false,beast);
   for(int j=0;j<4;j++){
    var wind=foot-V(52,60+j*35);
    canvas.DrawLine(wind-V(48+j*25,0),wind,Alpha(ink,.42f*trail),1+j%2,true);
   }
  }
  VanguardBody(7,beast,frame,foot,height,entry,retreat,opacity,tr.FromReveal,lean);
  if(!beast)VanguardEdge(frame,foot,height,entry,age,retreat,tr.Metal?ArmorSteel:ink,opacity,lean);
  if(age<0||age>=.16f)return;
  float t=age/.16f;
  if(beast&&tr.Targets.Count>0){
   foreach(var point in tr.Targets){
    // One shock front for every enemy in the same damage command.
    var origin=foot+V(135,-156)*(height/365);
    var span=point-origin;
    var n=span.Normalized().Orthogonal()*(1-t);
    if(span.Length()>24)for(int k=-1;k<=1;k++){
     var q=origin.Lerp(point,.83f*t)+n*(k*21);
     canvas.DrawLine(q,point+n*(k*14),Alpha(ink,(1-t)*opacity),4,true);
    }
    Rake(point,t,index,ink,opacity);
   }
  }else if(beast)Rake(aim,t,index,ink,opacity);
  else{
   float sign=index%2==0?1:-1;
   if(frame is 46 or 47){
    var blade=foot+((frame==46?V(207,-251):V(169.5f,-25))*(height/352)).Rotated(lean);
    canvas.DrawLine(blade,aim,Alpha(ink,(1-t)*opacity),5,true);
   }
   SignatureArc(aim,sign*.58f,157,24,63*sign,t,ink,opacity);
   SignatureArc(aim+V(-13,25),sign*.58f,119,5,44*sign,t,ink,opacity*.76f);
   IronSparks(aim,t,ink,opacity,tr.Metal?13:8);
  }
 }
 // The borrowed blade and Hundred-Man Slayer keep their own two-step run.
 public static float GutsAdvance(float entry)=>.82f*Ease(entry/.49f)+.18f*Ease((entry-.86f)/.14f);
 // The atlas changes weapons between frame 22 (down) and 25 (raised).
 // Both directions pass through 22 on ordinary targets. Frame 25 is now
 // the end of the lift, never a hit on an enemy at knee height.
 public static int GutsContactPose(float y)=>y< -282?21:22;
 static Vector2 GreatAnchor(int frame,bool point){
  var region=Frames.Regions[frame];
  var p=frame switch{
   21=>point?V(394,5):V(294,114),
   22=>point?V(403,190):V(240,109),
   23=>point?V(380,262):V(203,167),
   _=>point?V(369,5):V(261,80)
  };
  return (p-V(region.Size.X*.5f,region.Size.Y))*(339f/370);
 }
 static float GreatPitch(float y,int index)=>GutsContactPose(y)==21?
  Math.Clamp((y+305)/175,-.08f,.12f):GreatswordLean(1,0,index,false,false);
 static float GreatFraction(float y)=>GutsContactPose(y)==21?.74f:.89f;
 static float GreatTurn(float y,int index)=>BladeTurn(y,index,false);
 public static float PursuitTurn(float y,int index)=>BladeTurn(y,index,true);
 static float BladeTurn(float y,int index,bool chaseOnly){
  if(GutsContactPose(y)!=22)return 0;
  float tilt=GreatPitch(y,index);
  float level=-130*MathF.Sin(Math.Max(0,tilt));
  // The full-height knight has a raised hit centre. On the pursuit rig
  // keep the lower boot on the floor and meet that centre from the grip.
  // Support measured from cel 22 at +/-.038 radians and scale 339/370.
  float sole=chaseOnly
   ?Mathf.Lerp(level,(index&1)==0?-1.3f:2.45f,Ease((-216-y)/22))
   :Math.Min(level,Math.Clamp(y+216,-76,0));
  var wrist=GreatAnchor(22,false);
  var reach=(GreatAnchor(22,true)-wrist)*GreatFraction(y);
  float dy=y-sole-wrist.Rotated(tilt).Y;
  return MathF.Asin(Math.Clamp(dy/reach.Length(),-.98f,.98f))-reach.Angle()-tilt;
 }
 public static Vector2 GutsContactEdge(float y,int index,float along)=>BladeEdge(y,index,along,GreatTurn(y,index));
 public static Vector2 PursuitEdge(float y,int index,float along)=>BladeEdge(y,index,along,PursuitTurn(y,index));
 static Vector2 BladeEdge(float y,int index,float along,float turn){
  int pose=GutsContactPose(y);
  var wrist=GreatAnchor(pose,false);
  var blade=GreatAnchor(pose,true)-wrist;
  return (wrist+blade.Rotated(turn)*along).Rotated(GreatPitch(y,index));
 }
 public static Vector2 GutsPlant(Vector2 aim,int index)=>aim-GutsContactEdge(aim.Y,index,GreatFraction(aim.Y));
 public static Vector2 PursuitPlant(Vector2 aim,int index)=>aim-PursuitEdge(aim.Y,index,GreatFraction(aim.Y));
 // Draw a single original sword, using the gauntlet on 22 as the hinge.
 // The three seams are in empty space between the blade and leading knee.
 void GutsGrip(Vector2 foot,float tilt,float turn){
  const float scale=339f/370;
  var source=Sheet(2);
  void Region(int x,int y,int x2,int y2,Vector2 pivot){
   var rect=new Rect2(x,y,x2-x,y2-y);
   canvas.DrawTextureRectRegion(source,new Rect2((rect.Position-pivot)*scale,rect.Size*scale),rect,Colors.White);
  }
  var sole=V(629,797);
  var grip=V(666,611);
  GroundInk(V(foot.X,0),22,339,1,false,Math.Max(0,-foot.Y));
  try{
   canvas.DrawSetTransform(foot,tilt);
   Region(426,502,832,596,sole);
   Region(426,596,675,609,sole);
   Region(426,609,662,638,sole);
   Region(426,638,672,655,sole);
   Region(426,655,702,696,sole);
   Region(426,696,832,797,sole);
   Noel.Draw(canvas,22,new Rect2((V(426,502)-sole)*scale,V(406,295)*scale));
   canvas.DrawSetTransform(foot+GreatAnchor(22,false).Rotated(tilt),tilt+turn);
   Region(659,596,832,638,grip);
   Region(680,638,832,653,grip);
   Region(701,653,832,696,grip);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 Vector2 greatWrist,greatTip,greatLastWrist,greatLastTip,greatFrom,greatFromWrist;
 double greatSample=-20;
 void GreatPressure(BandReceipt impact,Vector2 at,int index,float age){
  if(age<0||age>.152f||impact==null||impact.surface==ClawSurface.Miss)return;
  var axis=(greatTip-greatWrist).Normalized();
  bool split=impact.surface==ClawSurface.Break;
  if(clawBare)return;
  if(split||impact.surface==ClawSurface.Guard&&!DrawDeflection(at,axis,age))ClawParry(at,axis,age,split);
  if(clawBrush==null)return;
  float weight=1-Ease(age/(impact.wound?.144f:.075f));
  if(weight<.01f)return;
  var steel=impact.wound?gilt:ArmorSteel;
  var tangent=(greatTip-greatFrom).Normalized();
  // Preserve the squared shoulder of a broad blade. The dark plane carries
  // momentum. A short edge brightens only on the side entering the target.
  if(greatFrom.DistanceSquaredTo(greatTip)>100){
   float travel=weight*(impact.wound?.75f:.27f);
   var back=greatTip.Lerp(greatFrom,travel);
   var heel=greatWrist.Lerp(greatFromWrist,travel);
   var face=greatWrist.Lerp(greatTip,.16f);
   var tail=heel.Lerp(back,.33f);
   ClawQuad(face,greatTip,back,tail,Alpha(clawBlack,.86f*weight),Alpha(midnight,.35f*weight),.45f,.80f);
   ClawBrush(back,greatTip,23*weight,Alpha(midnight,.94f*weight));
   ClawBrush(back,greatTip,10*weight,Alpha(steel,.97f*weight));
   if(impact.wound)ClawBrush(at-tangent*37,at+tangent*20,8*weight,Alpha(foilIvory,weight));
  }
  var side=axis.Orthogonal();
  if(side.Dot(tangent)<0)side=-side;
  ClawBrush(greatWrist.Lerp(greatTip,.12f)+side*11,greatTip,9*weight,Alpha(steel,.93f*weight));
  ClawBrush(greatWrist.Lerp(greatTip,.25f)+side*9,greatTip,4*weight,Alpha(foilIvory,weight));
 }
 void GutsCut(Vector2 aim,int index,float age,float entry,bool last,float back,bool metal,Color ink,BandReceipt impact){
  var home=GutsHome();
  bool first=impact!=null&&impact.hit>=0&&impact.hit!=impact.shown;
  bool live=impact!=null&&impact.hit>=0&&impact.surface!=ClawSurface.Miss;
  if(first)age=0;
  float t=GreatswordTime(age,metal);
  bool touching=age>=0&&t<.046f&&back<.1f;
  int contact=GutsContactPose(aim.Y);
  bool up=(index&1)!=0;
  var plant=PursuitPlant(aim,index);
  var foot=VanguardFoot(0,false,StartOfChase(home),home,plant,entry,back);
  float h=VanguardStepHeight(0,false,entry,back);
  float lean=GreatswordLean(entry,age,index,metal,last)*(1-back);
  int frame=VanguardStepPose(0,false,index,t,entry,back,last);
  bool stopped=impact?.surface==ClawSurface.Guard||impact==null&&metal;
  bool hinge=contact==22&&age>=0&&t<.097f&&back<.1f;
  float turn=PursuitTurn(aim.Y,index);
  if(hinge||touching){
   frame=contact;foot=plant;
   if(touching)lean=GreatPitch(aim.Y,index);
   if(hinge){
    // The first displayed edge is exact even if reception came mid-frame.
    float sweep=PursuitRelease(t,stopped,up);
    turn+=sweep*(up?.52f:Math.Clamp(.14f-turn,.24f,1.05f));
    foot.Y=Mathf.Lerp(foot.Y,home.Y,Ease((t-.032f)/.096f));
   }
  }else if(age>=0){
   if(stopped&&back<.19f)frame=19;
   foot.Y=Mathf.Lerp(foot.Y,home.Y,Ease((t-.032f)/.096f));
  }
  if(age>=0&&impact!=null&&!live)foot.X-=40*(1-back);
  int recovery=PursuitReturn(aim.Y,live,last,up,stopped,t,back);
  int load=LoadedStep(entry,age,index);
  var loadFoot=foot;
  if(contact==22&&live&&last&&!up)lean=LowFinishTilt(frame,lean);
  if(!touching&&(recovery<0||recoveryStrip==null||recoveryGuard==null))foot.X+=PursuitBrace(frame,entry,back);
  RememberGuts(foot);
  if(index==0&&!clawBare)HeelInk(foot,0,false,entry,age,back,metal);
  if(hinge)GutsGrip(foot,lean,turn);
  else if(!DrawLoad(load,loadFoot,h)&&!DrawRecovery(recovery,foot,h,back))VanguardBody(0,false,frame,foot,h,entry,back,1,false,lean);
  if(first){
   useDeflection=live&&impact.surface==ClawSurface.Guard&&deflectSheet!=null;
   greatWrist=foot+PursuitEdge(aim.Y,index,0);
   greatTip=foot+PursuitEdge(aim.Y,index,1);
   bool recent=greatSample>=chase.Start&&clock-greatSample<.095;
   greatFrom=recent?greatLastTip:greatTip;
   greatFromWrist=recent?greatLastWrist:greatWrist;
   impact.Painted(greatWrist.Lerp(greatTip,GreatFraction(aim.Y)).DistanceTo(aim),frame);
  }
  if(frame is 21 or 22 or 23 or 25){
   var wrist=GreatAnchor(frame,false);
   greatLastWrist=foot+wrist.Rotated(lean);
   greatLastTip=greatLastWrist+(GreatAnchor(frame,true)-wrist).Rotated(lean+(hinge?turn:0));
   greatSample=clock;
  }
  if(live)GreatPressure(impact,aim,index,age);
 }
 // Shared heavy windup callers still use this planted boot cue.
 void SwordWeight(Vector2 foot,float height,float strength,Color color){
  if(clawBare||strength<=0)return;
  var contact=foot+V(91*height/315,0);
  ClawBrush(contact-V(93*strength,0),contact+V(8,0),6*strength,Alpha(color,.66f*strength));
 }
 void Rake(Vector2 target,float u,int index,Color ink,float opacity){
  int sign=index%2==0?1:-1;
  for(int j=-1;j<=1;j++){
   var p=target+V(j*23,-j*12*sign);
   SignatureArc(p,sign*1.08f,j==0?146:107,12,30,u,ink,opacity);
  }
  IronSparks(target,u,ink,opacity,6);
 }
}
