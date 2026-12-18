namespace WhiteHawk;
public sealed partial class Motion {
 // The animation clock belongs to the actor. A nested follow-up supersedes this
 // lease, so late damage callbacks cannot make a different actor strike.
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
  internal VanguardCue(Motion motion){
   m=motion;
   var t=m.chase;launch=t.Start;sound=t.Tag;
   speed=m.BandTempo;
   if(t.Id is 0 or 12)cuts=new double[t.Hits];
   t.Tag=null;
   t.Duration=4; // bounded while waiting for game effects, released by Dispose
   m.vanguardCue=this;m.next=0;
   m.HeelTone(t.Id,t.Clip==Clips.Ascended[0]);
  }
  internal bool Valid=>m.vanguardCue==this&&m.chase.Tag==null&&m.chase.Start==launch&&m.chase.Clip!=null&&m.tree!=null&&!m.broken;
  internal async Task Hit(){
   if(!Valid)return;
   float interval=count==0?BandWindup(m.chase.Id):BandBeatGap(m.chase.Id,count);
   float rest=interval/speed-(float)(m.clock-(count==0?launch:last));
   if(rest>0)await BeatWait(rest);
   if(!Valid)return;
   last=m.clock;
   if(count==0)firstHit=last;
   if(cuts!=null&&count<cuts.Length)cuts[count]=last;
   count++;
   if(count==1&&tombStrike)m.TombStamp(TombBranch(true,false,true));
   if(count==1&&dragonSword)m.StampCrest(52);
   int variant=count>=m.chase.Hits?3:(count-1)%2+1;
   if(m.chase.Id==12)m.ArmorHitSound(count-1,m.chase.Metal);
   else if(sound!=null&&!muted)m.PlayWave(sound.StartsWith("Apostle")?sound:sound+(m.chase.Metal?"_Plate_":"_Body_")+variant,.12f,sound.StartsWith("Apostle")?-13:-10);
   m.next=0;
  }
  public void Dispose(){
   if(!Valid||complete)return;
   complete=true;
   if(count==0){m.chase.Clip=null;m.vanguardCue=null;return;}
   m.chase.Duration=(float)(Math.Max(m.clock,last+(cuts==null?.14:.222)/speed)-launch)+ReturnSpan/speed;
  }
 }
 internal static VanguardCue VanguardBeats(Creature owner,int id){
  if(id is not (0 or 7 or 12)||owner?.Player?.RunState?.Players.Count!=1)return null;
  VanguardCue cue=null;
  Try(owner,m=>{
   // The first windup includes any remaining transformation time.
   if(m.chase.Id==id&&m.chase.Clip!=null&&m.chase.Tag!=null)
    cue=new VanguardCue(m);
  });
  return cue;
 }
 void ZoddTargets(Creature owner){
  if(owner.CombatState==null)return;
  foreach(var foe in owner.CombatState.HittableEnemies){
   if(foe.GetCreatureNode() is not NCreature node||!node.IsInsideTree())continue;
   var p=canvas.ToLocal(node.VfxSpawnPosition);
   if(p.IsFinite()&&p.Length()<2600)chase.Targets.Add(p);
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
   GutsCut(aim,index,age,entry,last,retreat,tr.Metal,ink);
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
 // The front boot stops before the shoulders turn. A 29 ms transition carries
 // the weapon through the high diagonal into the real damage callback.
 public static float GutsAdvance(float entry)=>.82f*Ease(entry/.49f)+.18f*Ease((entry-.86f)/.14f);
 void GutsCut(Vector2 aim,int index,float age,float entry,bool last,float back,bool metal,Color ink){
  var home=GutsHome();
  var plant=V(aim.X-159f*339/315,Math.Clamp(aim.Y+132f*339/315,-88,11));
  float sign=(index&1)==0?1:-1;
  var foot=VanguardFoot(0,false,home,home,plant,entry,back)+V(sign*VanguardCarry(0,age,metal)*(1-back),0);
  float h=VanguardStepHeight(0,false,entry,back);
  float lean=GreatswordLean(entry,age,index,metal,last)*(1-back);
  if(index==0)HeelInk(foot,0,false,entry,age,back,metal);
  int frame=VanguardStepPose(0,false,index,GreatswordTime(age,metal),entry,back,last);
  float flash=age<0?Pulse((entry-.46f)/.54f):0;
  if(flash>.01f)SwordWeight(foot,h,flash,ink);
  if(age>=-.029f&&age<.043f&&entry>.8f)Draw(frame,foot-V(37,0),h,.19f,false);
  VanguardBody(0,false,frame,foot,h,entry,back,1,false,lean);
  VanguardEdge(frame,foot,h,entry,age,back,metal?ArmorSteel:ink,1,lean);
  if(age<0||age>=.176f)return;
  float t=age/.176f;
  var edge=metal?ArmorSteel:ink;
  SignatureArc(aim,sign*.92f,214,last?38:29,-31*sign,t,edge,1);
  SignatureArc(aim+V(19,-17*sign),sign*.92f,178,4,-20*sign,t,Colors.White,.61f);
  SteelFragments(aim,Vector2.Right.Rotated(sign*.92f),t,edge,index,1);
 }
 void SwordWeight(Vector2 foot,float height,float strength,Color color){
  var shoulder=foot+V(12,-192)*(height/315);
  for(int i=0;i<5;i++){
   var dir=Vector2.Right.Rotated(-2.85f+i*.36f);
   var tip=shoulder+dir*(145-42*strength);
   var tail=tip+dir*(19+i%3*24);
   canvas.DrawLine(tail,tip,Alpha(i==3?Colors.White:color,strength*.88f),i%2+1,true);
  }
  var contact=foot+V(91,0);
  canvas.DrawLine(contact-V(104*strength,0),contact+V(19,0),Alpha(color,.68f*strength),2,true);
 }
 void Rake(Vector2 target,float u,int index,Color ink,float opacity){
  int sign=index%2==0?1:-1;
  for(int j=-1;j<=1;j++){
   var p=target+V(j*23,-j*12*sign);
   SignatureArc(p,sign*1.08f,j==0?146:107,12,30,u,ink,opacity);
  }
  IronSparks(target,u,ink,opacity,6);
 }
 // A tapered blade ribbon. Two boundaries have identical longitudinal samples,
 // keeping the outline simple even on a deep hook.
 void SignatureArc(Vector2 p,float angle,float length,float width,float bend,float u,Color ink,float opacity){
  if(u<0||u>=1)return;
  var d=Vector2.Right.Rotated(angle);var n=d.Orthogonal();
  float a=opacity*(1-Ease(u));
  if(a<.004f)return;
  float from=-1+1.18f*Ease(u),to=.37f+.63f*Ease(u/.29f);
  var pts=new Vector2[24];
  for(int k=0;k<3;k++){
   float size=(k==0?1.25f:k==1?1:.36f)*width*(1-.82f*u);
   for(int j=0;j<12;j++){
    float f=j/11f,s=from+(to-from)*f;
    var center=p+d*(s*length)+n*(bend*s*s);
    var edge=n*(size*(.019f+Pulse(f)));
    pts[j]=center-edge;pts[23-j]=center+edge;
   }
   canvas.DrawColoredPolygon(pts,Alpha(k==0?new Color("280f1a"):k==1?ink:Colors.White,k==0?a*.84f:a));
  }
 }
 void IronSparks(Vector2 p,float u,Color ink,float opacity,int count){
  if(u<0||u>=1)return;
  for(int j=0;j<count;j++){
   var v=Vector2.Right.Rotated(j*2.4f+.17f);
   var tip=p+v*(16+(60+j%4*22)*Ease(u))+V(0,41*u*u);
   canvas.DrawLine(tip-v*(1+(1-u)*(12+4*(j%4))),tip,Alpha(j%3==0?Colors.White:ink,(1-u)*opacity),j%3+1,true);
  }
 }
}

