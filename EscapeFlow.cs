namespace WhiteHawk;
public sealed partial class Motion {
 double escapeAt=-80;
 int escapeKey,wagerOut,wagerIn,wagerMarks;
 bool escapeOpen,escapePaid;
 float escapeTempo=1;
 public static int WagerMarks(int count,bool includesSelf)=>Math.Clamp(count-(includesSelf?1:0),0,3);

 public static float EscapeSpan(int key)=>key switch{41 or 61=>.78f,90=>.92f,_=>0};
 bool EscapeMoving=>(clock-escapeAt)*escapeTempo<EscapeSpan(escapeKey);
 public static void EscapeReceipt(Creature actor,int key,bool qualified,bool paid,int lost,int received)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||EscapeSpan(key)==0)return;
  m.escapeKey=key;m.escapeAt=m.clock;m.escapeTempo=m.BandTempo;
  m.escapeOpen=qualified;m.escapePaid=qualified&&paid;
  m.wagerOut=lost;m.wagerIn=received;m.next=0;
  m.EscapeTone(key,m.escapePaid);
 });
 void EscapePaint(){
  if(!EscapeMoving)return;
  float t=(float)(clock-escapeAt)*escapeTempo;
  if(escapeKey==90)WagerInk(wagerOut,wagerIn,escapePaid,t);
  else EscapeInk(escapeKey,escapeOpen,escapePaid,t);
 }
 void WagerForecast(){
  if(wickKey!=90||!WickVisible||WickHeat<=.01f)return;
  if(wickStage is 1 or 2&&pendingHands.TryGetValue(90,out var card)&&card.Owner?.PlayerCombatState?.Hand?.Cards is {} hand){
   wagerMarks=WagerMarks(hand.Count,hand.Contains(card));
   wickReady=wagerMarks==3;
  }
  float a=WickHeat/.6f;
  if(wickStage==3)a*=1-Ease(((float)(clock-wickAt)-.18f)/.37f);
  var origin=EmberFocus(90,WickHeat,-1)+V(0,-60);
  for(int i=0;i<3;i++){
   var q=origin+V((i-1)*20,Math.Abs(i-1)*4);
   canvas.DrawCircle(q,8,Alpha(EmberNight,.92f*a));
   canvas.DrawArc(q,7,0,Mathf.Tau,18,Alpha(EmberHoney,a),1.5f,true);
   if(i<wagerMarks)canvas.DrawCircle(q,4.6f,Alpha(wagerMarks==3?EmberHoney:EmberRust,a));
  }
 }
}
