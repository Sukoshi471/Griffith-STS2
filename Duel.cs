namespace WhiteHawk;
public record Duel(int Key,string SourceName,int[] Poses,float First,float Seconds,float Lift,float Angle,float Sweep,float Pass=0){
 public string Name=>HawkText.T(SourceName);
 public static readonly Duel[] All=[
  new(0,"鹰击",[0,0,1,1,2,5],.42f,.33f,0,-.09f,3),
  new(3,"出击",[6,7,3,1,1,8],.51f,.39f,16,.24f,18),
  new(11,"剑下空隙",[8,3,2,2,5],.38f,.29f,4,-1.21f,10),
  new(28,"胜负已分",[3,4,4,1,8,3,5],.54f,.48f,104,.96f,52),
  new(29,"拨开重剑",[5,3,4,4,8,0],.46f,.36f,0,.55f,-38),
  new(30,"白马过境",[8,1,1,2,0,6],.44f,.39f,30,.03f,6,175),
  new(31,"鹰爪",[3,0,1,2,1,5],.36f,.34f,8,-.26f,4),
  new(32,"剑风",[8,0,2,4,7,6],.44f,.43f,0,-.37f,70),
  new(35,"穿插",[3,3,1,8,4,5],.39f,.42f,0,-.54f,-20,115),
  new(37,"预判一剑",[6,7,5,3,5],.48f,.32f,0,0,0),
  new(68,"拔剑相向",[6,6,8,2,0,5],.56f,.46f,0,-.85f,48),
  new(89,"独面使徒",[5,5,0,1,2,8,6],.49f,.45f,12,.68f,-51)
 ];
 public static Duel Find(int key){foreach(var d in All)if(d.Key==key)return d;return null;}
 public float Contact(int i,int count)=> (Seconds*First+i*.115f)/(Seconds+(count-1)*.115f);
 // A complete recovery between contacts, independent of the nearest pose index.
 public static float Recovery(float secondsSinceFirst,int hits){
  if(hits<2||secondsSinceFirst<=0||secondsSinceFirst>=(hits-1)*.115f)return 0;
  float phase=secondsSinceFirst/.115f;
  float delta=(phase-MathF.Floor(phase))*.115f;
  float wave=MathF.Sin(Mathf.Pi*Math.Clamp((delta-.034f)/.081f,0,1));
  return 37*wave*wave;
 }
 public static float Lion(int i,int count)=>LionRig.Hit(i)/(LionRig.Duration+(count-1)*LionRig.Beat);
}
public sealed partial class Motion {
 public static float AttackContact(int i,int hits)=>hits<=1?.56f:.36f+.44f*i/(hits-1);
 static float Contact(Track t,int i,bool ally)=>t.Clip==Clips.Allies[2]?.69f:t.Clip==Clips.Allies[3]?.5f:t.Style!=null?t.Style.Contact(i,t.Hits):
  ally?t.Id==12?Duel.Lion(i,t.Hits):.17f+.72f*(i+.55f)/t.Hits:AttackContact(i,t.Hits);
 static float Ease(float v){v=Math.Clamp(v,0,1);return v*v*(3-2*v);}
 // The point is measured on the opaque blade, before the atlas gutter and edge glow.
 public static Vector2 SwordAnchor(int form)=>(form==2?V(861-639,513-758):V(858-635.5f,182-372))*(310f/355);
 static float HitLevel(int i)=>i==0?0:i==1?-28:23;
 public static Vector2 SwordTarget(int form,Vector2 aim,int i){
  float y=aim.Y+HitLevel(i);
  // A grounded lunge at a short enemy strikes higher on its silhouette.
  return V(aim.X,Math.Min(y,SwordAnchor(form).Y+10));
 }
 public static Vector2 SwordStep(Duel d,int form,float u,int hits,Vector2 aim,out int frame,out float v){
  float first=d.Contact(0,hits),last=d.Contact(hits-1,hits);
  float duration=d.Seconds+(hits-1)*.115f;
  float since=(u-first)*duration,after=(u-last)*duration;
  v=u<first?u/first:1+(Math.Max(0,u-last)/(1-last));
  int pose=d.Poses[Math.Min(d.Poses.Length-1,(int)(v*.5f*d.Poses.Length))];
  bool guard=d.Key==37,far=form==1||d.Key==32;
  float begin=d.Key switch{68=>.61f,30=>.04f,35=>.11f,29=>.36f,3=>.28f,_=>.19f};
  float step=Ease((v-begin)/(1-begin));
  float back=1-Ease((v-1.39f)/.61f);
  Vector2 foot;
  if(guard||far)foot=V((guard?-42:29)*step*back,0);
  else{
   int beat=Math.Clamp((int)MathF.Floor(Math.Max(0,since)/.115f),0,hits-1);
   float local=since-beat*.115f;
   var contact=SwordTarget(form,aim,beat);
   if(beat+1<hits)contact=contact.Lerp(SwordTarget(form,aim,beat+1),Ease((local-.034f)/.081f));
   var landing=contact-SwordAnchor(form);
   float through=d.Pass*Ease((after-.034f)/.067f);
   float pull=0;
   if(beat+1<hits&&local>.034f){
    float f=(local-.034f)/.081f;
    pull=Duel.Recovery(since,hits);
    if(f<.80f)pose=d.Key==89?4:3;
   }
   float lift=d.Lift*Pulse((v-.06f)/.94f);
   foot=(landing*step+V(through-pull,-lift))*back;
   if(since>=-.012f&&after<=.034f&&(local<=.034f||local>=.099f))pose=1;
  }
  frame=form==0?pose:form==1?pose switch{1 or 2 or 7=>10,3 or 4 or 8=>11,_=>9}:pose switch{0=>12,1=>13,2 or 4=>14,3 or 5=>15,6 or 8=>16,_=>17};
  return foot;
 }
 void SwordPose(Vector2 p,Duel d){
  float u=U(main),first=d.Contact(0,main.Hits);
  if(DanceEntry(p,u,first,d.Key))return;
  var aim=main.HasAim?main.Aim:V(290,-152);
  if(d.Key!=31){
   if(form==1){DarkSword(d,p,aim,u);return;}
   if(form==2){DawnSword(d,p,aim,u);return;}
  }
  bool guard=d.Key==37,far=form==1||d.Key==32;
  var foot=p+SwordStep(d,form,u,main.Hits,aim,out int frame,out float v);
  if(bladeExit!=default&&u<first&&!guard&&!far)foot=bladeExit.Lerp(foot,FoilTransfer(u,first));
  if(Silver&&TalonLoaded&&d.Key!=31){InkBlade(d,foot,u,aim);return;}
  else{
  if(v>.55f&&v<1.26f&&!far&&!guard)Draw(frame,foot-V(58,-8),310,.18f,false);
  Draw(frame,foot,310);
  }
  var ink=new Color(main.Clip.Ink);
  if(guard){if(u>first)Burst(foot+V(62,-152),ink,(u-first)/(1-first),Clips.Ward);return;}
  if(d.Key==32&&main.Targets.Count>0){
   foreach(var pos in main.Targets)SwordImpact(d,u,pos,ink);
  }else SwordImpact(d,u,aim,ink);
 }
 void SwordImpact(Duel d,float u,Vector2 aim,Color ink){
  for(int i=0;i<main.Hits;i++){
   if(steelSync&&i>=steelNext||SteelBound&&SteelSingle(i)==null)continue;
   float t=SteelAge(i,(u-d.Contact(i,main.Hits))*main.Duration);
   if(t<-.044f||t>.16f)continue;
   var center=form==1||d.Key==32?aim+V(0,HitLevel(i)):SwordTarget(form,SteelPoint(i,aim),i);
   if(d.Key==89&&Silver&&TalonLoaded){
    var mark=SteelPoint(i,aim);
    int pose=ClawPose(mark.Y,i);
    var step=ClawFoot(mark,i);
    center=step+RapierTip(pose);
    if(t>=0)FoilBind(step+RapierRoot(pose),center,i,SteelPlate(i),t);
   }
   float angle=d.Angle*(i%2==0?1:-1)+(i==2?-.75f:0);
   float opacity=1-Ease(t/.16f);
   var axis=Vector2.Right.Rotated(angle);
   float length=d.Key==32?230:125;
   var prev=center-axis*length;
   for(int j=1;j<=16;j++){
    float s=j/8f-1;
    var point=center+axis*(length*s)+axis.Orthogonal()*(d.Sweep*s*s);
    if(s<Math.Clamp(1+t/.022f,-1,1)){
     canvas.DrawLine(prev,point,Alpha(ink,.48f*opacity),13*(1-.75f*s*s),true);
     canvas.DrawLine(prev,point,Alpha(Colors.White,opacity),3.5f,true);
    }
    prev=point;
   }
   if(t>=0)Burst(center,ink,t/.16f,form==1?Clips.Void:Clips.Strike);
  }
 }
 void Lion(){
  float elapsed=U(chase)*chase.Duration;
  var aim=chase.HasAim?chase.Aim:V(370,-140);
  float phase=LionRig.Phase(elapsed);
  var center=LionRig.Anchor(elapsed,chase.Hits,aim);
  int idx=LionRig.Frame(elapsed,chase.Hits);
  float a=Math.Clamp(Math.Min(elapsed*19,(chase.Duration-elapsed)*9),0,1);
  if(idx>=0)Draw(idx,center,323,a);
  else{
   // Full ink poses, anchored around the hips rather than the atlas cell centre.
   int key=Math.Min(5,(int)(phase*6));
   Vector2 hip=key switch{0=>V(306,199),1=>V(273,244),2=>V(310,218),3=>V(254,242),4=>V(300,218),_=>V(232,235)};
   float scale=key switch{0=>.74f,1=>.78f,2=>.72f,3=>.72f,4=>.68f,_=>.71f};
   canvas.DrawSetTransform(V(center.X,10),0,V(1,.13f));
   canvas.DrawCircle(Vector2.Zero,84*(1-LionRig.Lift(phase)/205),Alpha(Colors.Black,.38f*a));
   canvas.DrawSetTransform(Vector2.Zero);
   canvas.DrawTextureRectRegion(Sheet(20),new Rect2(center-hip*scale,V(512,512)*scale),
    new Rect2(key%3*512,key/3*512,512,512),Alpha(Colors.White,a));
    Noel.Draw(canvas,Noel.Leap+key,new Rect2(center-hip*scale,V(512,512)*scale),a);
  }
  for(int i=0;i<chase.Hits;i++){
   float t=(elapsed-LionRig.Hit(i))/.18f;
   if(t<-.3f||t>=1)continue;
   float alpha=1-Ease(t);
   var pivot=aim-V(116,0);
   float end=t<0?-2.18f*(1-Ease((t+.3f)/.3f)):1.12f*Ease(t/.31f);
   canvas.DrawArc(pivot,116,end-1.68f,end,28,Alpha(new Color("fc3919"),.75f*alpha),18,true);
   canvas.DrawArc(pivot,116,end-1.45f,end,28,Alpha(Colors.White,alpha),5,true);
   if(t>=0)Burst(aim,new Color("ff6536"),t,Clips.Strike);
  }
 }
}


