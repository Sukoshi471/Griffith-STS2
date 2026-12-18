namespace WhiteHawk;
public partial class CrimsonEgg {
 // A discard hook and a direct mill can both qualify this turn.
 // Exhaust never changes either input. The card grants a single reward.
 public int SupplySource=>milledThisTurn?(Drops>0?2:0):Drops>0?1:-1;
 public string SupplyHint()=>SupplySource switch{
  0=>HawkText.T("调兵")+" → "+HawkText.T("获得1能量"),
  1=>HawkText.T("本回合弃过牌，获得1能量。"),
  2=>HawkText.T("调兵")+" + "+HawkText.T("弃牌")+" → "+HawkText.T("获得1能量"),
  _=>null
 };
 int supplySerial;
 void ReportMill(CardModel card,PileType from,PileType to){
  bool first=!SupplyReady;
  bool armed=ObserveMove(card,from,to);
  supplySerial++;
  Motion.SupplyMove(Owner.Creature,0,first);
  if(!milling)Motion.MusterResult(Owner.Creature,1,armed?1:0);
 }
}
public sealed partial class Motion {
 readonly double[] supplyAt=[-80,-80,-80];
 readonly int[] supplyCount=new int[3],supplyLane=new int[3];
 CrimsonEgg supplyHeld;
 double supplyLiftAt=-80,lastSupply=-80;
 int supplyKind=-1;
 public static int SupplyCluster(int count,float age)=>age>=0&&age<.115f?Math.Min(12,count+1):1;
 public static void SupplyMove(Creature actor,int kind,bool first)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||kind is <0 or >2)return;
  int n=SupplyCluster(m.supplyCount[kind],(float)(m.clock-m.supplyAt[kind]));
  if(n==1){
   m.supplyAt[kind]=m.clock;
   if(kind>0)m.supplyLane[kind]=(m.offeringNext+2)%3;
  }
  m.supplyCount[kind]=n;m.lastSupply=m.clock;m.next=0;
  if(first&&kind!=2)m.SupplyTone(kind);
 });
 void SupplyHand(Creature actor,int stage,bool start){
  if(start){
   supplyHeld=BondOwner(actor);supplyKind=supplyHeld?.SupplySource??-1;
   supplyLiftAt=clock;SupplyTone(supplyKind>=0?2:3);
  }
  if(stage is 0 or 3 or 4)supplyHeld=null;
 }
 void PaintSupplies(){
  if(clock-lastSupply<.57){
   for(int i=0;i<3;i++){
    float t=(float)(clock-supplyAt[i]);
    if(t<.57f)SupplyTrail(i,supplyCount[i],t);
   }
  }
  if(wickKey!=40||!WickVisible)return;
  float alpha=WickHeat/.6f;
  if(wickStage==3)alpha*=1-Ease(((float)(clock-wickAt)-.18f)/.37f);
  if(alpha>.003f)SupplyToken(supplyKind,(float)(clock-supplyLiftAt),alpha,ClawLook);
 }
}
