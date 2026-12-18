namespace WhiteHawk;
public sealed partial class Motion {
 // The command owns hit timing. Never play a predicted end beat, even if an
 // earlier blow killed the enemy. Intermediate pulses fit a .06s cadence.
 public static float DescentImpact(int key,int beat,int count,float age){
  if(beat<0||beat>=count||age<0||age>=.43f)return 0;
  float span=key switch{19=>.237f,83 when beat<count-1=>.094f,83=>.304f,_=>.326f};
  return 1-Ease(age/span);
 }
 public static Vector2 DescentPoint(int key,Vector2 aim,int beat,float wind,float age){
  if(beat>=0&&age>=0)return aim;
  float w=Math.Clamp(wind,0,1);
  return key switch{
   19=>aim-V(0,49+158*(1-w*w)),
   83=>aim+V(0,67+78*(1-Ease(w))),
   _=>aim-V(0,68+292*(1-w*w*w))
  };
 }
 void DescentInk(int key,Vector2 aim,List<Vector2> targets,int beat,int count,float wind,float age){
  if(count<=0||beat>=count||age>=.43f)return;
  bool hit=beat>=0&&age>=0;
  float w=hit?1:Math.Clamp(wind,0,1);
  float t=hit?age:0;
  float alpha=Ease(w/.24f)*(1-Ease((t-.17f)/.26f));
  if(alpha<.003f)return;
  float force=DescentImpact(key,beat,count,age);
  var point=DescentPoint(key,aim,beat,w,age);
  if(key==19)FoldWings(point,w,t,force,alpha,hit);
  if(key==83)AbyssGrip(point,beat,count,w,t,force,alpha);
  if(key==91)HeavenFall(aim,targets,beat,w,t,force,alpha);
 }
 // Foreshortened bat-wing panels. The long outer rib leads the closing
 // gesture; the inner ribs keep unfolding after the leading edges meet.
 void FoldWings(Vector2 point,float w,float t,float force,float alpha,bool hit){
  float open=Ease(t/.25f);
  float reach=Ease(w);
  var crown=point-V(0,hit?117:66);
  BlackSun(crown,(27+16*force)*reach,alpha,w*5+t*9,riftBlood);
  for(int side=-1;side<=1;side+=2){
   var shoulder=crown+V(6*side,10);
   var joint=crown+V(side*(94+69*(1-reach)+56*open),-55+62*reach+16*open);
   var wrist=joint+V(side*(65-47*reach+82*open),119+46*reach);
   var prev=wrist;
   for(int j=0;j<5;j++){
    float q=(j+1)/5f;
    var finger=point+V(side*((163-142*q)*(1-.56f*reach)+84*(1-reach)+open*(185-98*q)),
                        18+q*128+33*Pulse(q)-45*open);
    var root=joint.Lerp(shoulder,q*.34f);
    var notch=prev.Lerp(finger,.53f).Lerp(root,.16f);
    var shadow=Alpha(j%2==0?riftNight:new Color("261432"),alpha*(.84f-.38f*open));
    canvas.DrawColoredPolygon([root,prev,notch],shadow);
    canvas.DrawColoredPolygon([root,notch,finger],shadow);
    canvas.DrawLine(root,finger,Alpha(riftRim,alpha*(.42f+.36f*force)),2,true);
    canvas.DrawPolyline([prev,notch,finger],Alpha(new Color("af4b77"),alpha),1.4f,true);
    prev=finger;
   }
   canvas.DrawColoredPolygon([shoulder,joint,wrist],Alpha(riftNight,.85f*alpha));
   canvas.DrawPolyline([shoulder,joint,wrist],Alpha(riftRim,alpha),3,true);
   if(!hit)continue;
   var axis=V(side*.52f,.855f);
   var corner=point+axis.Orthogonal()*side*61*open;
   var end=corner+axis*181;
   canvas.DrawColoredPolygon([corner-axis*139,end,corner-V(17*side,0)],Alpha(riftBlood,force));
   canvas.DrawLine(corner-axis*139,end,Alpha(Colors.White,force),2,true);
  }
  if(hit&&force>.02f)BlackSun(point,57*force,force,t*16,riftRim);
 }
 // Finger chains have fixed phalanx lengths. The knuckles flex before the
 // tips; the thumb opposes the four fingers from the other side of the palm.
 static readonly float[] abyssDigits=[73,97,106,93,86];
 void AbyssGrip(Vector2 point,int beat,int count,float w,float t,float force,float alpha){
  bool hit=beat>=0,last=beat==count-1;
  float progress=hit?(beat+1f)/count:0;
  float crush=last?Ease(t/.063f)*(1-Ease((t-.166f)/.24f)):0;
  float sink=last?Ease((t-.145f)/.28f):0;
  // Keep the opening at floor level while the forearm rises out of it.
  var wrist=V(point.X+18,Math.Min(27,point.Y+183));
  var palm=point+V(-18+9*progress,85-21*force);
  palm.Y=Math.Min(wrist.Y-5,palm.Y);
  palm=palm.Lerp(wrist-V(20,5),sink);
  var soot=new Color("1e111b");
  var coal=new Color("ef7136");
  var edge=new Color("ffb76c");
  var shadow=Alpha(soot,alpha*.92f);
  canvas.DrawSetTransform(wrist,-.09f,V(1,.17f));
  canvas.DrawCircle(Vector2.Zero,148*w,Alpha(riftNight,.8f*alpha));
  canvas.DrawArc(Vector2.Zero,150*w,0,Mathf.Tau,40,Alpha(coal,alpha),4,true);
  canvas.DrawSetTransform(Vector2.Zero);
  canvas.DrawColoredPolygon([wrist-V(59,0),palm-V(70,15),palm+V(56,-16),wrist+V(61,0)],shadow);
  canvas.DrawLine(wrist+V(61,0),palm+V(56,-16),Alpha(coal,alpha),3,true);
  canvas.DrawColoredPolygon([palm+V(-47,35),palm+V(-78,-34),palm+V(-34,-52),
   palm+V(51,-39),palm+V(72,1),palm+V(34,37)],shadow);
  int pulse=beat<0?-1:(beat*3)%5;
  for(int j=0;j<5;j++){
   bool thumb=j==4;
   var basePt=palm+(thumb?V(54,1):V(-62+j*33,-31-13*Pulse(j/3f)));
   float angle=thumb?-.56f:-2.17f+j*.271f;
   float bend=.18f+.26f*progress+.59f*crush+(pulse==j?.53f*force:0);
   float sign=thumb?-1:1;
   var p=basePt;
   for(int k=0;k<3;k++){
    float flex=bend*(k==0?.23f:k==1?1.28f:2.3f);
    var axis=Vector2.Right.Rotated(angle+sign*flex);
    var normal=axis.Orthogonal()*(thumb?14-k:12-k);
    var q=p+axis*abyssDigits[j]*(k==0?.46f:k==1?.30f:.24f);
    var bevel=normal*.88f;
    canvas.DrawColoredPolygon([p-normal,p+normal,q+bevel,q-bevel],shadow);
    canvas.DrawCircle(q,bevel.Length(),shadow);
    canvas.DrawLine(p-normal*sign,q-bevel*sign,Alpha(j==pulse?edge:coal,alpha*.84f),2,true);
    p=q;
   }
  }
  if(!hit)return;
  var sun=point-V(0,22);
  BlackSun(sun,(last?65:29)*force,alpha,progress*8,coal);
  if(force<.01f)return;
  int rays=last?13:5;
  for(int i=0;i<rays;i++){
   var d=Vector2.Right.Rotated(beat*2.4f+i*Mathf.Tau/rays);
   var end=sun+d*((last?172:106)*(1-.35f*force));
   var splinter=end-d*(force*61);
   canvas.DrawColoredPolygon([end,splinter,splinter+d.Orthogonal()*7],Alpha(i%2==0?edge:riftBlood,force));
  }
 }
 void HeavenFall(Vector2 aim,List<Vector2> targets,int beat,float w,float t,float force,float alpha){
  // Only the light columns repeat per target. The crown, winged fan and
  // drifting pinions are a single shared effect regardless of enemy count.
  int total=targets?.Count??0;
  var center=total==0?aim:targets[0];
  float left=center.X,right=center.X;
  for(int i=1;i<total;i++){
   left=Math.Min(left,targets[i].X);right=Math.Max(right,targets[i].X);
   center.Y=Math.Min(center.Y,targets[i].Y);
  }
  center.X=(left+right)*.5f;
  center.Y-=231;
  float spread=Ease(w/.79f);
  float flutter=Ease(t/.43f);
  for(int side=-1;side<=1;side+=2){
   for(int j=0;j<7;j++){
    var axis=Vector2.Right.Rotated(-.82f+j*.171f+.45f*flutter);
    axis.X*=side;
    var start=center+V(side*(22+j*2),j*3-10)+axis*(19+flutter*(74+11*j));
    start.Y+=flutter*flutter*(73+9*j);
    var mid=start+axis*(39*spread);
    var n=axis.Orthogonal()*(8*spread);
    var end=start+axis*((133-10*j)*spread);
    canvas.DrawColoredPolygon([start,mid+n,end,mid-n],Alpha(j%2==0?dawnPearl:dawnGold,alpha*.88f));
   }
  }
  canvas.DrawArc(center,44+19*force,0,Mathf.Tau,36,Alpha(dawnGold,alpha),4,true);
  DawnGlint(center,alpha,43+33*force);
  for(int i=0;i<Math.Max(total,1);i++){
   var mark=total==0?aim:targets[i];
   var stop=DescentPoint(91,mark,beat,w,t);
   var beam=mark-V(-46,426);
   var end=stop+V(0,beat<0?0:104*Ease(t/.083f));
   float width=(total>3?23:39)*force+4;
   var n=V(width,0);
   canvas.DrawColoredPolygon([beam-n*.33f,beam+n*.33f,end+n,end-n],Alpha(dawnGold,.42f*alpha));
   canvas.DrawLine(beam,end,Alpha(dawnPearl,alpha),width*.43f,true);
   if(beat<0||force<.01f)continue;
   var ray=V((total>3?69:100)*force,0);
   canvas.DrawColoredPolygon([mark-ray,mark-V(0,11),mark+ray,mark+V(0,11)],Alpha(dawnPearl,force));
   canvas.DrawArc(mark,16+67*(1-force),.16f,Mathf.Pi-.16f,14,Alpha(dawnGold,force),3,true);
  }
 }
}
