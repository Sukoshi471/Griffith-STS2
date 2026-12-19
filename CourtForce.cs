namespace WhiteHawk;
public sealed partial class Motion {
 // Only the real enemy command and its receipts move these four clocks.
 // After the first clip expires the wrist still belongs to that command.
 double palmAt=-50,clashAt=-50,doomAt=-50;
 Vector2 clashPoint;
 int clashSide;
 float AfterPalm=>(float)(clock-palmAt);
 float AfterClash=>(float)(clock-clashAt);
 float AfterDoom=>(float)(clock-doomAt);
 bool IsDoom=>doomAt>=0&&threads==0&&!releasedHill;
 bool HasClash(int id)=>enemyMove==id&&enemyCount!=0&&AfterClash<.32f;
 void CourtSwing(int id){
  palmAt=clock;clashAt=firstBurrow=-50;
  if(threads>=0&&id==3){
   doomAt=clock;
   if(!CourtProof)PlayWave("Rapier_Plate_3",.1f,-13);
  }
 }
 void CourtReceipt(EnemyMark h){
  if(h.move==1&&h.index==0)firstBurrow=clock;
  clashAt=clock;clashSide=h.index;clashPoint=h.pin;
  if(IsDoom&&witness!=null&&GodotObject.IsInstanceValid(witness.canvas)){
   witness.next=0;witness.canvas.QueueRedraw();
  }
 }
 void RecoilLash(){
  if(CourtProof||!HasClash(2)||!enemyAccepting||enemyCount>=GodHand.Hits[2])return;
  float t=AfterClash;
  float amount=Hold(t,.087f,.136f,.238f,.29f);
  if(amount<=.01f)return;
  // An unfinished arc never touches the player. Only EnemyContacts
  // may draw the last segment, even on a blocked or redirected swing.
  float pull=Ramp(t,.086f,.198f);
  CouncilLash(LashRoot(),clashPoint,clashSide+1,.08f+.68f*pull,.33f*(1-pull),.94f*amount);
 }
 float EarthWave(Vector2 src,int wave){
  if(enemyMove!=1)return 0;
  if(wave==0){
   if(enemyCount>0)return 1;
   return .964f*Ramp(AfterPalm,.069f,.322f);
  }
  if(enemyCount<1)return 0;
  if(enemyCount>1)return 1;
  return .94f*Ramp(AfterClash,0,.19f);
 }
 // A rat never starts from the victim's chest. Send the leading crack
 // along the ledge first. Both ridges start at the planted palm.
 void Breach(Vector2 from,Vector2 to){
  var earth=V(from.X,-7);
  var end=V(to.X,0);
  if((end-earth).Length()<40)return;
  for(int wave=0;wave<2;wave++){
   float f=EarthWave(from,wave);
   if(f<.001f)continue;
   float recent=wave==0?1-Ramp(AfterPalm,.39f,.59f):enemyCount>=2?1-Ramp(AfterClash,.02f,.236f):1;
   if(recent<=.001f)continue;
   var prev=earth;
   for(int i=1;i<=26;i++){
    float q=Math.Min(f,i/26f);
    float z=Grain(i+wave*47);
    var root=earth.Lerp(end,q)+V(0,(wave==0?-7:6)+z*14-8);
    float lift=Pulse((f-q)*4.4f);
    var top=root-V(0,lift*(9+z*22));
    var n=(root-prev).Orthogonal().Normalized();
    if(root.DistanceSquaredTo(prev)>1){
     canvas.DrawLine(prev,root,Alpha(ironBlack,recent*.81f),6+lift*5,true);
     canvas.DrawLine(prev+n*3,root+n*3,Alpha(new Color("cec6ab"),recent*(.29f+.52f*lift)),1.35f,true);
     if(lift>.15f){
      canvas.DrawColoredPolygon([prev,top,root],Alpha(new Color("313040"),recent));
      canvas.DrawLine(top,root,Alpha(bladeSilver,recent),1.54f,true);
     }
    }
    prev=root;
    if(q>=f)break;
   }
   if(verminSheet!=null){BreachRun(earth,end,wave,f,recent);continue;}
   if(CourtProof)continue;
   for(int j=0;j<6;j++){
    float q=f-.04f*j-.05f;
    if(q<=0)break;
    float z=.71f+Grain(j+wave*61)*.58f;
    float hop=Pulse((q*4.2f+wave*.37f)%1);
    var pos=earth.Lerp(end,q)+V(0,10*wave-7-hop*13);
    var dir=V(Math.Sign(end.X-earth.X),0)*z;
    var up=Vector2.Up*z;
    var rump=pos-dir*13;var snout=pos+dir*16;
    Color dark=Alpha(ironBlack,recent);
    canvas.DrawPolyline([rump,rump-dir*8+up*4,rump-dir*18-up*(2+6*hop),rump-dir*28],dark,2,true);
    canvas.DrawColoredPolygon([rump,pos-dir*8+up*11,pos+dir*5+up*10,snout,pos+dir*7-up*3,pos-dir*8-up*4],dark);
    canvas.DrawCircle(pos+dir*6+up*9,4*z,dark);
    canvas.DrawLine(rump+up*5,pos-dir*5+up*11,Alpha(bladeSilver,.81f*recent),1.25f,true);
    canvas.DrawCircle(pos+dir*9+up*4,1.6f,Alpha(new Color("ffb98d"),recent));
   }
  }
 }
 float GroundWave(float x){
  if(enemyMove!=1||AfterPalm>.87f||!main.HasAim)return 0;
  float q=(x-courtPins[1].X)/Math.Min(-1,main.Aim.X-courtPins[1].X);
  if(q<0||q>1)return 0;
  float crest=Pulse((EarthWave(courtPins[1],0)-q)*3.3f)*(1-Ramp(AfterPalm,.39f,.59f));
  if(enemyCount>0)crest+=Pulse((EarthWave(courtPins[1],1)-q)*4.6f)*(enemyCount>1?1-Ramp(AfterClash,.01f,.21f):1);
  return crest;
 }
 Texture2D judgement;
 void LastWrit(){
  if(!IsDoom||AfterDoom>1.36f)return;
  bool resolved=enemyCount>0;
  float pull=resolved?1:MathF.Pow(Math.Clamp(AfterDoom/.485f,0,1),1.86f)*.912f;
  float loose=resolved?Ramp(AfterClash,.061f,.46f):Ramp(AfterDoom,.67f,.895f);
  float reveal=Ramp(AfterDoom,0,.126f)*(1-loose);
  if(reveal<.001f)return;
  var start=V(Hollow,-372);
  var aimed=resolved?clashPoint:main.HasAim?main.Aim:WitnessFoot()-V(0,139);
  var tip=start.Lerp(aimed,pull)-V(0,127*Pulse(pull));
  var anchor=StayRoot(0);
  // The open road is forced shut from above. Keep a gap above the party
  // through the last anticipation frame, then release from the true pin.
  tip+=V(57,-311)*(loose*loose);
  float angle=-.17f+.128f*pull-.16f*loose;
  if(judgement!=null){
   float w=996+568*pull;
   var extent=judgement.GetSize()*(w/judgement.GetWidth());
   var index=V(extent.X*.046f,extent.Y*.971f);
   ridge.DrawSetTransform(tip,angle);
   ridge.DrawTextureRect(judgement,new Rect2(-index,extent),false,Alpha(Colors.White,reveal));
   ridge.DrawSetTransform(Vector2.Zero);
  }
  float tension=resolved?1-Ramp(AfterClash,0,.124f):1;
  if(tension<.006f||anchor.DistanceSquaredTo(tip)<25)return;
  var knot=anchor.Lerp(tip,.48f)+V(0,29*(1-pull)+60*(1-tension));
  var end=knot.Lerp(tip,tension);
  ridge.DrawPolyline([anchor,knot,end],Alpha(ironBlack,.94f*reveal*tension),6,true);
  ridge.DrawPolyline([anchor,knot,end],Alpha(stitchLight,reveal*tension),1.85f,true);
 }
}
