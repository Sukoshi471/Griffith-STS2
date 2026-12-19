namespace WhiteHawk;
public sealed partial class Motion {
 // One to three vane-shaped score marks, offset clear of the enemy's
 // vertical intent / damage / health lane. A fork marks the extra beat.
 public static Vector2 ClawNotch(int count,int index,float age){
  count=Math.Clamp(count,1,3);
  index=Math.Clamp(index,0,count-1);
  float draw=1-Ease(age/.119f);
  return V(-81-13*draw+(index-(count-1)*.5f)*(17+3*draw),-21+5*draw);
 }
 static readonly Color clawBlack=new("160f20"),clawBlood=new("ff7560"),
  clawLilac=new("a79be6"),clawLinen=new("ffe4b3"),clawMail=new("92badd");
 void ClawSight(Vector2 target,int count,int look,float age,float fade,bool releasing,bool bonus=true){
  float a=Math.Clamp(fade,0,1);
  if(a<.002f||!target.IsFinite())return;
  count=Math.Clamp(count,1,3);
  var trim=look switch{1=>clawBlood,2=>foilSun,3=>clawLinen,4=>clawMail,_=>foilSky};
  var ink=Alpha(clawBlack,.93f*a);
  float draw=Ease(age/.119f);
  float retreat=releasing?1-a:0;
  var drift=V(-18*retreat,6*retreat);
  for(int i=0;i<count;i++){
   var p=target+ClawNotch(count,i,age)+drift;
   bool earned=bonus&&i==2;
   var tip=p+V(7,-10-(earned?5:0));
   var heel=p+V(-6,10);
   var spine=p+V(-3,-3);
   var ridge=p+V(4,3);
   var light=Alpha(earned?foilSun:trim,a);
   canvas.DrawLine(heel,tip,ink,8,true);
   canvas.DrawColoredPolygon([heel,spine,tip,ridge],light);
   canvas.DrawLine(heel,tip,Alpha(foilIvory,a),1.45f,true);
   if(earned){
    canvas.DrawLine(heel+V(5,0),ridge+V(4,-3),ink,5,true);
    canvas.DrawLine(heel+V(5,0),ridge+V(4,-3),light,2,true);
   }
  }
  if(clawBare)return;
  // A matched pair of pinions closes on the aim point and then stays still.
  // No circles, motion loop or persistent path when the cursor leaves.
  for(int side=-1;side<=1;side+=2){
   var at=target+V(side*(35+18*(1-draw)+25*retreat),0);
   var t=at+V(side*(18+6*draw),-12);
   var heel=at+V(side*10,8);
   canvas.DrawPolyline([t,at,heel],ink,5,true);
   ClawBrush(at,t,4,Alpha(trim,a));
   canvas.DrawPolyline([t,at,heel],Alpha(foilIvory,a),1.4f,true);
  }
 }
}
