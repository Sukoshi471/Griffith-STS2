using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;
public sealed partial class Motion {
 public enum Gesture { None, Sword, Heavy, Guard, Siege, Raid, Charge, Ember, Choice, Bond, March, Crest, Eclipse }
 public static Gesture HandRoute(int key){
  if(key is 26 or 27)return Gesture.Eclipse;
  if(key is 14 or 58 or 76)return Gesture.Heavy;
  if(CrimsonEgg.Sword(key))return Gesture.Sword;
  if(IsGuard(key))return Gesture.Guard;
  if(IsSiege(key))return Gesture.Siege;
  if(IsRaid(key))return Gesture.Raid;
  if(IsCharge(key))return Gesture.Charge;
  if(IsEmber(key))return Gesture.Ember;
  if(IsChoice(key))return Gesture.Choice;
  if(IsBond(key))return Gesture.Bond;
  if(IsMarch(key))return Gesture.March;
  return IsCrest(key)?Gesture.Crest:Gesture.None;
 }
 public static bool ApostleStrike(int key,bool dark)=>dark&&key is 14 or 58;
 public static Gesture RouteGesture(int key,bool dark)=>ApostleStrike(key,dark)?Gesture.Siege:dark&&key==76?Gesture.None:HandRoute(key);
 public static void HandGesture(Creature actor,int key,int stage,Creature target,FalconCard source=null){
  var route=RouteGesture(key,(key is 14 or 58 or 76)&&actor?.Player?.Relics?.OfType<CrimsonEgg>().Any(e=>e.Dark)==true);
  if(stage==1&&route!=Gesture.Sword)Try(actor,m=>{if(m.intent==3)m.DropFoil();});
  if(route is Gesture.None or Gesture.Eclipse)return;
  if(stage!=4){
   if(route==Gesture.Heavy)HeavyHand(actor,key,stage,target);
   else if(route==Gesture.Sword)TalonAim(actor,stage,target,key);
  }
  Try(actor,m=>{
   if(stage!=4&&source!=null){
    if(stage==0)m.pendingHands.Remove(key);
    else m.pendingHands[key]=source;
    if(m.acceptedKey==key)m.acceptedKey=-1;
   }
   if(key is 10 or 58 or 83)m.ForecastGesture(key,stage,source);
   switch(route){
    case Gesture.Guard:m.GuardHand(key,stage);break;
    case Gesture.Siege:
     m.SiegeHand(actor,key,stage,target);
     if(key==19)m.PreviewFold(stage,target);
     break;
    case Gesture.Raid:m.RaidHand(actor,key,stage,target);break;
    case Gesture.Charge:m.ChargeHand(actor,key,stage,target);break;
    case Gesture.Ember:case Gesture.Choice:case Gesture.Bond:case Gesture.March:case Gesture.Crest:
     m.EmberHand(actor,key,stage);break;
   }
   if(m.wounded!=null)m.WoundHand(actor,key,stage,target);
  });
 }
 // An older order cannot clear a newer copy between Cleanup(true) and OnPlay.
 readonly Dictionary<int,FalconCard> pendingHands=new();
 int acceptedKey=-1;
 public static bool OwnsPreview(object preview,object played,bool automatic,bool first,bool holding)=>
  !automatic&&first&&!holding&&ReferenceEquals(preview,played)&&played!=null;
 public static void OrderAccepted(Creature actor,int key,FalconCard source,CardPlay play)=>Try(actor,m=>{
  m.pendingHands.TryGetValue(key,out var pending);
  bool own=OwnsPreview(pending,source,play.IsAutoPlay,play.IsFirstInSeries,TalonInput.Holding(actor,key));
  m.acceptedKey=own?key:-1;
  if(!own)return;
  m.pendingHands.Remove(key);
  if(key==31&&OwnsClaw(m.selectedBlade,m.intent))m.DropFoil();
  HandGesture(actor,key,4,null);
 });
 // Keep a returning unit in the same lane. Three non-vanguards can act in one tick.
 Track SupportTrack(int id){
  if(left.Clip!=null&&left.Id==id)return left;
  if(right.Clip!=null&&right.Id==id)return right;
  if(rear.Clip!=null&&rear.Id==id)return rear;
  if(left.Clip==null)return left;
  if(right.Clip==null)return right;
  if(rear.Clip==null)return rear;
  return rear.Start<Math.Min(left.Start,right.Start)?rear:left.Start<right.Start?left:right;
 }
 public static float BandStation(int id,int slot)=>slot switch{
  0=>id==3?197:Station(id),1=>313,_=>470
 };
 static float SupportOffset(Track tr,int slot)=>BandStation(tr.Id,slot)-Station(tr.Id);

 // Oath emblems are earned by an actual effect, separate from the permanent
 // pledge on a unit. Each trigger occupies its own short, non-blocking ribbon.
 readonly double[] oathStart=[-10,-10,-10,-10,-10,-10,-10];
 readonly int[] oathSlot=new int[7];
 static readonly AtlasTexture[] oathIcons=new AtlasTexture[7];
 double oathEnd=-10;
 bool OathMoving=>clock<oathEnd;
 const float OathLife=.59f;
 public static void Oath(CrimsonEgg egg,int id){
  if(TestMode.IsOn||id is <0 or >6)return;
  Try(egg.Owner?.Creature,m=>{
   if(m.dead>=0||m.form>=3)return;
   try{
    oathIcons[id]??=VowArt.Tile("vows",id);
    int used=0;
    for(int i=0;i<7;i++)if(m.clock-m.oathStart[i]<OathLife)used|=1<<m.oathSlot[i];
    m.oathSlot[id]=(used&1)==0?0:(used&2)==0?1:2;
    m.oathStart[id]=m.clock;m.oathEnd=m.clock+OathLife;m.next=0;
    m.canvas.QueueRedraw();
   }catch(Exception ex){Warn(ex);}
  });
 }
 public static float OathVisibility(float seconds)=>Ease(seconds/.065f)*(1-Ease((seconds-.395f)/.195f));
 void OathPaint(){
  if(!OathMoving||dead>=0||form>=3)return;
  for(int i=0;i<7;i++){
   float t=(float)(clock-oathStart[i]);
   if(t<0||t>=OathLife||oathIcons[i]==null)continue;
   float alpha=OathVisibility(t);
   var tint=new Color(Clips.Allies[i].Ink);
   var p=V(57+oathSlot[i]*122-61*(1-Ease(t/.13f)),-326-42*t);
   float radius=34+5*Pulse(t/.19f);
   var ink=Alpha(new Color("110f1b"),alpha*.9f);
   var gold=Alpha(new Color("ffdd8a"),alpha);
   canvas.DrawColoredPolygon([p+V(-55,35),p+V(-28,-37),p+V(73,-42),p+V(37,34)],ink);
   for(int j=0;j<4;j++){
    float s=Ease((t-.018f*j)/.16f);
    if(s<=.01f)continue;
    var root=p+V(26,22-j*12);
    var end=root+V((19+j*6)*s,-(10+j*5)*s);
    canvas.DrawColoredPolygon([root,end,root+V(0,-8)],Alpha(tint,alpha));
   }
   canvas.DrawTextureRect(oathIcons[i],new Rect2(p-V(radius,radius),V(radius*2,radius*2)),false,Alpha(Colors.White,alpha));
   for(int sign=-1;sign<=1;sign+=2){
    var b=p+V(0,sign*37);
    canvas.DrawLine(b+V(-54,3),b+V(52,-3),gold,2,true);
   }
  }
 }
}

