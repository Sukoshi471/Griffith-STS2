namespace WhiteHawk;
public sealed partial class Motion {
 // Only real BeforeDamage contacts open a rift or release a ray. No predicted
 // impacts on a third hit suppressed by a kill or an interrupted action.
 static readonly Color riftNight=new("10091d"),riftRim=new("c57bff"),riftBlood=new("ff4864");
 static readonly Color dawnGold=new("ffcd6a"),dawnPearl=new("fffbe8"),dawnSteel=new("445576");
 static int ClawStance(bool dark,int stage,float age,int beat,float after,float advance,float back){
  if(beat<0){
   if(stage==0)return dark?(age<.074f?9:93):(age<.07f?15:96);
   return dark?(stage==1&&age<.06f?9:11):(stage==1?age<.066f?15:14:12);
  }
  if(back>.04f)return dark?(back<.41f?11:back<.71f?9:93):(back<.32f?14:back<.72f?15:96);
  if(beat==0)return dark?(advance<.7f?11:9):(advance<.52f?12:14);
  if(dark)return beat switch{
   1=>after<.076f?10:9,
   2=>after<.081f?11:9,
   _=>after<.105f?10:11
  };
  return beat switch{
   1=>after<.066f?13:14,
   2=>after<.078f?12:14,
   _=>after<.11f?17:16
  };
 }
 void EclipseClaw(Vector2 origin,float age,float after,bool exit){
  bool dark=form==1;
  int beat=talonPlaying||exit?talonBeat:-1;
  float back=exit?Ease((float)(clock-talonEnd)/.28f):0;
  float advance=beat==0?Math.Clamp((float)(clock-talonAt)/Math.Max(windup,.01f),0,1):1;
  int pose=ClawStance(dark,intent,age,beat,after,advance,back);
  if(beat<0){
   float open=intent==0?1-Ease(age/.158f):intent==1?Ease(age/.11f):1;
   float breath=MathF.Sin((float)clock*3.6f);
   var root=origin+V((dark?0:-12)*open,dark?(-9+3*breath)*open:0);
   var point=root+(dark?V(68,-239):pose==12?V(97,-98):V(95,-312));
   if(dark)BlackSun(point,12*open,open,(float)clock,riftRim);
   Draw(pose,root,310);
   if(!dark&&open>.1f&&pose is 12 or 14)DawnGlint(point,open*(.8f+.2f*breath),22);
   return;
  }
  float strike=beat==0?Ease((advance-.36f)/.64f):1;
  float visible=1-back;
  if(dark){
   // The wrist stays near the caster. The far side of the fold moves instead.
   float snap=beat>0?1-Ease(after/.12f):0;
   var root=origin+V((pose==10?19:-9)*snap,-12-13*strike-7*snap)*visible;
   var palm=root+(pose==10?V(125,-279):V(68,-239));
   var rim=beat>=3?riftBlood:riftRim;
   BlackSun(palm,(17+16*snap)*visible,visible,(float)clock*2,rim);
   Draw(pose,root,310);
   if(beat==0){
    // The two halves of a severed ray converge from opposite directions.
    var bend=palm.Lerp(talonPoint,.59f)+V(0,-72);
    var mirror=bend+V(24,85);
    canvas.DrawLine(palm,palm.Lerp(bend,strike),Alpha(riftRim,.76f),2,true);
    canvas.DrawLine(mirror,mirror.Lerp(talonPoint,strike),Alpha(riftBlood,.84f),2,true);
   }
  }else{
   // Separate the grounded lunge, the rising return cut and the remote
   // judgement. The blade tip is registered to frame 13 in the forms atlas.
   var landing=DawnStep(talonPoint);

   float recoil=beat>0?Pulse(after/.145f):0;
   float progress=beat==0?strike:beat==1?1-.105f*Ease(after/.11f):
    beat==2?.895f-.24f*Ease(after/.17f):.655f;
   var root=origin+(landing*progress+V(-16*recoil,-22*Pulse(strike)-9*recoil))*visible;
   if(beat==0&&strike>.05f||beat==1&&after<.072f){
    FoilWake(root,visible,true);

   }
   Draw(pose,root,310);
   if(pose==13)DawnGlint(root+SwordAnchor(2),1-Ease(after/.075f),51);
   if(pose==17)DawnGlint(root+V(95,-312),visible,34);
  }
 }
 void BlackSun(Vector2 p,float r,float opacity,float phase,Color rim){
  if(r<1||opacity<.01f)return;
  canvas.DrawCircle(p,r+6,Alpha(rim,.16f*opacity));
  canvas.DrawCircle(p,r,Alpha(riftNight,.95f*opacity));
  canvas.DrawArc(p,r,phase,phase+Mathf.Tau,36,Alpha(rim,.86f*opacity),2,true);
  canvas.DrawArc(p,r+3,phase,phase+1.65f,14,Alpha(Colors.White,opacity),1.5f,true);
 }
 void RiftClaw(Vector2 p,int beat,float u){
  float fade=1-Ease(u);
  if(fade<.013f)return;
  var rim=beat==2?riftBlood:riftRim;
  float r=(beat==2?72:43)*(1-.88f*Ease(u));
  BlackSun(p,r,fade,4*u+beat,rim);
  int count=beat==2?8:4;
  for(int j=0;j<count;j++){
   var ray=Vector2.Right.Rotated(j*Mathf.Tau/count+beat*1.12f+.42f*Ease(u));
   var normal=ray.Orthogonal();
   var from=p+ray*(r+7);
   var split=from+ray*(34*fade)+normal*15;
   var end=split+ray*((beat==2?90:54)*fade)-normal*8;
   canvas.DrawLine(from,split,Alpha(riftNight,fade),8*fade+1,true);
   canvas.DrawLine(split,end,Alpha(rim,fade),3*fade+.4f,true);
   canvas.DrawLine(from,split,Alpha(Colors.White,.91f*fade),1.4f,true);
  }
 }
 void DawnGlint(Vector2 p,float alpha,float radius){
  if(alpha<.015f)return;
  canvas.DrawCircle(p,12*alpha,Alpha(dawnGold,.42f*alpha));
  for(int j=0;j<4;j++){
   var ray=Vector2.Right.Rotated(j*Mathf.Pi*.5f-.19f);
   var n=ray.Orthogonal()*3;
   canvas.DrawColoredPolygon([p-n,p+ray*(radius*alpha),p+n],Alpha(dawnPearl,alpha));
  }
 }
 void DawnClaw(Vector2 p,int beat,float u){
  float fade=1-Ease(u);
  if(fade<.015f)return;
  var axis=Vector2.Right.Rotated(beat switch{0=>-.045f,1=>-.94f,_=>-1.42f});
  var n=axis.Orthogonal();
  var tail=p-axis*((beat==2?245:168)*fade);
  var tip=p+axis*(78+76*Ease(u));
  canvas.DrawLine(tail,tip,Alpha(dawnSteel,.9f*fade),14*fade,true);
  canvas.DrawLine(tail,tip,Alpha(dawnGold,fade),9*fade,true);
  canvas.DrawLine(tail,tip,Alpha(dawnPearl,fade),4*fade,true);
  DawnGlint(p,fade,beat==2?95:56);
  // Fanned pinions on the third impact, single-sided feather spray on cuts.
  for(int j=0;j<(beat==2?12:5);j++){
   int side=beat==2?j%2==0?1:-1:beat==0?1:-1;
   int k=beat==2?j/2:j;
   var direction=(n*side).Rotated(side*(k*.235f-.68f));
   var basePoint=p+direction*(18+Ease(u)*(54+6*k));
   var mid=basePoint+direction*13;
   var width=direction.Orthogonal()*(4*fade);
   var top=basePoint+direction*(37+6*k);
   canvas.DrawColoredPolygon([basePoint,mid+width,top,mid-width],Alpha(k%2==0?dawnPearl:dawnGold,fade));
  }
 }
}
