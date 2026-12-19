namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color raidNight=new("111a30"),raidSilver=new("d7ebff"),raidFire=new("ffb349"),
  raidMoon=new("7d9fe5"),raidBrass=new("cda66b"),raidLeather=new("53392a");
 static int KnifeIndex(int beat)=>Math.Clamp(beat<0?-(beat+1):beat,0,2);
 static Vector2 KnifeGrip(int i)=>V(138,-219)+V(-7*i,i==2?11:-8*i);
 static Vector2 KnifeMark(Vector2 aim,int i)=>aim+V(0,i==0?0:i==1?-27:23);
 static float KnifeFlight(float wind)=>.948f*Math.Clamp((wind-.085f)/.915f,0,1);
 static float KnifeArc(int i)=>i==0?44:i==1?89:-48;
 static Vector2 KnifeAxis(Vector2 delta,int i,float f)=>
  Vector2.Right.Rotated((delta+V(0,4*KnifeArc(i)*(2*f-1))).Angle());
 static float KnifeTurn(float f)=>-Mathf.Tau*(1-Ease(f/.865f));

 // A negative beat means an individual projectile is still in flight. Stop
 // short of the hit until the game actually resolves it, including on haste.
 public static Vector2 AmbuscadeTip(int key,Vector2 aim,int beat,float wind,float age){
  float w=Math.Clamp(wind,0,1);
  float t=beat<0?0:Ease(age/.165f);
  if(key==71){
   int i=KnifeIndex(beat);
   var mark=KnifeMark(aim,i);
   if(beat>=0)return mark;
   var start=KnifeGrip(i);
   float f=KnifeFlight(w);
   var axis=KnifeAxis(mark-start,i,f);
   // Three arcs share one impact clock but pass above, below and across.
   var pivot=start.Lerp(mark,f)-V(0,KnifeArc(i)*4*f*(1-f))+axis*(21-53*f);
   return pivot+axis.Rotated(KnifeTurn(f))*32;
  }
  if(key==12)return aim+V(1,-.51f)*(beat<0?-234+201*w*w:168*t);
  return aim+V(beat<0?-162+137*w:154*t,beat<0?-66*Pulse(w):50*t);
 }
 void AmbuscadeInk(int key,Vector2 aim,int beat,float wind,float age){
  if(beat>=0&&age>=.42f)return;
  bool hit=beat>=0&&age>=0;
  float w=hit?1:Math.Clamp(wind,0,1);
  float after=hit?age:0;
  float a=Ease(w/.19f)*(1-Ease((after-.195f)/.225f));
  if(a<.005f)return;
  var tip=AmbuscadeTip(key,aim,beat,w,after);
  if(hit&&bounced[KnifeIndex(beat)]){
   if(key==66)SteelWires(aim,w,after,a,true,true);
   if(key==71){
    // A knife glances back from the metal. A later hit can be a wound,
    // so remember the surface separately for each blade.
    float v=Math.Min(1,after/.19f);
    if(v<1)CoverBlade(aim,tip+V(-116*v,107*v*v-68*v),KnifeIndex(beat),w,after,a*(1-Ease(v)),true,true);
   }
   return;
  }
  if(key==12)PineRaid(aim,tip,w,after,a,hit);
  if(key==66)SteelWires(aim,w,after,a,hit,false);
  if(key==71&&beat is -1 or 0&&age<.15f)
   Relief(vigil,V(24,-459),.59f,a*(1-Ease(after/.145f)));
  if(key==71)CoverBlade(aim,tip,KnifeIndex(beat),w,after,a,hit);
 }
 void PineRaid(Vector2 aim,Vector2 tip,float w,float age,float a,bool hit){
  float pass=.59f*w+.41f*Ease(age/.31f);
  PineColumn(aim,pass,age,a);
  var edge=V(1,-.51f);
  float cut=a*Ease((w-.5f)/.5f)*(1-Ease(age/.188f));
  if(cut>.01f){
   var tail=tip-edge*(hit?339-121*Ease(age/.17f):132);
   canvas.DrawColoredPolygon([tail,tip,(tip+tail)*.5f+V(6,12)],Alpha(raidFire,cut));
   canvas.DrawLine(tail,tip,Alpha(Colors.White,cut),3,true);
  }
  if(!hit)return;
  // Wind-blown leaves and splinters peel away from the cut.
  float lift=Ease(age/.42f);
  for(int j=0;j<7;j++){
   var axis=edge.Rotated((j%3-1)*.31f+j*.054f);
   var p=aim+axis*(18+lift*(67+16*(j%5)))+V(73*lift,105*lift*lift);
   var d=axis.Rotated(lift*8)*(6+j%6);
   var n=d.Orthogonal()*.44f;
   canvas.DrawColoredPolygon([p-d,p+n,p+d,p-n],Alpha(j%2==0?raidFire:new Color("8c9945"),a));
   canvas.DrawLine(p-d,p+d,Alpha(raidNight,a),1,true);
  }
 }
 void CoverBlade(Vector2 aim,Vector2 tip,int index,float w,float age,float a,bool hit,bool reflected=false){
  var delta=KnifeMark(aim,index)-KnifeGrip(index);
  float f=hit?1:KnifeFlight(w);
  var axis=KnifeAxis(delta,index,f);
  var n=axis.Orthogonal();
  // Rotate around the grip in flight. On impact only the hilt shudders.
  float turn=hit?.134f*MathF.Sin(age*115)*(1-Ease(age/.137f)):KnifeTurn(f);
  var blade=axis.Rotated(reflected?age*9:turn);
  var normal=blade.Orthogonal();
  var pivot=tip-blade*32;
  var point=tip;
  var guard=point-blade*41;
  var grip=guard-blade*24;
  if(!hit){
   for(int i=-1;i<=1;i++){
    float previous=Math.Max(0,w-.135f-.045f*i);
    float prior=KnifeFlight(previous);
    var rear=AmbuscadeTip(71,aim,-index-1,previous,-1)-KnifeAxis(delta,index,prior).Rotated(KnifeTurn(prior))*32;
    var head=pivot+n*i*9;
    canvas.DrawLine(rear+n*i*5,head,Alpha(i==0?raidSilver:raidMoon,.64f*a),i==0?3:1.2f,true);
   }
  }
  var belly=guard+blade*12;
  canvas.DrawColoredPolygon([point,belly+normal*8,guard,belly-normal*8],Alpha(raidNight,a));
  canvas.DrawColoredPolygon([point,belly+normal*6,guard],Alpha(Colors.White,a));
  canvas.DrawColoredPolygon([point,belly-normal*6,guard],Alpha(raidMoon,a));
  canvas.DrawLine(guard,grip,Alpha(raidNight,a),8,true);
  canvas.DrawLine(guard-normal*10,guard+normal*10,Alpha(raidBrass,a),4,true);
  for(int i=1;i<=4;i++){
   var knot=guard-blade*i*5;
   canvas.DrawLine(knot+normal*3,knot-normal*3-blade*2,Alpha(raidBrass,a),1.7f,true);
  }
  canvas.DrawArc(grip-blade*4,4,0,Mathf.Tau,12,Alpha(raidBrass,a),2,true);
  if(!hit||reflected||age>=.151f)return;
  ChipSpray(tip,axis,age/.151f,raidBrass,a,3,index,false);
 }
}
