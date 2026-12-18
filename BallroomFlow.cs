namespace WhiteHawk;
public sealed partial class Motion {
 int maskA=-1,maskB=-1,ledgerCount;
 double secondAt=-80,maskAt=-80,pageAt=-80,claspAt=-80;
 bool maskPaid,awaitPartner;
 public static int MaskCue(int a,int b,bool gained)=>a<0&&b<0?-1:
  a<0||b<0?0:a!=b&&gained?2:1;
 public static float MaskAge(float t,bool waiting)=>waiting&&t>.24f?.24f+.025f*Mathf.Sin((t-.24f)*4):t;
 public static void DanceChoice(Creature actor,CardModel first,CardModel second,bool waiting,bool gained)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3)return;
  int a=first==null?-1:(int)first.Type,b=second==null?-1:(int)second.Type;
  int cue=MaskCue(a,b,gained);
  if(!waiting&&b<0){
   if(m.awaitPartner)m.maskAt=m.clock-MaskAge((float)(m.clock-m.maskAt),true);
   m.awaitPartner=false;return;
  }
  if(cue<0)return;
  float carry=!waiting&&m.awaitPartner&&m.maskA==a?MaskAge((float)(m.clock-m.maskAt),true):0;
  m.awaitPartner=waiting;
  m.maskA=a<0?b:a;m.maskB=a<0?-1:b;m.maskPaid=cue==2;
  m.secondAt=m.clock;m.maskAt=m.clock-carry;m.next=0;m.BallroomTone(cue);
 });
 public static void LedgerEvent(Creature actor,int count)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3)return;
  if(count>0){m.pageAt=m.clock;m.ledgerCount=count;m.BallroomTone(3);}
  else m.claspAt=m.clock;
  m.next=0;
 });
 void PaintBallroom(){
  float t=MaskAge((float)(clock-maskAt),awaitPartner);
  if(t>=0&&t<.84f)BallroomInk(maskA,maskB,t,maskPaid);
  float page=(float)(clock-pageAt),clasp=(float)(clock-claspAt);
  if(page<.72f&&clasp<.72f&&Math.Abs(page-clasp)<.035f)LedgerInk(ledgerCount,true,Math.Min(page,clasp));
  else{
   if(page<.72f)LedgerInk(ledgerCount,false,page);
   if(clasp<.72f)LedgerInk(0,true,clasp);
  }
 }
}
