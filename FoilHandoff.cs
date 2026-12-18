namespace WhiteHawk;
public sealed partial class Motion {
 Creature foilOwner;
 bool foilLocked;
 int foilSerial;
 Vector2 foilLaunch;
 public static bool FoilExpired(int stage,float age,bool holding)=>stage==3?age>1.6f:stage is 1 or 2&&!holding&&age>45;
 public static float FoilRecovery(float sinceHit,float sinceEnd){
  float carry=Math.Clamp((sinceHit-Math.Max(0,sinceEnd)-.07f)/.42f,0,.31f);
  return Math.Clamp(carry+Math.Max(0,sinceEnd)/.28f,0,1);
 }
 public static float FoilTransfer(float u,float first){
  float start=Math.Min(.19f,first*.62f);
  return Ease((u-start)/Math.Max(.001f,first-start));
 }
 public static Vector2 FoilHome(Vector2 start,float u)=>start.Lerp(Vector2.Zero,Ease((u-.19f)/.66f))-V(0,21*Pulse(u));
 float ReturnPhase=>FoilRecovery((float)(clock-lastBeat),talonPlaying?-1:(float)(clock-talonEnd));
 Vector2 ReturningFoot()=>Silver&&talonBeat>0&&clock-talonEnd<.28?
  FoilHome(ClawFoot(talonPoint,talonBeat-1),ReturnPhase):Vector2.Zero;
 void DropFoil(){
  intent=0;intentAt=-30;lockTarget=null;previewEgg=null;foilOwner=null;
  clawSeen=false;clawReleaseAt=-40;next=0;
 }
}
