namespace WhiteHawk;
public sealed partial class Motion {
 // These actions supply resources. The dragon's end-turn retaliation and
 // the knight's sword echo belong to separate gameplay hooks.
 internal static void ScoutMoved(Creature owner,int moved)=>Try(owner,m=>{
  var tr=m.SupportTrack(10);
  if(tr.Id==10&&tr.Clip!=null)tr.Milled=Math.Clamp(moved,0,2);
 });
 static readonly float SupportBeat=AttackContact(0,1);
 public static int ApostleSupportFrame(int id,bool beast,float u){
  if(id==11&&beast)return 135+Math.Clamp((int)(u*9),0,8);
  int key=id switch{
   8=>u<.22f?0:u<SupportBeat||u>.88f?1:2,
   9=>beast||u<.19f||u>.81f?0:1,
   10=>u<.16f||u>=.79f?0:u<HunterRelease?1:2,
   11=>u<.24f||u>.89f?0:u<.48f||u>.78f?1:2,
   _=>-1
  };
  return key<0?-1:(beast?126:48)+(id-8)*3+key;
 }
 void ApostleSupport(Track tr,Vector2 p,float u,float a){
  int id=tr.Id;
  bool beast=tr.Clip==Clips.Ascended[id-7];
  int frame=ApostleSupportFrame(id,beast,u);
  if(id==10&&tr.Milled==0&&u>=HunterRelease)frame=beast?132:54;
  var ink=new Color(tr.Clip.Ink);
  // Common reference height per row; atlas cropping changes with the pose.
  float scale=FormScale(frame);
  float height=scale*(frame is >=48 and <=50?352:Frames.Regions[frame].Size.Y);
  switch(id){
   case 8:CrystalGuard(frame,p,height,beast,u,ink,a);break;
   case 9:MoonLance(frame,p,height,beast,u,ink,a);break;
   case 10:HunterSignal(frame,p,height,beast,u,a,Math.Clamp(tr.Milled,0,2));break;
   case 11:ShroudGift(frame,p,height,beast,u,ink,a,scale);break;
  }
 }
 void CrystalGuard(int frame,Vector2 p,float h,bool beast,float u,Color ink,float a){
  float plant=Ease((u-.28f)/.28f);
  var foot=p+V((beast?18:32)*plant,0);
  Draw(frame,foot,h,a);
  // The facets lock at the shield's foot and grow toward its upper rim.
  float t=(u-SupportBeat)/(1-SupportBeat);
  var basePt=foot+V((beast?137:126)*FormScale(frame),-5);
  if(t>=0){IronSparks(basePt,t,ink,a,beast?11:6);GuardLink(foot,t,ink,a);}
  if(u<.34f)return;
  int count=beast?5:3;
  for(int i=0;i<count;i++){
   float f=i-(count-1)*.5f;
   float rise=Ease((u-.34f-Math.Abs(f)*.038f)/.26f);
   if(rise<.018f)continue;
   var root=basePt+V(21*f,-6*Math.Abs(f));
   var crown=root+V(13*f-16,-(beast?297:231)*rise*(1-.15f*Math.Abs(f)));
   var mid=root.Lerp(crown,.69f);
   var left=mid-V(14,0);var right=mid+V(14,0);
   float alpha=a*(1-Ease((u-.75f)/.25f));
   canvas.DrawColoredPolygon([root,left,crown],Alpha(beast?new Color("932e31"):new Color("463138"),alpha*.81f));
   canvas.DrawColoredPolygon([root,crown,right],Alpha(ink,alpha*.39f));
   canvas.DrawPolyline([left,crown,right,root],Alpha(ink,alpha),2.5f,true);
   var glint=root.Lerp(crown,Math.Clamp(t*1.8f,0,1));
   if(t>=0)canvas.DrawLine(glint,glint.Lerp(crown,.36f),Alpha(Colors.White,alpha),3,true);
  }
 }
 void MoonLance(int frame,Vector2 p,float h,bool beast,float u,Color ink,float a){
  // Brace the lance, then send strength to the leader. Only the echo
  // commits the mounted thrust to an enemy.
  Draw(frame,p,h,a);
  if(u<.28f)return;
  var tip=p+V(24,-Math.Min(310,h*.82f));
  float t=(u-SupportBeat)/(1-SupportBeat);
  if(u<.8f){
   float b=Pulse((u-.28f)/.52f);
   canvas.DrawArc(tip,29+19*b,-2.96f,-.16f,22,Alpha(ink,a*b),3,true);
   canvas.DrawPolyline([tip+V(-24,14),tip-V(0,8),tip+V(24,14)],Alpha(Colors.White,a*b),4,true);
  }
  if(t<0)return;
  var point=tip.Lerp(V(0,-243),Ease(t/.83f))-V(0,95*Pulse(t/.83f));
  for(int i=0;i<(beast?3:2);i++){
   var peak=point+V(0,17*i);
   var l=peak+V(-27,17);var r=peak+V(27,17);
   canvas.DrawPolyline([l,peak,r],Alpha(new Color("162739"),a),8,true);
   canvas.DrawPolyline([l,peak,r],Alpha(i==0?Colors.White:ink,a),4,true);
  }
 }
 const float HunterRelease=.46f;
 static readonly Color arrowGold=new("ecad57"),arrowEdge=new("fff6dc"),arrowIron=new("362130");
 // The arrow is a signal above the fight. It has no enemy target or impact.
 public static Vector2 SignalTravel(bool beast,float t){
  t=Math.Clamp(t,0,1);
  // Signal shot, cleared for a tall ally one rank ahead. Keep the
  // velocity tangent to a shallow gravity arc after it leaves the bow.
  return V((beast?653:532)*t,-(beast?468:394)*t+49*t*t);
 }
 void HunterSignal(int frame,Vector2 p,float h,bool beast,float u,float a,int count){
  float age=u-HunterRelease;
  float shock=age<0?0:1-Ease(age/.135f);
  float tension=Ease((u-.17f)/.27f);
  float k=FormScale(frame);
  var foot=p+V(-8*tension*(1-Ease(age/.24f)),0);
  if(frame==134){
   // The third painted pose includes an arrow in the air. Separate it
   // from the stag, keeping the antlers above and the muzzle below.
   var r=Frames.Regions[134];
   var corner=foot-V(r.Size.X*.5f,r.Size.Y)*k;
   GroundInk(foot,132,ParkHeight(10,132,0),a);
   void Strip(float y,float w,float height){
    var src=new Rect2(r.Position+V(0,y),V(w,height));
    canvas.DrawTextureRectRegion(Sheet(14),new Rect2(corner+V(0,y*k),src.Size*k),src,Alpha(Colors.White,a));
   }
   Strip(0,417,112);Strip(112,336,40);Strip(152,417,250);
   Noel.Draw(canvas,134,new Rect2(corner,r.Size*k),a);
  }else Draw(frame,foot,h,a);
  if(u<.16f||count==0)return;
  if(age<0){
   // Light travels backwards down the shaft to the nock, not on a crosshair.
   var anchor=foot+(beast?V(89,-265):V(145,-291))*k;
   var tangent=SignalTravel(beast,.01f).Normalized();
   var head=anchor+tangent*(39*k);
   var tail=head-tangent*(beast?148:122)*k;
   var pull=head.Lerp(tail,tension);
   if(tension>.008f){
    canvas.DrawLine(pull,head,Alpha(arrowGold,a*tension*.68f),1.4f,true);
    var flare=tail.Lerp(head,1-tension*.93f);
    var across=tangent.Orthogonal();
    canvas.DrawColoredPolygon([flare-tangent*7,flare+tangent*6-across*2,flare+tangent*26,flare+tangent*6+across*2],Alpha(arrowEdge,a*tension));
   }
   return;
  }
  float t=age/(beast?.245f:.26f);
  if(t>=1)return;
  var bow=foot+(beast?V(89,-265):V(145,-291))*k;
  var d=V(beast?653:532,-(beast?468:394)+98*t).Normalized();
  var normal=d.Orthogonal();
  var tip=bow+d*48+SignalTravel(beast,t);
  float fade=a*(1-Ease((t-.64f)/.36f));
  // A single loaded string snaps beyond the grip, then settles.
  if(shock>0){
   var snap=bow+V(19*MathF.Sin(age*111)*shock,0);
   var top=foot+(beast?V(54,-348):V(120,-387))*k;
   var bottom=foot+(beast?V(119,-189):V(122,-152))*k;
   canvas.DrawPolyline([top,snap,bottom],Alpha(arrowEdge,a*shock),1.6f,true);
   if(shock<.99f){
    var wake=snap-d*(42*(1-shock));
    canvas.DrawColoredPolygon([top,snap,wake],Alpha(arrowGold,a*shock*.31f));
    canvas.DrawColoredPolygon([bottom,snap,wake],Alpha(arrowGold,a*shock*.21f));
   }
  }
  var heel=tip-d*(beast?99:111);
  float length=Math.Min((tip-bow).Length(),beast?266:203);
  var back=heel-d*Math.Min(length,82+110*t);
  float width=(beast?8:6)*(1-t*.72f);
  canvas.DrawColoredPolygon([back,heel+normal*width,tip-d*16,heel-normal*width*.55f],Alpha(arrowGold,.51f*fade));
  canvas.DrawColoredPolygon([back+d*17,heel+normal*2,tip-d*17,heel-normal*1.6f],Alpha(arrowEdge,.91f*fade));
  // Two split fletchings stay attached to one signal. No extra projectiles.
  for(int sign=-1;sign<=1;sign+=2){
   var root=heel+normal*sign;
   canvas.DrawColoredPolygon([root+d*18,root-d*8+normal*(sign*7),root-d*21+normal*(sign*5),root-d*14],Alpha(arrowIron,fade));
   canvas.DrawLine(root-d*16+normal*(sign*5),root+d*9,Alpha(arrowGold,fade),1.6f,true);
  }
  canvas.DrawLine(heel,tip-d*11,Alpha(arrowIron,fade),5,true);
  canvas.DrawLine(heel,tip-d*11,Alpha(arrowEdge,fade),1.8f,true);
  if(beast){
   canvas.DrawTextureRectRegion(Sheet(14),new Rect2(tip-V(88,20),V(93,46)),new Rect2(1168,939,81,40),Alpha(Colors.White,fade));
  }else{
   canvas.DrawColoredPolygon([tip,tip-d*28+normal*8,tip-d*18,tip-d*28-normal*8],Alpha(arrowGold,fade));
   canvas.DrawColoredPolygon([tip,tip-d*28+normal*8,tip-d*18],Alpha(arrowEdge,fade));
  }
 }
 // Mask centre offsets from each crop's bottom midpoint (bandD, shroud).
 static readonly Vector2[] MaskPins=[
  new(103,-199),new(125,-314),new(81,-274),
  new(79,-338),new(73,-315),new(110,-301),new(69,-281),new(68,-271),
  new(78,-282),new(94,-305),new(68,-315),new(73,-348)];
 void ShroudGift(int frame,Vector2 p,float height,bool beast,float u,Color ink,float a,float scale){
  var mask=p+(beast?V(79+35*Pulse(u),-338+20*Pulse(u)):V(103+48*Pulse(u),-199-53*Pulse(u)))*scale;
  var foot=mask-MaskPins[beast?3+frame-135:frame-57]*scale;
  if(!stepping||SupportBlend(stepTime)>=1){
   float floor=BandHome(11).Y;
   GroundInk(V(foot.X,floor),frame,height,a,false,Math.Max(0,floor-foot.Y));
  }
  Draw(frame,foot,height,a,false);
  if(u<.22f)return;
  var focus=mask+V(beast?147:86,27);
  float t=(u-SupportBeat)/(1-SupportBeat);
  float f=Ease(t);
  var gift=focus.Lerp(V(0,-124),f)-V(0,67*Pulse(f));
  // Two separate folds converge and turn into one energy mote.
  for(int side=-1;side<=1;side+=2){
   var prev=mask+V(-8,23);
   for(int j=1;j<=12;j++){
    float v=j/12f*Ease((u-.22f)/.34f);
    var end=mask.Lerp(gift,v)+V(0,side*Pulse(v)*(beast?54:33)+23*(1-v));
    float w=(1+Pulse(v)*(beast?11:6))*(1-f*.85f);
    canvas.DrawLine(prev,end,Alpha(new Color("20142e"),a),w+4,true);
    canvas.DrawLine(prev,end,Alpha(ink,a*.77f),w*.48f,true);
    prev=end;
   }
  }
  if(t<0)return;
  EnergyCut(gift,a*(1-Ease((t-.68f)/.32f)),ink);
 }
}
