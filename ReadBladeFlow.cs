namespace WhiteHawk;
public sealed partial class Motion {
 double parriedAt=-30,emptyAt=-30;
 int emptyKey,emptyLook,parryLook;
 bool ReadBladeMoving=>clock-parriedAt<.48||clock-emptyAt<.40;
 void ReadBladePaint(bool front){
  if(dead>=0)return;
  if(clock-parriedAt<.46)ReadBladeInk((float)(clock-parriedAt),parryLook,front);
  if(front&&clock-emptyAt<.38)EmptyXInk(emptyKey,(float)(clock-emptyAt),emptyLook);
 }
 public static bool EmptyOrder(int key,int repeats,int allies)=>
  key is 10 or 58 or 83 && repeats==0 && (key!=10||allies<=0);
 public static void EmptyRelease(Creature actor,int key)=>Try(actor,m=>{
  if(m.dead>=0)return;
  m.emptyAt=m.clock;m.emptyKey=key;m.emptyLook=m.ClawLook;m.next=0;
  m.ReadBladeSound(key,m.emptyLook);
 });
 public static async Task ReadBladeGuard(Creature actor,CardPlay play,int amount){
  Motion fx=null;int serial=0;float gap=0;
  Try(actor,m=>{
   if(m.dead>=0||m.main.Style?.Key!=37||m.main.Clip==null)return;
   fx=m;serial=m.steelSerial;
   gap=(float)(m.main.Start+m.main.Style.First*m.main.Duration-m.clock);
  });
  if(fx!=null&&gap>0&&actor.Player?.RunState?.Players.Count==1)
   await BeatWait(gap);
  var block=await CreatureCmd.GainBlock(actor,amount,ValueProp.Move,play,false);
  if(block<=0||fx==null)return;
  Try(actor,m=>{
   if(m!=fx||serial!=m.steelSerial||m.dead>=0)return;
   m.parriedAt=m.clock;m.parryLook=m.ClawLook;m.next=0;
   m.ReadBladeSound(37,m.parryLook);
  });
 }
 public static bool Committed(int key,int selected,int stage)=>key==selected&&stage==3;
}
