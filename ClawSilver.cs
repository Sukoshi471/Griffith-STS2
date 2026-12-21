namespace WhiteHawk;

public sealed partial class Motion {
 // Place each low cut from an actual, grounded cup, never from standing guard 9/12.
 // Keep the steel at its measured length and turn only at the cup. Higher
 // enemies use the original climbing actions and their registered axes.
 public static bool ClawLow(float y,int beat)=>y+HitLevel(beat) is >=-209 and <=0;
 public static int ClawReachPose(float y,int beat)=>ClawLow(y,beat)?2+Math.Clamp(beat,0,2):ClawPose(y,beat);
 public static Vector2 ClawReachFoot(Vector2 p,int beat){
  if(!ClawLow(p.Y,beat))return ClawFoot(p,beat);
  int pose=ClawReachPose(p.Y,beat);
  var wrist=RapierRoot(pose);
  float dy=p.Y+HitLevel(beat)-wrist.Y;
  float span=(RapierTip(pose)-wrist).LengthSquared();
  return V(p.X-wrist.X-MathF.Sqrt(Math.Max(0,span-dy*dy)),0);
 }
 public static Vector2 ClawReachAxis(Vector2 p,int beat){
  int pose=ClawReachPose(p.Y,beat);
  var wrist=RapierRoot(pose);
  if(!ClawLow(p.Y,beat))return (RapierTip(pose)-wrist).Normalized();
  return (p+V(0,HitLevel(beat))-ClawReachFoot(p,beat)-wrist).Normalized();
 }
 // Before a confirmed result, the tip always stops on the attacker's side.
 // A long enemy reaction can stretch this anticipation, never the impact.
 public static Vector2 ClawSet(int pose,Vector2 foot,Vector2 target,float clearance){
  var edge=RapierTip(pose);
  return V(Math.Min(foot.X,target.X-edge.X-Math.Max(0,clearance)),foot.Y);
 }
 // Raising the cup clears both the vanguard's forearm and the sword
 // resting on his shoulder. Aim adjusts pitch without growing the blade.
 public static Vector2 ClawReadyPoint(int pose,float y,float brace){
  var root=RapierRoot(pose);
  float pitch=(pose switch{13=>.164f,14=>.23f,15=>.115f,_=>.066f})+Math.Clamp((y+148)/1700,-.052f,.031f);
  return root+Vector2.Up.Rotated(pitch*brace)*root.DistanceTo(RapierTip(pose));
 }
 static float ClawHold(int index)=>index switch{0=>.049f,1=>.057f,_=>.071f};
 void ClawSilver(Vector2 origin,float after,bool exit){
  int i=Math.Max(0,talonBeat-1);
  int pose;
  Vector2 mark=talonBeat>0?clawHits[i]:talonPoint;
  var impact=ClawReachFoot(mark,i);
  Vector2 foot;
  bool first=talonBeat>0&&!clawDrawn[i];
  bool contact=first||talonBeat>0&&after<ClawHold(i);
  bool returnHome=exit||talonBeat>=talonCount;
  Vector2? passTip=null;
  float light=0;
  if(talonBeat==0){
   float u=Math.Clamp((float)(clock-talonAt)/Math.Max(.01f,windup),0,1);
   var launch=foilLaunch==Vector2.Zero&&!talonLinked?V(fieldMask!=0?-22:-8,0):foilLaunch;
   foot=FoilAdvance(launch,impact,u,talonLinked)+origin;
   pose=FoilCrossing(foot.X,FoilFront)?13:u<.25f&&!talonLinked?1:u<.58f?2:3;
   foot=ClawSet(pose,foot,mark,21);
   light=u;
  }else if(contact){
   pose=ClawReachPose(mark.Y,i);
   foot=impact; // damage can cause recoil on the attacker too. Keep the tip pinned.
  }else if(returnHome){
   float u=ReturnPhase;
   pose=u<.32f?6:u<.56f?3:fieldMask!=0?(intent>0?10:0):u<.78f?1:intent>0?10:9;
   // A final hit may be held for the enemy reaction before Execute returns.
   foot=FoilHome(impact,u)+origin;
   if(foot.X>0&&u<.55f)foot=ClawSet(pose,foot,mark,16);
   if(u>.32f&&foot.X>42&&FoilCrossing(foot.X,FoilFront))pose=13;
  }else{
   int coming=i+1;
   float held=ClawHold(i);
   float gap=TalonContact(coming,0)-TalonContact(i,0);
   float u=Math.Clamp((after-held)/(gap-held),0,1);
   if(ClawLow(mark.Y,i)&&ClawLow(talonPoint.Y,coming)){
    var pass=SilverPass(talonPoint,i,u);
    pose=pass.pose;foot=pass.foot;passTip=pass.tip;
    light=Ease((u-.38f)/.62f);
   }else{
    // Preserve the high-target approach and the transition between levels.
    pose=coming==1?6:mark.Y< -230?7:ClawLow(mark.Y,coming)?1:16;
    float draw=coming==1?.36f:.57f;
    float run=Ease((u-draw)/(1-draw));
    float retract=Ease(u/draw)*(1-run);
    var nextFoot=ClawReachFoot(talonPoint,coming);
    foot=impact.Lerp(nextFoot,Ease(u));
    foot.X-=retract*(coming==1?35:69);
    foot.Y=Mathf.Lerp(foot.Y,-4,retract*.77f);
    foot=ClawSet(pose,foot+origin,talonPoint,19+12*retract);
    light=run;
   }
  }
  bool steering=ClawLow(mark.Y,i)&&pose is 2 or 3 or 4&&(contact||talonBeat==0);
  bool highGuard=talonBeat==0&&pose==13||fieldMask!=0&&returnHome&&!contact&&pose is 10 or 13;
  var root=foot+RapierRoot(pose);
  var tip=passTip??(foot+(highGuard?ClawReadyPoint(pose,mark.Y,1):RapierTip(pose)));
  if(steering){
   if(contact)tip=mark+V(0,HitLevel(i));
   else{
    float length=root.DistanceTo(tip);
    float shortfall=Math.Max(0,root.X+length+21-mark.X);
    root.X-=shortfall;foot.X-=shortfall;
    tip=root+(mark-root).Normalized()*length;
   }
  }
  // A moving pool of shadow remains on the floor even on high targets.
  GroundInk(V(foot.X,0),90,310,1,false,Math.Max(0,-foot.Y));
  if(!clawBare){
   if(highGuard||fieldMask!=0&&talonBeat==0&&foot.X<195)clawSamples=0;
   else if(talonBeat==0||contact||!returnHome)ClawSweep(root,tip,i,first,talonBeat==0||contact);
   else clawSamples=0;
  }
  TalonFigure(pose,foot,1,steering||highGuard||passTip.HasValue?tip:null);
  if(contact){
   ClawBurnish(root,tip,i,first?0:after);
   if(first&&clawTrace)GD.Print($"[WhiteHawk/claw-pose] serial={foilSerial} hit={i+1} pose={pose} foot={foot} cup={root} tip={tip} error={tip.DistanceTo(ClawMark(i)):F3} frame={Engine.GetProcessFrames()}");
  }
  if(!clawBare&&light>0)FoilInk(root,tip,1,talonLinked,light);
 }
}
