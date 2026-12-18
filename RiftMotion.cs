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
 bool WarpMoving=>foldStage!=0||clock-foldTime<.16||clock-warpStart<.72||clock-warpArmed<.51||clock-warpHit<.25;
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
  var palm=foot+(pose switch{
   10=>V(125,-279),11=>V(78,-239),12=>V(97,-98),14=>V(95,-312),
   16=>V(75,-318),17=>V(95,-312),_=>dark?V(68,-239):V(0,-238)
  });
  Draw(pose,foot,310);
  if(weight<.02f)return;
  var style=Duel.Find(selectedBlade);
  float sweep=style.Angle;
  if(pose==15||pose>=93)return;
  if(dark)BlackSun(palm,(intent==2?19:12)*weight,weight,(float)clock*2,riftRim);
  else DawnGlint(palm,weight,21+3*breath);
  var ink=dark?riftRim:dawnGold;
  for(int i=0;i<3;i++){
   var axis=Vector2.Right.Rotated(sweep+i*.21f);
   var q=palm-axis*(24+i*11);
   canvas.DrawLine(q,q-axis*((29+i*12)*weight),Alpha(ink,.67f*weight),2,true);
  }
 }
 public static Vector2 FoldPoint(Vector2 from,Vector2 to,float t,float bend){
  t=Math.Clamp(t,0,1);
  return from.Lerp(to,t)-V(0,bend*(4*t*(1-t)));
 }
 void RiftGate(Vector2 p,float size,float fade,float time,bool exit){
  if(size<1||fade<.01f)return;
  var rim=exit?riftBlood:riftRim;
  canvas.DrawSetTransform(p,exit?.25f:-.25f,V(.41f,1));
  canvas.DrawCircle(Vector2.Zero,size,Alpha(riftNight,.87f*fade));
  for(int i=0;i<3;i++){
   float a=(exit?-time:time)+i*Mathf.Tau/3;
   canvas.DrawArc(Vector2.Zero,size,a,a+1.86f,24,Alpha(rim,fade),7,true);
   canvas.DrawArc(Vector2.Zero,size*.82f,-a,-a+1.45f,19,Alpha(Colors.White,.75f*fade),2,true);
  }
  canvas.DrawSetTransform(Vector2.Zero);
 }
 void DrawWarp(){
  if(dead>=0||!WarpMoving)return;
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
   BlackSun(center,19*s,s,armed*8,riftBlood);
   for(int i=0;i<3;i++){
    float a=i*Mathf.Tau/3+armed*3;
    canvas.DrawArc(center,23+51*(1-armed),a,a+1.25f,16,Alpha(riftRim,s),3,true);
   }
  }
  float t=(float)(clock-warpStart);
  if(t>=0&&t<.68f){
   var gate=V(78,-149);
   float fade=1-Ease((t-.37f)/.31f);
   RiftGate(gate,92*Ease(t/.12f),fade,t*11,false);
   if(!selfMirror)RiftGate(warpEnd,85*Ease((t-.16f)/.14f),fade,t*12,true);
   var from=selfMirror?warpSource:gate;
   for(int i=0;i<13;i++){
    float u=(t-.108f-i*.009f)/.198f;
    if(u<=0||u>1.25f)continue;
    var tip=FoldPoint(from,warpEnd,u,74+i*2);
    var tail=FoldPoint(from,warpEnd,u-.22f,74+i*2);
    canvas.DrawLine(tail,tip,Alpha(i==0?Colors.White:riftRim,fade*(1-i/14f)),i==0?4:2,true);
   }
   if(!selfMirror&&t<.18f){
    var end=FoldPoint(warpSource,gate,t/.12f,-36);
    var start=FoldPoint(warpSource,gate,(t-.06f)/.12f,-36);
    canvas.DrawLine(start,end,Alpha(riftBlood,.86f),6,true);
   }
  }
  float v=(float)(clock-warpHit)/.24f;
  if(v>=0&&v<1){
   if(warpPierced)SignatureArc(warpEnd,-.91f,141,27,18,v,riftBlood,1);
   if(warpGuard)canvas.DrawArc(warpEnd,47+46*v,1.54f,4.81f,22,Alpha(ice,1-v),5,true);
   IronSparks(warpEnd,v,warpGuard?ice:riftRim,1,12);
  }
 }
}

