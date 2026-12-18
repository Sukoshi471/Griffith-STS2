namespace WhiteHawk;
public sealed partial class Motion {
 // A delayed damage callback can hold the last anticipation frame indefinitely.
 // Never let the point cross the impact plane until that callback arrives.
 public static float ChargeSweep(int key,int beat,float wind,float age){
  if(beat<0){
   float s=Math.Clamp(wind,0,1);
   return key==24?.84f*s*s*s:.89f*s*s;
  }
  return key==24?1+.085f*Pulse(age/.128f):1+.29f*Ease(age/.116f);
 }
 static readonly Color chargeBlue=new("263967"),chargeHem=new("e8b96a"),chargeSteel=new("e2ecff"),chargeBlack=new("191524");
 void ChargeInk(int key,Vector2 aim,int beat,float wind,float age){
  if(key is not (8 or 24)||beat>=0&&age>=.38f)return;
  bool flag=key==24,impact=beat>=0&&age>=0;
  float ready=impact?1:Math.Clamp(wind,0,1);
  float elapsed=impact?age:0;
  float advance=ChargeSweep(key,impact?beat:-1,ready,elapsed);
  float alpha=Ease(ready*5)*(1-Ease((elapsed-.135f)/.245f));
  if(alpha<=.005f)return;
  // The leader always issues the order. Empty and banished slots add no lances.
  int ranks=Math.Min(3,System.Numerics.BitOperations.PopCount((uint)fieldMask));
  for(int i=ranks-1;i>=0;i--){
   var station=StationFoot(i);
   if(flag){
    float lift=Ease((ready-.075f*i)/.68f);
    if(lift>.01f){
     var top=station+V(57+26*(1-lift),-253-83*lift-17*i);
     float end=1-Ease((elapsed-.07f)/.19f);
     if(end>.01f){
      float opacity=alpha*lift*end;
      var heel=top+V(.21f,1)*(129+55*lift);
      canvas.DrawLine(top,heel,Alpha(chargeBlack,.84f*opacity),4,true);
      canvas.DrawLine(top,heel,Alpha(chargeHem,.84f*opacity),1.6f,true);
      ChargeStandard(top,.69f,ready*4+elapsed*16+i*.84f,opacity);
     }
    }
   }else{
    var start=V(Math.Min(station.X-70,aim.X-306),station.Y-62-19*i);
    var target=aim+V(0,(i-1)*26);
    var point=start.Lerp(target,advance)-V(0,(1-Math.Min(1,advance))*(103+i*33));
    var along=(target-start).Normalized().Rotated((i-1)*.16f-.43f*(1-Math.Min(1,advance)));
    float fade=1-Ease((elapsed-.018f)/.121f);
    if(fade>.01f)RidingLance(point,along,134+23*i,alpha*fade*.81f,false);
    if(!impact)HoofPrints(station,ready,i,alpha);
   }
  }
  if(flag){
   // The standard drops in from above. Its pole carries the blow, the cloth
   // follows several frames later and shivers after the shaft stops.
   var tip=aim+V(73,-278)*(1-advance);
   var shaft=V(-.21f,1).Normalized().Rotated(.043f*MathF.Sin(elapsed*87)*(1-Ease(elapsed/.17f)));
   float plant=Ease((ready-.26f)/.59f);
   if(plant>.01f){
    RidingLance(tip,shaft,201,alpha*plant,true);
    ChargeStandard(tip-shaft*191,1.07f,ready*3+elapsed*19,alpha*plant);
   }
  }else{
   var start=V(Math.Min(36,aim.X-345),-112);
   var dir=(aim-start).Normalized();
   var point=start.Lerp(aim,advance)+V(0,35*Pulse(advance));
   float fade=1-Ease((elapsed-.048f)/.145f);
   if(fade>.01f)RidingLance(point,dir.Rotated(.31f*(1-Math.Min(1,advance))),196,alpha*fade,false);
  }
  if(impact)ChargeStrike(aim,flag,elapsed,alpha);
 }
 void RidingLance(Vector2 tip,Vector2 axis,float length,float a,bool standard){
  var n=axis.Orthogonal();
  var socket=tip-axis*39;
  var basePt=tip-axis*length;
  canvas.DrawLine(basePt,socket,Alpha(chargeBlack,a),8,true);
  canvas.DrawLine(basePt+n,socket+n,Alpha(chargeHem,a),2,true);
  if(!standard){
   var pennant=socket-axis*14;
   canvas.DrawColoredPolygon([pennant,pennant-axis*88+n*24,pennant-axis*53+n*3],Alpha(chargeBlue,a));
   canvas.DrawLine(pennant,pennant-axis*88+n*24,Alpha(chargeSteel,a),1.6f,true);
   canvas.DrawLine(basePt,basePt-axis*69,Alpha(chargeHem,.48f*a),2,true);
  }
  var barb=socket+axis*6;
  canvas.DrawColoredPolygon([tip,barb+n*8,socket-axis*6,barb-n*8],Alpha(chargeBlack,a));
  canvas.DrawColoredPolygon([tip,barb+n*6,socket],Alpha(chargeSteel,a));
  canvas.DrawColoredPolygon([tip,barb-n*6,socket],Alpha(standard?chargeHem:new Color("829bcd"),a));
  canvas.DrawLine(socket-n*6,socket+n*6,Alpha(chargeHem,a),4,true);
 }
 // The stitch lines and the white feather shafts follow the same cloth surface.
 // Only the free edge ripples. The hoist is pinned to the pole at x=0.
 void ChargeStandard(Vector2 top,float scale,float phase,float a){
  Vector2 Cloth(float x,float y){
   float f=x/128;
   return top+V(-x+.21f*y,y+f*(9*MathF.Sin(phase-.055f*x+.014f*y)+7))*scale;
  }
  var bottom=Cloth(0,101);
  canvas.DrawLine(top-V(4,19)*scale,bottom,Alpha(chargeBlack,a),6*scale,true);
  canvas.DrawLine(top-V(4,19)*scale,bottom,Alpha(chargeHem,a),2*scale,true);
  canvas.DrawCircle(top-V(3,14)*scale,4*scale,Alpha(chargeHem,a));
  for(int k=0;k<8;k++){
   float x=k*16;
   var p=Cloth(x,0);var q=Cloth(x+16,0);
   var r=Cloth(x+16,87);var z=Cloth(x,87);
   float fold=.48f+.43f*MathF.Sin(phase-.055f*(x+8));
   canvas.DrawColoredPolygon([p,q,r,z],Alpha(chargeBlue.Lerp(new Color("586dac"),fold),a));
   canvas.DrawLine(p,q,Alpha(chargeSteel,a),1.4f,true);
   canvas.DrawLine(z,r,Alpha(chargeHem,a),2,true);
  }
  // Split white wings around a narrow central spine, as on the card.
  for(int s=-1;s<=1;s+=2){
   for(int j=0;j<6;j++){
    float y=31+j*6;
    canvas.DrawColoredPolygon([Cloth(64+s*6,y),Cloth(64+s*(42-j*3),9+j*9),
     Cloth(64+s*(39-j*3),17+j*9),Cloth(64+s*6,y+6)],Alpha(chargeSteel,a));
   }
  }
  canvas.DrawColoredPolygon([Cloth(64,20),Cloth(70,50),Cloth(64,78),Cloth(58,50)],Alpha(chargeSteel,a));
 }
 void HoofPrints(Vector2 start,float wind,int lane,float a){
  for(int j=0;j<3;j++){
   float t=(wind-.13f*j-.043f*lane)/.59f;
   if(t<=0||t>=1)continue;
   var foot=start+V(j*39,-7);
   var front=foot-V(96*t,24*Pulse(t));
   canvas.DrawColoredPolygon([foot,front,front+V(31,13)],Alpha(chargeHem,a*.65f*Pulse(t)));
   canvas.DrawLine(foot,foot-V(74*t,1),Alpha(chargeSteel,a*Pulse(t)),2,true);
  }
 }
 void ChargeStrike(Vector2 hit,bool flag,float age,float a){
  float t=age/(flag?.34f:.266f);
  if(t>=1)return;
  var tint=flag?chargeHem:chargeSteel;
  var drive=flag?V(-.21f,1).Normalized():Vector2.Right;
  float fade=a*(1-Ease(t));
  if(fade<.01f)return;
  int shards=flag?17:12;
  for(int j=0;j<shards;j++){
   var axis=drive.Rotated(j*2.4f);
   var side=axis.Orthogonal();
   var tip=hit+axis*(39+(74+14*(j%5))*Ease(t)) +drive*42*t;
   var tail=hit+axis*(92*t)+V(0,42*t*t);
   canvas.DrawColoredPolygon([tip,tail+side*(6*fade),tail-side*(3*fade)],Alpha(j%3==0?Colors.White:tint,fade));
  }
  if(flag){
   // A broad shock front across the field, confined to the selected target.
   for(int s=-1;s<=1;s+=2){
    var p=hit+V(s*(26+136*Ease(t)),0);
    canvas.DrawLine(p-V(s*68*fade,0),p,Alpha(chargeHem,fade),5,true);
    canvas.DrawLine(p-V(s*39*fade,-7),p+V(11*s,7),Alpha(chargeSteel,fade),1.5f,true);
   }
  }else{
   canvas.DrawArc(hit,28+72*Ease(t),-1.31f,1.31f,22,Alpha(chargeSteel,fade),6*fade,true);
  }
 }
}
