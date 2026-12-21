namespace WhiteHawk;
public sealed partial class Motion {
 // The impact hold belongs to the actor only. Dust and steel continue in real time.
 public static float GreatswordTime(float age,bool metal){
  if(age<=0||age>=.144f)return age;
  float hold=metal?.051f:.030f;
  return .144f*Math.Max(0,age-hold)/(.144f-hold);
 }
 public static float GreatswordLean(float entry,float age,int index,bool metal,bool last){
  if(age<0){
   float load=Ease((entry-.38f)/.33f);
   return .042f*Pulse(entry/.46f)-.094f*load+.132f*Ease((entry-.785f)/.215f);
  }
  float sign=(index&1)==0?1:-1;
  float t=GreatswordTime(age,metal);
  float travel=metal?-.082f:last?.054f:.033f;
  return sign*(.038f+travel*Ease(t/.078f))*(1-Ease((t-.09f)/.119f));
 }
 // Measured front boot relative to each cel's crop centre. Use the boot on
 // the contact drawing as the reference and release it on the way home.
 public static float PursuitBrace(int pose,float entry,float back){
  float dx=pose switch{19=>-31,20=>-37,21=>-40,23=>-8,25=>-17,_=>0};
  return dx*(339f/370)*Ease((entry-.38f)/.21f)*(1-Ease(back/.53f));
 }
 // Let the blade tip continue around the wrist after impact. An intact
 // shield pushes it up. A break goes through, with a longer initial bind.
 public static float PursuitRelease(float time,bool stopped,bool rising){
  float travel=Ease((time-.012f)/.085f);
  return (rising?-1:1)*(stopped?-.19f:1)*travel;
 }
}
