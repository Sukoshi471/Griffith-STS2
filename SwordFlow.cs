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
  steelSamples.Clear();clawSamples=0;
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
  await m.RunSword(ctx,actor,key,cmd);
 }
 float BladeClock(Track tr,float u){
  if(tr!=main||!steelSync||tr.Clip==null)return u;
  int available=Math.Min(steelRecorded,steelNext);
  // Pin the current anticipation until the game confirms the strike. This
  // clock is used only for drawing. Never delay the command for a receipt.
  if(available>0)u=Math.Max(u,Contact(tr,available-1,false));
  return available>=tr.Hits?u:Math.Min(u,Contact(tr,available,false)-.005f/tr.Duration);
 }
 void InkBlade(Duel d,Vector2 foot,float u,Vector2 aim){
  int beat=0;
  while(beat+1<main.Hits&&u>=d.Contact(beat+1,main.Hits))beat++;
  float first=d.Contact(0,main.Hits);
  float t=SteelAge(beat,(u-d.Contact(beat,main.Hits))*main.Duration);
  var s=SteelSingle(beat);
  bool contact=!SteelBound||s!=null;
  bool fresh=s!=null&&!s.painted;
  if(fresh)t=0;
  int phase=u<first?(u<first*.33f?1:u<first*.68f?2:3):t<.055f&&contact?4:t<.12f?5:6;
  int key=d.Key;
  int pose=BladeFrame(key,phase,beat);
  bool guard=key==37,fan=key==32;
  bool drawBack=key==89&&phase>=5&&beat+1<main.Hits;
  if(guard||fan){
   foot=V((guard?-23:32)*Pulse(u),0);
   if(fan||fieldMask!=0){
    pose=phase is 2 or 6?10:13;
    foot.X=fan?-24:Math.Min(-18,foot.X);
   }
   bool high=pose is 10 or 13;
   GroundInk(foot,90,310,1,false);
   var pivot=foot+(fan?FoilFanTip(pose,t):high?ClawReadyPoint(pose,aim.Y,1):RapierTip(pose));
   TalonFigure(pose,foot,1,high?pivot:null);
   // 37 grants block only. ReadBladeGuard owns its confirmed glint.
   if(fan){
    if(SteelBound){
     var local=canvas.GetGlobalTransformWithCanvas().AffineInverse();
     float centre=(local*(canvas.GetViewportRect().Size*.5f)).X;
     bool common=false;
     foreach(var target in steelSamples){
      if(!target.Visible)continue;
      float age=target.painted?(float)(clock-target.at):0;
      if(!target.painted)target.launch=pivot;
      bool tall=target.point.X>=centre+72;
      FoilFanWake(target.launch,target.point,centre,age,tall&&common,target.Metal);
      if(tall&&age<.139f)common=true;
      var near=FoilFanPoint(target.launch,target.point,centre,.95f);
      FoilGust(near,target.point,age,target);
     }
    }else if(t>=0)foreach(var mark in main.Targets)FoilGust(pivot,mark,t,null);
   }
   return;
  }
  var markAt=s?.point??aim;
  var targetPoint=markAt+V(0,HitLevel(beat));
  bool direct=phase==4&&contact;
  bool low=ClawLow(markAt.Y,beat);
  if(direct){
   pose=FoilPose(key,markAt.Y,beat);
   foot=FoilPlant(key,markAt,beat);
  }else if(drawBack){
   // The old horizontal hold passed through the victim for four frames
   // between two real wounds. Fold below the first stroke and above the
   // second. Only a confirmed beat is allowed back across the mark.
   pose=beat==0?6:13;
   float span=(d.Contact(beat+1,main.Hits)-d.Contact(beat,main.Hits))*main.Duration;
   float v=Math.Clamp((t-.055f)/Math.Max(.025f,span-.055f),0,1);
   foot=FoilPlant(key,markAt,beat).Lerp(FoilPlant(key,markAt,beat+1),Ease(v));
   foot.X-=Pulse(v)*32;
   foot=ClawSet(pose,foot,targetPoint,64);
  }else if(phase<4){
   // A blade raised over the front rank is lowered only after the dash.
   if(fieldMask!=0&&foot.X<183)pose=13;
   foot=ClawSet(pose,foot,targetPoint,23);
  }else if(fieldMask!=0&&foot.X<145)pose=phase==6?0:10;
  if(key==89&&phase>=5&&!drawBack)foot=ClawSet(pose,foot,targetPoint,41);
  if(phase>=5&&!drawBack){
   // Start the short basic thrust's retreat at its actual planted foot,
   // never the longer upright reference pose used by other forms.
   if(key==0)foot=FoilWithdraw(FoilPlant(key,markAt,beat),t,(1-first)*main.Duration);
   if(foot.X>42&&FoilCrossing(foot.X,FoilFront))pose=13;
   StoreSteelFoot(foot);
  }
  bool release=key==0&&phase>=5&&s!=null&&(fieldMask&1)!=0&&!fieldArmor&&beat==main.Hits-1;
  if(release)pose=WingLift(pose,t,foot.X,FoilFront);
  bool raised=!direct&&fieldMask!=0&&pose is 10 or 13;
  // After the last receipt, retract the point along the thrust for one
  // drawing. Carry no burnish, extra sample or collision into this pose.
  bool withdraw=release&&t<.091f&&foot.X>42&&!FoilCrossing(foot.X,FoilFront);
  if(withdraw){pose=FoilPose(key,markAt.Y,beat);raised=false;}
  var root=foot+RapierRoot(pose);
  var tip=direct&&low?targetPoint:foot+(raised?ClawReadyPoint(pose,aim.Y,1):RapierTip(pose));
  if(withdraw&&low)tip=root+FoilAxis(key,markAt,beat)*RapierRoot(pose).DistanceTo(RapierTip(pose));
  else if(release&&raised)tip=foot+WingReturnPoint(pose,markAt.Y,t);
  GroundInk(V(foot.X,0),90,310,1,false,Math.Max(0,-foot.Y));
  if(!clawBare){
   if(raised||phase>=5)clawSamples=0;
   else if(direct||phase==3){
    int lane=FoilLane(key,beat);
    ClawSweep(root,tip,lane,fresh,direct);
   }
  }
  TalonFigure(pose,foot,1,(direct||withdraw)&&low||raised?tip:null);
  if(direct)ClawBurnish(root,tip,FoilLane(key,beat),t);
  if(!contact||t<0||t>.17f)return;
  var axis=FoilAxis(key,markAt,beat);
  var stroke=key is 0 or 11 or 30?axis:Vector2.Right.Rotated(d.Angle*(beat==1?-1:1));
  if(direct&&fresh)SteelPainted(s,tip.DistanceTo(targetPoint));
  FoilReceipt(targetPoint,axis,stroke,s,t);
 }
}
