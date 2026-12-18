namespace WhiteHawk;

public sealed partial class Motion {
 static float ArmorLift(Vector2 home,Vector2 aim,float flight)=>
  flight*(121+Math.Min(35,Math.Abs(aim.X-248*FieldHeight(12)/370-home.X)*.07f));
 // Canonical foot anchor, independent of the crop around each sword pose.
 // All times are actor seconds. back is a linear fraction of the return.
 public static Vector2 ArmorStride(Vector2 home,Vector2 aim,float elapsed,float age,bool final,float back){
  float load=Math.Clamp(elapsed/ArmorPlant,0,1);
  var takeoff=home+V(22*Ease((load-.57f)/.43f)-11*Pulse(load),0);
  float t=Math.Clamp((elapsed-ArmorPlant)/(ArmorWindup-ArmorPlant),0,1);
  var contact=V(aim.X-248*FieldHeight(12)/370,Math.Clamp(aim.Y+162.5f*FieldHeight(12)/370,-85,4));
  float lift=ArmorLift(home,aim,4*t*(1-t));
  var root=takeoff.Lerp(contact,t*(1.35f-.35f*t))-V(0,lift);
  if(elapsed<ArmorWindup)return root;
  float drive=Pulse(age/(final?.121f:.108f));
  root.X+=drive*(final?26:13);
  if(final)root.Y=Mathf.Lerp(root.Y,4,Ease((age-.038f)/.101f));
  float pull=Ease(back);
  return root.Lerp(home,pull)-V(0,26*Pulse(pull));
 }
 public static float ArmorScale(float elapsed,float back)=>
  FieldHeight(12);

 // Horizontal offsets from the painted pelvis to the centre of each crop.
 // The planted boot remains on the floor while the blade changes sides.
 // 108/109/116 have a blade crossing the helm. Keep the contact frames intact.
 public static int ArmorCel(int frame)=>frame switch{108 or 116=>113,109=>114,_=>frame};
 static float ArmorPivot(int frame)=>frame switch{
  108=>37,109=>43,110=>58,111=>73,112=>-48,113=>-47,114=>-33,115=>-21,116=>24,_=>0
 };
 void ArmorGround(int frame,Vector2 root,float height,float a,float rest){
  frame=ArmorCel(frame);
  height=Mathf.Lerp(height,ParkHeight(0,113,FieldSlot(fieldMask,0)),rest);
  var foot=root+V((Mathf.Lerp(ArmorPivot(108),ArmorPivot(113),rest)-ArmorPivot(frame))*height/370,0);
  float tilt=.008f*MathF.Sin((float)clock*2.65f)*rest;
  canvas.DrawSetTransform(foot,tilt);
  Draw(frame,Vector2.Zero,height,a,false);
  canvas.DrawSetTransform(Vector2.Zero);
 }
 void ArmorShade(Vector2 floor,float flight,float rest,float opacity){
  GroundInk(floor,rest>.8f?113:108,550,opacity,false,flight*75);
 }
 static Vector2 ArmorHip(Vector2 home,Vector2 aim,float elapsed){
  var root=ArmorStride(home,aim,elapsed,0,false,0);
  float t=Math.Clamp((elapsed-ArmorPlant)/(ArmorWindup-ArmorPlant),0,1);
  return root+V(37,Mathf.Lerp(-132,-114,t))*(ArmorScale(elapsed,0)/370);
 }
}

