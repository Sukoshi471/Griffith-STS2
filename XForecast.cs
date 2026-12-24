using MegaCrit.Sts2.Core.Models.Relics;
namespace WhiteHawk;
public abstract partial class FalconCard {
 internal (int Energy,int Total,int Bonus) PreviewX(CrimsonEgg egg,ChemicalX chemical){
  int pool=Owner.PlayerCombatState?.Energy??0;
  int x=chemical?.ModifyXValue(this,pool)??pool;
  int sorties=egg?.Sorties??0,burned=egg?.Burned??0;
  return (x,Repetitions(x,sorties,burned),Motion.ForecastBonus(Key,egg?.Active??0,sorties,burned));
 }
}
public sealed partial class Motion {
 // X is captured by the engine only at payment. Preview native Chemical X
 // without invoking other mods' gameplay hooks from the render loop.
 sealed class Forecast {
  FalconCard source;
  CrimsonEgg egg;
  ChemicalX chemical;
  public int Energy,Bonus,Total;
  public double Born;
  public void Bind(FalconCard card,double now){
   source=card;Born=now;
   egg=card.Owner.Relics.OfType<CrimsonEgg>().FirstOrDefault();
   chemical=card.Owner.Relics.OfType<ChemicalX>().FirstOrDefault();
   Refresh();
  }
  public void Refresh(){
   if(source==null)return;
   (Energy,Total,Bonus)=source.PreviewX(egg,chemical);
  }
  public void Freeze(){source=null;egg=null;chemical=null;}
 }
 readonly Forecast wallX=new(),hundredX=new(),abyssX=new();
 public static int ForecastBonus(int key,int active,int sorties,int burned)=>key switch{
  10=>Math.Max(0,active),58=>FalconCard.HundredBonus(sorties),83=>FalconCard.AbyssBonus(burned),_=>0
 };
 static readonly Vector2 duskOrigin=V(77,-217),duskReady=V(162,-212);
 Vector2 duskAnchor=duskOrigin,duskFrom=duskOrigin;
 double duskChanged=-70;
 public static Vector2 ForecastSlide(Vector2 from,Vector2 to,float seconds,bool cancel)=>
  from.Lerp(to,Ease(seconds/(cancel?.175f:.115f)));
 void ForecastGesture(int key,int stage,FalconCard source){
  if(dead>=0||form>=3)return;
  var x=key==10?wallX:key==58?hundredX:abyssX;
  if(stage==4){x.Freeze();return;}
  bool start=stage==1&&source!=null&&(key switch{
   10=>shieldKey!=10||!ShieldHeld||shieldStage is 0 or 3,
   83=>signKey!=83||!SignVisible||signStage is 0 or 3,
   _=>true
  });
  if(start)x.Bind(source,clock);
  if(stage is 0 or 3)x.Freeze();
  if(key==58)return;
  if(key==83&&stage!=3){
   if(start&&!(SignVisible&&signKey==83))duskAnchor=duskOrigin;
   duskFrom=duskAnchor;duskChanged=clock;
  }
  if(start||stage!=1)ForecastAudio(key,stage,x.Bonus);
 }
 void DrawDusk(float alpha){
  abyssX.Refresh();
  float age=(float)(clock-abyssX.Born);
  bool locked=Point(signTarget,out var aim);
  float facing=locked&&aim.X<0?-1:1;
  var destination=signStage==0?duskOrigin:locked?aim+AbyssOffset(facing,age):duskReady;
  duskAnchor=ForecastSlide(duskFrom,destination,(float)(clock-duskChanged),signStage==0);
  AbyssForecast(duskAnchor,facing,abyssX.Energy,abyssX.Bonus,abyssX.Total,age,alpha);
 }
 void DrawWall(){
  if(!ShieldHeld||shieldKey!=10||ShieldLift<.005f)return;
  wallX.Refresh();
  ShieldForecast(wallX.Total,wallX.Bonus,(float)(clock-wallX.Born),ShieldLift);
 }
 public static float ForecastFade(float from,float seconds,float duration,bool cancel)=>
  Mathf.Lerp(from,cancel?0:1,Ease(seconds/duration));
}
