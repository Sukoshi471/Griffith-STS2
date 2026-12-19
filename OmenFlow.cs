namespace WhiteHawk;
public sealed partial class Motion {
 double guardDawnAt=-90,fifthAt=-90,omenFanAt=-90,omenTakeAt=-90,relayAt=-90,lastDispatch=-90;
 readonly double[] relayTimes=Enumerable.Repeat(-90d,7).ToArray();
 int fifthEnergy,omenCount,omenLane,omenKey,relayCount;
 bool fifthFirst,omenChoosing,omenFree;
 double coveredWing=-1;
 bool OmenMoving=>clock-guardDawnAt<1.12||coveredWing<0&&clock-fifthAt<(fifthFirst?1.05:.45)||
  (omenChoosing&&clock-omenFanAt<.38)||clock-omenTakeAt<.72||clock-relayAt<.72||clock-lastDispatch<.42;
 public static int WingCue(int gained,bool first)=>gained<=0?-1:first?Math.Min(gained,2):3;
 public static void OpeningShield(Creature owner)=>Try(owner,m=>{
  if(m.dead>=0||m.form>=3)return;
  m.guardDawnAt=m.clock;m.next=0;m.OmenSound(0);
 });
 public static void OpeningWing(Creature owner,int gained,bool first)=>Try(owner,m=>{
  int cue=WingCue(gained,first);
  if(cue<0||m.dead>=0||m.form>=3)return;
  m.fifthEnergy=Math.Min(gained,2);m.fifthFirst=first;
  m.coveredWing=-1;m.fifthAt=m.clock;m.next=0;m.OmenSound(cue);
 });
 public static void FanOpen(Creature owner,int count)=>Try(owner,m=>{
  if(m.dead>=0||m.form>=3||count<2)return;
  // The mandatory grid covers both wings within a few frames of the
  // energy receipt. Freeze only their local age underneath that grid.
  if(!m.omenChoosing&&m.fifthFirst&&m.fifthEnergy>0&&m.clock-m.fifthAt is >=0 and <1.05)
   m.coveredWing=m.clock-m.fifthAt;
  m.omenChoosing=true;m.omenCount=Math.Min(5,count);m.omenFanAt=m.clock;
  m.next=0;m.OmenSound(4);
 });
 public static void FanClose(Creature owner)=>Try(owner,m=>{
  if(m.omenChoosing&&m.coveredWing>=0)
   m.fifthAt=m.dead<0&&m.form is 1 or 2?m.clock-m.coveredWing:-90;
  m.coveredWing=-1;m.omenChoosing=false;m.next=0;
 });
 public static void FanReceive(Creature owner,int count,int index,int key,bool waived)=>Try(owner,m=>{
  if(m.dead>=0||m.form>=3||index<0||index>=count||count>5)return;
  m.omenCount=count;m.omenLane=index;m.omenKey=key;m.omenFree=waived;
  m.omenTakeAt=m.clock;m.next=0;m.OmenSound(waived?5:6);
 });
 public static void RelayCount(Creature owner,int count)=>Try(owner,m=>{
  if(m.dead>=0||m.form>=3||count is <1 or >3)return;
  m.relayCount=count;m.relayAt=m.clock;m.next=0;m.OmenSound(6+count);
 });
 public static void RelayMember(Creature owner,int id)=>Try(owner,m=>{
  if(m.dead>=0||m.form>=3||id is <0 or >6)return;
  m.lastDispatch=m.relayTimes[id]=m.clock;m.next=0;
 });
 public static Vector2 OmenCard(int count,int index,float spread,float age){
  if(age>=.42f)return V(-69,-86);
  float u=Ease(age/.42f),dist=index-(count-1)*.5f;
  var start=V(-164+dist*43*spread,-300+dist*dist*10*spread);
  return start.Lerp(V(-69,-86),u)+V(-62*Pulse(u),-45*Pulse(u));
 }
 void FanInk(){
  if(omenChoosing){
   float t=(float)(clock-omenFanAt);
   float spread=Ease(t/.11f);
   for(int j=0;j<omenCount;j++)
    TrapBack(OmenCard(omenCount,j,spread,0),(j-(omenCount-1)*.5f)*.23f*spread,18,.85f*spread,trapViolet);
  }
  float age=(float)(clock-omenTakeAt);
  if(age<0||age>=.72f)return;
  float a=1-Ease((age-.45f)/.27f);
  var p=OmenCard(omenCount,omenLane,1,age);
  var trim=omenFree?trapGold:trapViolet;
  float flip=Math.Abs(MathF.Cos(Mathf.Pi*Ease(age/.21f)));
  if(flip>.035f){
   canvas.DrawSetTransform(p,-.13f*(1-Ease(age/.42f)),V(flip,1));
   try{
    TrapBack(Vector2.Zero,0,22,a,trim);
    if(age>=.105f&&omenKey>=0){
     if(!sceneTextures.TryGetValue(omenKey,out var art))sceneTextures[omenKey]=art=Art.Tex("card"+omenKey);
     if(art!=null)canvas.DrawTextureRect(art,new Rect2(-20,-28,40,31),false,Alpha(Colors.White,a));
    }
   }finally{canvas.DrawSetTransform(Vector2.Zero);}
  }
  if(age<.16f)return;
  var seal=p+V(0,16);
  var gold=Alpha(trim,a);
  canvas.DrawCircle(seal,12,Alpha(trapNavy,a));
  canvas.DrawArc(seal,10,0,Mathf.Tau,24,gold,2,true);
  if(omenFree)canvas.DrawLine(seal-V(8,-8),seal+V(8,-8),gold,2,true);
  else{
   canvas.DrawLine(seal-V(5,6),seal+V(5,6),gold,2,true);
   canvas.DrawLine(seal-V(5,-6),seal+V(5,-6),gold,2,true);
  }
  // The cost badge is the only information that matters after the flip.
  // Keep it legible while the actual hand card finishes moving.
 }
 public static Vector2 RelayPoint(int slot,float t){
  var from=V(-46,-254);
  return from.Lerp(FieldPosition(slot)-V(0,slot==0?262:210),Ease(t))-V(0,74*Pulse(t));
 }
 void RelayInk(){
  float age=(float)(clock-relayAt);
  if(age<.72f){
   float a=Ease(age/.05f)*(1-Ease((age-.42f)/.3f));
   float flare=relayCount==3?Ease(age/.15f):0;
   var basePt=V(-52,-254-28*flare);
   for(int i=0;i<3;i++){
    var p=basePt+V(22*(i-1),-6*Pulse(age/.16f)*(i==relayCount-1?1:0));
    var h=V(0,11+flare*6);
    var color=i<relayCount?trapGold:trapNavy;
    canvas.DrawColoredPolygon([p-h,p+V(8,0),p+h,p-V(8,0)],Alpha(color,a));
    canvas.DrawPolyline([p-h,p+V(8,0),p+h,p-V(8,0),p-h],Alpha(trapPaper,a),1.6f,true);
   }
   if(flare>.01f)for(int d=-1;d<=1;d+=2)for(int j=0;j<3;j++){
    var root=basePt+V(d*28,j*5-6);
    var tip=root+V(d*(66-j*14)*flare,-(34-j*8)*flare);
    canvas.DrawColoredPolygon([root,tip,root+V(d*4,8)],Alpha(trapPaper,a*flare));
   }
  }
  for(int id=0;id<relayTimes.Length;id++){
   float t=(float)(clock-relayTimes[id])/.42f;
   if(t<0||t>=1)continue;
   int slot=FieldSlot(fieldMask,id);
   if(slot<0||slot>=3)continue;
   Vector2 Point(float v)=>RelayPoint(slot,Math.Clamp(v,0,1))+RankShift(slot)*Ease(v);
   float phase=t*1.45f;
   for(int j=0;j<5;j++){
    var head=Point(phase-j*.044f);var tail=Point(phase-(j+1)*.044f);
    if((head-tail).LengthSquared()<.1f)continue;
    var edge=(head-tail).Normalized().Orthogonal()*(5-j)*1.1f;
    canvas.DrawColoredPolygon([head,tail+edge,tail-edge*.43f],Alpha(j<2?trapPaper:trapGold,(1-j*.14f)*Pulse(t)));
   }
  }
 }
 void OmenPaint(bool front){
  if(dead>=0||form>=3)return;
  if(clock-guardDawnAt<1.12)DawnGuard((float)(clock-guardDawnAt),fieldMask,woundHeight>260,front);
  if(coveredWing<0&&clock-fifthAt<(fifthFirst?1.05:.45))FifthWing((float)(clock-fifthAt),fifthEnergy,fifthFirst,front);
  if(!front)return;
  if(omenChoosing||clock-omenTakeAt<.72)FanInk();
  if(clock-relayAt<.72||clock-lastDispatch<.42)RelayInk();
 }
}
