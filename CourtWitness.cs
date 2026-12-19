namespace WhiteHawk;
public sealed partial class Motion {
 PlateLoad witnessRequest;
 Texture2D witnessSheet;
 // The hem of the robe and the planted toe are the roots, not the
 // midpoint of a rectangle containing a wing. A closing wing never
 // changes the footprint or displaces the other side of the body.
 static readonly CouncilGripPose[] witnessPoses=[
  new(new(10,20,484,362),new(254,366),new(194,201),.481f),
  new(new(508,17,497,364),new(755,366),new(626,188),.480f),
  new(new(1014,36,519,345),new(1269,365),new(1114,351),.487f),
  new(new(74,397,294,601),new(187,986),new(191,503),.454f),
  new(new(421,389,563,609),new(566,986),new(511,524),.453f),
  new(new(991,389,539,610),new(1126,986),new(1209,527),.454f)
 ];
 // The body answers during the hand-over, *before* a damage command.
 // Release the speaker to the attack atlas when a real move owns the arm.
 public static int MantlePose(int who,bool live,bool leaving,float age,float open,float rise,float wound){
  if(who is not (1 or 2))return -1;
  if(wound>=0&&wound<.191f)return who==1?2:5;
  if(rise<.73f)return who==1?rise<.409f?2:0:rise<.246f?5:3;
  if(who==1){
   if(live)return age<.151f?0:1;
   if(leaving&&age<.166f)return 2;
   if(open<1.12f)return 1;
   if(open<1.47f)return 2;
   return 0;
  }
  if(live)return age<.083f?3:4;
  if(leaving&&age<.196f)return 5;
  return open>1.364f&&open<2.104f?4:3;
 }
 // Only the cloth opens. Set the eye line up when the near bank leans
 // toward the empty seat. The distant shoulder takes the weight on return.
 bool DrawMantle(int i,Vector2 foot,float tilt,float age,float t,bool acts,Color shade){
  if(witnessSheet==null||i is not (1 or 2)||acts||HasClash(i))return false;
  bool speaks=visitor==i;
  bool leaves=outgoing==i;
  float wound=speaks?(float)(clock-hurt):1;
  int f=MantlePose(i,speaks,leaves,age,t,RiseTime,wound);
  // Each witness absorbs the return of its own anchor once.
  // No strike clip is launched here.
  if(threads==1&&former==2&&i==2&&TollAge is >.065f and <.416f)f=5;
  if(threads==0&&former==1&&i==1&&HasClash(3))f=2;
  if(f<0)return false;
  var g=witnessPoses[f];
  float shock=Pulse(wound/.233f);
  if(i==1){
   // Clasped hands separate for the new turn. One forearm arrests the
   // fall instead of shaking the whole group on a hit.
   float sink=Pulse((t-1.03f)/.467f);
   tilt+=.031f*sink-.071f*shock+(speaks?.036f*Pulse(age/.307f):0);
  }else{
   tilt+=.092f*shock-(speaks?.064f*Pulse(age/.283f):0);
   // During the reveal the forward wing must clear the neighbouring
   // cowl. Both poses keep their planted foot and face on the same side.
  }
  canvas.DrawSetTransform(foot,tilt);
  canvas.DrawTextureRectRegion(witnessSheet,new Rect2((g.Region.Position-g.Sole)*g.Scale,g.Region.Size*g.Scale),g.Region,shade);
  canvas.DrawSetTransform(Vector2.Zero);
  courtPins[i]=foot+((g.Hand-g.Sole)*g.Scale).Rotated(tilt);
  return true;
 }
}
