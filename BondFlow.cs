namespace WhiteHawk;
public partial class CrimsonEgg {
 // An extra action sets acted without consuming spent. A refresh only changes spent.
 public int BondMask(int key)=>key switch{
  5 or 22=>ResetTargets(key==22),
  9 or 47 or 62 or 69=>acted,
  25 when !VanguardActed=>0,
  42 when Sorties!=0=>0,
  15 or 17 or 25 or 42 or 67=>Team&(1<<Lead(0)),
  _=>0
 };
}
public sealed partial class Motion {
 public static bool IsBond(int key)=>key is 5 or 9 or 15 or 17 or 22 or 25 or 42 or 47 or 62 or 67 or 69;
 static CrimsonEgg BondOwner(Creature actor)=>actor.Player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
 CrimsonEgg heldBond;
 int bondSnapshot,linkUnit,linkDrawn;
 double linkAt=-90,linkDrawAt=-90,linkRestored=-90;
 readonly double[] resetStamps=Enumerable.Repeat(-90d,12).ToArray();
 bool BondMoving=>clock-linkAt<.33||clock-linkDrawAt<.61||clock-linkRestored<.83;
 void BondBackdrop(int key,float wind,float age){
  int mask=EmberVisible?bondSnapshot:heldBond?.BondMask(key)??0;
  if(key is 9 or 47 or 62 or 69)BondScene(key,wind,age,mask);
  else BannerScene(key,wind,age,mask);
 }
 public static int BondPose(int key,float wind,float age){
  if(age>.4f)return 12;
  if(age>.24f)return key is 25 or 42 or 69?17:11;
  if(age>=0)return key switch{5=>10,9=>9,15=>13,17=>1,22=>14,25=>3,42=>16,47=>10,62=>13,67=>7,_=>15};
  if(wind<.23f)return 9;
  if(wind<.54f)return key is 15 or 25 or 42 or 69?13:10;
  return key switch{5 or 22=>13,9 or 47=>11,15 or 67=>14,17 or 25=>1,42 or 69=>15,_=>10};
 }
 void BondBody(int key,Vector2 origin,float wind,float age){
  float hold=wind*(1-Ease((age-.115f)/.33f));
  float step=key switch{5=>-18,15 or 25=>31,42 or 69=>-26,67=>43,_=>9};
  var foot=origin+V(step*hold,-Pulse(age/.26f)*(key is 15 or 67?13:4));
  if(Silver&&TalonLoaded)TalonFigure(BondPose(key,wind,age),foot);
  else Draw(Clips.Heroes[form*3+(key is 15 or 25 or 42 or 69?1:2)].At(age<0?.48f*wind:.5f+.5f*Ease(age/.41f)),foot,310);
 }
 public static void BondReset(Creature actor,int mask,bool all)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||mask==0)return;
  int rank=0;
  for(int id=0;id<12;id++)if((mask&(1<<id))!=0){
   m.renewSpeed[id]=m.BandTempo;
   m.resetStamps[id]=m.clock+(RenewArrival(all,rank++)-.23f)/m.renewSpeed[id];
   m.renewAll[id]=all;
  }
  m.linkRestored=m.clock;m.next=0;
  m.BondSound(-1,Flight.Count(mask)>1?1:0);
  m.RenewChime(all?22:5,mask,m.BandTempo>1);
 });
 public static void BondRally(Creature actor,int id)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||id<0||id>=12)return;
  m.linkAt=m.clock;m.linkUnit=id;m.next=0;m.BondSound(-1,2);
 });
 public static void BondDraw(Creature actor,int count)=>Try(actor,m=>{
  if(m.dead>=0||m.form>=3||count<=0)return;
  m.linkDrawAt=m.clock;m.linkDrawn=Math.Min(count,6);m.next=0;m.BondSound(-1,3);
 });
 public static Vector2 BondPoint(int slot,float t){
  var home=FieldPosition(slot);
  return V(0,-210).Lerp(home-V(0,slot==0?285:242),Ease(t))-V(0,82*Pulse(t));
 }
 static readonly Color linkGold=new("ffcf66"),linkIce=new("b2fbff"),linkBlue=new("20384d");
 void BondPaint(){
  if(form>=3||dead>=0)return;
  RenewHints();
  if(!BondMoving)return;
  float speed=BandTempo;
  if(clock-linkRestored<.75){
   for(int id=0;id<12;id++){
    float age=(float)(clock-resetStamps[id])*renewSpeed[id];
    if(renewSpeed[id]==0)continue;
    int slot=FieldSlot(fieldMask,id);
    if(age>=.62f||slot<0)continue;
    if(age<.28f)RenewPennon(id,slot,renewAll[id],.22f,.82f*(1-Ease((age-.18f)/.1f)));
    if(age<0)continue;
    float u=age/.23f;
    float a=Ease(age/.055f)*(1-Ease((age-.39f)/.23f));
    var p=BondPoint(slot,u)+BondRise(slot)*Ease(u);
    for(int j=1;j<=5;j++){
     var v=BondPoint(slot,u-j*.036f)+BondRise(slot)*Ease(u-j*.036f);
     canvas.DrawCircle(v,5-j*.65f,Alpha(linkIce,a*(1-j*.16f)));
    }
    var x=V(11+5*Pulse(u),0);
    var y=V(0,17+6*Pulse(u));
    canvas.DrawColoredPolygon([p-y,p+x,p+y,p-x],Alpha(linkBlue,a));
    canvas.DrawPolyline([p-y,p+x,p+y,p-x,p-y],Alpha(linkIce,a),2,true);
    float filled=.78f*Ease((age-.21f)/.08f);
    if(filled>.01f)canvas.DrawColoredPolygon([p-y*filled,p+x*filled,p+y*filled,p-x*filled],Alpha(linkGold,a));
    if(age>.23f){
     float spread=Ease((age-.23f)/.35f);
     canvas.DrawArc(p,14+30*spread,-1.6f,4.67f,28,Alpha(linkGold,a*(1-spread)),2,true);
    }
   }
  }
  float chaseTime=(float)(clock-linkAt)*speed/.33f;
  if(chaseTime<1&&FieldSlot(fieldMask,linkUnit)>=0){
   var to=BandHome(linkUnit)-V(0,154);
   var from=V(56,-205);
   var p=from.Lerp(to,Ease(chaseTime/.63f));
   var d=(to-from).Normalized();var n=d.Orthogonal();
   float a=Pulse(chaseTime);
   canvas.DrawLine(from.Lerp(to,Ease((chaseTime-.27f)/.68f)),p,Alpha(linkGold,a),3,true);
   canvas.DrawPolyline([p-d*22+n*13,p,p-d*22-n*13],Alpha(linkGold,a),5,true);
  }
  for(int i=0;i<linkDrawn;i++){
   float t=((float)(clock-linkDrawAt)*speed-i*.032f)/.44f;
   if(t<=0||t>=1)continue;
   var x=V(-112-i*9,-267).Lerp(V(114+i*29,-70),Ease(t))-V(0,69*Pulse(t));
   TrapBack(x,-.42f+.58f*t,13,Pulse(t),linkGold);
  }
 }
}
