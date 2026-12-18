using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 // Each sequence lists pickup, aim, load, approach, impact, follow-through and recover.
 static readonly Dictionary<int,int[]> phrases=new(){
  [0]=[9,10,1,3,4,11,12], [3]=[10,1,2,3,7,8,11],
  [11]=[11,2,6,2,5,8,12], [28]=[10,13,14,7,5,8,6],
  [29]=[10,14,15,13,7,11,10], [30]=[0,2,8,3,4,3,6],
  [31]=[9,1,2,3,4,8,11], [32]=[10,13,14,6,7,5,12],
  [35]=[1,2,6,3,4,8,11], [37]=[10,13,14,15,16,17,11],
  [68]=[9,12,6,8,7,13,11], [89]=[11,14,15,3,4,6,12]
 };
 public static int BladeFrame(int key,int phase,int hit=0){
  if(key==89&&phase==4)return hit switch{1=>5,2=>7,_=>4};
  return phrases[key][phase];
 }
 int selectedBlade=31;
 bool steelSync;
 int steelSerial,steelNext;
 bool swordLink;
 void PrepareSword(Duel style){
  steelSync=false;steelSerial++;steelRecorded=0;
  swordLink=false;
  if(style==null)return;
  swordLink=priorBlade>=0&&priorBlade!=style.Key&&clock-bladeEnd<.56;
  if(acceptedKey==style.Key&&Committed(style.Key,selectedBlade,intent)){
   main.Start-=Math.Min(style.First*.47f,.15f)*style.Seconds;
   intent=0;intentAt=-30;previewEgg=null;lockTarget=null;
  }else if(swordLink&&bladeExit==default)main.Start-=.09f*style.Seconds;
 }
 // Keep the engine's single attack and all modifiers. Only the contact callback controls the pose.
 public static async Task BladeCommand(PlayerChoiceContext ctx,Creature actor,int key,AttackCommand cmd,bool more=false,int segments=1){
  if(IsSiege(key)){await SiegeCommand(ctx,actor,key,cmd,segments);return;}
  if(IsRaid(key)){await RaidCommand(ctx,actor,key,cmd,segments);return;}
  if(IsCharge(key)){await ChargeCommand(ctx,actor,key,cmd,more);return;}
  Motion m=null;
  if(key!=31&&CrimsonEgg.Sword(key)&&actor?.Player?.RunState?.Players.Count==1)
   Try(actor,f=>{if(f.main.Clip!=null&&f.main.Style?.Key==key&&f.dead<0)m=f;});
  if(m==null){await cmd.Execute(ctx);return;}
  int serial=m.steelSerial;
  m.steelSync=true;m.steelNext=0;
  try{
   await cmd.BeforeDamage(async ()=>{
    if(m.steelSerial!=serial||m.tree==null||m.broken||m.main.Clip==null)return;
    int beat=m.steelNext;
    if(beat>=m.main.Hits)return;
    float stamp=Contact(m.main,beat,false)*m.main.Duration;
    float left=(float)(m.main.Start+stamp-m.clock);
    if(left>0)await BeatWait(left);
    if(m.steelSerial!=serial||m.tree==null||m.broken||m.main.Clip==null)return;
    try{m.StampSword(actor,cmd,key,beat);}catch(Exception ex){Warn(ex);}
    m.steelNext++;m.main.Next=m.steelNext;
    m.main.Start=m.clock-stamp;
    m.bladeEnd=m.main.Start+m.main.Duration;
    m.next=0;
    try{m.SteelHit(key,beat,m.main.Metal);if(m.form is 1 or 2)m.RiftAudio(m.form+1,beat);m.canvas.QueueRedraw();}catch(Exception ex){Warn(ex);}
   }).Execute(ctx);
  }finally{
   if(m.steelSerial==serial){
    m.FinishSword();
   }
  }
 }
 float BladeClock(Track tr,float u){
  if(tr!=main||!steelSync||tr.Clip==null||steelNext>=tr.Hits)return u;
  return Math.Min(u,Contact(tr,steelNext,false)-.005f/tr.Duration);
 }
 void InkBlade(Duel d,Vector2 foot,float u,Vector2 aim){
  int beat=0;
  while(beat+1<main.Hits&&u>=d.Contact(beat+1,main.Hits))beat++;
  float t=SteelAge(beat,(u-d.Contact(beat,main.Hits))*main.Duration);
  float first=d.Contact(0,main.Hits);
  int phase=u<first?(u<first*.33f?1:u<first*.68f?2:3):t<.055f?4:t<.12f?5:6;
  int pose=BladeFrame(d.Key,phase,beat);
  if(d.Key==89&&phase==5&&beat+1<main.Hits)pose=beat==0?2:6;
  if(d.Key==37)foot=V(-23*Pulse(u),0);
  if(d.Key==32)foot=V(32*Pulse(u),0);
  if(d.Key is not (32 or 37)){
   int contactPose=d.Key==89?ClawPose(aim.Y,beat):BladeFrame(d.Key,4,beat);
   if(phase==4)pose=contactPose;
   Vector2 tip=RapierTip(contactPose);
   var strike=aim+V(0,HitLevel(beat))-tip;
   if(d.Key==89)strike=ClawFoot(aim,beat);
   else strike.Y=Math.Clamp(strike.Y,-125,0);
   float hold=Ease((t+.085f)/.076f)*(1-Ease((t-.029f)/.087f));
   foot=foot.Lerp(strike,hold);
  }
  if(phase is 3 or 4){

   FoilWake(foot,phase==3?.68f:1-Ease(t/.055f),swordLink);

  }
  TalonFigure(pose,foot);
  if(t<0||t>.18f)return;
  float p=t/.18f;float a=1-Ease(p);
  var tint=swordLink?gilt:ice;
  if(d.Key is 37 or 29){
   var c=foot+V(86,-193);
   for(int j=0;j<3;j++)canvas.DrawArc(c,83+22*j+35*p,-1.4f+.2f*j,1.2f-.2f*j,25,Alpha(j==1?gilt:tint,a),4-j,true);
  }else if(d.Key==32){
   foreach(var point in main.Targets){
    var v=point-V(78,0);
    canvas.DrawArc(v,101+p*68,-1.12f,1.12f,28,Alpha(tint,a),6,true);
    canvas.DrawArc(v,94+p*68,-.81f,1.04f,28,Alpha(Colors.White,a),2,true);
   }
  }else if(d.Key is 30 or 35){
   for(int j=0;j<6;j++){
    float y=-88-j*21;
    var tip=V(aim.X+170*p,aim.Y+(j-3)*21);
    canvas.DrawLine(V(5,y).Lerp(tip,p),tip,Alpha(j%2==0?Colors.White:tint,.73f*a),j%3+1,true);
   }
  }else if(d.Key==28||d.Key==89&&beat==main.Hits-1)EyeSlash(t);
 }
}



