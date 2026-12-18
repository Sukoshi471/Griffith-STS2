namespace WhiteHawk;
public sealed partial class Motion {
 // The impact hold belongs to the actor only. Dust and steel continue in real time.
 public static float GreatswordTime(float age,bool metal){
  if(age<=0||age>=.144f)return age;
  float hold=metal?.037f:.023f;
  return .144f*Math.Max(0,age-hold)/(.144f-hold);
 }
 public static float GreatswordLean(float entry,float age,int index,bool metal,bool last){
  if(age<0){
   float load=Ease((entry-.38f)/.36f);
   return -.084f*load+.122f*Ease((entry-.855f)/.145f);
  }
  float sign=(index&1)==0?1:-1;
  float t=GreatswordTime(age,metal);
  float travel=metal?-.064f:last?.049f:.033f;
  return sign*(.038f+travel*Ease(t/.049f))*(1-Ease((t-.052f)/.087f));
 }
}
