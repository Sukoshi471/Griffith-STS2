namespace WhiteHawk;

public sealed partial class Motion {
 // lead advances only before damage. age starts at the actual damage callback.
 // Separate entry and return curves let a stalled card hold its final pose.
 static Vector2 BorrowRelease(Vector2 aim)=>V(Math.Min(153,aim.X-298)+62,6-56*Pulse(.31f));
 static float BorrowBack(int id,float age)=>id==7?Ease((age-.032f)/.236f):Ease((age-.081f)/.219f);
 public static Vector2 BorrowFoot(int id,Vector2 home,Vector2 aim,float from,float lead,float age){
  float back=BorrowBack(id,age);
  if(back>=1)return home;
  if(id==7){
   var start=home+V(39*from,0);
   float approach=Ease(lead/.31f);
   var release=BorrowRelease(aim);
   var launch=start.Lerp(release,approach)-V(0,17*Pulse(approach));
   float follow=Ease((lead-.31f)/.69f);
   launch+=V(22*follow,41*follow);
   return launch.Lerp(home,back)-V(0,14*Pulse(back));
  }
  float step=Ease((lead-.44f)/.56f);
  var runner=home.Lerp(V(aim.X-186,4),step)-V(0,18*Pulse(step));
  runner.X+=13*Pulse(Ease(age/.081f));
  return runner.Lerp(home,back)-V(0,13*Pulse(back));
 }
 public static float BorrowHeight(int id,float from,float lead,float age){
  float start=id==7?Mathf.Lerp(FieldHeight(7),315,from):FieldHeight(0);
  float u=id==7?Ease(lead/.31f):Ease((lead-.44f)/.47f);
  return Mathf.Lerp(Mathf.Lerp(start,id==7?352:370,u),FieldHeight(id),BorrowBack(id,age));
 }
 public static Vector2 HundredFoot(Vector2 home,Vector2 aim,float from,float lead,float age){
  float back=Ease((age-.176f)/.124f);
  var start=home+V(36*from,0);
  var plant=V(aim.X-163,Math.Clamp(aim.Y+146,-102,13));
  var root=start.Lerp(plant,GutsAdvance(lead))-V(0,17*Pulse(lead/.45f));
  return root.Lerp(home,back)-V(0,17*Pulse(back));
 }
 public static float HundredHeight(float from,float lead,float age){
  float start=Mathf.Lerp(FieldHeight(0),315,from);
  return Mathf.Lerp(Mathf.Lerp(start,338,Ease(lead/.42f)),FieldHeight(0),Ease((age-.176f)/.124f));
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
  if(lead<.31f||back>.72f){
   int frame=back>.72f?WaitingPose(7,beast,false):GripPose(14,false,beast,true,Math.Max(heavyFrom,lead/.265f));
   Draw(frame,p,h,a,true,frame==66);
   return;
  }
  // Blade and extended arm are adjacent crops of frame 46. At release
  // the first pixel of the guard is exactly (292-212,124-337) from p.
  float scale=h/352;
  var rect=Frames.Regions[46];
  canvas.DrawSetTransform(p,0,V(1,.15f));
  try{canvas.DrawCircle(Vector2.Zero,102*scale,Alpha(Colors.Black,.39f*a));}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
  canvas.DrawTextureRectRegion(Sheet(5),new Rect2(p-V(212,337)*scale,V(292,337)*scale),
   new Rect2(rect.Position,V(292,337)),Alpha(Colors.White,a));
 }
 void BorrowRunner(Vector2 aim,float lead,float age){
  var p=BorrowFoot(0,GripHome(0,0),aim,0,lead,age);
  float step=Ease((lead-.44f)/.56f);
  float back=BorrowBack(0,age);
  float a=BorrowVisibility(0,0,step,back);
  if(a<=.001f)return;
  float h=BorrowHeight(0,0,lead,age);
  if(step<.08f||back>.77f){
   Draw(WaitingPose(0,false,fieldArmor),p,h,a);
   return;
  }
  canvas.DrawSetTransform(p,0,V(1,.15f));
  try{canvas.DrawCircle(Vector2.Zero,100*h/370,Alpha(Colors.Black,.39f*a));}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
  BrokenSwordRun(p,h,a);
 }
}
