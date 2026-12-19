namespace WhiteHawk;
public sealed partial class Motion {
 // Only real damage results open a rift or release a ray. No predicted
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
  bool first=FirstClawImage(beat)&&after<.21f;
  after=ClawInkAge(after,first);
  float back=exit&&!first?Ease((float)(clock-talonEnd)/.28f):0;
  float advance=beat==0?Math.Clamp((float)(clock-talonAt)/Math.Max(windup,.01f),0,1):1;
  int pose=ClawStance(dark,intent,age,beat,after,advance,back);
  if(!dark&&beat<=0)pose=DawnReadyPose(pose,fieldMask!=0);
  if(beat<0){
   float open=intent==0?1-Ease(age/.158f):intent==1?Ease(age/.11f):1;
   var held=origin+V((dark?0:-12)*open,dark?-9*open:0);
   Draw(pose,held,310);
   if(!dark)DawnSteel(pose,held);
   if(clawBare||open<.05f)return;
   if(dark){
    var palm=held+V(72,-244);
    ClawBrush(palm+V(-8,13),palm+V(11,-17),6*open,Alpha(riftBlood,.82f*open));
   }else if(pose is 12 or 14 or 16){
    var point=held+DawnTip(pose);
    var edge=pose==12?V(29,6):V(21,-23);
    ClawBrush(point-edge,point,5*open,Alpha(foilSun,open));
   }
   return;
  }
  float strike=beat==0?Ease((advance-.36f)/.64f):1;
  int i=Math.Max(0,beat-1);
  bool pinned=beat>0&&after<ClawHold(i);
  if(dark){
   // Keep the fold attached to the outstretched fingers, even on a recoil.
   float kick=beat>0?1-Ease(after/.12f):0;
   var caster=origin+V((pose==10?19:-9)*kick,-12-13*strike-7*kick)*(1-back);
   var palm=caster+(pose==10?V(123,-266):pose==11?V(74,-244):V(67,-245));
   if(pinned&&!clawDrawn[i])clawOrigins[i]=palm;
   Draw(pose,caster,310);
   if(!clawBare&&pose is 9 or 10 or 11){
    float pinch=beat>0?kick:1-strike;
    var tilt=V(8+5*pinch,-15-6*pinch);
    ClawBrush(palm-tilt,palm+tilt,8*pinch,Alpha(riftNight,pinch));
    ClawBrush(palm-tilt+V(2,0),palm+tilt,3*pinch,Alpha(riftRim,pinch));
   }
   return;
  }
  var landing=DawnStep(talonPoint);
  float pull=beat>0?Pulse(after/.145f):0;
  // Raise the last stroke on the near side of the victim. Falling back
  // a third of the lane put the head and hilt behind the played card.
  float progress=beat==0?strike:beat==1?1-.105f*Ease(after/.11f):
   beat==2?.895f+.07f*Ease(after/.17f):.965f;
  var root=origin+(landing*progress+V(-16*pull,-14*Pulse(strike)-8*pull))*(1-back);
  if(beat==0)root.X=Math.Min(root.X,talonPoint.X-DawnTip(pose).X-19);
  if(pinned&&i==0){
   pose=DawnTouchPose(clawHits[0].Y);
   root=DawnStep(clawHits[0]);
  }
  if(pinned&&i!=0&&!clawDrawn[i])clawOrigins[i]=root+DawnTip(pose);
  Draw(pose,root,310);
  DawnSteel(pose,root);
  if(pinned&&i==0)DawnReach(root+DawnTip(pose),ClawMark(0),after);
 }
 // The eclipse is present only as a torn penumbra. Even the largest
 // version leaves the centre of the hand, face or victim unobscured.
 // Phase tightens the bend once. A held target never spins or pulses.
 void BlackSun(Vector2 p,float r,float opacity,float phase,Color rim){
  if(clawBare||r<2||opacity<.01f||clawBrush==null)return;
  float a=Math.Min(1,opacity);
  float curl=Ease(Math.Abs(phase)*.34f);
  float wide=Ease((r-18)/52);
  float pad=2+r*(.12f+.17f*wide);
  float width=1.5f+Math.Min(14,r*.22f);
  var spine=V(.432f,-.902f);
  var cross=V(.902f,.432f);
  var cut=p-cross*pad;
  var heel=p-spine*(r*.91f)+cross*(r*.17f);
  var nib=p+spine*(r*(.79f+.13f*curl))+cross*(r*.12f);
  var kink=cut-spine*(.14f*r);
  var lip=cut+spine*(.29f*r)+cross*(.06f*r);
  // A soft, thick edge on the occluded side and a broken filament
  // on the lit side. Keep the trailing lip shorter at small sizes.
  ClawBrush(heel,kink+spine*(r*.24f),width*1.34f,Alpha(riftNight,a*.92f));
  ClawBrush(kink-spine*(r*.12f),nib,width*1.58f,Alpha(riftNight,a*.94f));
  var inner=cross*(width*.33f);
  ClawBrush(heel.Lerp(kink,.34f)+inner,kink+inner,Math.Max(1.7f,.31f*width),Alpha(rim,a*.58f));
  ClawBrush(kink+inner,nib+inner,Math.Max(2.5f,.47f*width),Alpha(rim,a));
  if(r>16)ClawBrush(lip+inner,lip.Lerp(nib,.73f)+inner,1.9f,Alpha(dawnPearl,a*.78f));
 }
 // 89's third cut already has a vertical DarkCrease. Two fragments
 // of its edge pull in towards that cut and cease when the seam shuts.
 void RiftClaw(Vector2 p,int beat,float u){
  if(clawBare||clawBrush==null||u<0||u>=1)return;
  float fade=1-Ease(u);
  float opening=1-Ease(u/.72f);
  if(fade<.015f||opening<.004f)return;
  float depth=(beat==2?84:50)*(.47f+.53f*fade);
  float gap=(beat==2?35:18)*opening;
  var crest=p+V(-gap*.23f,-depth);
  var lower=BladeEnvelope(p+V(gap*.16f,depth*.82f),17);
  var left=p+V(-gap,-depth*.18f);
  var right=BladeEnvelope(p+V(gap*.78f,depth*.26f),16);
  var rim=beat==2?riftBlood:riftRim;
  ClawBrush(crest,left,20*opening,Alpha(riftNight,fade));
  ClawBrush(left,lower,17*opening,Alpha(riftNight,fade*.85f));
  ClawBrush(right,lower,16*opening,Alpha(riftNight,fade));
  ClawBrush(crest,left,6*opening,Alpha(rim,fade));
  ClawBrush(left.Lerp(lower,.13f),left.Lerp(lower,.63f),3*opening,Alpha(riftRim,fade*.81f));
  ClawBrush(right,lower,4*opening,Alpha(dawnPearl,fade*.86f));
 }
 // One sided reflection, like light catching a chamfer. Its position and
 // energy come from the parent action. No free-running halo or cross.
 void DawnGlint(Vector2 p,float alpha,float radius){
  if(clawBare||clawBrush==null||alpha<.015f||radius<1)return;
  float a=Math.Min(1,alpha);
  float span=Math.Min(41,radius*.49f)*(.46f+.54f*a);
  float width=(2+Math.Min(7,radius*.105f))*a;
  var light=V(-.784f,-.621f);
  var tip=p+light*span;
  var basePoint=p-light*(span*.31f);
  var bevel=light.Orthogonal()*width;
  ClawBrush(basePoint-bevel*.38f,tip,width*1.37f,Alpha(dawnGold,a*.69f));
  ClawBrush(basePoint,p.Lerp(tip,.81f),width*.74f,Alpha(dawnPearl,a));
  if(span>14)ClawBrush(p.Lerp(tip,.14f)+bevel*.56f,tip,width*.39f,Alpha(dawnGold,a*.78f));
 }
}
