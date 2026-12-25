namespace WhiteHawk;

public sealed partial class Motion {
 PlateLoad recoveryStripJob,recoveryGuardJob,deflectJob;
 Texture2D recoveryStrip,recoveryGuard,deflectSheet;
 PlateLoad carryJob,apexJob;
 Texture2D carrySheet,apexSheet;
 // Frame 23 already includes the drop to the floor. The tip is 187.5 px
 // ahead of the pivot and has only 8 px of clearance in the source.
 public static float LowFinishTilt(int pose,float tilt)=>pose==23?Math.Min(tilt,.034f):tilt;
 void PrimeRecovery(int team){
  if((team&1)==0)return;
  if(carrySheet==null&&carryJob==null)carryJob=new("load-step.png");
  if(apexSheet==null&&apexJob==null)apexJob=new("load-apex.png");
  if(deflectSheet==null&&deflectJob==null)deflectJob=new("steel-deflect.png");
  if(recoveryStrip==null&&recoveryStripJob==null)recoveryStripJob=new("recovery-strip.png");
  if(recoveryGuard==null&&recoveryGuardJob==null)recoveryGuardJob=new("recovery-guard.png");
 }
 void DropRecovery(){
  PlateLoad.Discard(ref carryJob);PlateLoad.Discard(ref apexJob);
  carrySheet=null;apexSheet=null;
  PlateLoad.Discard(ref recoveryStripJob);
  PlateLoad.Discard(ref recoveryGuardJob);
  PlateLoad.Discard(ref deflectJob);deflectSheet=null;
  recoveryStrip=null;recoveryGuard=null;
 }
 // The old running pose holds steel at the ankle. Keep the load on
 // the shoulder up to the planted guard, then pass overhead once.
 public static int LoadedStep(float entry,float age,int index){
  if(age>=0||index!=0)return -1;
  return entry switch{>=.09f and <.395f=>0,>=.716f and <.849f=>1,_=>-1};
 }
 public static (Vector2 anchor,float nominal,float heel) LoadDrawing(int pose)=>pose switch{
  0=>(V(792,1052),1280,0),
  1=>(V(840,1504),1060,71),
  _=>throw new ArgumentOutOfRangeException(nameof(pose))
 };
 bool DrawLoad(int n,Vector2 foot,float height){
  if(n<0||carrySheet==null||apexSheet==null)return false;
  var tex=n==0?carrySheet:apexSheet;
  var (anchor,nominal,heel)=LoadDrawing(n);
  var pos=foot+V(heel*height/339,0);
  var ground=GutsHome().Y;
  GroundInk(V(foot.X,ground),-4,height,1,false,Math.Max(0,ground-foot.Y));
  canvas.DrawSetTransform(Vector2.Zero);
  canvas.DrawTextureRect(tex,new Rect2(pos-anchor*(height/nominal),tex.GetSize()*(height/nominal)),false);
  Noel.Draw(canvas,Noel.Lift+n,new Rect2(pos-anchor*(height/nominal),tex.GetSize()*(height/nominal)));
  if(clawTrace)GD.Print($"[WhiteHawk/load] cel={n} foot={pos.X:F2},{pos.Y:F2} frame={Engine.GetProcessFrames()}");
  return true;
 }
 // Last confirmed downswing only. The blade leaves intact metal before
 // the floor. All four drawings run inside the existing nonblocking tail.
 public static int RecoveryCel(int contact,bool live,bool last,bool up,bool stopped,float time,float back){
  // At 30 fps in fast mode a tick spans 45 ms on this clock. Even if
  // recovery starts immediately at 222 ms, each cell spans >45 ms.
  if(contact!=22||!live||!last||up||time<(stopped?.097f:.153f)||back>=.80f)return -1;
  // The hold on metal delays the first cell until age .11365.
  if(stopped)return time switch{<.160f=>0,<.209f=>1,<.265f=>2,_=>3};
  return time switch{<.1985f=>0,<.244f=>1,<.2895f=>2,_=>3};
 }
 // Cell 22 grips high on this target. A stopped edge has already left
 // the shield above the wrist. Dropping it through cel 0 would look like
 // another downswing. Let a real rising strike finish its raised pose 25
 // before turning the blade upright. Never delay another attack or UI.
 public static int PursuitReturn(float y,bool live,bool last,bool up,bool stopped,float time,float back){
  int contact=GutsContactPose(y);
  if(contact!=22||y> -246f||!live||!last||back>=.8f||(!up&&!stopped))
   return RecoveryCel(contact,live,last,up,stopped,time,back);
  if(stopped)return time switch{<.097f=>-1,<.209f=>1,<.265f=>2,_=>3};
  return time switch{<.195f=>-1,<.265f=>2,_=>3};
 }
 // Sword Wind has a separate brake drawing (8). The blade is already
 // low, so lift directly from that step instead of repeating the drop.
 public static int SweepReturnCel(float t,bool armor,bool real){
  if(armor||!real||t<.313f||t>=.497f)return -1;
  return t switch{<.359f=>0,<.405f=>1,<.451f=>2,_=>3};
 }
 // Pixels in the artist's sheets, not equal thirds. The heel and ground
 // line register the body independently of where the tip travels.
 public static (Rect2 area,Vector2 heel,float nominal) RecoveryDrawing(int cel)=>cel switch{
  0=>(new(4,194,740,506),V(471,690),682),
  1=>(new(746,75,687,625),V(1237,690),682),
  2=>(new(144,4,1018,1235),V(943,1221),1080),
  3=>(new(1488,24,664,676),V(2006,690),682),
  _=>throw new ArgumentOutOfRangeException(nameof(cel))
 };
 bool DrawRecovery(int cel,Vector2 foot,float height,float back){
  if(cel<0||recoveryStrip==null||recoveryGuard==null)return false;
  var (area,heel,nominal)=RecoveryDrawing(cel);
  var front=foot+V(71*height/339,0);
  var dst=new Rect2(front+(area.Position-heel)*(height/nominal),area.Size*(height/nominal));
  var ground=GutsHome().Y;
  GroundInk(V(foot.X,ground),-4,height,1,false,Math.Max(0,ground-foot.Y));
  try{
   canvas.DrawSetTransform(Vector2.Zero);
   canvas.DrawTextureRectRegion(cel==2?recoveryGuard:recoveryStrip,dst,area,Colors.White);
   Noel.Draw(canvas,Noel.Recovery+cel,dst);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
  if(clawTrace)GD.Print($"[WhiteHawk/recover] cel={cel} heel={front.X:F2},{front.Y:F2} back={back:F3} frame={Engine.GetProcessFrames()}");
  return true;
 }
}
