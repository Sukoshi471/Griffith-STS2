namespace WhiteHawk;
public sealed partial class Motion {
 // Pickup, lock, anticipation, approach, contact, recoil, recovery. 11 folds
 // the wings around the fist; 10 opens them as the wrist turns outwards.
 static readonly Dictionary<int,int[]> darkPhrases=new(){
  [0]=[93,9,11,9,10,9,93],  [3]=[9,11,11,9,10,10,94],
  [11]=[94,9,9,11,10,11,93], [28]=[95,11,9,10,11,11,9],
  [29]=[9,11,11,11,10,11,94], [30]=[93,9,95,11,9,10,93],
  [32]=[94,11,11,9,10,10,95], [35]=[9,11,10,11,10,9,94],
  [37]=[93,11,9,11,11,11,9], [68]=[95,9,11,10,11,9,93],
  [89]=[94,11,9,11,10,11,9]
 };
 public static int DarkSwordFrame(int key,int phase,int beat=0){
  if(key==89&&beat==1&&phase is 4 or 5)return phase==4?11:9;
  return darkPhrases.TryGetValue(key,out var poses)?poses[Math.Clamp(phase,0,6)]:9;
 }
 static Vector2 DarkTravel(int key,float wind,float release,float back){
  float rise=Ease(wind),snap=1-Ease(release/.10f);
  var delta=key switch{
   0=>V(-9+23*snap,-7),
   3=>V(-22+72*Ease(wind*3-2),-26),
   11=>V(12,-14*Pulse(wind)),
   28=>V(-16+19*snap,-82+54*snap),
   29=>V(-32+32*snap,-5),
   30=>V(-40+153*Ease(wind*2-1),-42*Pulse(wind)-12),
   32=>V(18,-53),
   35=>V(65-35*Pulse(wind),-28-29*snap),
   37=>V(-29,0),
   68=>V(39-61*snap,-21),
   _=>V(32*snap,-54+24*snap)
  };
  return delta*rise*(1-back);
 }
 void DarkSword(Duel d,Vector2 origin,Vector2 aim,float u){
  int hits=main.Hits,key=d.Key;
  float first=d.Contact(0,hits),last=d.Contact(hits-1,hits);
  int beat=-1;
  while(beat+1<hits&&(!steelSync||beat+1<steelNext)&&u>=d.Contact(beat+1,hits))beat++;
  float wind=Math.Clamp(u/first,0,1);
  float release=beat<0?-.1f:(u-d.Contact(beat,hits))*main.Duration;
  float back=Ease((u-last)/(1-last)*1.67f-.67f);
  int phase=beat<0?(wind<.31f?1:wind<.69f?2:3):release<.063f?4:release<.123f?5:6;
  int pose=DarkSwordFrame(key,phase,Math.Max(0,beat));
  // The end of the coil is continuous with the contact frame, even if
  // BeforeDamage holds the character at the end of the approach.
  var root=origin+DarkTravel(key,wind,beat<0?.10f*(1-Ease((wind-.76f)/.24f)):release,back);
  var focus=root+(pose==10?V(125,-279):pose==11?V(78,-239):V(68,-239));
  float power=Ease(wind/.62f)*(1-back);
  var tint=main.Metal?new Color("c7daff"):swordLink?riftBlood:riftRim;
  if(key is 30 or 35){
   float drift=Pulse((wind-.29f)/.71f);
   if(drift>.01f){
    DarkMantle(root,key,drift,swordLink);

   }
  }
  if(key is 28 or 32 or 89)
   BlackSun(root+V(0,-219),power*(key==89?114:86),power*.83f,u*7,tint);
  Draw(pose,root,310);
  if(pose is 10 or 11)BlackSun(focus,power*(pose==11?14:23),power,8*u,tint);
  if(pose is 9 or 10 or 11){
   var eye=root+(pose==9?V(68,-239):pose==10?V(34,-275):V(47,-273));
   canvas.DrawLine(eye-V(15*power,0),eye+V(8*power,0),Alpha(riftBlood,power),2,true);
  }
  if(key==37){
   // This sword technique only grants block. The wing catches a deflected
   // edge in front of the caster; nothing is drawn on the opponent.
   var guard=root+V(7,-163);
   for(int j=0;j<3;j++){
    float arc=power*(1.24f-.18f*j);
    if(arc<.01f)continue;
    canvas.DrawArc(guard,97+15*j,-arc,arc,24,Alpha(j==1?Colors.White:tint,power),4-j,true);
   }
   return;
  }
  if(beat<0){
   // First half of the fold stops well inside the caster's lane.
   if(power>.03f){
    var ray=(aim-focus).Normalized().Rotated(d.Angle*(1-wind));
    var hinge=focus+ray*power*Math.Min(73,focus.DistanceTo(aim)*.25f);
    canvas.DrawLine(focus,hinge,Alpha(tint,power),2,true);
    canvas.DrawLine(hinge,hinge+ray.Orthogonal()*22*power,Alpha(Colors.White,power),1.5f,true);
   }
   return;
  }
  for(int i=0;i<=beat;i++){
   float t=SteelAge(i,(u-d.Contact(i,hits))*main.Duration)/.176f;
   if(t<0||t>=1)continue;
   if(key==32&&main.Targets.Count!=0){
    foreach(var target in main.Targets)DarkContact(d,target,i,t,tint);
   }else DarkContact(d,SteelPoint(i,aim)+V(0,HitLevel(i)),i,t,SteelPlate(i)?new Color("c7daff"):swordLink?riftBlood:riftRim);
  }
 }
 // A crease tapers to zero at both ends. The two sides separate along the
 // normal, so a parry can kink the ray without rotating the target sprite.
 void DarkCrease(Vector2 p,float angle,float length,float split,float width,float a,Color edge){
  if(a<.01f)return;
  var axis=Vector2.Right.Rotated(angle);
  var offset=axis.Orthogonal();
  var start=p-axis*length+offset*split;
  var end=p+axis*length+offset*split;
  var upper=p+offset*width;
  var lower=p-offset*width;
  canvas.DrawColoredPolygon([start,upper,lower],Alpha(riftNight,a));
  canvas.DrawColoredPolygon([end,lower,upper],Alpha(riftNight,a));
  canvas.DrawPolyline([start,upper,end],Alpha(edge,a),3,true);
  canvas.DrawPolyline([start,lower,end],Alpha(Colors.White,.83f*a),1.25f,true);
 }
 void DarkContact(Duel d,Vector2 p,int beat,float t,Color edge){
  float r=Ease(t),a=1-r,spread=Ease(t/.36f);
  if(a<.01f)return;
  float length=62+86*spread;
  switch(d.Key){
   case 0: // A single near-horizontal pressure cut.
    DarkCrease(p,d.Angle,length,3,8*a,a,edge);
    break;
   case 3: // Two sides of a broken line pull away from the same point.
    for(int s=-1;s<=1;s+=2)
     DarkCrease(p+V(s*42*spread,s*23*r),d.Angle,length*.71f,s*29,12*a,a,edge);
    break;
   case 11: // A needle-thin gap closes vertically.
    DarkCrease(p,d.Angle,99+19*r,0,21*a*a,a,edge);
    break;
   case 28: // The elevated caster clenches his fist and collapses the seam.
    DarkCrease(p,d.Angle,200-100*r,-42*a,29*a,a,edge);
    BlackSun(p,53*a,a,-8*t,riftBlood);
    break;
   case 29: // A reflected ray hinges at the target.
    DarkCrease(p,d.Angle-1.1f*r,length,-94*spread,12*a,a,edge);
    break;
   case 30: // Slip through three displaced planes.
    for(int j=-1;j<=1;j++)
     DarkCrease(p+V(121*r-32*j,j*27),.03f,length,0,j==0?10*a:3*a,a,edge);
    break;
   case 32:
    DarkCrease(p,d.Angle-.48f*r,164,89*spread,15*a,a,edge);
    DarkCrease(p+V(31,21),d.Angle-.48f*r,127,62*spread,4*a,a,edge);
    break;
   case 35:
    for(int s=-1;s<=1;s+=2)
     DarkCrease(p+V(s*16*r,0),s*d.Angle,length,s*28,11*a,a,s==1?edge:riftBlood);
    break;
   case 68: // Opposed blades are drawn back in opposite directions.
    for(int s=-1;s<=1;s+=2)
     DarkCrease(p+V(s*46*r,-s*67*r),d.Angle+s*.16f,115,0,13*a,a,edge);
    break;
   case 89:
    float angle=beat switch{0=>d.Angle,1=>-d.Angle,_=>Mathf.Pi*.5f};
    DarkCrease(p,angle,length*(beat==2?1.4f:1),beat==1?51:-51,19*a,a,edge);
    if(beat==2)RiftClaw(p,2,t);
    else BlackSun(p,31*a,a,beat+8*t,edge);
    break;
  }
 }
}
