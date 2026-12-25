using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;
public sealed partial class Motion {
 // Intent and playback are independent. A new drag may begin while damage is resolving.
 int intent,talonBeat,talonCount;
 bool talonPlaying,talonLinked,talonMetal;
 double intentAt=-30,talonAt=-30,talonEnd=-30,bladeEnd=-30,lastBeat=-30;
 Vector2 talonPoint,bladeExit;
 CrimsonEgg previewEgg;
 Creature lockTarget;
 float windup;
 int priorBlade=-1;
 readonly double[] impacts=[-30,-30,-30];
 static Texture2D talonArt,guardArt,talonEye;
 static Godot.Image DecodeTalon(string name){
  using var stream=typeof(Motion).Assembly.GetManifestResourceStream(name);
  if(stream==null)return null;
  using var buf=new System.IO.MemoryStream();stream.CopyTo(buf);
  var image=new Godot.Image();
  try{
   if(image.LoadPngFromBuffer(buf.ToArray())==Error.Ok)return image;
  }catch{image.Dispose();throw;}
  image.Dispose();
  return null;
 }
 static Texture2D ReadTalon(string name){
  using var image=DecodeTalon(name);
  return image==null?null:ImageTexture.CreateFromImage(image);
 }
 static void WarmTalon(){
  try{talonArt??=ReadTalon("talon.png");guardArt??=ReadTalon("talon-guard.png");talonEye??=ReadTalon("talon-eye.png");WarmClawBrush();WarmPuncture();}
  catch(Exception ex){Warn(ex);}
 }
 // Body, shop and combat use the same registered white-mantle drawings.
 internal static Texture2D HawkPortrait(int pose=0){
  if(talonArt==null||guardArt==null)WarmTalon();
  if(talonArt==null)pose=9;
  else if(guardArt==null)pose=0;
  var sheet=pose>=9?guardArt:talonArt;
  if(sheet==null)return null;
  var r=cuts[pose];
  return new AtlasTexture{Atlas=sheet,Region=new Rect2(r[0],r[1],r[2],r[3]),FilterClip=true};
 }
 static bool TalonLoaded=>talonArt!=null&&guardArt!=null;
 bool Silver=>form==0&&wounded==null;
 bool TalonMoving=>intent!=0||clock-intentAt<.19||talonPlaying||clock-talonEnd<.3||clock-lastBeat<.22;
 bool Point(Creature target,out Vector2 pos){
  pos=default;
  if(target?.GetCreatureNode() is not NCreature node||!node.IsInsideTree())return false;
  pos=ShowHit(node);
  return OnStage(pos);
 }
 public static void TalonAim(Creature actor,int stage,Creature target,int key=31)=>Try(actor,m=>{
  if(m.form>=3||m.dead>=0||!TalonLoaded)return;
  int old=m.intent;
  if(stage is 0 or 3&&m.selectedBlade!=key)return;
  if(m.selectedBlade==31&&old==2&&stage is 0 or 1)m.LoseClaw();
  if(stage is 2 or 3){m.clawSeen=false;m.clawReleaseAt=-40;}
  m.selectedBlade=key;
  if(key==31)m.TraceClaw(stage switch{0=>"cancel",1=>"lift",2=>"aim",_=>"release"});
  if(key==31){
   // A manual TryPlayCard can run OnPlay synchronously before Cleanup.
   // Skip only this release if its still-live preview has already launched.
   bool used=m.clawLiveRelease;
   m.clawLiveRelease=false;
   if(stage==3&&used){m.DropFoil();return;}
  }
  if(stage==3){
   if(old>0){
    // OrderAccepted consumes the committed preview before StrikeTalon.
    // Transfer its readiness only, never a later drag's target or timer.
    if(key==31){m.clawReady=old;m.clawReadyAt=m.intentAt;}
    m.intent=3;m.intentAt=m.clock;
   }
   return;
  }
  if(stage==0&&old==0)return;
  m.foilLocked=stage==0&&old==2;m.foilOwner=stage==0?null:actor;
  m.intent=stage;m.intentAt=m.clock;m.lockTarget=target;
  m.previewEgg=stage==0?null:actor.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  if(stage==0||stage==2||old==0||old==3){
   if(key==31)m.ClawVoice(m.ClawLook,stage);else m.TalonSound(stage);
  }
  m.next=0;m.canvas.QueueRedraw();
 });
 public static float TalonContact(int index,float first)=>first+(index switch{0=>0,1=>.169f,_=>.414f});
 public static float TalonWindup(int ready,double age,bool chain)=>chain?.082f:ready>=2?.111f:ready==1?.17f-.05f*Math.Clamp((float)age/.12f,0,1):.19f;
 public static async Task StrikeTalon(PlayerChoiceContext ctx,Creature actor,Creature target,AttackCommand command,int hits,bool linked){
  Motion fx=null;int serial=0;
  Try(actor,m=>{
   if(!TalonLoaded||m.dead>=0||!m.Point(target,out var p))return;
   m.talonLinked=(linked&&m.clock-m.bladeEnd<.68)||m.clock-m.talonEnd<.42;
   bool committed=m.acceptedKey==31;
   serial=++m.foilSerial;
   m.foilLaunch=m.ReturningFoot();
   bool live=m.selectedBlade==31&&m.intent is 1 or 2&&TalonInput.Holding(actor,31)&&
    m.pendingHands.TryGetValue(31,out var source)&&ReferenceEquals(command.ModelSource,source);
   m.clawLiveRelease=live;
   m.windup=TalonWindup(live?m.intent:committed?m.clawReady:0,m.clock-(live?m.intentAt:m.clawReadyAt),m.talonLinked);
   m.clawSamples=0; m.clawEchoAt=-40;
   m.deniedBeat=-1;m.checkingAt=m.deniedAt=-90;
   Array.Clear(m.clawDrawn); Array.Clear(m.clawSurface); Array.Clear(m.clawOrigins);
   Array.Clear(m.clawDamage);
   Array.Fill(m.impacts,-30d);
   if(committed)m.acceptedKey=-1;
   m.talonPoint=p;m.talonCount=hits;m.talonBeat=0;
   m.talonAt=m.clock;m.talonPlaying=true;m.talonEnd=-30;
   m.main.Clip=null;m.next=0;m.canvas.QueueRedraw();fx=m;
   m.TraceClaw("begin");
  });
  if(fx==null){Hero(actor,0,target,31,hits);await command.Execute(ctx);return;}
  await fx.RunClaw(ctx,actor,target,command,serial,hits);
 }
 void ChainSword(Duel style){
  if(style==null){priorBlade=-1;bladeEnd=-30;talonEnd=-30;return;}
  if(priorBlade==31&&style.Key!=31&&clock-talonEnd<.48&&Silver){
   main.Start=clock-Math.Min(.19f,style.Contact(0,main.Hits)*.62f)*main.Duration;
   bladeExit=ReturningFoot();
  }else bladeExit=default;
  priorBlade=style.Key;bladeEnd=clock+main.Duration;
  talonEnd=-30;
 }
 void TalonTick(){
  if(intent!=0&&(dead>=0||FoilExpired(intent,(float)(clock-intentAt),TalonInput.Holding(foilOwner,selectedBlade))))DropFoil();
 }
 // Source rectangle and registration point. Positions 9–12 are the fencing guard sheet.
 static readonly int[][] cuts=[
  [0,0,297,399,180,391],[391,30,415,368,550,385],[800,60,454,335,982,379],
  [0,405,393,354,165,750],[353,451,503,305,563,749],[813,441,441,315,1018,750],
  [0,853,390,364,183,1205],[350,782,452,453,545,1218],[784,776,470,444,1000,1206],
  [0,0,397,405,173,394],[413,0,393,406,590,395],[410,823,407,420,570,1230],[825,820,425,425,1005,1235],
  [833,0,421,406,1025,393],[0,410,398,402,183,789],[410,422,395,388,597,791],
  [818,439,436,366,1018,785],[0,828,387,426,186,1226]];
 // Resolve legacy clip numbers before generic sheet lookup, including recoil and fall.
 public static int HawkPose(int idx)=>idx switch{
  0=>1,1=>4,2=>5,3=>9,4=>10,5=>0,6=>13,7=>14,8=>17,
  >=90 and <=92=>0,99=>12,100=>8,101=>8,_=>-1
 };
 void DrawHawk(int pose,Vector2 foot,float height,float alpha,bool shade,bool mirror){
  if(!TalonLoaded)WarmTalon();
  if(!TalonLoaded)throw new InvalidOperationException("White Hawk atlas unavailable");
  if(shade)GroundInk(foot,90,height,alpha,mirror);
  if(mirror)canvas.DrawSetTransform(V(foot.X*2,0),0,V(-1,1));
  TalonFigure(pose,foot,alpha);
  if(mirror)canvas.DrawSetTransform(Vector2.Zero);
 }
 void TalonFigure(int pose,Vector2 foot,float alpha=1,Vector2? activeTip=null){
  var b=cuts[pose];
  void Band(int x,int y,int right,int bottom){
   var src=new Rect2(x,y,right-x,bottom-y);
   const float k=.795f;
   var dest=new Rect2(foot+V(x-b[4],y-b[5])*k,src.Size*k);
   canvas.DrawTextureRectRegion(pose>=9?guardArt:talonArt,dest,src,Alpha(Colors.White,alpha));
  }
  // Partition the sheet along the gaps between projecting blades and adjacent capes.
  switch(pose){
   // Crop only the painted blade beyond its cup in low claw lunges.
   // The third drawing's jaw projects above the swept-back steel.
   case 10 when activeTip.HasValue:Band(413,0,691,123);Band(413,123,806,406);break;
   case 13 when activeTip.HasValue:Band(833,0,1119,83);Band(833,83,1254,406);break;
   case 14 when activeTip.HasValue:Band(0,410,251,470);Band(0,470,398,812);break;
   case 15 when activeTip.HasValue:Band(410,422,671,499);Band(410,499,805,810);break;
   case 2 when activeTip.HasValue:Band(800,60,1141,395);break;
   case 3 when activeTip.HasValue:
    Band(0,405,393,540);Band(0,540,311,554);Band(0,554,287,558);
    Band(0,558,269,569);Band(0,569,346,759);break;
   case 4 when activeTip.HasValue:Band(393,451,752,575);Band(353,575,812,756);break;
   case 3:Band(0,405,393,569);Band(0,569,346,759);break;
   case 4:Band(393,451,856,575);Band(353,575,812,756);break;
   case 5:Band(856,441,1254,575);Band(813,575,1254,756);break;
   case 6:Band(0,853,343,1064);Band(0,1064,390,1217);break;
   case 7:Band(350,782,802,895);Band(350,895,774,1064);Band(395,1064,774,1235);break;
   case 8:Band(810,776,1254,895);Band(784,895,1254,1220);break;
   default:Band(b[0],b[1],b[0]+b[2],b[1]+b[3]);break;
  }
  Noel.Draw(canvas,Noel.Hawk+pose,new Rect2(foot+V(b[0]-b[4],b[1]-b[5])*.795f,V(b[2],b[3])*.795f),alpha);
  if(pose<cups.Length)LongSteel(foot+RapierRoot(pose),activeTip??(foot+RapierTip(pose)),alpha);
 }
 bool DrawTalonBody(Vector2 origin){
  if(!TalonLoaded||dead>=0||ending||form>=3||wounded!=null)return false;
  float age=(float)(clock-intentAt),after=(float)(clock-lastBeat);
  bool exit=!talonPlaying&&clock-talonEnd<.28&&talonBeat>0;
  if(!talonPlaying&&main.Clip!=null)return false;
  if(Silver&&(talonPlaying||deniedBeat>=0&&clock-talonEnd<.245)&&SlipBody(origin))return true;
  if(!talonPlaying&&!exit&&intent==0&&age>=.17f)return false;
  if(!Silver){
   if(!talonPlaying&&!exit&&selectedBlade!=31)EclipseReady(origin,age);
   else EclipseClaw(origin,age,after,exit);
   return true;
  }
  if(!talonPlaying&&!exit){
   int ready=intent switch{0=>age<.075f?11:9,1=>age<.04f?0:age<.105f?9:10,_=>age<.045f?10:1};
   if(selectedBlade!=31)ready=intent==0?(age<.08f?BladeFrame(selectedBlade,6):12):BladeFrame(selectedBlade,intent==1&&age<.13f?0:1);
   bool stacked=fieldMask!=0;
   if(stacked)ready=intent switch{
    0=>age<.072f?10:0,1=>age<.052f?0:10,_=>age<.041f?10:RankGuard(selectedBlade)
   };
   float brace=intent==0?1-Ease(age/.17f):stacked&&intent==2?1:Ease(age/.12f);
   var guard=origin+V((stacked?-22:-8)*brace,0);
   GroundInk(guard,90,310,1,false);
   Vector2 aim=default;
   bool aimed=intent==2&&lockTarget?.IsAlive==true&&Point(lockTarget,out aim);
   bool high=stacked&&ready is 10 or 13 or 14 or 15;
   var edge=guard+(high?ClawReadyPoint(ready,aimed?aim.Y:-148,brace):RapierTip(ready));
   TalonFigure(ready,guard,1,high?edge:null);
   if(clawBare)return true;
   if(aimed){
    var line=aim-(high?guard+V(103,-177):edge);
    // Only point back from the near edge of the target. Never run a guide
    // through the front rank, even when a third unit fills the outer seat.
    float clear=aim.X;
    int members=System.Numerics.BitOperations.PopCount((uint)fieldMask);
    for(int slot=0;slot<Math.Min(3,members);slot++){
     clear=Math.Min(clear,aim.X-StationFoot(slot).X-185);
    }
    float length=Math.Min(83,Math.Min(clear,line.Length())-113);
    if(length>14){
     float settle=Ease(age/.146f);
     var stop=aim-line.Normalized()*109;
     var start=stop-line.Normalized()*length*(.36f+.64f*settle);
     ClawBrush(start,stop,2.5f,Alpha(foilSky,.69f*settle));
    }
   }
   float shine=intent==0?1-Ease(age/.17f):Ease(age/.29f);
   if(intent==0)FoilCancel(guard+RapierRoot(ready),edge,age/.17f,foilLocked);
   else FoilInk(guard+RapierRoot(ready),edge,1,
    previewEgg?.Link(selectedBlade)==true,shine);
   return true;
  }
  ClawSilver(origin,after,exit);
  return true;
 }
}
