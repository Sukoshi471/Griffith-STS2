namespace WhiteHawk;
public sealed partial class Motion {
 // The Council mirror can interrupt the player's attack. Its fold never
 // replaces main, so callbacks and the steel clock keep their original owner.
 double warpStart=-30,warpArmed=-30,warpHit=-30;
 Vector2 warpEnd,warpSource,warpMark;
 bool selfMirror,warpGuard,warpPierced,warpHasMark;
 int foldStage;
 double foldTime=-60;
 Creature foldTarget;
 void PreviewFold(int stage,Creature target){
  if(form!=1||dead>=0)return;
  if(stage==3&&foldStage==0)return;
  foldStage=stage==4?0:stage;foldTime=stage==4?-60:clock;foldTarget=target;
  next=0;canvas.QueueRedraw();
 }
 bool WarpMoving=>foldStage!=0||clock-foldTime<.16||clock-warpStart<.72||(!selfMirror&&warpHit<warpStart&&clock-warpStart<1.65)||clock-warpArmed<.51||clock-warpHit<.25;
 void ClearWarp(){foldTime=-60;foldStage=0;foldTarget=null;warpStart=warpArmed=warpHit=-30;warpHasMark=false;}
 public static void ArmWarp(Creature actor,Creature to)=>Try(actor,m=>{
  if(m.form>=3||m.dead>=0)return;
  m.warpArmed=m.clock;m.warpHasMark=to?.IsAlive==true&&m.Point(to,out m.warpMark);
  m.RiftAudio(0,0);m.next=0;
 });
 public static void Warp(Creature actor,Creature to,Creature source=null)=>Try(actor,m=>{
  if(m.form>=3||m.dead>=0)return;
  m.selfMirror=actor==to;m.warpHit=m.warpArmed=-30;
  if(!m.selfMirror){
   m.main.CardKey=-1;
   m.Play(m.main,Clips.Heroes[3*m.form+1],1,to);
  }
  m.warpStart=m.clock;m.next=0;
  m.warpEnd=m.selfMirror?V(0,-145):m.main.HasAim?m.main.Aim:V(290,-152);
  if(!m.Point(source,out m.warpSource))
   m.warpSource=m.selfMirror?(m.talonPlaying?m.talonPoint:m.main.HasAim?m.main.Aim:V(274,-190)):m.warpEnd;
  m.RiftAudio(m.selfMirror?0:1,0);
 });
 public static void WarpResult(Creature actor,IEnumerable<DamageResult> events)=>Try(actor,m=>{
  if(m.clock-m.warpStart>4||m.selfMirror)return;
  bool shield=false,wound=false;
  foreach(var hit in events){shield|=hit.BlockedDamage>0;wound|=hit.UnblockedDamage>0;}
  if(!shield&&!wound)return;
  m.warpGuard=shield;m.warpPierced=wound;
  m.warpHit=m.clock;m.next=0;
 });
 void EclipseReady(Vector2 origin,float age){
  bool dark=form==1;
  int phase=intent==0?6:intent==1?0:1;
  float weight=intent==0?1-Ease(age/.17f):intent==1?Ease(age/.1f):1;
  int pose=dark?DarkSwordFrame(selectedBlade,phase,0):DawnSwordFrame(selectedBlade,phase,0);
  float breath=MathF.Sin((float)clock*4);
  var foot=origin+V((dark?6:-13)*weight,dark?(-13+3*breath)*weight:0);
  if(!dark)pose=DawnReadyPose(pose,fieldMask!=0);
  var palm=foot+(dark?pose switch{
   10=>V(125,-279),11=>V(78,-239),_=>V(68,-239)
  }:DawnTip(pose));
  Draw(pose,foot,310);
  if(!dark)DawnSteel(pose,foot);
  if(clawBare||weight<.02f||pose==15||pose>=93||clock-hurt<.32)return;
  if(dark)BlackSun(palm,(intent==2?19:12)*weight,weight,(float)clock*2,riftRim);
  else DawnGlint(palm,weight,21+3*breath);
 }
 public static Vector2 FoldPoint(Vector2 from,Vector2 to,float t,float bend){
  t=Math.Clamp(t,0,1);
  return from.Lerp(to,t)-V(0,bend*(4*t*(1-t)));
 }
 void RiftGate(Vector2 p,float size,float fade,float time,bool exit){
  if(size<1||fade<.01f)return;
  var rim=exit?riftBlood:riftRim;
  // Separate the lips of a narrow fold. The near side catches light
  // first, with small breaks in the edge. No spinning portal.
  float sign=exit?-1:1;
  var shift=V(0,-size);
  var mid=p+V(sign*3,0);
  for(int i=0;i<14;i++){
   float q=i/14f,r=(i+1)/14f;
   Vector2 Lip(float u,float side){
    float bulge=4*u*(1-u);
    float crease=Mathf.Sin(u*29+sign)*.015f;
    float x=sign*(.16f-.33f*u)+side*bulge*(.17f+.12f*(1-u)+crease);
    return mid+shift*(1-2*u)+V(x*size,0);
   }
   var l=Lip(q,-1);var b=Lip(r,-1);
   var j=Lip(q,1);var k=Lip(r,1);
   if(i==0)canvas.DrawColoredPolygon([l,b,k],Alpha(riftNight,.81f*fade));
   else if(i==13)canvas.DrawColoredPolygon([l,b,j],Alpha(riftNight,.81f*fade));
   else canvas.DrawColoredPolygon([l,b,k,j],Alpha(riftNight,.81f*fade));
   var light=Pulse((time*.29f-q)*1.36f);
   canvas.DrawLine(l,b,Alpha(rim,fade*(i==7?.32f:.9f)),2+3*light,true);
   if(i is not (1 or 10))canvas.DrawLine(j,k,Alpha(rim,fade*.64f),1.4f,true);
   if(light>.08f)canvas.DrawLine(l,b,Alpha(Colors.White,light*fade),1.35f,true);
  }
 }
 void DrawWarp(){
  if(dead>=0||!WarpMoving||selfMirror&&(holdAdvance&&StrokePlaying||clock-warpStart<.69&&foldBack))return;
  float held=(float)(clock-foldTime);
  if(foldStage!=0&&held>(foldStage==3?1.6f:45f)){foldStage=0;foldTarget=null;}
  if(foldStage!=0||held<.16f){
   float lift=foldStage==0?1-Ease(held/.16f):foldStage==1?Ease(held/.13f):1;
   var hand=V(62,-243);
   BlackSun(hand,22*lift,lift,held*5,riftRim);
   if(foldStage==2&&Point(foldTarget,out var pos)){
    var crown=pos-V(0,75);
    for(int i=0;i<15;i++){
     float f=(i+held*2%1)/15;
     var a=FoldPoint(hand,crown,f,58);
     var b=FoldPoint(hand,crown,f+.033f,58);
     canvas.DrawLine(a,b,Alpha(riftRim,.67f),2,true);
    }
    BlackSun(crown,14+6*Ease(held/.13f),.86f,held*5,riftBlood);
   }
  }
  float armed=(float)(clock-warpArmed)/.5f;
  if(armed<1){
   var center=warpHasMark?warpMark-V(0,75):V(61,-263);
   float s=Pulse(armed);
   RiftGate(center,44*s,s,armed*4.5f,true);
  }
  float t=(float)(clock-warpStart);
  float v=(float)(clock-warpHit)/.24f;
  var seam=warpEnd+V(-37,-9);
  if(!selfMirror&&t>.16f&&t<1.65f){
   float hold=warpHit>=warpStart?1-Ease(v/.49f):1-Ease((t-1.37f)/.28f);
   float compress=1-.57f*Ease((t-.34f)/.33f);
   RiftGate(seam,83*Ease((t-.16f)/.14f)*compress,hold,t*12,true);
  }
  if(t>=0&&t<.68f){
   var gate=V(78,-149);
   float fade=1-Ease((t-.37f)/.31f);
   RiftGate(gate,92*Ease(t/.12f),fade,t*11,false);
   var from=selfMirror?warpSource:gate;
   var destination=selfMirror?warpEnd:seam;
   float bend=selfMirror?74:Math.Clamp(Math.Abs(destination.X-from.X)*.34f,112,361);
   for(int i=0;i<8;i++){
    float u=(t-.108f-i*.012f)/.216f;
    if(u<=0||u>1.25f)continue;
    var tip=FoldPoint(from,destination,u,bend+i*1.75f);
    var tail=FoldPoint(from,destination,u-.089f,bend+i*1.75f);
    canvas.DrawLine(tail,tip,Alpha(i==0?Colors.White:riftRim,fade*(1-i/14f)),i==0?4:2,true);
   }
   if(!selfMirror&&t<.18f){
    var end=FoldPoint(warpSource,gate,t/.12f,-36);
    var start=FoldPoint(warpSource,gate,(t-.06f)/.12f,-36);
    canvas.DrawLine(start,end,Alpha(riftBlood,.86f),6,true);
   }
  }
  if(v>=0&&v<1){
   if(warpPierced)SignatureArc(warpEnd,-.91f,141,27,18,v,riftBlood,1);
   if(warpGuard)canvas.DrawArc(warpEnd,47+46*v,1.54f,4.81f,22,Alpha(ice,1-v),5,true);
   ChipSpray(warpEnd,V(1,-.41f),v,warpGuard?ice:riftRim,1,4,19,false);
  }
 }
}
