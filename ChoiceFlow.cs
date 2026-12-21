namespace WhiteHawk;
public sealed partial class Motion {
 // All hand-selection skills use the same pickup/commit clock. A second,
 // independent clock starts only when the selected card actually moves.
 public static bool IsChoice(int key)=>key is 4 or 23 or 43 or 44 or 59 or 63 or 73 or 75 or 82 or 84 or 87;
 public static bool IsScene(int key)=>IsEmber(key)||IsChoice(key)||IsBond(key)||IsMarch(key)||IsCrest(key);
 static int SceneLead(int key)=>IsCrest(key)?CrestLeadMs(key):IsMarch(key)?MarchLeadMs(key):IsBond(key)?BondLeadMs(key):IsChoice(key)?ChoiceLeadMs(key):EmberLeadMs(key);
 void SceneSound(int key,int cue){
  if(key is 50 or 54 or 55 or 81)return;
  if(key is 75 or 79)Warm(17);
  if(IsCrest(key)){CrestSound(key,cue);return;}
  if(IsMarch(key)){MarchSound(key,cue);return;}
  if(IsBond(key)){BondSound(key,cue);return;}
  if(!IsChoice(key)){EmberSound(key,cue);return;}
  if(key==84)crownEgg??=Art.Tex("egg");
  ChoiceSound(key,cue);
 }
 void SceneInk(int key,float wind,float age,bool ready){
  if(key is 50 or 54 or 55 or 81)return;
  if(IsCrest(key)){
   if(key<=56)CommandScene(key,wind,age);
   else LegendScene(key,wind,age);
   return;
  }
  if(IsMarch(key)){
   if(key is 21 or 36 or 39 or 72)MarchScene(key,wind,age,ready);
   else KingdomScene(key,wind,age,ready);
   return;
  }
  if(IsBond(key)){BondBackdrop(key,wind,age);return;}
  // The discard grid occupies this space. Only show a quiet preview on
  // pickup. The completed gesture belongs to a confirmed transfer.
  if(key is 63 or 82){
   if(!EmberVisible&&age<0){
    if(key==63)RecoveredGrip(RelicFocus(key,wind,age),wind,0,.55f*Ease(wind));
    else CrownReversal(wind,0,.55f*Ease(wind));
   }
   return;
  }
  if(IsEmber(key))EmberInk(key,wind,age,ready);
  else if(key<=63)RelicScene(key,wind,age);
  else CrownScene(key,wind,age);
 }
 public static int ChoicePose(int key,float wind,float age){
  if(age>=.39f)return 12;
  if(age>=.22f)return key is 44 or 73?17:11;
  if(age>=0)return key switch{
   4 or 84=>13,23 or 59=>14,43 or 75=>15,44=>16,63 or 82=>10,73=>3,_=>9
  };
  if(wind<.23f)return 9;
  if(wind<.47f)return key is 44 or 75?14:10;
  return key switch{4 or 43 or 87=>11,23 or 84=>13,44 or 73=>15,59 or 82=>17,75=>16,_=>10};
 }
 public static int ChoiceTransfer(bool waived,bool kept)=>waived?4:kept?5:3;
 // Opposite motions signal stacking above the deck and returning to hand.
 public static Vector2 ChoicePoint(int cue,int lane,float age){
  float s=Ease(age/.32f);
  var home=V(122+lane*79,-121);
  return cue switch{
   0=>home+V(-27*Pulse(s),-136*s),
   1=>home+V(0,-44*Pulse(s)),
   2=>home+V(0,-78*s+17*Pulse(age/.13f)),
   _=>home+V(117*(1-s),-128*(1-s)-43*Pulse(s))
  };
 }
 readonly int[] pickCues=new int[3],pickCounts=new int[3];
 readonly double[] pickTimes=[-90,-90,-90];
 int pickNext;
 double lastPick=-90;
 int fetchedBy;
 bool ChoiceMoving=>(clock-lastPick)*BandTempo<.59;
 public static void ChoiceResult(Creature actor,int cue,int count=1,int source=0)=>Try(actor,m=>{
  if(m.form>=3||m.dead>=0||count<1||cue is <0 or >5)return;
  m.fetchedBy=source;
  int lane=m.pickNext;
  m.pickCues[lane]=cue;m.pickCounts[lane]=Math.Min(10,count);
  m.pickTimes[lane]=m.lastPick=m.clock;
  m.pickNext=(lane+1)%3;m.next=0;
  m.ChoiceSound(-1,cue);
 });
 void ChoicePaint(){
  if(!ChoiceMoving||form>=3||dead>=0)return;
  if(fetchedBy is 63 or 82){
   if((EmberVisible&&emberKey!=fetchedBy)||WickVisible&&wickKey!=fetchedBy){fetchedBy=0;return;}
   float time=(float)(clock-lastPick)*BandTempo;
   float reveal=Ease(time/.067f)*(1-Ease((time-.32f)/.245f));
   if(fetchedBy==63)RecoveredGrip(RelicFocus(63,1,time),1,time/.58f,reveal);
   else CrownReversal(1,time,reveal);
  }
  for(int i=0;i<3;i++){
   int lane=(pickNext+i)%3;
   float age=(float)(clock-pickTimes[lane])*BandTempo;
   if(age<=0||age>=.58f)continue;
   int cue=pickCues[lane];
   var p=ChoicePoint(cue,lane,age);
   float a=Ease(age/.055f)*(1-Ease((age-.36f)/.22f));
   var rim=cue switch{0=>trapViolet,1 or 5=>trapBlue,2 or 4=>trapGold,_=>trapPaper};
   var ink=Alpha(rim,a);
   int count=pickCounts[lane];
   for(int j=Math.Min(2,count-1);j>=0;j--)TrapBack(p+V(-5*j,2*j),-.14f*j,15,a,rim);
   var at=p+V(0,-33);
   switch(cue){
    case 0:
     canvas.DrawLine(at+V(-17,-9),at+V(17,-9),ink,3,true);
     canvas.DrawPolyline([at+V(-11,7),at+V(0,-3),at+V(11,7)],ink,3,true);break;
    case 1:case 5:
     canvas.DrawArc(at,7,Mathf.Pi,Mathf.Tau,13,ink,3,true);
     canvas.DrawRect(new Rect2(at-V(10,0),V(20,12)),ink);
     canvas.DrawCircle(at+V(0,5),2,Alpha(trapNavy,a));break;
    case 2:
     canvas.DrawLine(at-V(11,0),at+V(11,0),ink,5,true);
     canvas.DrawLine(at-V(0,11),at+V(0,11),ink,5,true);break;
    case 4:
     canvas.DrawArc(at,11,0,Mathf.Tau,22,ink,2,true);
     canvas.DrawLine(at+V(-10,10),at+V(10,-10),ink,3,true);break;
   }
   if(count>1)for(int j=0;j<count;j++)
    canvas.DrawCircle(p+V((j%5-(Math.Min(5,count)-1)*.5f)*8,31+8*(j/5)),2.8f,ink);
  }
 }
}
