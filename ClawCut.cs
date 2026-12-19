namespace WhiteHawk;
public sealed partial class Motion {
 // Effect coordinates are relative to the combat floor. Only the falling
 // tail of a cut is compressed here. Leave the measured weapon and victim
 // unchanged. The tangent matches the original at the start of the bend.
 public static Vector2 BladeEnvelope(Vector2 p,float width){
  float limit=-Math.Max(8,4+1.08f*width);
  float down=p.Y-limit+25;
  if(down>0)p.Y=limit-625/(25+down);
  return p;
 }
 public static Vector2 DawnCutPoint(Vector2 p,float angle,float length,float bend,float u,float width){
  var axis=Vector2.Right.Rotated(angle);
  return BladeEnvelope(p+axis*(length*u)+axis.Orthogonal()*(bend*u*u),width);
 }
 // The trailing and leading edges slide over a single changing tangent.
 // A woven gold underside stays a beat after the short white crest.
 void DawnStroke(Vector2 p,float angle,float length,float bend,float width,float t,float weight=1){
  if(clawBare||clawBrush==null||t<0||t>=1)return;
  float f=weight*(1-Ease(t));
  if(f<.012f)return;
  float size=width*(.21f+.79f*f);
  float from=-1+.94f*Ease(t/.86f);
  float to=.16f+.84f*Ease(t/.42f);
  Vector2 Point(float u)=>DawnCutPoint(p,angle,length,bend,u,size*1.2f);
  var heel=Point(from);
  var lip=Point(to);
  var middle=Point((from+to)*.5f);
  var broad=heel.Lerp(middle,.18f);
  var edge=lip.Lerp(middle,.13f);
  ClawBrush(heel,middle.Lerp(lip,.42f),size*1.18f,Alpha(dawnSteel,.93f*f));
  ClawBrush(heel.Lerp(middle,.71f),lip,size*.95f,Alpha(dawnGold,.88f*f));
  ClawBrush(broad,middle.Lerp(edge,.14f),size*.64f,Alpha(dawnGold,f));
  float hot=1-Ease(t/.51f);
  if(hot>.01f){
   ClawBrush(broad.Lerp(middle,.23f),edge,size*.39f,Alpha(dawnPearl,hot*weight));
   ClawBrush(middle,lip,size*.23f,Alpha(dawnPearl,f));
  }
 }
}
