namespace WhiteHawk;
public partial class CrimsonEgg {
 internal bool EchoArmed=>firstTrap&&queued.Count==0&&Sworn(2)&&!VowSpent(2);
 void PreviewTrap(FalconCard card,int stage){
  if(stage==1&&(!waiting.Contains(card)||queued.Contains(card)||Automatic||!Playing))return;
  Motion.TrapCursor(this,card,stage);
  SignalHint(card,true,stage==1);
 }
}
public sealed partial class Motion {
 readonly List<Vector2> trapPins=new(5);
 FalconCard trapHover;
 CrimsonEgg trapOwner;
 int trapHintKey;
 bool trapDouble;
 double trapEntered=-80,trapLeft=-80;
 float trapLeaveAlpha;
 bool TrapHoverMoving=>trapHover!=null||clock-trapLeft<.14;
 public static float TrapHintOpacity(float seconds,bool leaving,float from)=>
  leaving?from*(1-Ease(seconds/.14f)):Ease(seconds/.094f);
 public static bool TrapOwns(object current,object next,int stage)=>
  next!=null&&(stage==1?!ReferenceEquals(current,next):ReferenceEquals(current,next));
 public static void TrapCursor(CrimsonEgg egg,FalconCard card,int stage)=>Try(egg.Owner?.Creature,m=>{
  if(m.form>=3||m.dead>=0||!TrapOwns(m.trapHover,card,stage)||TrapFocus(card.Key)<0)return;
  if(stage==1){
   m.trapHover=card;m.trapOwner=egg;m.trapDouble=egg.EchoArmed;
   m.trapEntered=m.clock;m.trapHintKey=card.Key;m.trapPins.Clear();
  }else{
   m.trapLeft=m.clock;m.trapHover=null;m.trapOwner=null;
   m.trapLeaveAlpha=stage==3?0:TrapHintOpacity((float)(m.clock-m.trapEntered),false,0);
  }
  m.next=0;m.TrapVoice(card.Key,stage);
 });
 void CaptureTrap(List<Vector2> points,Creature actor,Creature first,int key){
  points.Clear();
  if(actor?.CombatState==null)return;
  switch(TrapFocus(key)){
   case 0:points.Add(V(0,-156));break;
   case 1:if(Point(first??actor.CombatState.HittableEnemies.FirstOrDefault(),out var p))points.Add(p);break;
   case 2:foreach(var enemy in actor.CombatState.HittableEnemies)
    if(Point(enemy,out var mark))points.Add(mark);
    break;
  }
 }
 void TrapCursorPaint(){
  if(!TrapHoverMoving)return;
  bool exit=trapHover==null;
  if(!exit){
   trapDouble=trapOwner.EchoArmed;
   CaptureTrap(trapPins,trapOwner.Owner.Creature,null,trapHintKey);
  }
  float age=(float)(clock-trapEntered);
  float a=TrapHintOpacity(exit?(float)(clock-trapLeft):age,exit,trapLeaveAlpha);
  if(a<=.002f)return;
  foreach(var p in trapPins)TrapSight(trapHintKey,p,age,a,trapDouble);
 }
}
