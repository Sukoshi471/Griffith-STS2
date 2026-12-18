namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color ice=new("83e4ff"),gilt=new("ffe192"),midnight=new("101736");
 void TalonInk(){
  if(dead>=0||!TalonLoaded||form>=3)return;
  SightInk();
  if(selectedBlade!=31&&intent==2&&!talonPlaying&&Point(lockTarget,out var point)){
   int preview=FalconCard.AttackBeats(selectedBlade,previewEgg?.VanguardActed==true,previewEgg?.Sorties??0,1,false);
   for(int j=0;j<preview;j++){
    var claw=point+V((j-(preview-1)*.5f)*13,-69);
    canvas.DrawLine(claw+V(-5,8),claw+V(5,-8),midnight,7,true);
    canvas.DrawLine(claw+V(-5,8),claw+V(5,-8),j==2?gilt:ice,3,true);
   }
   float t=(float)(clock-intentAt);
   float r=52+28*(1-Ease(t/.115f))+2*MathF.Sin(5*t);
   for(int j=0;j<4;j++){
    float a=.7854f+Mathf.Pi*.5f*j+.32f*(1-Ease(t/.14f));
    canvas.DrawArc(point,r,a-.27f,a+.27f,10,Alpha(midnight,.78f),6,true);
    canvas.DrawArc(point,r,a-.27f,a+.27f,10,gilt,2,true);
    var dir=Vector2.Right.Rotated(a);
    canvas.DrawLine(point+dir*(r-6),point+dir*(r+6),gilt,2,true);
   }
   var from=V(145,-201);
   if(Silver&&from.DistanceTo(point)>135)canvas.DrawLine(from,from.Lerp(point,.78f),Alpha(ice,.31f),1.35f,true);
  }
  if(wounded!=null&&talonPlaying&&talonBeat==0){
   float u=Math.Clamp((float)(clock-talonAt)/Math.Max(.01f,windup),0,.94f);
   WoundClawInk(talonPoint,0,u,-1,false);
  }
  if(!talonPlaying&&clock-lastBeat>.23)return;
  if(talonPlaying&&talonBeat==0&&Silver){
   float run=Ease(((float)(clock-talonAt)/windup-.25f)/.75f);
   for(int j=0;j<6;j++){
    var p=V(40,-70-j*24);
    var d=talonPoint+V(-80,32-j*16);
    canvas.DrawLine(p.Lerp(d,run*.57f),p.Lerp(d,run),Alpha(j%2==0?ice:Colors.White,.65f*run),j==3?4:1.4f,true);
   }
  }
  for(int i=0;i<talonBeat;i++){
   float age=(float)(clock-impacts[i]);
   if(age<0||age>.22f)continue;
   if(clawForms[i]!=form)continue;
   var pointAtHit=clawHits[i];
   var hit=pointAtHit+V(0,HitLevel(i));
   if(wounded!=null){WoundClawInk(hit,i,1,age,clawBlocks[i]);continue;}
   if(form==1){FoldRelay(RelayStart(1,pointAtHit,i),hit,i,age,clawBlocks[i]);RiftClaw(hit,i,age/.22f);continue;}
   if(form==2){
    var mark=DawnMark(pointAtHit,i);
    if(i>0)DawnRelay(RelayStart(2,pointAtHit,i),mark,i,age,clawBlocks[i]);
    DawnClaw(mark,i,age/.22f);continue;
   }
   var pose=ClawPose(pointAtHit.Y,i);
   var foot=ClawFoot(pointAtHit,i);
   FoilBind(foot+RapierRoot(pose),foot+RapierTip(pose),i,clawBlocks[i],age);
   var axis=Vector2.Right.Rotated(i==0?-.12f:i==1?.66f:-.93f);
   var norm=axis.Orthogonal();float u=age/.22f,fade=1-Ease(u);
   float length=i==2?222:163;
   var edge=i==2?gilt:ice;
   var tail=hit-axis*(length*(1-u));var tip=hit+axis*length*(.45f+.66f*Ease(age/.08f));
   void Slice(float width,Color tint){
    var mid=tail.Lerp(tip,.46f);
    canvas.DrawColoredPolygon([tail,mid+norm*width,tip,mid-norm*width],tint);
   }
   Slice(17*fade+.05f,Alpha(midnight,.86f*fade));
   Slice(9*fade+.05f,Alpha(edge,fade));
   Slice(3*fade+.05f,Alpha(Colors.White,fade));
   for(int j=0;j<(i==2?17:9);j++){
    var d=axis.Rotated(j*2.4f+i);
    var spark=hit+d*(11+(51+j%5*16)*Ease(u));
    canvas.DrawLine(spark,spark+d*(3+(j%4+1)*10*fade),Alpha(j%3==0?Colors.White:clawBlocks[i]?ice:gilt,fade),1+j%3,true);
   }
   if(i==2&&Silver&&talonEye!=null)EyeSlash(age);
  }
 }
 void EyeSlash(float age){
  float open=Math.Min(Ease(age/.036f),1-Ease((age-.118f)/.097f));
  if(open<.035f)return;
  var a=V(-110,-332);var d=V(446,-47);var height=V(0,51*open);
  var tilt=V(37*open,0);
  Vector2[] corners=[a-height+tilt,a+d-height+tilt,a+d+height-tilt,a+height-tilt];
  float x=.58f+age*.12f;
  Vector2[] uv=[V(x+.019f,.043f),V(x+.35f,.043f),V(x+.331f,.284f),V(x,.284f)];
  canvas.DrawPolygon(corners,new Color[]{Colors.White},uv,talonEye);
  canvas.DrawLine(corners[0],corners[1],gilt,3,true);
  canvas.DrawLine(corners[3],corners[2],ice,2,true);
 }
}
