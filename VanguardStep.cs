namespace WhiteHawk;

public sealed partial class Motion {
 // Entry and return are normalized independently. In particular, a stalled
 // BeforeDamage can hold the loaded stance without triggering a swing.
 public static float VanguardStepHeight(int id,bool beast,float entry,float back){
  float full=beast?Clips.Ascended[0].Height:Clips.Allies[id].Height;
  float advance=id==0?Ease(entry/.47f):Ease(entry/.69f);
  return Mathf.Lerp(ParkHeight(id,WaitingPose(id,beast,false),0),full,advance*(1-Ease(back)));
 }
 public static Vector2 VanguardFoot(int id,bool beast,Vector2 start,Vector2 home,Vector2 plant,float entry,float back){
  if(back>=1)return home;
  if(entry<=0)return start;
  if(id==0){
   // As the foil withdraws, load on the rear leg. End horizontal travel
   // before the high guard. Never ease forward again on the wound frame.
   float reach=Math.Min(1,Math.Abs(plant.X-start.X)/240);
   float step=Math.Clamp((entry-.11f)/.52f,0,1);
   var boot=start.Lerp(plant,Ease(step));
   boot.X-=MathF.Sign(plant.X-start.X)*reach*9*Pulse(entry/.23f);
   boot.Y+=3*Pulse(entry/.22f)-reach*9*Pulse(step);
   return boot.Lerp(home,back)-V(0,9*Pulse(back));
  }
  float run=Ease((entry-.095f)/.905f);
  float lift=(beast?59:43)*Pulse((entry-.095f)/.905f);
  float crouch=6*Pulse(entry/.28f);
  var p=start.Lerp(plant,run)+V(0,crouch-lift);
  if(entry>=1)p=plant;
  return p.Lerp(home,back)-V(0,24*Math.Max(0,Pulse(back)));
 }
 public static int VanguardStepPose(int id,bool beast,int index,float age,float entry,float back,bool last){
  if(id==0){
   if(back>.73f)return WaitingPose(0,false,false);
   if(back>.19f)return 19;
   if(age<0)return entry switch{<.09f=>26,<.395f=>18,<.592f=>19,<.849f=>20,_=>21};
   if(age<.046f)return 22;
   if((index&1)!=0)return age<.097f?21:25;
   return 23;
  }
  if(back>=.67f||entry<.12f&&age<0)return WaitingPose(id,beast,false);
  if(back>.26f)return beast?67:60;
  if(age<0){
   if(beast)return entry switch{<.32f=>66,<.69f=>65,_=>63};
   return entry switch{<.43f=>60,<.84f=>61,_=>45};
  }
  return VanguardPose(id,beast,index,age,last);
 }
 // Apply only after a contact. The first interval holds the leading heel,
 // followed by a low recovery. A blocked edge springs back sooner.
 public static float VanguardCarry(int id,float age,bool metal){
  if(age<=0)return 0;
  float load=id==0?.028f:.017f;
  float pull=metal?.052f:.079f;
  float settle=id==0?.148f:.134f;
  return (metal?-8:id==0?17:21)*Ease((age-load)/(pull-load))*(1-Ease((age-pull)/(settle-pull)));
 }
 void VanguardBody(int id,bool beast,int pose,Vector2 foot,float height,float entry,float back,float alpha,bool handoff,float lean){
  float stride=(handoff?1:Ease(entry/.48f))*(1-Ease(back));

  float tilt=lean+.008f*MathF.Sin((float)clock*2.65f+id*2.31f)*(1-stride);
  float opacity=alpha*(.96f+.04f*stride);
  float ground=BandHome(id).Y;
  float lift=Math.Max(0,ground-foot.Y);
  GroundInk(V(foot.X,ground),pose,height,opacity,beast,lift);
  try{
   canvas.DrawSetTransform(foot,tilt,beast?V(-1,1):Vector2.One);
   Draw(pose,Vector2.Zero,height,opacity,false);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 // Blade points in the local coordinate system of each individual crop.
 // The bright line slides along real steel. Never bridge two atlas poses
 // with a second tip, since the backhand reverses its cutting edge.
 void VanguardEdge(int pose,Vector2 foot,float height,float entry,float age,float back,Color tint,float opacity,float lean){
  (Vector2 hilt,Vector2 tip)=pose switch{
   19=>(V(280,61),V(34,6)),20=>(V(222,18),V(6,56)),
   21=>(V(270,119),V(390,4)),22=>(V(250,108),V(402,187)),
   23=>(V(203,167),V(377,258)),25=>(V(230,94),V(367,4)),
   61=>(V(166,26),V(8,34)),45=>(V(137,178),V(5,264)),
   46=>(V(292,124),V(419,86)),47=>(V(193,218),V(352,284)),
   _=>(Vector2.Zero,Vector2.Zero)
  };
  if(hilt==tip||back>=.2f)return;
  bool guts=pose<27;
  var size=Frames.Regions[pose].Size;
  float scale=height/(guts?370:pose==61?size.Y:352);
  var origin=foot-V(size.X*.5f,size.Y)*scale;
  float q=age<0?Math.Clamp((entry-(guts?.35f:.41f))/.65f,0,1):1-Math.Clamp(age/.111f,0,1);
  float a=opacity*Pulse(q)*(1-back);
  if(a<.01f)return;
  var glint=origin+hilt.Lerp(tip,q)*scale;
  glint=foot+(glint-foot).Rotated(lean);
  var line=(tip-hilt).Normalized().Rotated(lean);
  var cross=line.Orthogonal();
  canvas.DrawLine(glint-line*15,glint+line*13,Alpha(tint,.76f*a),2.7f,true);
  canvas.DrawLine(glint-cross*7,glint+cross*7,Alpha(Colors.White,.88f*a),1.3f,true);
 }
}
