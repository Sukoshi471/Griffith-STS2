namespace WhiteHawk;

public sealed partial class Motion {
 // Scoped to SupportAction. Its effects retain their original fade; only the
 // foreground body inherits the seat's scale, breathing and ground shadow.
 bool stepping;
 int stepId;
 float stepTime,stepInk;
 Vector2 stepFoot;

 public static float SupportBlend(float u)=>Ease(u/.26f)*(1-Ease((u-.72f)/.28f));
 public static float SupportBodyHeight(int id,float activeHeight,float u)=>Mathf.Lerp(FieldHeight(id),activeHeight,SupportBlend(u));
 public static float SupportBodyOpacity(float u)=>.96f+.04f*SupportBlend(u);
 public static Vector2 SupportStride(int id,Vector2 home,Vector2 station,float u){
  if(u<=0||u>=1)return home;
  if(u>=.26f&&u<=.72f)return station;
  bool back=u>.72f;
  float phase=back?(u-.72f)/.28f:u/.26f;
  float progress=Ease(phase);
  var start=back?station:home;
  var end=back?home:station;
  // The take-off and landing tangents vanish at both joins. A step with
  // little lateral travel still shifts weight but does not look like a leap.
  float direction=Math.Clamp((end.X-start.X)/55f,-1,1);
  float span=.55f+.45f*Math.Min(1,Math.Abs(end.X-start.X)/162f);
  float lift=Pulse(progress);
  float plant=Pulse(Ease((phase-.64f)/.36f));
  float gather=Pulse(Ease(phase/.41f));
  float second=Pulse(Ease((phase-.42f)/.58f));
  var offset=id switch{
   1=>V(-10*gather+6*plant,-9*lift+4*plant),                // Casca braces
   2=>V(13*lift,-19*lift+2*plant),                          // Judeau skips
   3=>V(-5*gather,2*gather-4*lift+5*plant),                 // Pippin plants
   4=>V(-14*gather+8*lift,-7*lift+2*plant),                 // Corkus checks his step
   5=>V(-3*gather,-6*gather-4*second),                      // Rickert shuffles
   6=>V(8*lift,-7*gather-9*second+3*plant),                 // Gaston's two strides
   8=>V(-9*gather-4*plant,-5*lift+5*plant),                 // shield-weighted
   9=>V(18*lift,-15*lift+3*plant),                          // lance bound
   10=>V(-8*gather+3*second,-11*lift),                      // archer's sidestep
   11=>V(-8*lift,-25*lift),                                 // floating shroud
   _=>Vector2.Zero
  };
  return start.Lerp(end,progress)+offset*V(direction,span)*(back?.75f:1);
 }
 static bool StepFrame(int id,int index)=>id switch{
  1=>index is >=27 and <=29,
  2=>index is >=30 and <=32,
  3=>index is >=162 and <=167,
  4 or 5 or 6=>index>=24+3*id&&index<27+3*id,
  8 or 9 or 10 or 11=>index>=24+3*id&&index<27+3*id
    ||index>=102+3*id&&index<(id==11?144:105+3*id),
  _=>false
 };
 bool StepActor(int idx,Vector2 foot,float height,float alpha,bool shade,bool mirror){
  // MoonLance draws a faint trailing frame first. ShroudGift, uniquely, draws
  // its primary unshaded. Neither the trail nor unrelated draws are actors.
  if(!StepFrame(stepId,idx)||(!shade&&stepId!=11)||alpha!=stepInk)return false;

  float blend=SupportBlend(stepTime);
  if(blend>=1)return false;
  int idle=WaitingPose(stepId,(knownForms&(1<<stepId))!=0,fieldArmor);
  int pose=blend<.14f?idle:idx;
  var origin=stepFoot.Lerp(foot,blend);
  float h=Mathf.Lerp(ParkHeight(stepId,idle,FieldSlot(fieldMask,stepId)),height,blend);
  float opacity=SupportBodyOpacity(stepTime);
  float tilt=.008f*MathF.Sin((float)clock*2.65f+stepId*2.31f)*(1-blend);
  float floor=BandHome(stepId).Y;
  // Draw() is re-entered exactly once with interception disabled. Reset the
  // canvas even if loading a sheet fails so later effects keep their origin.
  stepping=false;
  try{
   GroundInk(V(origin.X,floor),pose,h,opacity,mirror,Math.Max(0,floor-origin.Y));
   canvas.DrawSetTransform(origin,tilt,mirror?V(-1,1):Vector2.One);
   Draw(pose,Vector2.Zero,h,opacity,false);
  }finally{
   canvas.DrawSetTransform(Vector2.Zero);
   stepping=true;
  }
  return true;
 }
}
