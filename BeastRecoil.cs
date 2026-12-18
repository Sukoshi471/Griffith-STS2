namespace WhiteHawk;

public sealed partial class Motion {
 // Local displacement only: VanguardCarry already supplies the long
 // horizontal slide. Each lobe has zero velocity at both endpoints.
 static float BeastLobe(float age,float start,float peak,float end){
  if(!(age>start&&age<end))return 0;
  return age<peak?Ease((age-start)/(peak-start)):Ease((end-age)/(end-peak));
 }
 public static Vector2 BeastRecoil(bool beast,int index,float age,bool last,bool metal){
  if(!(age>0&&age<.132f))return Vector2.Zero;
  float side=(index&1)==0?1:-1;
  float weight=last?1.18f:1;
  if(beast){
   // Both forelegs take the load. A blocked rake pushes the planted
   // claws back sooner; the hindquarters lift only after the chest sinks.
   float load=BeastLobe(age,0,metal?.031f:.047f,last?.106f:.094f);
   float rise=BeastLobe(age,.061f,last?.108f:.098f,.132f);
   return V((metal?-4.8f:2.7f*side)*load+(metal?1.5f:-.9f*side)*rise,
    (metal?5.6f:7.3f)*load*weight-(last?1.6f:2.5f)*rise);
  }
  // The sabre binds, then the supporting heel checks the backhand.
  float check=BeastLobe(age,0,metal?.018f:.027f,metal?.054f:.069f);
  float heel=BeastLobe(age,.034f,last?.088f:.076f,.132f);
  return V((metal?-5.5f:3.4f*side)*check*weight+(metal?2.1f:-1.6f*side)*heel,
   (side>0?3.3f:1.9f)*check*weight-(metal?1.9f:1.3f)*heel);
 }
 public static float BeastTilt(bool beast,int index,float age,bool last,bool metal){
  if(!(age>0&&age<.132f))return 0;
  // Godot rotates around the planted foot before the atlas mirror.
  // Positive pitch leans toward the enemy even for the left-facing sheet.
  float hand=(index&1)==0?1:-.76f;
  float lean=beast?(metal?-.021f:.024f*hand):(metal?-.042f:.036f*hand);
  float peak=beast?(metal?.043f:.056f):(metal?.024f:.034f);
  float turn=BeastLobe(age,0,peak,beast?.099f:.072f);
  float unwind=BeastLobe(age,peak+.013f,beast?.109f:.089f,.132f);
  return lean*((last?1.13f:1)*turn-(last?.23f:.39f)*unwind);
 }
}
