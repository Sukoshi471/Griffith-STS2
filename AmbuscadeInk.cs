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
  if(key==12)PineRaid(aim,tip,w,after,a,hit);
  if(key==66)MoonWire(aim,tip,w,after,a,hit);
  if(key==71)CoverBlade(aim,tip,KnifeIndex(beat),w,after,a,hit);
 }
 void PineRaid(Vector2 aim,Vector2 tip,float w,float age,float a,bool hit){
  float pass=.59f*w+.41f*Ease(age/.31f);
  float cover=a*(1-Ease(age/.17f));
  // Foreground trees pass faster than distant firs. Break up the silhouette
  // around the target so that its intent, health and face stay readable.
  if(cover>.01f)for(int j=0;j<5;j++){
   float z=j%2==0?1:.6f;
   var foot=aim+V(-352+109*j+z*(.56f-pass)*128,126);
   var crown=foot+V(-16+7*j,-343-18*(j%3));
   var normal=V(13*z,0);
   float opacity=cover*z*Math.Clamp(Math.Abs(foot.X-aim.X)/87,.12f,.69f);
   canvas.DrawColoredPolygon([foot-normal,foot+normal,crown+normal*.31f,crown-normal*.31f],Alpha(raidNight,opacity));
   canvas.DrawLine(foot+normal,crown+normal*.31f,Alpha(raidMoon,.54f*opacity),1.8f,true);
   for(int k=0;k<4;k++){
    var node=crown.Lerp(foot,.14f+k*.085f);
    var twig=node+V(((j+k)%2==0?-1:1)*(41+k*6),25+k*3);
    canvas.DrawColoredPolygon([node,twig,node+V(0,11)],Alpha(raidNight,opacity));
   }
  }
  for(int i=0;i<3;i++){
   float f=Math.Clamp((pass-.063f*i)*1.15f,0,1);
   var flame=aim+V(-426+391*f-53*i,-95+33*i+9*MathF.Sin(12*f+i));
   float glow=a*(1-Ease(age/.26f));
   if(glow<.01f)continue;
   canvas.DrawLine(flame,flame-V(18,-51),Alpha(raidLeather,glow),5,true);
   canvas.DrawCircle(flame,28,Alpha(raidFire,.17f*glow));
   var flare=flame-V(44+12*MathF.Sin(24*f+i),18);
   canvas.DrawColoredPolygon([flame+V(6,9),flare,flame+V(0,-11)],Alpha(raidFire,glow));
   canvas.DrawLine(flame,flame.Lerp(flare,.57f),Alpha(Colors.White,glow),3,true);
   for(int j=0;j<4;j++){
    var ash=flame-V(24+19*j,18+12*MathF.Sin(8*f+2*j+i));
    canvas.DrawLine(ash,ash+V(5+j,3),Alpha(raidFire,glow),1.6f,true);
   }
  }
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
  for(int j=0;j<13;j++){
   var axis=edge.Rotated(2.4f*j);
   var p=aim+axis*(18+lift*(67+16*(j%5)))+V(73*lift,105*lift*lift);
   var d=axis.Rotated(lift*8)*(6+j%6);
   var n=d.Orthogonal()*.44f;
   canvas.DrawColoredPolygon([p-d,p+n,p+d,p-n],Alpha(j%2==0?raidFire:new Color("8c9945"),a));
   canvas.DrawLine(p-d,p+d,Alpha(raidNight,a),1,true);
  }
 }
 void MoonWire(Vector2 aim,Vector2 tip,float w,float age,float a,bool hit){
  // Two bundles of flexible steel. The trailing loops stay in the blue haze
  // as the lit ends pass over the same contact in opposite directions.
  float open=Ease(age/.165f);
  var points=new Vector2[25];
  for(int side=-1;side<=1;side+=2){
   for(int j=2;j>=0;j--){
    float reach=hit?1:Ease(w);
    var end=aim+(tip-aim)*side;
    if(!hit)end+=V(0,side*(22+j*9)*(1-w));
    var start=aim+V(-side*(206+19*j),-141+31*j);
    for(int k=0;k<points.Length;k++){
     float f=k/24f;
     float loop=Pulse(f);
     float angle=f*4.2f-1.4f+w*2.2f+open*2.9f+j*.115f;
     var bow=V(MathF.Cos(angle)*(102+19*j),MathF.Sin(angle)*(133+20*j));
     points[k]=start.Lerp(end,f)+bow*loop*side*(.45f+.55f*reach);
    }
    float fade=a*(1-Ease((age-.078f-j*.021f)/.246f));
    if(fade<.01f)continue;
    canvas.DrawPolyline(points,Alpha(raidNight,.52f*fade),j==0?8:4,true);
    canvas.DrawPolyline(points,Alpha(j==0?raidSilver:raidMoon,fade),j==0?2.5f:1.4f,true);
    int glint=Math.Clamp((int)((w*.64f+open*.36f)*20)+2-j,1,23);
    canvas.DrawLine(points[glint-1],points[glint+1],Alpha(Colors.White,fade),3.2f,true);
   }
  }
  if(!hit||age>=.182f)return;
  float t=age/.182f;
  for(int j=0;j<4;j++){
   var d=Vector2.Right.Rotated(-.51f+j*Mathf.Pi/2+.38f*t);
   var n=d.Orthogonal()*8*(1-t);
   canvas.DrawColoredPolygon([aim+n,aim+d*(j%2==0?109:59)*(1-t),aim-n],Alpha(Colors.White,1-t));
  }
 }
 void CoverBlade(Vector2 aim,Vector2 tip,int index,float w,float age,float a,bool hit){
  var delta=KnifeMark(aim,index)-KnifeGrip(index);
  float f=hit?1:KnifeFlight(w);
  var axis=KnifeAxis(delta,index,f);
  var n=axis.Orthogonal();
  // Rotate around the grip in flight. On impact only the hilt shudders.
  float turn=hit?.134f*MathF.Sin(age*115)*(1-Ease(age/.137f)):KnifeTurn(f);
  var blade=axis.Rotated(turn);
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
  if(!hit||age>=.151f)return;
  float t=age/.151f;
  for(int i=0;i<7;i++){
   var ray=axis.Rotated(i*2.4f+index*.36f);
   var end=tip+ray*(12+(36+7*i)*Ease(t))+V(0,22*t*t);
   canvas.DrawLine(end-ray*(2+23*(1-t)),end,Alpha(i%2==0?raidFire:raidSilver,1-t),2,true);
  }
 }
}
