namespace WhiteHawk;
public sealed partial class Motion {
 // Only BeforeDamage moves beat forward. The follow-through is interrupted by
 // the next swing, so neither attack speed nor an odd bonus hit needs a loop.
 void HeavyInk(int key,Vector2 aim,float u,int beat,float after){
  float lead=Math.Clamp(u/.4f,0,1);
  float tail=Math.Clamp(after/.30f,0,1);
  float a=Ease(lead*5)*(1-Ease((tail-.63f)/.37f));
  if(key==14)BorrowedSteel(aim,lead,after,a);
  if(key==58)HundredCuts(aim,lead,after,beat,a);
 }
 public static int HundredPose(float lead,float age,int beat,bool armored){
  if(beat<0)return armored
   ?lead switch{<.31f=>108,<.55f=>109,<.91f=>110,_=>111}
   :lead switch{<.31f=>18,<.55f=>19,<.91f=>20,_=>21};
  if(armored)return BerserkPose(beat,age,false);
  bool up=(beat&1)!=0;
  return age switch{<.036f=>up?25:22,<.078f=>up?21:23,<.126f=>up?20:24,_=>26};
 }
 void HundredCuts(Vector2 aim,float lead,float age,int beat,float a){
  bool rising=beat>=0&&(beat&1)!=0;
  float sign=rising?-1:1;
  int pose=HundredPose(lead,age,beat,fieldArmor);
  if(beat<0&&lead<.55f&&heavyFrom>0)pose=GripPose(58,fieldArmor,false,true,Math.Max(heavyFrom,lead*1.05f));
  var home=GripHome(0,heavyFrom);
  float back=Ease((age-.176f)/.124f);
  var root=HundredFoot(home,aim,heavyFrom,lead,age)+(GripHome(0,0)-home)*back;
  root.X+=sign*21*Pulse(age/.108f)*(1-back);
  float height=HundredHeight(heavyFrom,lead,age);
  var rust=new Color("b42c25");
  if(lead<1&&!GutsChasing){
   SwordWeight(root,height,Pulse((lead-.38f)/.62f),fieldArmor?ArmorCinder:ArmorSteel);
   for(int i=0;i<5;i++){
    var p=root-V(58+i*7,49+i*29);
    var end=p-V(110+18*i,-24+7*i);
    canvas.DrawColoredPolygon([p+V(0,5),end,p-V(0,3)],Alpha(i==2?Colors.White:rust,a*.82f));
   }
  }
  if(!GutsChasing){
   float bodyAlpha=BorrowVisibility(0,heavyFrom,lead,back);
   if(age>=0&&age<.038f)Draw(pose,root-V(41,0),height,.21f*bodyAlpha,false);
   Draw(back>.5f?fieldArmor?108:18:pose,root,height,bodyAlpha);
  }
  if(beat<0)return;
  float t=age/.17f;
  if(t>=1)return;
  var steel=heavyPlate?new Color("99e8ff"):new Color("ffc47e");
  // Keep a fine cut from the previous stroke for a single crossed impact.
  if(beat>0){
   var line=V(81,-sign*117);
   canvas.DrawLine(aim-line,aim+line,Alpha(steel,.8f*(1-Ease(t*2))),2,true);
  }
  float swing=Ease(t/.56f);
  var axis=V(.49f,sign*.872f);
  var normal=V(.872f,-sign*.49f);
  float opacity=a*(1-Ease(t));
  var strip=new Vector2[30];
  for(int layer=0;layer<4;layer++){
   float width=(layer switch{0=>27,1=>21,2=>7,_=>1.8f})*(1-.76f*t);
   var tint=layer switch{0=>new Color("23151d"),1=>rust,2=>Colors.White,_=>steel};
   for(int j=0;j<15;j++){
    float q=j/14f;
    float v=Mathf.Lerp(-1+1.52f*Ease(t),.36f+.69f*swing,q);
    var p=aim+axis*(v*212)-normal*(109*v*v+(layer==3?42:0));
    var edge=normal*(width*(.025f+Pulse(q)));
    strip[j]=p+edge;strip[29-j]=p-edge;
   }
   canvas.DrawColoredPolygon(strip,Alpha(tint,opacity));
  }
  SteelFragments(aim,axis,t,steel,beat,a);
 }
 // Extract the blade from Zodd's extended pose. The guard is its pivot.
 void CastBlade(Vector2 pivot,float angle,float size,float a){
  canvas.DrawSetTransform(pivot,angle,V(size,size));
  var region=Frames.Regions[46];
  canvas.DrawTextureRectRegion(Sheet(5),new Rect2(0,-44,132,66),
   new Rect2(region.Position+V(292,80),V(132,66)),Alpha(Colors.White,a));
  canvas.DrawLine(V(-49,0),V(-1,0),Alpha(new Color("352125"),a),11,true);
  for(int i=0;i<7;i++)
   canvas.DrawLine(V(-47+i*6,-4),V(-44+i*6,4),Alpha(new Color("c19760"),a),2,true);
  canvas.DrawCircle(V(-51,0),7,Alpha(new Color("95714c"),a));
  canvas.DrawArc(V(-51,0),6,2.7f,5.7f,9,Alpha(Colors.White,a),1.4f,true);
  canvas.DrawSetTransform(Vector2.Zero);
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
 void BorrowedSteel(Vector2 aim,float lead,float age,float a){
  float flight=Math.Clamp((lead-.31f)/.69f,0,1);
  float fall=Ease(age/.067f);
  var gold=new Color("ffbf63");
  if(!ZoddChasing)BorrowThrower(aim,lead,age);
  if(lead>.44f&&!GutsChasing)BorrowRunner(aim,lead,age);
  if(lead<.31f)return;
  var ground=V(aim.X-24,12);
  var start=BorrowRelease(aim)+V(80,-213);
  var end=ground+V(99,-184);
  var contact=aim+V(53,-88);
  var pivot=start.Lerp(contact,flight)-V(0,126*Pulse(flight));
  pivot=pivot.Lerp(end,fall);
  float angle=Mathf.Lerp(0,2.33f,flight)+.068f*MathF.Sin(108*age)*fall*(1-Ease(age/.18f));
  if(flight<1){
   var axis=Vector2.Right.Rotated(angle);
   var p=pivot+axis*112;
   canvas.DrawColoredPolygon([p+axis.Orthogonal()*9,p-V(148,97*(flight-.55f)),p-axis.Orthogonal()*7],
    Alpha(gold,a*.79f));
  }
  CastBlade(pivot,angle,1+flight*.59f,a);
  if(age<0)return;
  float t=Math.Clamp(age/.19f,0,1);
  SteelFragments(aim,V(-.42f,.91f),t,heavyPlate?new Color("bcf7ff"):gold,14,a);
  if(age<.042f)return;
  float shock=Math.Clamp((age-.042f)/.245f,0,1);
  for(int i=-1;i<=1;i+=2){
   var p=ground+V(i*169*Ease(shock),0);
   canvas.DrawColoredPolygon([ground,p-V(i*71,10+24*Pulse(shock)),p],Alpha(gold,a*(1-shock)));
   for(int j=0;j<6;j++){
    var rock=ground+V(i*(32+j*27)*shock,-(26+j%3*28)*Pulse(shock));
    var d=Vector2.Right.Rotated(i*shock*7+j)*(4+j);
    canvas.DrawColoredPolygon([rock+d,rock-d,rock+d.Orthogonal()*1.22f],Alpha(new Color("533730"),a));
    canvas.DrawLine(rock+d,rock+d.Orthogonal()*1.22f,Alpha(gold,a),2,true);
   }
  }
 }
 void SteelFragments(Vector2 hit,Vector2 axis,float t,Color tint,int seed,float a){
  if(t<0||t>=1)return;
  float alpha=a*(1-t);
  for(int j=0;j<13;j++){
   var ray=axis.Rotated(j*2.4f+.31f*seed);
   var tip=hit+ray*(17+(80+23*(j%4))*t)+V(0,65*t*t);
   var tail=tip-ray*((17+8*(j%5))*(1-t));
   canvas.DrawColoredPolygon([tip,tail,tail+ray.Orthogonal()*(2+j%4)],
    Alpha(j%3==0?Colors.White:tint,alpha));
  }
 }
}
