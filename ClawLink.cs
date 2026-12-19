namespace WhiteHawk;

public sealed partial class Motion {
 // The third beat belongs to the card. The amber edge is a single follow-
 // through on its existing mark, with no second actor, weapon or hit.
 public static float ClawLinkOpacity(float age)=>age<0||age>=.22f?0:1-Ease((age-.028f)/.192f);
 void ClawBackdrop(){
  if(clawBare||form>=3||dead>=0||clawForms[2]!=ClawLook||talonBeat!=3)return;
  float t=(float)(clock-clawEchoAt);
  float a=ClawLinkOpacity(t);
  if(a<.005f||clawDamage[2].lost<=0)return;
  // Only the exposed outer edge of the last cut survives the return.
  var at=ClawMark(2);
  var d=clawStroke[2];
  var n=d.Orthogonal();
  float sweep=Ease(t/.16f);
  var heel=ClawFloorTip(at+d*(4+28*sweep)-n*5,15*a);
  var point=ClawFloorTip(at+d*(31+17*sweep)+n*6,15*a);
  ClawBrush(heel,point,15*a,Alpha(midnight,.67f*a));
  ClawBrush(heel+n*4,point,5*a,Alpha(form==1?riftBlood:foilSun,.73f*a));
 }
}
