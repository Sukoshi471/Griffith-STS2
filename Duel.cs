namespace WhiteHawk;
public record Duel(int Key,string Name,int[] Poses,float First,float Seconds,float Lift,float Angle,float Sweep,float Pass=0){
 public static readonly Duel[] All=[
  new(0,"鹰击",[0,0,1,1,2,5],.42f,.33f,0,-.09f,3),
  new(3,"出击",[6,7,3,1,1,8],.51f,.39f,16,.24f,18),
  new(11,"裂隙",[8,3,2,2,5],.38f,.29f,4,-1.21f,10),
  new(28,"先登",[3,4,4,1,8,3,5],.54f,.48f,104,.96f,52),
  new(29,"刀背",[5,3,4,4,8,0],.46f,.36f,0,.55f,-38),
  new(30,"白马疾驰",[8,1,1,2,0,6],.44f,.39f,30,.03f,6,175),
  new(31,"鹰爪",[3,0,1,2,1,5],.36f,.34f,8,-.26f,4),
  new(32,"剑风",[8,0,2,4,7,6],.44f,.43f,0,-.37f,70),
  new(35,"穿插",[3,3,1,8,4,5],.39f,.42f,0,-.54f,-20,115),
  new(37,"斥候回报",[6,7,5,3,5],.48f,.32f,0,0,0),
  new(68,"拔剑相向",[6,6,8,2,0,5],.56f,.46f,0,-.85f,48),
  new(89,"不属于任何人的剑",[5,5,0,1,2,8,6],.49f,.45f,12,.68f,-51)
 ];
 public static Duel Find(int key){foreach(var d in All)if(d.Key==key)return d;return null;}
 public float Contact(int i,int count)=> (Seconds*First+i*.115f)/(Seconds+(count-1)*.115f);
 public static float Lion(int i,int count)=>LionRig.Hit(i)/(LionRig.Duration+(count-1)*LionRig.Beat);
}
public sealed partial class Motion {
 static float Contact(Track t,int i,bool ally)=>t.Style!=null?t.Style.Contact(i,t.Hits):
  ally?t.Id==12?Duel.Lion(i,t.Hits):.17f+.72f*(i+.55f)/t.Hits:.56f;
 static float Ease(float v){v=Math.Clamp(v,0,1);return v*v*(3-2*v);}
 void SwordPose(Vector2 p,Duel d){
  float u=U(main),first=d.Contact(0,main.Hits),last=d.Contact(main.Hits-1,main.Hits);
  float v=u<first?u/first:1+(Math.Max(0,u-last)/(1-last));
  float inStep=Ease((v-(d.Key==68?.68f:.21f))/(d.Key==68?.32f:.79f));
  float back=1-Ease((v-1.39f)/.61f);
  var aim=main.HasAim?main.Aim:V(290,-152);
  bool guard=d.Key==37,far=form==1||d.Key==32;
  float dx=guard?-42:far?29:Math.Clamp(aim.X-147,0,1900);
  float pass=far?0:d.Pass*Ease((v-.94f)/.36f);
  float lift=far?0:d.Lift*Pulse((v-.06f)/1.03f);
  int beat=Math.Clamp((int)MathF.Round((u-first)*main.Duration/.115f),0,main.Hits-1);
  float delta=(u-d.Contact(beat,main.Hits))*main.Duration;
  float recoil=main.Hits>1?Pulse(delta/.115f)*37:0;
  var foot=p+V((dx*inStep+pass-recoil)*back, -lift+(far||guard?0:Math.Clamp(aim.Y+166,-150,0)*inStep*back));
  int pose=d.Poses[Math.Min(d.Poses.Length-1,(int)(v*.5f*d.Poses.Length))];
  if(main.Hits>1&&u>=first&&v<1.2f)pose=delta<-.02f?3:beat%2==0?1:2;
  int frame=form==0?pose:form==1?pose switch{1 or 2 or 7=>10,3 or 4 or 8=>11,_=>9}:pose switch{0=>12,1=>13,2 or 4=>14,3 or 5=>15,6 or 8=>16,_=>17};
  if(v>.55f&&v<1.26f&&!far&&!guard)Draw(frame,foot-V(58,-8),310,.18f,false);
  Draw(frame,foot,310);
  var ink=new Color(main.Clip.Ink);
  if(guard){if(u>first)Burst(foot+V(62,-152),ink,(u-first)/(1-first),Clips.Ward);return;}
  if(d.Key==32&&main.Targets.Count>0){
   foreach(var pos in main.Targets)SwordImpact(d,u,pos,ink);
  }else SwordImpact(d,u,aim,ink);
 }
 void SwordImpact(Duel d,float u,Vector2 aim,Color ink){
  for(int i=0;i<main.Hits;i++){
   float t=(u-d.Contact(i,main.Hits))*main.Duration;
   if(t<-.044f||t>.16f)continue;
   var center=aim+V(0,i==0?0:i==1?-28:23);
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
   int frame=-1-idx;
   var batch=LionRig.Meshes[frame];
   float shadow=1-LionRig.Lift(phase)/205;
   canvas.DrawSetTransform(V(center.X,10),0,V(1,.13f));
   canvas.DrawCircle(Vector2.Zero,84*shadow,Alpha(Colors.Black,.4f*shadow));
   canvas.DrawSetTransform(Vector2.Zero);
   // Sample actual blade tips rather than a stationary spinning circle.
   var last=center+LionRig.Keys[frame].Tip;
   for(int j=1;j<=Math.Min(frame,4);j++){
    float past=LionRig.Takeoff+(LionRig.Contact-LionRig.Takeoff)*(frame-j)/LionRig.Samples;
    var tail=LionRig.Center(past,aim)+LionRig.Keys[frame-j].Tip;
    canvas.DrawLine(last,tail,Alpha(new Color("f04422"),(5-j)*.16f),14-j*2,true);
    canvas.DrawLine(last,tail,Alpha(new Color("ffe8c1"),(5-j)*.19f),2,true);
    last=tail;
   }
   canvas.DrawSetTransform(center);
   RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(),batch.Indices,batch.Points,batch.Colors);
   canvas.DrawSetTransform(Vector2.Zero);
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
