namespace WhiteHawk;
public sealed partial class Motion {
 // Track feet in player space. Only the boss atlas used by allied Zodd faces left.
 static float Station(int id)=>id switch{1=>147,3=>285,8=>196,2 or 10=>142,7=>190,_=>162};
 void AllyPose(int frame,Vector2 foot,float height,float a){
  bool mirror=frame is >=63 and <=68;
  Draw(frame,foot,height,a,true,mirror);
 }
 void DrawReveals(){
  if(!revealing)return;

  foreach(var t in reveals){
   if(t.Clip==null)continue;
   float u=U(t),a=Math.Clamp(Math.Min(u*10,(1-u)*9),0,1);
   var human=Clips.Allies[t.Id];var c=t.Clip;
   var foot=V(Station(t.Id)+t.Lane*195,8);
   var ink=new Color(c.Ink);
   float change=Ease((u-.34f)/.18f);
   if(change<1)AllyPose(human.Keys[0],foot,human.Height,a*(1-change));
   if(change>0){
    int frame=t.Id==7?66:c.At(Math.Clamp((u-.45f)*1.5f,0,1));
    AllyPose(frame,foot,c.Height*(.86f+.14f*Ease((u-.34f)/.28f)),a*change);
   }
   float flash=Pulse((u-.22f)/.46f);
   if(flash<=0)continue;
   var mid=foot-V(0,143);
   canvas.DrawCircle(mid,115*flash,Alpha(new Color("250f1e"),.51f*flash));
   for(int j=0;j<13;j++){
    var v=Vector2.Right.Rotated(j*2.4f);
    canvas.DrawLine(mid+v*(9+u*72),mid+v*(95+u*112),Alpha(ink,flash*.78f),2+j%3,true);
   }
   canvas.DrawArc(mid,159*flash,-u*7,4.7f-u*7,44,Alpha(ink,flash),4,true);
  }
 }
 void Missile(Vector2 start,Vector2 aim,float u,bool arrow,Color ink,float a){
  const float release=.405f,contact=.69f;
  if(u<release)return;
  if(u<contact){
   float t=(u-release)/(contact-release);
   var dir=(aim-start).Normalized();var n=dir.Orthogonal();
   var tip=start.Lerp(aim,t);
   float len=arrow?86:46;
   var tail=tip-dir*len;
   canvas.DrawLine(tail-dir*96,tip,Alpha(ink,.4f*a),5,true);
   canvas.DrawLine(tail-dir*54,tip,Alpha(Colors.White,.85f*a),2,true);
   canvas.DrawLine(tail,tip,Alpha(new Color("472d21"),a),5,true);
   var basePt=tip-dir*(arrow?19:33);
   canvas.DrawColoredPolygon([tip,basePt+n*6,basePt-dir*5,basePt-n*6],Alpha(Colors.White,a));
   canvas.DrawLine(tip,basePt-n*5,Alpha(ink,a),3,true);
   if(arrow)canvas.DrawColoredPolygon([tail,tail-dir*17+n*6,tail-dir*13,tail-dir*17-n*6],Alpha(ink,a));
  }else{
   float v=(u-contact)/(1-contact);
   Burst(aim,ink,v,Clips.Strike);
   canvas.DrawArc(aim,10+49*v,0,Mathf.Tau,22,Alpha(Colors.White,1-v),3,true);
  }
 }
 void Support(Track tr,float lane,float y){
  var c=tr.Clip;float u=U(tr);
  if(u<0)return;
  int id=tr.Id;
  var aim=tr.HasAim?tr.Aim:V(475,-147);
  var ink=new Color(c.Ink);
  float x=Station(id)+lane;
  float a=Math.Clamp(Math.Min(u*11,(1-u)*8),0,1);
  var p=V(x-44*(1-Ease(u/.23f)),y);
  if(id==3){
   int idx=c.At(u);
   var guard=p+V(GuardShift(idx)-100,0);
   Draw(idx,guard,c.Height*Frames.Regions[idx].Size.Y/502f,a);
   if(u>=.5f)GuardFlash(guard+V(95,-177),ink,(u-.5f)*2);
   return;
  }
  if(id is 2 or 10){
   bool bow=id==10,beast=c==Clips.Ascended[3];
   int idx=id==2?u<.14f?30:u<.405f?31:32:c.At(u);
   Draw(idx,p,c.Height,a);
   var start=p+V(bow?(beast?161:87):138,-c.Height*(bow?.74f:.83f));
   Missile(start,aim,u,bow,ink,a);return;
  }
  if(id is 4 or 9 or 11){
   float step=Ease((u-.19f)/.36f)*(1-Ease((u-.71f)/.29f));
   int idx=c.At(u);
   bool spear=id==9;
   if(spear&&u>=.41f&&u<.81f)idx=c==Clips.Ascended[2]?131:53;
   float reach=spear?Frames.Regions[idx].Size.X*c.Height/Frames.Regions[idx].Size.Y*.48f:id==4?83:115;
   float level=spear?(idx==53?.76f:.69f):id==4?.98f:.66f;
   float thrust=Ease((u-.41f)/.13f)*(1-Ease((u-.65f)/.2f));

   p.X=Mathf.Lerp(p.X,aim.X-reach,step);
   p.Y=Mathf.Lerp(y,Math.Clamp(aim.Y+level*c.Height,-18,18),thrust);
   if(id==11)p.Y-=34*Pulse(u);
   if(spear&&thrust>.05f){
    float tilt=Math.Clamp((aim.Y-p.Y+level*c.Height)/reach,-.7f,.7f)*thrust;
    var pivot=p-V(0,level*c.Height);
    canvas.DrawSetTransform(pivot-pivot.Rotated(tilt),tilt);
    Draw(idx,p,c.Height,a,false);canvas.DrawSetTransform(Vector2.Zero);
   }else
   Draw(idx,p,c.Height,a);
   if(u>=.55f)Burst(aim,ink,(u-.55f)/.45f,id==11?Clips.Void:spear?Clips.Thrust:Clips.Cut);
   return;
  }
  Draw(c.At(u),p,c.Height,a);
  if(id is 1 or 8){
   if(u>=.42f)GuardFlash(p+V(86,-c.Height*.56f),ink,(u-.42f)/.58f);
  }else if(u>.4f)Burst(p+(id==5?V(62,-49):V(96,-183)),ink,(u-.4f)/.6f,c.Fx);
 }
 void GuardFlash(Vector2 hit,Color ink,float t){
  float a=(1-t)*(1-t);
  canvas.DrawArc(hit-V(59,0),76+24*t,-1.18f,1.18f,26,Alpha(ink,a),6,true);
  for(int k=0;k<9;k++){
   var ray=Vector2.Right.Rotated((k-4)*.33f);
   canvas.DrawLine(hit+ray*(16+61*t),hit+ray*(41+87*t),Alpha(Colors.White,a),2,true);
  }
 }
}
