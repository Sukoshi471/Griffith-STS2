namespace WhiteHawk;
public sealed partial class Motion {
 // Only an actual result moves the painted contact forward.
 // The next swing may take over a previous follow-through.
 void HeavyInk(int key,Vector2 aim,float u,int beat,float after){
  float lead=Math.Clamp(u/.4f,0,1);
  if(key==14)BorrowedSteel(aim,lead,after);
  if(key==58)HundredCuts(aim,lead,after,beat);
 }
 public static int HundredPose(float lead,float age,int beat,bool armored){
  if(beat<0)return armored
   ?lead switch{<.31f=>108,<.55f=>109,<.91f=>110,_=>111}
   :lead switch{<.31f=>18,<.55f=>19,<.91f=>20,_=>21};
  if(armored)return BerserkPose(beat,age,false);
  bool up=(beat&1)!=0;
  return age switch{<.036f=>up?25:22,<.078f=>up?21:23,<.126f=>up?20:24,_=>26};
 }
 static Vector2 HundredFist=>V(656-625.5f,616-787)*(550f/370);
 static Vector2 HundredFang=>V(820-656,630-616)*(550f/370);
 static float HundredTurn(float y){
  float dy=y-HundredFist.Y-Math.Clamp(y+317,-110,0);
  return MathF.Asin(Math.Clamp(dy/HundredFang.Length(),-.999f,.999f))-HundredFang.Angle();
 }
 public static Vector2 HundredAnchor(Vector2 aim,int beat,bool armored)=>armored?
  aim-HundredFist-HundredFang.Rotated(HundredTurn(aim.Y)):GutsPlant(aim,beat);
 public static Vector2 HundredEdge(Vector2 aim,int beat,bool armored){
  var foot=HundredAnchor(aim,beat,armored);
  return armored?foot+HundredFist+HundredFang.Rotated(HundredTurn(aim.Y)):
   foot+GutsContactEdge(aim.Y,beat,GreatFraction(aim.Y));
 }
 // Only a confirmed impact whose entire value was absorbed kicks
 // back. A break with damage must still complete its cutting motion.
 public static float HeavyBounce(float age,int blocked,int loss)=>
  blocked>0&&loss==0?Ease((age-.027f)/.096f):0;
 float HeavyBounce(float age)=>heavyHit==null?0:HeavyBounce(age,heavyHit.blocked,heavyHit.lost);
 void HundredArmor(Vector2 foot,float y,float recoil=0){
  var source=Sheet(12);
  const float scale=550f/370;
  void Part(int x,int y0,int right,int bottom,Vector2 pivot){
   var r=new Rect2(x,y0,right-x,bottom-y0);
   canvas.DrawTextureRectRegion(source,new Rect2((r.Position-pivot)*scale,r.Size*scale),r,Colors.White);
  }
  var basePoint=V(625.5f,787);
  GroundInk(V(foot.X,0),112,550,1,false,Math.Max(0,-foot.Y));
  try{
   canvas.DrawSetTransform(foot,0);
   Part(416,510,835,581,basePoint);
   Part(416,581,667,641,basePoint);
   Part(416,641,835,787,basePoint);
   Noel.Draw(canvas,112,new Rect2((V(416,510)-basePoint)*scale,V(419,277)*scale));
   canvas.DrawSetTransform(foot+HundredFist,HundredTurn(y)-recoil*.238f);
   Part(656,581,835,641,V(656,616));
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 void HundredCuts(Vector2 aim,float lead,float age,int beat){
  bool rising=beat>=0&&(beat&1)!=0;
  var home=GripHome(0,heavyFrom);
  float back=Ease((age-.176f)/.124f);
  int index=Math.Max(0,beat);
  var planted=HundredAnchor(aim,index,fieldArmor);
  var root=HundredFoot(home,aim,heavyFrom,lead,age)+(GripHome(0,0)-home)*back;
  root+=(planted-GutsPlant(aim,0))*GutsAdvance(lead)*(1-back);
  float height=fieldArmor?FieldHeight(12):HundredHeight(heavyFrom,lead,age);
  float recoil=HeavyBounce(age);
  bool touch=beat>=0&&(age<.046f||recoil>0&&age<.215f);
  var brace=planted.Lerp(home,back)+V(-61*recoil*(1-back),0);
  if(recoil>0&&age>=.215f)root=brace;
  if(!GutsChasing){
   if(touch&&fieldArmor)HundredArmor(brace,aim.Y,recoil);
   else if(touch&&GutsContactPose(aim.Y)==22)GutsGrip(brace,GreatPitch(aim.Y,index),GreatTurn(aim.Y,index)-.236f*recoil);
   else if(touch)VanguardBody(0,false,21,brace,339,1,0,1,false,GreatPitch(aim.Y,index));
   else{
    int pose=HundredPose(lead,age,beat,fieldArmor);
    if(beat<0&&lead<.55f&&heavyFrom>0)pose=GripPose(58,fieldArmor,false,true,Math.Max(heavyFrom,lead*1.05f));
    if(lead<1)SwordWeight(root,height,Pulse((lead-.38f)/.62f),fieldArmor?ArmorCinder:ArmorSteel);
    float alpha=BorrowVisibility(0,heavyFrom,lead,back);
    if(age>=0)root.Y=Mathf.Lerp(root.Y,0,Ease((age-.05f)/.083f)*(1-back));
    Draw((back>.5f||recoil>0)?WaitingPose(0,false,fieldArmor):pose,root,height,alpha);
   }
  }
  if(beat<0)return;
  var hand=planted+(fieldArmor?HundredFist:GutsContactEdge(aim.Y,index,0));
  HeavyContactInk(aim,hand,HundredEdge(aim,index,fieldArmor),age,rising,!GutsChasing);
 }
 void HeavyContactInk(Vector2 aim,Vector2 hand,Vector2 edge,float age,bool rising,bool present){
  if(heavyHit is not {Visible:true}||age<0)return;
  var axis=(edge-hand).Normalized();
  var stroke=V(-axis.Y,axis.X)*(rising?-1:1);
  FoilReceipt(aim,axis,stroke,heavyHit,age);
  if(!clawBare&&present&&age<.045f){
   float weight=1-Ease(age/.045f);
   var shade=heavyHit.Metal?foilSky:gilt;
   ClawBrush(hand.Lerp(edge,.17f),edge,15*weight,Alpha(midnight,.71f*weight));
   ClawBrush(hand.Lerp(edge,.39f),edge,6*weight,Alpha(shade,.87f*weight));
  }
  HeavyPainted(present?edge:aim);
 }
 // Extract the blade from Zodd's extended pose. The guard is its pivot.
 void CastBlade(Vector2 pivot,float angle,float size,float a,bool airborne){
  canvas.DrawSetTransform(pivot,angle,V(size,size));
  try{
   var region=Frames.Regions[46];
   canvas.DrawTextureRectRegion(Sheet(5),new Rect2(0,-44,132,66),
    new Rect2(region.Position+V(292,80),V(132,66)),Alpha(Colors.White,a));
   if(!airborne)return;
   canvas.DrawLine(V(-49,0),V(-1,0),Alpha(new Color("352125"),a),11,true);
   for(int i=0;i<7;i++)
    canvas.DrawLine(V(-47+i*6,-4),V(-44+i*6,4),Alpha(new Color("c19760"),a),2,true);
   canvas.DrawCircle(V(-51,0),7,Alpha(new Color("95714c"),a));
   canvas.DrawArc(V(-51,0),6,2.7f,5.7f,9,Alpha(Colors.White,a),1.4f,true);
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 // Frame 18 has a full sword. Clip along the gap between cloak and blade,
 // preserving the hilt, a short broken stub, and the entire trailing leg.
 void BrokenSwordRun(Vector2 foot,float height,float a){
  var rect=Frames.Regions[18];
  float scale=height/370;
  var top=foot-V(187,276)*scale;
  void Part(float x,float y,float w,float h){
   var offset=V(x,y);
   canvas.DrawTextureRectRegion(Sheet(2),new Rect2(top+offset*scale,V(w,h)*scale),
    new Rect2(rect.Position+offset,V(w,h)),Alpha(Colors.White,a));
  }
  Part(0,0,374,165);
  Noel.Draw(canvas,18,new Rect2(top,rect.Size*scale),a);
  Part(0,165,102,13);
  Part(0,178,94,6);
  Part(0,184,62,7);
  Part(128,165,246,17);
  Part(126,182,248,17);
  Part(126,199,248,11);
  Part(112,210,262,66);
  Part(92,224,20,52);
  canvas.DrawLine(top+V(128,168)*scale,top+V(126,195)*scale,Alpha(new Color("ffdda4"),a),2*scale,true);
 }
 void BorrowedSteel(Vector2 aim,float lead,float age){
  bool cast=!ZoddChasing;
  if(cast)BorrowThrower(aim,lead,age);
  if(lead<.16f)return;
  float flight=BorrowArc(lead);
  bool caught=lead>=BorrowCatch;
  float back=BorrowBack(0,age);
  var foot=BorrowFoot(0,GripHome(0,0),aim,0,lead,age);
  float alpha=BorrowVisibility(0,0,Ease((lead-BorrowRun)/.29f),back);
  bool raised=lead<BorrowSwing;
  bool moving=!GutsChasing&&lead>=BorrowRun;
  float angle=BorrowSwingAngle(aim.Y,lead,age);
  float recoil=HeavyBounce(age);
  if(recoil>0){
   angle=BorrowPitch(aim.Y)-.315f*recoil;
   foot.X-=65*recoil*(1-back);
  }
  var guard=BorrowGuard(foot,lead,angle);
  var axis=Vector2.Right.Rotated(angle);
  if(moving&&alpha>.001f){
   if(caught&&back<=.78f){
    // The plate sits 13 pixels ahead of the palm. Hide just two more
    // pixels of leather inside it, behind the painted knuckles.
    var heel=guard-axis*15;
    var lip=guard+axis*3;
    var ridge=axis.Orthogonal()*2;
    canvas.DrawLine(heel,lip,Alpha(new Color("3e2820"),alpha),9,true);
    canvas.DrawLine(heel+ridge,lip+ridge,Alpha(new Color("bd9061"),alpha),2,true);
   }
   if(back>.78f)Draw(WaitingPose(0,false,fieldArmor),foot,fieldArmor?FieldHeight(12):339,alpha);
   else if(lead<.56f){
    GroundInk(V(foot.X,0),18,339,alpha,false,Math.Max(0,-foot.Y));
    BrokenSwordRun(foot,339,alpha);
   }else BorrowGripDrawing(foot,raised,alpha);
  }
  if(!caught){
   if(!cast||GutsChasing)return;
   var launch=BorrowRelease(aim)+V(80,-213);
   var hand=BorrowGuard(BorrowPlant(aim),BorrowCatch,-.84f);
   var grip=BorrowFlight(launch,hand,flight);
   float pitch=-.84f*Ease(flight);
   float scale=Mathf.Lerp(1,BorrowScale,Ease(flight));
   if(flight>.035f&&flight<.97f&&!clawBare){
    var old=BorrowFlight(launch,hand,Math.Max(0,flight-.095f));
    var blade=V(83,8).Rotated(pitch)*scale;
    ClawBrush(old+blade,grip+blade,10*Pulse(flight),Alpha(gilt,.68f));
   }
   CastBlade(grip,pitch,scale,1,flight>.025f);
   return;
  }
  if(back>.78f)return;
  var point=guard+(BorrowPressure*BorrowScale).Rotated(angle);
  if(moving){
   CastBlade(guard,angle,BorrowScale,alpha,false);
   if(!clawBare&&raised){
    float catchLight=1-Ease((lead-BorrowCatch)/.131f);
    ClawBrush(guard-axis*9,guard+axis*32,8*catchLight,Alpha(gilt,catchLight));
   }
  }
  if(age<0)return;
  HeavyContactInk(aim,guard,point,age,false,moving);
 }
}
