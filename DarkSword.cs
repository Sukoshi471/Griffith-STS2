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
   BlackSun(root+V(-62,-188),power*(key==89?99:77),power*.68f,u*7,tint);
  Draw(pose,root,310);
  if(pose is 10 or 11)BlackSun(focus,power*(pose==11?14:23),power,8*u,tint);
  if(key==37)return; // The player's block receipt owns the deflection.
  if(beat<0){
   if(!clawBare&&power>.03f){
    var axis=(aim-focus).Normalized().Rotated(d.Angle*(1-wind));
    var crease=focus+axis*(Math.Min(47,focus.DistanceTo(aim)*.16f)*power);
    ClawBrush(focus,crease,8*power,Alpha(riftNight,.86f*power));
    ClawBrush(focus,crease,4*power,Alpha(tint,power));
   }
   return;
  }
  if(SteelBound){
   foreach(var s in steelSamples){
    if(!s.Visible||s.beat>beat)continue;
    float age=s.painted?(float)(clock-s.at):0;
    if(age>=.176f)continue;
    var at=s.point+V(0,HitLevel(s.beat));
    var axis=(at-focus).Normalized();
    var dir=Vector2.Right.Rotated(d.Angle*(s.beat==1?-1:1));
    if(!clawBare&&s.lost>0)DarkContact(d,at,s.beat,age/.176f,swordLink?riftBlood:riftRim);
    // Stamp the palm once. When the fist closes the seam must keep
    // its launch point instead of sliding back with the next pose.
    if(!s.painted)s.launch=focus;
    if(!clawBare){
     float strength=key==32?1f/Math.Max(1,steelSamples.Count):.90f;
     FoldRelay(s.launch,at,s.beat,age,s.Metal,strength);
    }
    FoilReceipt(at,axis,dir,s,age);
    SteelPainted(s);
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
  if(clawBare||clawBrush==null)return;
  float weight=Math.Max(1.5f,width*1.42f);
  var start=BladeEnvelope(p-axis*length+offset*split,weight*1.2f);
  var end=BladeEnvelope(p+axis*length+offset*split,weight*1.2f);
  // Keep the dark fold pinched at both ends. The pale torn lip opens
  // on the side being pulled, never outlining a second straight sword.
  var shoulder=BladeEnvelope(p+offset*width,weight*.58f);
  var lip=p-offset*(width*.47f);
  var upper=BladeEnvelope(lip+axis*(length*.16f),weight);
  var lower=BladeEnvelope(lip-axis*(length*.24f),weight*1.2f);
  ClawBrush(start,upper,weight,Alpha(riftNight,a));
  ClawBrush(lower,end,weight*1.18f,Alpha(riftNight,a));
  ClawBrush(start.Lerp(shoulder,.27f),shoulder,weight*.43f,Alpha(edge,a));
  ClawBrush(shoulder,end,weight*.55f,Alpha(edge,a));
  ClawBrush(shoulder.Lerp(end,.12f),shoulder.Lerp(end,.56f),2.5f,Alpha(dawnPearl,.88f*a));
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
    BlackSun(p,Math.Min(53,-p.Y*.82f)*a,a,-8*t,riftBlood);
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
    else BlackSun(p,Math.Min(31,-p.Y*.82f)*a,a,beat+8*t,edge);
    break;
  }
 }
}
