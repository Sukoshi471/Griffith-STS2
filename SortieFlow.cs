namespace WhiteHawk;
public partial class CrimsonEgg {
 // Only direct triggers. Choices, deaths, subsequent draws and nested vows
 // light up on actual Take, never during a speculative hand gesture.
 public (int regular,int extra) SortiePlan(CardModel card,bool ambush){
  var flags=ReadSignals(card,ambush,false,true);
  int key=card is FalconCard fc?fc.Key:-1;
  int front=1<<Lead(0);
  int regular=0,extra=0;
  if((flags&Signal.Chase)!=0)regular|=front;
  if((flags&Signal.Guard)!=0)regular|=(1<<1)|(1<<8);
  if((flags&Signal.Scout)!=0)regular|=1<<2;
  if((flags&Signal.Banner)!=0)regular|=1<<6;
  if((flags&Signal.Lance)!=0)regular|=1<<9;
  if((flags&Signal.Armor)!=0)extra|=front;
  if(!ambush){
   int assigned=card.IsMutable&&card.IsClone?-1:PreviewPledge(key);
   if(assigned>=0)extra|=1<<assigned;
   if(card.Type==CardType.Power)regular|=1<<5;
   if(key is 8 or 18 or 24||Defiant&&manual==2)extra|=Team;
   if(key is 15 or 17 or 19 or 52 or 67||key==25&&VanguardActed||
      key==42&&Sorties==0||key==91&&!Dark)extra|=front;
  }
  if(ambush&&key==13&&card is FalconCard trap){
   int limit=trap.TrapAmount*(EchoArmed?2:1);
   foreach(int id in RallyTargets(limit))regular|=1<<id;
  }
  int available=Team&~spent;
  if(!ambush&&key is 5 or 22)available|=ResetTargets(key==22);
  regular&=available;extra&=Team;
  if((regular|extra)!=0)regular|=available&(1<<3);
  if(((regular|extra)&~1)!=0&&Sworn(0)&&!VowSpent(0))extra|=1;
  return(regular,extra);
 }
 FalconCard handSignal,trapSignal;
 int sortieRegular,sortieExtra;
 readonly ulong[] sortieEnds=new ulong[3];
 readonly int[] sortieOwners=new int[3];
 int bonusSlots;
 internal void SignalHint(FalconCard card,bool ambush,bool visible){
  if(!GodotObject.IsInstanceValid(panel))return;
  ref var source=ref (ambush?ref trapSignal:ref handSignal);
  if(!visible&&!ReferenceEquals(source,card))return;
  source=visible?card:null;
  RefreshSignals();
 }
 void RefreshSignals(){
  var source=handSignal??trapSignal;
  (int regular,int extra) plan=source==null?default:SortiePlan(source,handSignal==null);
  if(plan.regular==sortieRegular&&plan.extra==sortieExtra)return;
  sortieRegular=plan.regular;sortieExtra=plan.extra;
  panel.QueueRedraw();
 }
 void ResetSignals(){
  handSignal=trapSignal=null;sortieRegular=sortieExtra=bonusSlots=0;
  Array.Clear(sortieEnds);
 }
 void SignalAction(int id,bool extra){
  if(MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn)return;
  Motion.SortieBegin(Owner.Creature,id,extra,War.Changed(id));
  if(!GodotObject.IsInstanceValid(panel))return;
  int slot=Motion.FieldSlot(Team,id);
  if(slot is <0 or >2)return;
  sortieOwners[slot]=id;
  sortieEnds[slot]=Time.GetTicksMsec()+640;
  bonusSlots=extra?bonusSlots|(1<<slot):bonusSlots&~(1<<slot);
  panel.QueueRedraw();
 }
 bool TickSignals(Panel box){
  bool animate=false,dirty=false;
  ulong now=Time.GetTicksMsec();
  for(int i=0;i<3;i++){
   if(sortieEnds[i]==0)continue;
   dirty=true;
   if(now>=sortieEnds[i])sortieEnds[i]=0;
   else animate=true;
  }
  if(dirty||sortieRegular!=0||sortieExtra!=0)box.QueueRedraw();
  return animate;
 }
 void DrawSignals(Panel box,Rect2 rect,int slot){
  if(!faces[slot].HasMeta("ally"))return;
  int id=faces[slot].GetMeta("ally").AsInt32();
  ulong now=Time.GetTicksMsec();
  if(sortieOwners[slot]==id&&sortieEnds[slot]>now)
   SortieBadge(box,rect,id,false,(bonusSlots&(1<<slot))!=0,.64f-(sortieEnds[slot]-now)*.001f);
  else if(((sortieRegular|sortieExtra)&(1<<id))!=0)
   SortieBadge(box,rect,id,true,(sortieExtra&(1<<id))!=0,now%60000*.001f);
 }
}
public sealed partial class Motion {
 readonly double[] sortieStart=Enumerable.Repeat(-80d,12).ToArray();
 int extraUnits,beastUnits;
 double lastSortie=-80;
 public static void SortieBegin(Creature actor,int id,bool extra,bool beast)=>Try(actor,m=>{
  if(id is <0 or >11||m.dead>=0||m.form>=3)return;
  m.sortieStart[id]=m.lastSortie=m.clock;
  m.extraUnits=extra?m.extraUnits|(1<<id):m.extraUnits&~(1<<id);
  m.beastUnits=beast?m.beastUnits|(1<<id):m.beastUnits&~(1<<id);
  m.next=0;
 });
 void SortieFeet(){
  if(dead>=0||form>=3||clock-lastSortie>=.38)return;
  for(int id=0;id<12;id++){
   float age=(float)(clock-sortieStart[id])*BandTempo;
   if(age>=.38f)continue;
   int slot=FieldSlot(fieldMask,id);
   if(slot is <0 or >2)continue;
   SortieInk(id==0&&fieldArmor?12:id,slot,(extraUnits&(1<<id))!=0,(beastUnits&(1<<id))!=0,age);
  }
 }
}
