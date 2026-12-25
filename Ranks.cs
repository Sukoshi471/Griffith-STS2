using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
namespace WhiteHawk;
public sealed partial class Motion {
 // Only the resting actor may answer. Command events carry their actor
 // through nested rallies. No render callback can cause a draw or block.
 // Scope the read to one genuine 54 command. The history entry is
 // available before the internal block VFX wait finishes. The result
 // fallback is idempotent and used if the history was unavailable.
 internal sealed class BlockReceipt:IDisposable {
  readonly CombatHistory history;
  readonly Creature receiver;
  bool shown;
  internal BlockReceipt(Creature actor){
   receiver=actor;history=CombatManager.Instance?.History;
   if(history!=null)history.Changed+=Check;
  }
  void Check(){
   try{
    if(!shown&&history.Entries.LastOrDefault() is BlockGainedEntry e&&e.Amount>0&&
       ReferenceEquals(e.Receiver,receiver)&&e.CardPlay==null&&e.Props==ValueProp.Move)Confirm();
   }catch(Exception ex){Warn(ex);}
  }
  public void Confirm(){
   if(shown)return;
   shown=true;Regroup(receiver,true);
  }
  public void Dispose(){if(history!=null)history.Changed-=Check;}
 }
 enum OrderBeat {None,Call,Set,Answer,Plant,Shuffle,Block}
 struct OrderCue {public OrderBeat Beat;public double At;public double Deadline;public int Speaker;public bool Heard;}
 const int HawkSlot=12;
 readonly OrderCue[] line=new OrderCue[HawkSlot+1];
 readonly Queue<OrderCue>[] replies=new Queue<OrderCue>[HawkSlot+1];
 PlateLoad captainRequest,bannerRequest,ironRequest;
 Texture2D captainSheet,bannerSheet,ironSheet;
 bool lineBusy;
 // The short acknowledgement of 81 stops at a vertical salute. Only
 // the confirmed 50 team bonus carries the weapon into a forward guard.
 PlateLoad saluteRequest;
 Texture2D saluteSheet;
 void ReadySalute(){
  if((fieldMask&1)!=0&&saluteSheet==null&&saluteRequest==null)saluteRequest=new("watch.png");
 }
 static readonly Vector2[] salutePin=[
  new(231,474),new(726,474),new(1212,474),
  new(238,1005),new(729,1006),new(1206,1007)];
 static readonly int[] saluteColumn=[0,499,987,1536];
 public static int SalutePose(float u,bool advance){
  if(u<0||u>=1)return -1;
  if(advance)return u<.216f?0:u<.398f?1:2;
  return u<.218f||u>=.8f?0:1;
 }
 bool DrawSalute(float u,bool advance,Vector2 anchor,float opacity){
  if(saluteSheet==null)return false;
  int f=SalutePose(u,advance);
  if(f<0)return false;
  int left=saluteColumn[f],width=saluteColumn[f+1]-left;
  var box=new Rect2(left,fieldArmor?482:0,width,fieldArmor?542:482);
  var pin=salutePin[f+(fieldArmor?3:0)];
  float k=fieldArmor?.915f:.836f;
  GroundInk(anchor,fieldArmor?113:26,fieldArmor?550:339,opacity);
  canvas.DrawTextureRectRegion(saluteSheet,new Rect2(anchor+(box.Position-pin)*k,box.Size*k),box,Alpha(Colors.White,opacity));
  Noel.Draw(canvas,Noel.Salute+f+(fieldArmor?3:0),new Rect2(anchor+(box.Position-pin)*k,box.Size*k),opacity);
  return true;
 }
 void PrepareLine(){
  if(bannerSheet==null&&bannerRequest==null)bannerRequest=new("banner-grip.png");
  if(captainSheet==null&&captainRequest==null)captainRequest=new("captain.png");
 }
 void ReadyIron(){
  LoadSweep(true);
  if(ironSheet==null&&ironRequest==null)ironRequest=new("iron-call.png");
 }
 void ClearLine(bool release){
  Array.Clear(line);Array.Clear(replies);lineBusy=false;
  if(!release)return;
  CloseReplies();PlateLoad.Discard(ref saluteRequest);saluteSheet=null;
  PlateLoad.Discard(ref captainRequest);PlateLoad.Discard(ref bannerRequest);
  PlateLoad.Discard(ref ironRequest);captainSheet=bannerSheet=ironSheet=null;
 }
 static double BeatLength(OrderBeat beat)=>beat switch{
  OrderBeat.Call=>.948,OrderBeat.Set=>.976,OrderBeat.Answer=>.314,
  OrderBeat.Plant=>.389,OrderBeat.Shuffle=>.93,OrderBeat.Block=>.387,_=>0
 };
 bool FreeToAnswer(int id){
  if(id!=HawkSlot)return !FieldActive(id)&&!EchoActor(id);
  return !talonPlaying&&clock-hurt>.31&&
   (main.Clip==null||main.CardKey is 50 or 54)&&!PalmReady;
 }
 void Answer(int id,OrderBeat beat,int speaker=-1){
  if(id<0||id>HawkSlot||dead>=0||form>=3||ending)return;
  if(id!=HawkSlot&&(fieldMask&(1<<id))==0)return;
  var q=new OrderCue{Beat=beat,At=clock,Deadline=clock+1.47,Speaker=speaker};
  lineBusy=true;next=0;
  var pending=replies[id]??=new();
  // New manual orders supersede any old presentation, never a live attack.
  if(beat is OrderBeat.Call or OrderBeat.Set){pending.Clear();line[id]=q;return;}
  if(beat==OrderBeat.Block&&line[id].Beat==OrderBeat.Shuffle&&FreeToAnswer(id)){
   line[id]=q;canvas.QueueRedraw();return;
  }
  if(pending.Count>=4)pending.Dequeue();
  pending.Enqueue(q);
 }
 void Formation(OrderBeat beat){
  int first=fieldMask==0?HawkSlot:System.Numerics.BitOperations.TrailingZeroCount((uint)fieldMask);
  for(int i=0;i<=HawkSlot;i++)Answer(i,beat,first);
 }
 void Drill(int key){
  if(key==50){ReadySalute();Formation(OrderBeat.Call);}
  if(key==54)Formation(OrderBeat.Set);
 }
 internal static void BackGlance(Creature actor,int id)=>Try(actor,m=>m.Answer(id,OrderBeat.Answer));
 internal static void FirmLine(Creature actor)=>Try(actor,m=>m.Formation(OrderBeat.Plant));
 internal static void Regroup(Creature actor,bool received)=>Try(actor,m=>m.Formation(received?OrderBeat.Block:OrderBeat.Shuffle));
 // A strength receipt follows the last member's reply. Keep the actual
 // look back, but let the shared step consume its recovery. A weapon already
 // in contact owns its body. The others must not wait out a whole attack
 // queue. On release the busy actor picks up the same beat, never a replay.
 static double UntilPlant(OrderBeat prior)=>prior==OrderBeat.Answer?.121:Math.Min(.57,BeatLength(prior));
 bool Together(){
  bool waiting=false;
  for(int i=0;i<=HawkSlot;i++){
   if(i!=HawkSlot&&(fieldMask&(1<<i))==0)continue;
   var q=replies[i];
   if(q==null||q.Count==0)continue;
   if(q.Peek().Beat!=OrderBeat.Plant){
    if(q.Count>1&&q.Any(c=>c.Beat==OrderBeat.Plant))return false;
    continue;
   }
   waiting=true;
   if(!FreeToAnswer(i)&&clock-q.Peek().At<.075)return false;
   ref var prior=ref line[i];
   if(prior.Beat!=OrderBeat.None&&clock-prior.At<UntilPlant(prior.Beat))return false;
  }
  return waiting;
 }
 void StepLine(){
  if(form>=3)return;
  if(!PlateLoad.Commit(ref bannerRequest,ref bannerSheet)&&!PlateLoad.Commit(ref captainRequest,ref captainSheet))
   if(!PlateLoad.Commit(ref ironRequest,ref ironSheet)&&!PlateLoad.Commit(ref saluteRequest,ref saluteSheet))StepReplies();
  if(!lineBusy)return;
  if(dead>=0||ending){ClearLine(false);return;}
  lineBusy=false;
  bool together=Together();
  for(int i=0;i<=HawkSlot;i++){
   ref var playing=ref line[i];
   var q=replies[i];
   if(i!=HawkSlot&&(fieldMask&(1<<i))==0){playing=default;q?.Clear();continue;}
   if(playing.Beat!=OrderBeat.None&&clock-playing.At>=BeatLength(playing.Beat))playing=default;
   if(q!=null){
    while(q.Count!=0&&clock>q.Peek().Deadline)q.Dequeue();
    if(q.Count!=0&&playing.Beat==OrderBeat.Shuffle&&q.Peek().Beat==OrderBeat.Block)playing=default;
    if(q.Count!=0&&(q.Peek().Beat==OrderBeat.Plant?together:
        FreeToAnswer(i)&&(playing.Beat==OrderBeat.None||clock-playing.At>.57))){
     playing=q.Dequeue();playing.At=clock;
    }
   }
   if(i==HawkSlot&&!CourtProof&&!playing.Heard&&playing.Beat!=OrderBeat.None){
    double elapsed=clock-playing.At;
    double strike=playing.Beat switch{OrderBeat.Set=>.54,OrderBeat.Call=>.18,OrderBeat.Plant=>.088,OrderBeat.Block=>.0,_=>9};
    if(elapsed>=strike){
     playing.Heard=true;
     if(elapsed<strike+.09){
      int gear=playing.Beat switch{OrderBeat.Call=>61,OrderBeat.Plant=>31,OrderBeat.Set=>62,_=>63};
      Foley(gear,playing.Beat==OrderBeat.Block?-17:-15);
     }
    }
   }
   lineBusy|=playing.Beat!=OrderBeat.None||q?.Count>0;
  }
  if(!lineBusy)next=0;
 }
 // The rear heel is registered for the call. The long stance of the
 // defensive drawing closes on the lead foot before the arms lift.
 static readonly Vector2[] captainFeet=[new(244,492),new(775,492),new(1271,492),new(189,1007),new(716,1007),new(1200,1007)];
 static readonly Vector2[] ironFeet=[new(227,483),new(752,483),new(1260,483),new(212,998),new(741,998),new(1248,998)];
 static readonly Vector2[] hawkFeet=[new(272,480),new(718,480),new(1276,480),new(302,980),new(767,983),new(1237,983)];
 static int DrillFrame(OrderBeat beat,bool captain,float t)=>beat switch{
  OrderBeat.Call=>captain?t<.186f?0:t<.504f?1:2:t<.283f?0:t<.413f?2:1,
  OrderBeat.Set=>captain?t<.168f?0:t<.359f?3:t<.54f?4:5:t<.132f?0:t<.286f?3:t<.438f?4:5,
  OrderBeat.Answer=>t<.12f?1:0,
  OrderBeat.Plant=>captain?t<.139f?4:5:t<.134f?2:1,
  OrderBeat.Shuffle=>captain?t<.197f?3:4:t<.137f?3:4,
  OrderBeat.Block=>5,
  _=>-1
 };
 bool ReadOrder(int i,out OrderBeat beat,out float t,out float weight,out bool speaks){
  var cue=line[i];beat=cue.Beat;speaks=cue.Speaker==i;
  var lag=beat==OrderBeat.Call&&!speaks?(i==HawkSlot?.07f:.197f+.066f*FieldSlot(fieldMask,i)):0;
  t=(float)(clock-cue.At)-lag;
  weight=(beat==OrderBeat.Block?1:Ease(t/.088f))*(1-Ease((t+lag-(float)BeatLength(beat)+.134f)/.134f));
  return t>=0&&beat!=OrderBeat.None&&dead<0&&form<3&&!ending;
 }
 void DrawOrder(bool captain,int f,Vector2 foot,float angle,float a){
  var area=new Rect2(f%3*512,f/3*512,512,512);
  bool wolf=captain&&fieldArmor;
  var pin=wolf?ironFeet[f]:captain?captainFeet[f]:hawkFeet[f];
  float k=wolf?.874f:captain?.765f:.71f;
  // Keep the guard and hilt in the actor's hand. The rapier is pitched
  // above the pointing arm in ranks and held level when there is room.
  bool raised=!captain&&f is 1 or 5&&fieldMask!=0;
  if(raised)area.Size=V(f==1?365:364,512);
  canvas.DrawSetTransform(foot,angle);
  canvas.DrawTextureRectRegion(wolf?ironSheet:captain?captainSheet:bannerSheet,new Rect2((area.Position-pin)*k,area.Size*k),area,Alpha(Colors.White,a));
  Noel.Draw(canvas,Noel.Call+f+(wolf?12:captain?0:6),new Rect2((area.Position-pin)*k,area.Size*k),a);
  if(raised){
   var root=((f==1?V(874,131):V(1385,647))-pin)*k;
   var point=root+(f==1?V(52,-12):V(28,-68));
   var n=(point-root).Normalized().Orthogonal();
   canvas.DrawColoredPolygon([root+n*2.3f,point,root-n*2.6f],new Color("534865"));
   canvas.DrawColoredPolygon([root+n*1.4f,point,root-n*1.2f],new Color("fff3d7"));
  }
  canvas.DrawSetTransform(Vector2.Zero);
 }
 bool OrderLeader(Vector2 origin){
  if(!ReadOrder(HawkSlot,out var beat,out float t,out float w,out _)||!FreeToAnswer(HawkSlot))return false;
  int frame=DrillFrame(beat,false,t);
  if(frame<0)return false;
  GroundInk(origin,Clips.Idle[form][0],310,1);
  if(Silver&&bannerSheet!=null){
   float turn=frame switch{0=>-.014f*Pulse(t/.27f),1=>.032f*Pulse((t-.408f)/.223f),5=>-.037f*Pulse((t-.434f)/.218f),_=>0};
   DrawOrder(false,frame,origin,turn,1);
   if(!CourtProof)HeelSnow(origin,beat,t,false);
  }else{
   int lane=form*3+(beat is OrderBeat.Call or OrderBeat.Plant?2:1);
   Draw(Clips.Heroes[lane].At(.59f*w),origin,310,1,false);
  }
  return true;
 }
 int OrderReins(int pose){
  if(!ReadOrder(HawkSlot,out var beat,out float t,out float w,out _)||!FreeToAnswer(HawkSlot))return pose;
  if(w<.18f)return 1;
  return beat switch{
   OrderBeat.Call=>t<.24f?1:t<.47f?2:3,OrderBeat.Plant=>3,
   OrderBeat.Set=>t<.186f?1:t<.42f?5:2,OrderBeat.Shuffle=>5,_=>t<.134f?5:2
  };
 }
 void HeelSnow(Vector2 foot,OrderBeat beat,float t,bool broad){
  if(beat is not (OrderBeat.Set or OrderBeat.Block))return;
  float dt=t-(beat==OrderBeat.Set?(broad?.357f:.29f):0);
  if(dt<0||dt>.31f)return;
  var heel=foot+V(broad?-66:-22,-4);
  for(int i=0;i<(broad?9:4);i++){
   float u=(dt-i%3*.018f)/(.153f+i%4*.029f);
   if(u<0||u>1)continue;
   var chip=heel+V(14-(16+i*5)*u,-(5+9*(i%3))*4*u*(1-u));
   float size=(i%3+1)*.92f*(1-.52f*u);
   canvas.DrawColoredPolygon([chip-V(size*1.6f,0),chip-V(size,.85f*size),chip+V(size,.8f*size)],Alpha(new Color("d8e6f2"),.68f*(1-u)));
  }
 }
 bool OrderFollower(int id,int slot,ref int pose,ref Vector2 shift,ref float tilt,float opacity){
  if(!ReadOrder(id,out var beat,out float t,out var w,out bool calls))return false;
  bool command=beat is OrderBeat.Call or OrderBeat.Plant;
  if(id==0&&(fieldArmor?ironSheet:captainSheet)!=null){
   var foot=StationFoot(slot);
   if(beat==OrderBeat.Plant&&DrawSalute(t/(float)BeatLength(beat),true,foot,opacity))return true;
   int f=DrillFrame(beat,true,t);
   float pivot=f switch{
    0=>.027f*Pulse(t/.164f),1=>-.029f*Pulse((t-.18f)/.21f),
    2=>.022f*Pulse((t-.5f)/.196f),4=>-.028f*Pulse((t-.36f)/.184f),
    5=>-.044f*Pulse((t-(beat==OrderBeat.Block?.16f:.54f))/.276f),_=>0
   };
   GroundInk(foot,fieldArmor?113:26,fieldArmor?550:339,opacity);
   DrawOrder(true,f,foot,pivot,opacity);
   if(!CourtProof)HeelSnow(foot,beat,t,true);
   return true;
  }
  float bend=command?Pulse(t/.186f):Pulse(t/.209f);
  tilt+=(command?-.037f:.045f)*w+bend*.031f;
  return w>.086f&&Respond(id,slot,ReplyPose(beat,calls,t),shift,tilt,opacity,beat is OrderBeat.Set or OrderBeat.Block);
 }
}
