namespace WhiteHawk;
public sealed partial class Motion {
 PlateLoad sweepRequest,wolfRequest,lowerRequest,shearRequest;
 Texture2D sweepSheet,wolfSheet,lowerSheet,shearSheet;
 void LoadSweep(bool armor){
  ReadyTurn();
  if(lowerSheet==null&&lowerRequest==null)lowerRequest=new("low-sweep.png");
  ReadyWind();

  if(armor){if(wolfSheet==null&&wolfRequest==null)wolfRequest=new("iron-sweep.png");}
  else if(sweepSheet==null&&sweepRequest==null)sweepRequest=new("sweep.png");
 }
 void ReadyWind(){
  if(!CourtProof&&shearSheet==null&&shearRequest==null)shearRequest=new("air.png");
 }
 void ClearSweep(){
  DropRecovery();
  PlateLoad.Discard(ref turnRequest);turnSheet=null;
  PlateLoad.Discard(ref sweepRequest);PlateLoad.Discard(ref wolfRequest);
  PlateLoad.Discard(ref lowerRequest);PlateLoad.Discard(ref shearRequest);
  sweepSheet=wolfSheet=lowerSheet=shearSheet=null;ClearLane();ResetStroke();
 }
 int stroke=-1;
 bool cutWithGuts,foldBack,cutArmor,cutSettled;
 double struckAt=-80;
 Vector2 cutBegin,cutMark,cutFoot,cutWrist,cutEdge,firstWrist,firstEdge;
 Vector2 LastGutsFoot,chaseFrom;
 double chaseFromAt=-80;
 bool holdAdvance;
 // Only the final attack command may redirect the pressure or paint the return.
 // Once the manual play has consumed a rift, shorten the last stride to the
 // near side of that plane. Never teleport the actor at the damage callback.
 internal static void ShortAdvance(Creature actor)=>Try(actor,m=>{
  if(m.StrokeCurrent&&m.main.CardKey==32)m.holdAdvance=true;
 });
 void RememberGuts(Vector2 foot){LastGutsFoot=foot;lastGutsDraw=clock;}
 Vector2 RecentGuts()=>clock-lastGutsDraw<.105?LastGutsFoot:GutsHome();
 void BeginGutsChase(){
  chaseFrom=RecentGuts();chaseFromAt=clock;
  if(StrokePlaying)cutWithGuts=false;
 }
 Vector2 StartOfChase(Vector2 home)=>chase.Start==chaseFromAt?chaseFrom:home;
 double lastGutsDraw=-80;
 bool StrokeCurrent=>stroke>=0&&stroke==steelSerial&&dead<0&&form<3;
 bool StrokePlaying=>StrokeCurrent&&(main.Clip!=null||struckAt>=0&&clock-struckAt<.522);
 bool SweepWait=>!StrokePlaying&&dead<0&&form<3&&main.Clip==null
   &&(selectedBlade==32&&intent>0||woundKey==32&&woundStage>0);
 bool OwnGuts=>cutWithGuts&&StrokePlaying&&!GutsPerforming&&(fieldMask&1)!=0;
 bool EdgeReady=>form<3&&dead<0&&SweepWait&&(fieldMask&1)!=0&&!GutsPerforming;
 void ResetStroke(){
  stroke=-1;cutWithGuts=cutSettled=foldBack=false;
  struckAt=lastGutsDraw=chaseFromAt=-80;holdAdvance=false;
 }
 static Vector2 NearPoint(List<Vector2> points,Vector2 fallback){
  foreach(var p in points)if(p.X>0&&(fallback.X<=0||p.X<fallback.X))fallback=p;
  return fallback;
 }
 void StageStroke(Creature actor){
  if(actor.Player?.RunState?.Players.Count!=1||main.Targets.Count==0||dead>=0||main.Style?.Key!=32)return;
  stroke=steelSerial;cutArmor=fieldArmor;struckAt=-80;
  cutWithGuts=(fieldMask&1)!=0&&(cutArmor?wolfSheet:sweepSheet)!=null;
  holdAdvance=foldBack=cutSettled=false;cutMark=NearPoint(main.Targets,main.Aim);
  cutBegin=RecentGuts();
  if(cutWithGuts&&GutsChasing&&vanguardCue is {Valid:true,complete:true} done
      &&(done.receipt==null||done.receipt.shown==done.receipt.hit)){
   // Only transfer a recovery. An unresolved hit keeps the existing actor.
   chase.Clip=null;vanguardCue=null;
  }else if(GutsPerforming)cutWithGuts=false;
  cutFoot=cutBegin;firstWrist=firstEdge=default;next=0;
 }
 void AdjustTargets(Creature actor,Creature only){
  if(!StrokeCurrent)return;
  foldBack=ReferenceEquals(only,actor);
  Vector2 nearest=default;
  foreach(var s in steelSamples)if(s.placed&&(nearest==default||s.point.X<nearest.X))nearest=s.point;
  if(nearest!=default&&!foldBack)cutMark=nearest;
 }
 void ReceiveWind(SteelSample s){
  if(!StrokeCurrent)return;
  if(struckAt<0)struckAt=s.at;
  if(!cutSettled&&!foldBack&&s.point.X>0&&s.point.X<=cutMark.X+12)cutMark=s.point;
 }
 float AttackWind{
  get{
   float lead=main.Duration*main.Style.Contact(0,main.Hits);
   return Math.Clamp((float)(clock-main.Start)/lead,0,1);
  }
 }
 float WindTime=>struckAt<0?-.001f:(float)(clock-struckAt);
 static readonly Vector2[] crossPin=[new(256,504),new(763,504),new(1281,504),new(214,986),new(738,988),new(1258,992)];
 static Rect2 CutBounds(int f)=>f switch{
  0=>new(0,0,501,512),1=>new(502,0,522,512),2=>new(1024,0,512,512),
  3=>new(0,525,527,499),4=>new(527,525,512,499),_=>new(1038,525,498,499)
 };
 // Hand, guard and both boots belong to the drawings. The projecting
 // blade is a rigid second piece pivoting just past the crossguard.
 public static Vector2 EdgeOnSweep(bool armor)=>V(369-214,719-986)*(armor?.891f:.808f);
 public static float EdgeLength(bool armor)=>armor?282:244;
 public static float EdgePitch(float y,bool armor){
  float rise=(y-EdgeOnSweep(armor).Y)/(EdgeLength(armor)*.885f);
  return MathF.Asin(Math.Clamp(rise,-.70f,.81f));
 }
 public static Vector2 EdgePlant(Vector2 aim,bool armor){
  float pitch=EdgePitch(aim.Y,armor);
  return aim-EdgeOnSweep(armor)-V(EdgeLength(armor)*.885f,0).Rotated(pitch);
 }
 // For a redirected blow the steel stops before the first silhouette.
 // The reflected pressure alone crosses back to the real recipient.
 public static float FoldPlant(float target,bool armor){
  float reach=EdgeOnSweep(armor).X+EdgeLength(armor);
  return Math.Max(86,target-351-reach);
 }
 public static int SweepCel(float approach,float seconds)=>seconds<0?
    (approach<.32f?0:approach<.818f?1:2):seconds<.066f?3:seconds<.139f?4:5;
 void DrawStrokeCel(int f,Vector2 foot,float pitch){
  var sheet=cutArmor?wolfSheet:sweepSheet;
  float k=cutArmor?.891f:.808f;
  var source=CutBounds(f);
  var pin=crossPin[f];
  void Strip(Rect2 from)=>canvas.DrawTextureRectRegion(sheet,new Rect2(foot+(from.Position-pin)*k,from.Size*k),from);
  void Cap()=>Noel.Draw(canvas,Noel.Sweep+f+(cutArmor?6:0),new Rect2(foot+(V(f%3*512,f/3*512)-pin)*k,V(512,512)*k));
  if(f!=3&&f!=4){Strip(source);Cap();return;}
  int x=f==3?369:884,top=f==3?693:723,bottom=f==3?749:809;
  Strip(new(source.Position.X,top,x-source.Position.X,bottom-top));
  Strip(new(source.Position,new(source.Size.X,top-source.Position.Y)));
  Strip(new(source.Position.X,bottom,source.Size.X,source.End.Y-bottom));
  cutWrist=foot+((f==3?V(369,719):V(884,748))-pin)*k;
  ProjectSteel(sheet,pitch);
 }
 void ProjectSteel(Texture2D sheet,float pitch){
  cutEdge=cutWrist+V(EdgeLength(cutArmor),0).Rotated(pitch);
  // Sample the exact same bevel at maximum extension and in follow-through.
  float height=cutArmor?41:29;
  canvas.DrawSetTransform(cutWrist,pitch);
  canvas.DrawTextureRectRegion(sheet,new Rect2(-5,-height*.5f,EdgeLength(cutArmor)+5,height),
   new Rect2(371,cutArmor?700:702,155,cutArmor?39:35));
  canvas.DrawSetTransform(Vector2.Zero);
 }
 // The low bind uses a second pair of hip and shoulder drawings.
 // Each ends at the guard. Sample the same physical bevel for both
 // levels, and aim by turning at the wrist instead of raising the shoe.
 public static int LowStroke(float y,bool armor)=>y<(armor?-173:-158)?-1:y<(armor?-105:-98)?0:1;
 readonly record struct LowRegister(Vector2 Pin,Vector2 Guard,Vector2[] Silhouette);
 static readonly LowRegister[] lowFrames=[
  new(V(266,474),V(465,265),[V(472,0),V(472,228),V(469,255),V(461,290),V(571,403),V(591,512)]),
  new(V(1022,474),V(1218,273),[V(1236,0),V(1236,241),V(1228,267),V(1205,299),V(1232,327),V(1323,468),V(1331,512)]),
  new(V(269,987),V(483,772),[V(491,512),V(490,747),V(486,775),V(477,806),V(557,896),V(591,1024)]),
  new(V(1022,987),V(1220,777),[V(1236,512),V(1236,755),V(1228,781),V(1200,812),V(1223,837),V(1322,980),V(1323,1024)])
 ];
 static float LowScale(bool armor)=>armor?.818f:.748f;
 static LowRegister LowRegistration(int pose,bool armor)=>lowFrames[(armor?2:0)+pose];
 // The wolf's long mantle needs another half step to clear the
 // crouching flank. Slide the point of contact up the blade, stopping
 // short of burying the tip in the floor for ankle-height enemies.
 static float LowBind(float y,bool armor)=>Mathf.Lerp(armor?.682f:.808f,.954f,Ramp(y,-58,-18));
 public static (Vector2 grip,Vector2 end) LowEdge(int pose,bool armor,float height){
  var g=LowRegistration(pose,armor);
  var grip=(g.Guard-g.Pin)*LowScale(armor);
  float len=EdgeLength(armor);
  float sin=Math.Clamp((height-grip.Y)/(len*LowBind(height,armor)),-.22f,.75f);
  return (grip,grip+V(MathF.Sqrt(1-sin*sin),sin)*len);
 }
 public static Vector2 LowPlant(Vector2 mark,bool armor,int pose){
  var (grip,edge)=LowEdge(pose,armor,mark.Y);
  return mark-grip.Lerp(edge,LowBind(mark.Y,armor));
 }
 // Registered body strips stop just outside the guard and follow the
 // front knee. Four poses, all UVs in the same atlas as the source art.
 static readonly int[] bodyStrip=[0,1,2,1,3,2];
 static readonly Color[] bodyTint=[Colors.White,Colors.White,Colors.White,Colors.White];
 readonly Vector2[] lowXY=new Vector2[4],lowUV=new Vector2[4];
 void LowBody(int pose,Vector2 foot,bool braking){
  var g=LowRegistration(pose,cutArmor);
  var (grip,end)=LowEdge(pose,cutArmor,cutMark.Y);
  float pitch=(end-grip).Angle();
  if(braking)pitch=Mathf.Lerp(pitch,Math.Max(.58f,pitch),Ramp(WindTime,.051f,.124f));
  cutWrist=foot+grip;
  ProjectSteel(cutArmor?wolfSheet:sweepSheet,pitch);
  int left=768*pose;
  float scale=LowScale(cutArmor);
  Noel.Draw(canvas,Noel.Low+pose+(cutArmor?2:0),new Rect2(foot+(V(left,cutArmor?512:0)-g.Pin)*scale,V(768,512)*scale));
  var tex=lowerSheet.GetRid();
  for(int j=1;j<g.Silhouette.Length;j++){
   var top=g.Silhouette[j-1];var bottom=g.Silhouette[j];
   lowUV[0]=V(left,top.Y);lowUV[1]=top;
   lowUV[2]=V(left,bottom.Y);lowUV[3]=bottom;
   for(int i=0;i<4;i++){
    lowXY[i]=foot+(lowUV[i]-g.Pin)*scale;
    lowUV[i]/=V(1536,1024);
   }
   RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(),bodyStrip,lowXY,bodyTint,lowUV,texture:tex);
  }
 }
 void StepWind(){
  if(form>=3)return;
  if(!PlateLoad.Commit(ref sweepRequest,ref sweepSheet)&&!PlateLoad.Commit(ref wolfRequest,ref wolfSheet)
     &&!PlateLoad.Commit(ref turnRequest,ref turnSheet)
     &&!PlateLoad.Commit(ref lowerRequest,ref lowerSheet)&&!PlateLoad.Commit(ref shearRequest,ref shearSheet)
     &&!PlateLoad.Commit(ref recoveryStripJob,ref recoveryStrip)&&!PlateLoad.Commit(ref recoveryGuardJob,ref recoveryGuard)
     &&!PlateLoad.Commit(ref deflectJob,ref deflectSheet)
     &&!PlateLoad.Commit(ref carryJob,ref carrySheet)&&!PlateLoad.Commit(ref apexJob,ref apexSheet))StepLane();
  if(stroke<0)return;
  if(!StrokeCurrent||ending){stroke=-1;return;}
  if((fieldMask&1)==0)cutWithGuts=false;
  if(!StrokePlaying){stroke=-1;next=0;}
 }
 bool DirectWind(Vector2 origin){
  if(!StrokePlaying||main.Style?.Key!=32||wounded!=null)return false;
  if(!OwnGuts&&!foldBack&&form!=0)return false;
  float t=WindTime,w=AttackWind;
  if(!Silver){
   Draw(Clips.Heroes[form*3+2].At(t<0?.45f*w:.5f+.5f*Ease(t/.28f)),origin,310);
   return true;
  }
  GroundInk(origin,90,310,1);
  if(OwnGuts&&bannerSheet!=null){
   if(t>.271f)TalonFigure(0,origin);
   else DrawOrder(false,t<0&&w<.57f?0:t>.142f?4:5,origin,0,1);
  }else{
   int phase=t<0?w<.38f?1:6:t<.079f?7:t<.16f?5:t<.285f?11:0;
   TalonFigure(phase,origin);
  }
  return true;
 }
 void PaintWind(){
  if(EdgeReady){
   cutArmor=fieldArmor;
   if((cutArmor?wolfSheet:sweepSheet)!=null){
    var p=GutsHome();
    GroundInk(p,cutArmor?113:26,cutArmor?550:339,1);
    DrawStrokeCel(0,p,0);
   }
   return;
  }
  if(!StrokePlaying||main.Style?.Key!=32)return;
  float t=WindTime,w=AttackWind;
  if(!OwnGuts&&!foldBack&&form!=0)return;
  if(!cutSettled&&t>=0){
   Vector2 near=default;
   foreach(var s in steelSamples)if(s.Visible&&(near==default||s.point.X<near.X))near=s.point;
   if(near!=default&&!foldBack)cutMark=near;
   cutSettled=true;
  }
  bool seen=OwnGuts;
  if(seen){
   var home=GutsHome();
   int low=lowerSheet==null||holdAdvance?-1:LowStroke(cutMark.Y,cutArmor);
   var step=low>=0?LowPlant(cutMark,cutArmor,low):EdgePlant(cutMark,cutArmor);
   if(holdAdvance)step=new Vector2(FoldPlant(cutMark.X,cutArmor),home.Y);
   bool run=!holdAdvance&&step.X-cutBegin.X>110;
   int frame=turnSheet==null?SweepCel(w,t):SweepStride(w,t,run);
   PlantSweep(frame,step,home,low,w,t,out float lift);
   float pitch=holdAdvance?-.045f:EdgePitch(cutMark.Y,cutArmor);
   if(frame==4)pitch=Mathf.Lerp(pitch,.63f,Ease((t-.046f)/.103f));
   if(t>=.313f){
    float back=Ease((t-.248f)/.264f);
    int pose=cutArmor?(back<.52f?114:113):(back<.48f?23:back<.86f?19:26);
    bool valid=false;
    if(!cutArmor&&SteelBound)foreach(var hit in steelSamples)if(hit.Visible){valid=true;break;}
    int cel=SweepReturnCel(t,cutArmor,valid);
    if(!DrawRecovery(cel,cutFoot,339,back))Draw(pose,cutFoot,cutArmor?550:339);
   }else{
    CastSoles(frame,low,lift);
    if(frame>=6)DrawTurnCel(frame);
    else if(low>=0&&frame is 3 or 4){
     int cel=frame==3?low:1;
     LowBody(cel,cutFoot,frame==4);
    }else DrawStrokeCel(frame,cutFoot,pitch);
    if(t>=0&&firstEdge==default){firstWrist=cutWrist;firstEdge=cutEdge;}
   }
   RememberGuts(cutFoot);
  }
  if(t<0||t>.235f||!SteelBound)return;
  WindContacts(t,seen);
 }
 void WindContacts(float t,bool seen){
  Vector2 pivot=seen?firstWrist:V(121,wounded!=null&&woundHeight<=250?-112:-162);
  Vector2 from=foldBack&&seen?firstEdge:pivot;
  Vector2 far=default;
  foreach(var s in steelSamples)if(s.Visible&&(far==default||s.point.X>far.X))far=s.point;
  if(far==default)return;
  if(!CourtProof&&t<.223f){
   if(foldBack)ReturnEdge(from,far,t,seen);
   else FlowFromEdge(from,far,t,seen);
  }
  foreach(var hit in steelSamples){
   if(!hit.Visible)continue;
   float age=hit.painted?(float)(clock-hit.at):0;
   var d=(hit.point-from).Normalized();
   if(!CourtProof){
    FoilReceipt(hit.point,d,d,hit,age);
    if(hit.lethal&&hit.lost>0&&!foldBack)BreakThrough(hit.point,d,age);
   }
   float error=seen&&!foldBack&&hit.point==cutMark?hit.point.DistanceTo(Geometry2D.GetClosestPointToSegment(hit.point,firstWrist,firstEdge)):0;
   SteelPainted(hit,error);
  }
 }
 // Carry the same cut out the far side of a lethal target. Two edges of
 // the spent air split and drop away. No second impact, mark or voice.
 void BreakThrough(Vector2 pin,Vector2 direction,float age){
  if(shearSheet==null||age<.009f||age>=.228f||direction.LengthSquared()<.9f)return;
  float t=Ramp(age,.009f,.228f);
  float length=96+57*Pulse(t)-44*t;
  float a=1-Ramp(age,.069f,.226f);
  for(int sign=-1;sign<=1;sign+=2){
   float slant=sign*(.104f+.147f*t);
   var start=pin+direction*(12+72*t)+direction.Orthogonal()*(sign*(3+16*t))+V(0,18*t*t);
   canvas.DrawSetTransform(start,direction.Angle()+slant);
   var region=new Rect2(sign<0?711:198,age<.084f?552:798,575,176);
   canvas.DrawTextureRectRegion(shearSheet,new Rect2(0,-12,length,29),region,Alpha(Colors.White,.93f*a));
  }
  canvas.DrawSetTransform(Vector2.Zero);
 }
 // A single strip runs from the real end of the bevel. The first
 // tangent matches the sword, then the air straightens along the row.
 // The force can detach in recovery; it never follows the returning hand.
 const int FlowSegments=18;
 static readonly int[] flowOrder=Enumerable.Range(0,FlowSegments)
  .SelectMany(k=>new[]{2*k,2*k+1,2*k+2,2*k+1,2*k+3,2*k+2}).ToArray();
 sealed class ShearRibbon {
  internal readonly Vector2[] points=new Vector2[2*(FlowSegments+1)];
  internal readonly Vector2[] coords=new Vector2[2*(FlowSegments+1)];
  internal readonly Color[] ink=new Color[2*(FlowSegments+1)];
  internal readonly Vector2[] keel=new Vector2[FlowSegments+1];
 }
 ShearRibbon ribbon;
 public static Vector2 ShearPoint(Vector2 tip,Vector2 end,Vector2 steel,float u){
  var p=tip.Lerp(end,u);
  float x=end.X-tip.X;
  if(steel.X<1||x<1)return p;
  float span=Math.Min(124,x);
  float d=u*x;
  if(d>=span)return p;
  float slope=steel.Y/steel.X-(end.Y-tip.Y)/x;
  float remaining=1-d/span;
  return p+V(0,d*remaining*remaining*remaining*Math.Clamp(slope,-1.5f,1.5f));
 }
 void FlowFromEdge(Vector2 from,Vector2 far,float t,bool seen){
  float v=Ease(t/.223f);
  Vector2 origin=seen?firstEdge:from;
  var end=far+V(68,0);
  if(end.X-origin.X<36)return;
  var axis=end-origin;
  var unit=axis.Normalized();
  var steel=seen?firstEdge-firstWrist:axis;
  var bright=new Color("fff1dc");
  var red=new Color("eda466");
  var air=ribbon??=new();
  int f=t<.042f?0:t<.096f?1:t<.163f?2:3;
  float h=Math.Clamp(axis.Length()*.18f,43,144)*(1+.37f*v);
  float opacity=(f<2?.97f:.86f)*(1-Ease((t-.135f)/.09f));
  float peel=1-Ease(t/.103f);
  for(int j=0;j<=FlowSegments;j++){
   float u=(float)j/FlowSegments;
   var p=ShearPoint(origin,end,steel,u)+axis*(.087f*v)-V(0,v*18);
   air.keel[j]=p;
   float top=f<2?.657f:.5f;
   float width=h*Ramp(u,-.06f,.22f);
   air.points[2*j]=p-V(0,width*top);
   air.points[2*j+1]=p+V(0,width*(1-top));
   air.coords[2*j]=V(u,.25f*f+.001f);
   air.coords[2*j+1]=V(u,.25f*(f+1)-.001f);
   var a=Alpha(Colors.White,opacity*(1-Ramp(u,.914f,1))*(1-v*(1-u)));
   air.ink[2*j]=air.ink[2*j+1]=a;
  }
  if(shearSheet!=null)
   RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(),flowOrder,air.points,air.ink,air.coords,texture:shearSheet.GetRid());
  if(peel>0)canvas.DrawPolyline(air.keel,Alpha(bright,peel),2+peel*3,true);
  for(int i=1;i<=5;i++){
   float u=(t-.014f*i)/.137f;
   if(u<=0||u>=1)continue;
   var p=ShearPoint(origin,end,steel,i*.14f+.19f*Ease(u))+V(0,(i%2==0?-1:1)*(17+i*4)*Pulse(u));
   var d=unit*(9+21*Pulse(u));
   canvas.DrawColoredPolygon([p,p-d+V(0,-1.5f),p-2*d],Alpha(i%2==0?bright:red,.83f*Pulse(u)));
  }
 }
 void ReturnEdge(Vector2 from,Vector2 to,float t,bool steel){
  float a=1-Ramp(t,.039f,.187f);
  // Stop visibly clear of a mounted actor's muzzle. With a real sword
  // point, the edge itself sets the approach. The reflected part can
  // only be drawn from an actual receipt on the caster.
  float clearance=Math.Clamp(to.X+322-from.X,31,208);
  Vector2 fold=from+V(clearance,steel?-9:-32);
  if(shearSheet!=null&&a>.001f){
   int phase=t<.045f?0:t<.095f?1:t<.149f?2:3;
   void Cut(Vector2 start,Vector2 end,float width,Color ink){
    Vector2 d=end-start;
    if(d.LengthSquared()<15)return;
    canvas.DrawSetTransform(start,d.Angle());
    canvas.DrawTextureRectRegion(shearSheet,new Rect2(0,width*-.56f,d.Length(),width),
     new Rect2(0,phase*256,1536,256),Alpha(ink,a*.91f));
    canvas.DrawSetTransform(Vector2.Zero);
   }
   var bite=fold-V(0,36);
   Cut(from,bite,Math.Clamp(clearance*.243f,12,53),Colors.White);
   Cut(fold+V(-6,27),to,Math.Clamp((to-fold).Length()*.126f,33,87),new Color("dccef3"));
  }
  RiftGate(fold,(steel?77:113)+14*Pulse(t/.196f),1-Ramp(t,.055f,.211f),t*9,false);
  if(a<=0)return;
  // One pressure front, with its base still hooked into the split.
  var heel=fold+V(-6,27);
  var edge=(to-heel).Normalized();
  var normal=edge.Orthogonal();
  var bend=heel.Lerp(to,.42f)+normal*(13+15*(1-a));
  if(heel.DistanceSquaredTo(to)>36){
   var lit=new Color("fff4d8");
   var dark=Alpha(riftNight,.69f*a);
   var seam=Alpha(riftRim,.94f*a);
   var teeth=normal*(a*10);
   canvas.DrawPolygon([heel,bend-teeth,bend+teeth],[seam,dark,seam]);
   canvas.DrawPolygon([bend-teeth,to,bend+teeth],[dark,seam,seam]);
   canvas.DrawPolyline([from,fold-V(0,36),heel,bend+teeth*.86f,to],Alpha(lit,a),1.6f+1.8f*a,true);
  }
 }
}
