namespace WhiteHawk;

public sealed partial class Motion {
 // A single blade. Its origin is the guard, its pressure point is on
 // the underside of the recurved edge, not the empty space at its tip.
 const float BorrowReleaseTime=.225f,BorrowCatch=.656f,BorrowSwing=.84f;
 const float BorrowScale=1.47f;
 static Vector2 BorrowRelease(Vector2 aim)=>V(Math.Min(191,aim.X-354),0);
 static Vector2 BorrowPressure=>V(106,2);
 static Vector2 BorrowGrip(bool raised)=>(raised?V(296-205,554-804):V(665-629,613-797))*(339f/370);
 static Vector2 BorrowEdge=>V(13,0)+BorrowPressure*BorrowScale;
 public static float BorrowPitch(float y){
  float lift=Math.Clamp(y+292,-124,0);
  float dy=y-lift-BorrowGrip(false).Y;
  return MathF.Asin(Math.Clamp(dy/BorrowEdge.Length(),-.999f,.999f))-BorrowEdge.Angle();
 }
 public static Vector2 BorrowPlant(Vector2 aim)=>aim-BorrowGrip(false)-BorrowEdge.Rotated(BorrowPitch(aim.Y));
 public static Vector2 BorrowContact(Vector2 aim)=>BorrowPlant(aim)+BorrowGrip(false)+BorrowEdge.Rotated(BorrowPitch(aim.Y));
 public static float BorrowArc(float lead)=>Math.Clamp((lead-BorrowReleaseTime)/(BorrowCatch-BorrowReleaseTime),0,1);
 public static float BorrowSwingAngle(float y,float lead,float age){
  if(lead<BorrowSwing)return -.84f;
  float pitch=BorrowPitch(y);
  if(age<0)return Mathf.Lerp(-.46f,pitch-.18f,Ease((lead-BorrowSwing)/(1-BorrowSwing)));
  float follow=.25f*Ease((age-.045f)/.069f);
  return pitch+Math.Max(0,Math.Min(1.21f-pitch,follow))-.79f*Ease((age-.125f)/.157f);
 }
 public static Vector2 BorrowGuard(Vector2 foot,float lead,float pitch)=>
  foot+BorrowGrip(lead<BorrowSwing)+Vector2.Right.Rotated(pitch)*13;
 public static Vector2 BorrowFlight(Vector2 launch,Vector2 hand,float t){
  if(t<=0)return launch;
  if(t>=1)return hand;
  float rise=Math.Clamp((hand.X-launch.X)*.47f,110,288);
  return launch.Lerp(hand,t)-V(0,4*rise*t*(1-t));
 }
 static float BorrowBack(int id,float age)=>id==7?Ease((age-.032f)/.236f):Ease((age-.081f)/.219f);
 public static Vector2 BorrowFoot(int id,Vector2 home,Vector2 aim,float from,float lead,float age){
  float back=BorrowBack(id,age);
  if(back>=1)return home;
  if(id==7){
   var start=home+V(39*from,0);
   float approach=Ease(lead/.16f);
   var release=BorrowRelease(aim);
   var launch=start.Lerp(release,approach)-V(0,17*Pulse(approach));
   float follow=Ease((lead-BorrowReleaseTime)/.52f);
   launch+=V(13*follow,0);
   return launch.Lerp(home,back)-V(0,14*Pulse(back));
  }
  float step=Ease((lead-BorrowRun)/(BorrowCatch-BorrowRun));
  var runner=home.Lerp(BorrowPlant(aim),step)-V(0,18*Pulse(step));
  return runner.Lerp(home,back)-V(0,13*Pulse(back));
 }
 public static float BorrowHeight(int id,float from,float lead,float age){
  float start=id==7?Mathf.Lerp(FieldHeight(7),315,from):FieldHeight(0);
  float u=id==7?Ease(lead/.16f):Ease((lead-BorrowRun)/.39f);
  return Mathf.Lerp(Mathf.Lerp(start,id==7?352:339,u),FieldHeight(id),BorrowBack(id,age));
 }
 public static Vector2 HundredFoot(Vector2 home,Vector2 aim,float from,float lead,float age){
  float back=Ease((age-.176f)/.124f);
  var start=home+V(36*from,0);
  var plant=GutsPlant(aim,0);
  var root=start.Lerp(plant,GutsAdvance(lead))-V(0,17*Pulse(lead/.45f));
  return root.Lerp(home,back)-V(0,17*Pulse(back));
 }
 public static float HundredHeight(float from,float lead,float age){
  float start=Mathf.Lerp(FieldHeight(0),315,from);
  return Mathf.Lerp(Mathf.Lerp(start,339,Ease(lead/.42f)),FieldHeight(0),Ease((age-.176f)/.124f));
 }
 float BorrowVisibility(int id,float from,float entry,float back){
  bool seated=FieldSlot(fieldMask,id)>=0;
  float mix=Mathf.Lerp(from,1,Ease(entry/.39f))*(1-back);
  return seated?.91f+.09f*mix:mix;
 }
 void BorrowThrower(Vector2 aim,float lead,float age){
  float back=BorrowBack(7,age);
  var home=GripHome(7,heavyFrom);
  var p=BorrowFoot(7,home,aim,heavyFrom,lead,age)+(GripHome(7,0)-home)*back;
  float h=BorrowHeight(7,heavyFrom,lead,age);
  float a=BorrowVisibility(7,heavyFrom,lead,back);
  if(a<=.001f)return;
  bool beast=(knownForms&128)!=0;
  if(lead<.16f||back>.72f){
   int frame=back>.72f?WaitingPose(7,beast,false):GripPose(14,false,beast,true,Math.Max(heavyFrom,lead/.265f));
   Draw(frame,p,h,a,true,frame==66);
   return;
  }
  // Keep the forearm and the boot. The blade is drawn only once,
  // separately, even on the last frame before it leaves the hands.
  float scale=h/352;
  var rect=Frames.Regions[46];
  GroundInk(V(p.X,0),46,h,a,false,Math.Max(0,-p.Y));
  var top=p-V(212,337)*scale;
  void Part(int x,int y,int w,int rows){
   var size=V(w,rows);
   canvas.DrawTextureRectRegion(Sheet(5),new Rect2(top+V(x,y)*scale,size*scale),
    new Rect2(rect.Position+V(x,y),size),Alpha(Colors.White,a));
  }
  Part(0,0,292,148);
  Part(0,148,424,189);
  Noel.Draw(canvas,46,new Rect2(top,rect.Size*scale),a);
 }
 // Separate the drawing at the fingers. Never include the straight
 // blade on frames 21 or 22 while Guts holds Zodd's curved steel.
 void BorrowGripDrawing(Vector2 foot,bool raised,float alpha){
  var source=Sheet(2);
  const float scale=339f/370;
  var sole=raised?V(205,804):V(629,797);
  void Region(int x,int y,int right,int bottom){
   var r=new Rect2(x,y,right-x,bottom-y);
   canvas.DrawTextureRectRegion(source,new Rect2(foot+(r.Position-sole)*scale,r.Size*scale),r,Alpha(Colors.White,alpha));
  }
  GroundInk(V(foot.X,0),raised?21:22,339,alpha,false,Math.Max(0,-foot.Y));
  if(raised){
   Region(6,436,272,543);Region(6,543,298,548);
   Region(6,548,305,554);Region(6,554,311,561);
   Region(6,561,404,804);
   Noel.Draw(canvas,21,new Rect2(foot+(V(6,436)-sole)*scale,V(398,368)*scale),alpha);
  }else{
   Region(426,502,681,608);Region(426,608,677,616);
   Region(426,616,674,625);Region(426,625,663,638);
   Region(426,638,672,655);Region(426,655,702,696);Region(426,696,832,797);
   Noel.Draw(canvas,22,new Rect2(foot+(V(426,502)-sole)*scale,V(406,295)*scale),alpha);
  }
 }
}
