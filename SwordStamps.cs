using MegaCrit.Sts2.Core.Commands.Builders;
namespace WhiteHawk;
public sealed partial class Motion {
 readonly double[] steelAt=new double[5];
 readonly Vector2[] steelPoint=new Vector2[5];
 readonly bool[] steelPlate=new bool[5];
 int steelRecorded;
 public static float SwordAge(double now,double stamp,int recorded,int index,float fallback)=>
  index<recorded?(float)Math.Max(0,now-stamp):fallback;
 float SteelAge(int index,float fallback)=>SwordAge(clock,steelAt[index],steelRecorded,index,fallback);
 Vector2 SteelPoint(int index,Vector2 fallback)=>index<steelRecorded?steelPoint[index]:fallback;
 bool SteelPlate(int index)=>index<steelRecorded?steelPlate[index]:main.Metal;
 void StampSword(Creature actor,AttackCommand cmd,int key,int index){
  if(key==32){
   main.Targets.Clear();main.Metal=false;
   foreach(var enemy in actor.CombatState.HittableEnemies){
    if(Point(enemy,out var p))main.Targets.Add(p);
    main.Metal|=enemy.Block>0;
   }
  }else if(cmd.SingleTarget is {} target){
   if(Point(target,out var p)){main.Aim=p;main.HasAim=true;}
   main.Metal=target.Block>0;
  }
  steelAt[index]=clock;
  steelPoint[index]=main.HasAim?main.Aim:V(290,-152);
  steelPlate[index]=main.Metal;
  steelRecorded=index+1;
 }
 public static float SwordDuration(Duel style,int actual)=>actual<=0?0:style.Seconds+.115f*(actual-1);
 void FinishSword(){
  steelSync=false;
  if(main.Clip==null||steelNext>=main.Hits)return;
  if(steelNext==0||main.Style==null){main.Clip=null;return;}
  // All contact times in seconds are independent of the planned total.
  // Shorten the combo without re-starting the final hit or its sound.
  main.Hits=main.Next=steelNext;
  main.Duration=SwordDuration(main.Style,steelNext);
  bladeEnd=main.Start+main.Duration;
  next=0;
 }
}
