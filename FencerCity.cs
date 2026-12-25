namespace WhiteHawk;

public sealed partial class Motion {
 PlateLoad pasLoad,standardLoad,cityLoad;
 Texture2D pasSheet,standardSheet,citySheet;
 // Study pass B1 keeps the pointe and the planted standard. B2 ties the
 // chain to changing grips and gives the formation the lead instead.
 static readonly bool FootLead=true;
 static readonly bool StandardLead=true;
 double openingDance=-80,cityAt=-80,watchLiftAt=-80,danceStart=-80;
 int nextGuard,previousGuard;
 bool finishedDance,citySound,danceSound;
 bool ReadyDancer=>dead<0&&form<3&&!ending;
 float StandardAge=>(float)(clock-cityAt);
 float WatchAge=>(float)(clock-watchLiftAt);
 bool PowerMoving=>ReadyDancer&&(StandardAge<1.62f||WatchAge<.52f||clock-openingDance<.85||finishedDance||clock-danceStart<.67);
 void ArmStudy(int key){
  if(key is 50 or 81)ReadySalute();
  if(key==55&&pasSheet==null&&pasLoad==null)pasLoad=new("pas.png");
  if(key==81){
   if(standardSheet==null&&standardLoad==null)standardLoad=new("standard.png");
   if(!CourtProof&&citySheet==null&&cityLoad==null)cityLoad=new("portcullis.png");
  }
 }
 void OpenStudy(int key){
  if(key!=55&&key!=81)return;
  ArmStudy(key);
  if(key==55){openingDance=clock;danceSound=false;nextGuard=0;finishedDance=false;}
  else {cityAt=clock;citySound=false;}
  next=0;
 }
 void ClearStudy(){
  PlateLoad.Discard(ref pasLoad);PlateLoad.Discard(ref standardLoad);PlateLoad.Discard(ref cityLoad);
  pasSheet=standardSheet=citySheet=null;
  danceStart=cityAt=watchLiftAt=openingDance=-80;
  nextGuard=previousGuard=0;finishedDance=false;
 }
 void StudyTick(){
  if(form>=3)return;
  if(!PlateLoad.Commit(ref pasLoad,ref pasSheet)&&!PlateLoad.Commit(ref standardLoad,ref standardSheet))
   PlateLoad.Commit(ref cityLoad,ref citySheet);
  if(!ReadyDancer)return;
  if(!CourtProof&&!citySound&&StandardAge>=.466f&&StandardAge<.545f){
   citySound=true;PlayWave("Greatsword_Plate_3",.112f,-19);
  }
  // A completed turn can use the first quiet part of a recovery, but
  // never steal a target's unresolved contact or extend a game action.
  if(finishedDance&&danceStart<0&&(main.Clip==null&&!talonPlaying)){
   danceStart=clock;next=0;
  }
  if(finishedDance&&danceStart>=0){
   if(clock-danceStart>=.61)finishedDance=false;
   else if(!CourtProof&&!danceSound&&clock-danceStart>=.29&&clock-danceStart<.39){
    danceSound=true;PlayWave("Rapier_Plate_3",.117f,-22);
   }
  }
 }
 internal static void DanceStep(Creature owner,int count,bool complete)=>Try(owner,m=>{
  if(!m.ReadyDancer)return;
  m.next=0;
  m.nextGuard=complete?0:Math.Clamp(count,0,2);
  m.finishedDance=complete;m.danceSound=false;
  m.danceStart=complete?-1:count>0?m.clock:-80;
 });
 internal static void NewWatch(Creature owner)=>Try(owner,m=>{
  if(!m.ReadyDancer)return;
  m.ReadySalute();m.watchLiftAt=m.clock;m.next=0;
 });
 void StoreStep(int key){
  previousGuard=CrimsonEgg.Sword(key)?nextGuard:0;
  if(key!=55)openingDance=-80;
  if(key!=81)cityAt=-80;
  if(finishedDance){finishedDance=false;danceStart=-80;}
  watchLiftAt=-80;
 }
 static readonly Vector2[] pasPin=[new(242,484),new(708,482),new(1294,493),new(151,996),new(695,996),new(1304,964)];
 static readonly Rect2[] pasUv=[
  new(0,0,506,506),new(512,0,509,506),new(1024,0,512,506),
  new(0,514,467,510),new(469,514,534,510),new(1005,514,531,510)];
 static readonly Vector2[] standardPin=[new(263,475),new(790,475),new(1296,475),new(239,985),new(750,985),new(1262,985)];
 static readonly float[] standardScale=[.844f,.847f,.845f,.84f,.838f,.838f];
 void DrawPas(int f,Vector2 foot){
  var box=pasUv[f];
  float k=f is 2 or 4?.678f:.701f;
  canvas.DrawTextureRectRegion(pasSheet,new Rect2(foot+(box.Position-pasPin[f])*k,box.Size*k),box);
  Noel.Draw(canvas,Noel.Pas+f,new Rect2(foot+(box.Position-pasPin[f])*k,box.Size*k));
 }
 void DrawFlag(int f,Vector2 foot){
  var box=new Rect2((f%3)*512,(f/3)*512,512,512);
  var k=standardScale[f];
  canvas.DrawTextureRectRegion(standardSheet,new Rect2(foot+(box.Position-standardPin[f])*k,box.Size*k),box);
  Noel.Draw(canvas,Noel.Flag+f,new Rect2(foot+(box.Position-standardPin[f])*k,box.Size*k));
 }
 public static int DancePoint(int count,bool toe)=>toe?count==1?2:3:count==1?1:2;
 public static int DanceLanding(float t,bool toe)=>toe?t<.073f?3:t<.207f?4:t<.388f?5:t<.505f?2:0:
  t<.103f?1:t<.207f?5:t<.398f?0:2;
 bool DanceEntry(Vector2 origin,float u,float contact,int key){
  if(!Silver||pasSheet==null||previousGuard==0||key is 31 or 32||!ReadyDancer||
    u>=contact*.34f||steelRecorded>0)return false;
  GroundInk(origin,90,310,1);
  int f=DancePoint(previousGuard,CourtProof&&FootLead);
  if(!CourtProof&&previousGuard==2&&u>=contact*.135f)f=3;
  DrawPas(f,origin+V(9*Pulse(u/(contact*.34f)),0));
  return true;
 }
 bool StudyBody(Vector2 p){
  if(!ReadyDancer||wounded!=null||talonPlaying||PalmReady||clock-hurt<.206||
    main.Clip!=null&&main.CardKey is not (55 or 81)||WickVisible||intent>0)return false;
  bool rest=main.Clip==null;
  float d=(float)(clock-openingDance);
  bool start=d<.819f;
  bool finish=finishedDance&&danceStart>=0&&rest;
  bool hold=rest&&nextGuard>0;
  bool castle=StandardAge<1.291f||WatchAge<.426f;
  if(!start&&!finish&&!hold&&!castle)return false;
  if(!Silver){
   if(hold&&!finish&&!start&&!castle)return false;
   float t=castle?Math.Min(StandardAge/.97f,WatchAge/.426f):start?d/.819f:(float)(clock-danceStart)/.61f;
   Draw(Clips.Heroes[form*3+2].At(Math.Clamp(t,0,1)),p,310);return true;
  }
  if(castle){
   if(standardSheet==null||bannerSheet==null)return false;
   GroundInk(p,90,310,1);
   float t=StandardAge;
   if(WatchAge<.426f){
    DrawOrder(false,WatchAge<.137f?0:WatchAge<.316f?2:4,p,0,1);
   }else if(!StandardLead){
    DrawOrder(false,t<.26f?4:t<.605f?1:t<1.05f?2:0,p,0,1);
   }else{
    int f=t<.157f?0:t<.265f?1:t<.459f?2:t<.615f?3:t<.878f?4:5;
    DrawFlag(f,p);
   }
   return true;
  }
  if(pasSheet==null)return false;
  GroundInk(p,90,310,1);
  if(start){
   DrawPas(FootLead?(d<.22f?0:d<.52f?2:1):(d<.26f?1:d<.478f?5:0),p);
  }else if(finish){
   float t=(float)(clock-danceStart);
   int f=DanceLanding(t,FootLead);
   float rise=FootLead?Pulse(t/.211f):0;
   DrawPas(f,p+V((FootLead?22:-9)*Pulse(t/.395f),-rise*29));
  }else{
   // A balanced high guard can be held while the player reads a card.
   // The raised knee is reserved for the instant of takeoff.
   int f=DancePoint(nextGuard,CourtProof&&FootLead);
   DrawPas(f,p);
  }
  return true;
 }
 // A fixed mortise hides the rising teeth. The crop belongs to the grille,
 // not to the wings or to an opaque rectangle covering the combat view.
 public static float GateRise(float at)=>Ease((at-.477f)/.476f);
 // Cast the moving portcullis onto the actual floor. Project only the
 // strip between the threshold and the near edge of the combat lane.
 // Every bar takes its pitch and spacing from the grille atlas region.
 static readonly Color gateShade=new("181523"),gateLintel=new("958875");
 public static float RaisedTeeth(float lift)=>Math.Clamp((1-lift*1.24f),0,1);
 void GateFloor(Vector2 foot,float k,float lift,float opacity){
  float span=202*k;
  var a=foot+V(-span,1);
  var b=foot+V(span,1);
  var cold=Alpha(gateShade,.72f*opacity);
  var clear=Alpha(gateShade,0);
  canvas.DrawPolygon([a-V(159,0),b+V(159,0),b+V(214,42),a-V(157,-42)],[cold,cold,clear,clear]);
  var fall=RaisedTeeth(lift);
  if(fall<.025f||opacity<.025f)return;
  // The lit interval grows from the far ends of the shadows. The same
  // foreshortening is applied to the chain, crossbar and iron points.
  var dark=Alpha(new Color("100f20"),opacity*.66f);
  Vector2 Project(float x,float y)=>foot+V(x,0)+(V(116+x*.32f,56)*y);
  float shift=1-fall;
  for(int i=0;i<8;i++){
   float x=(i-3.5f)*(49.4f*k);
   float w=9.75f*k;
   var s=Project(x-w,shift);
   var e=Project(x+w,shift);
   var s1=Project(x-w,1);
   var e1=Project(x+w,1);
   canvas.DrawPolygon([s,e,e1,s1],[dark,dark,clear,clear]);
  }
  for(int i=0;i<3;i++){
   float r=.17f+i*.291f+shift;
   if(r>.92f)break;
   var ink=Alpha(gateShade,opacity*.57f*(1-r));
   canvas.DrawColoredPolygon([Project(-span,r),Project(span,r),Project(span,r+.056f),Project(-span,r+.056f)],ink);
  }
 }
 void GateTunnel(Vector2 basePoint,float k,float lift,float opacity){
  // The stone surround hides this inner barrel vault. Keep its horizon
  // fixed while the grille rises. No full-screen light or phantom allies.
  var floor=basePoint+V(0,2);
  var sill=V(204*k,0);
  var soffit=floor-V(0,608*k);
  var top=Alpha(new Color("0e1224"),.97f*opacity);
  var bottom=Alpha(new Color("393245"),.93f*opacity);
  canvas.DrawPolygon([soffit-sill,soffit+sill,floor+sill,floor-sill],[top,top,bottom,bottom]);
  var far=floor+V(-32,-57);
  var warm=Alpha(new Color("f6d899"),opacity*(.14f+.32f*lift));
  var cold=Alpha(new Color("887984"),.73f*opacity);
  var shoulder=far-V(0,102);
  const int slices=12;
  Vector2 Arch(int i,float r)=>shoulder+V(-MathF.Cos(MathF.PI*i/slices),-MathF.Sin(MathF.PI*i/slices))*r;
  var half=V(39,0);
  canvas.DrawPolygon([shoulder-half,shoulder+half,far+half,far-half],[bottom,bottom,warm,warm]);
  for(int i=0;i<slices;i++){
   var shade=Alpha(gateLintel,.29f*opacity*(1-.36f*(i%2)));
   var inner=Arch(i,39);var next=Arch(i+1,39);
   canvas.DrawColoredPolygon([inner,next,Arch(i+1,48),Arch(i,48)],shade);
  }
  for(int side=-1;side<2;side+=2){
   var l=V(side*39,0);var r=V(side*48,0);
   canvas.DrawPolygon([shoulder+l,shoulder+r,far+r,far+l],[cold,top,top,cold]);
  }
  canvas.DrawPolygon([far-half,far+half,floor+sill,floor-sill],[warm,warm,cold,cold]);
  for(int i=0;i<6;i++){
   float u=i/6f;
   var l=(far-half).Lerp(floor-sill,u*u);
   var r=(far+half).Lerp(floor+sill,u*u);
   canvas.DrawLine(l,r,Alpha(gateShade,opacity*.38f),1+u*.94f,true);
  }
  GateFloor(floor,k,lift,opacity);
 }
 void StudyBackdrop(){
  if(!ReadyDancer||CourtProof||StandardAge>=1.56f||citySheet==null)return;
  float t=StandardAge;
  float a=Ease(t/.303f)*(1-Ease((t-1.024f)/.514f));
  if(a<.002f)return;
  const float k=.55f;
  var pin=V(545,985);
  var basePoint=V(-57,-38);
  var lift=GateRise(t);
  GateTunnel(basePoint,k,lift,a);
  var offset=V(0,626*lift);
  const float top=359;
  float y=top+offset.Y;
  if(y<977){
   var crop=new Rect2(1079,y,415,977-y);
   canvas.DrawTextureRectRegion(citySheet,new Rect2(basePoint+(V(337,top)-pin)*k,crop.Size*k),crop,
    Alpha(new Color("bfd0ed"),a*.97f));
  }
  canvas.DrawTextureRectRegion(citySheet,new Rect2(basePoint-pin*k,V(1078,1024)*k),new Rect2(0,0,1078,1024),
    Alpha(new Color("a9b5c9"),a*.974f));
 }
 bool DressRank(int id,int slot,ref int pose,ref Vector2 shift,ref float tilt,float opacity){
  bool check=WatchAge<.51f;
  if(!check&&StandardAge>=1.4f||!ReadyDancer)return false;
  float t=check?WatchAge:StandardAge;
  float onset=check?slot*.031f:StandardLead?.45f+slot*.074f:.06f+slot*.141f;
  float duration=check?.418f:StandardLead?.71f:.89f;
  float u=(t-onset)/duration;
  if(u<=0||u>=1)return false;
  float close=Ease(u/.34f)*(1-Ease((u-.76f)/.24f));
  var advance=V((check?5:StandardLead?15:37)*close,-4*Pulse(u/.314f));
  if(id==0&&(fieldArmor?ironSheet:captainSheet)!=null){
   var foot=StationFoot(slot);
   if(check&&DrawSalute(u,false,foot,opacity))return true;
   if(!check)foot+=advance;
   int f=check?u<.28f?4:5:StandardLead?u<.23f?0:u<.48f?4:5:u<.32f?1:2;
   GroundInk(foot,fieldArmor?113:26,fieldArmor?550:339,opacity);
   DrawOrder(true,f,foot,0,opacity);return true;
  }
  shift+=advance;tilt-=.032f*close;
  return close>.085f&&Respond(id,slot,check?2:u<.45f?1:2,shift,tilt,opacity);
 }
}
