namespace WhiteHawk;
public sealed partial class Motion {
 // The command owns hit timing. Never play a predicted end beat, even if an
 // earlier blow killed the enemy. Intermediate pulses fit a .06s cadence.
 public static float DescentImpact(int key,int beat,int count,float age){
  if(beat<0||beat>=count||age<0||age>=.43f)return 0;
  float span=key switch{19=>.237f,83 when beat<count-1=>.094f,83=>.304f,_=>.326f};
  return 1-Ease(age/span);
 }
 public static Vector2 DescentPoint(int key,Vector2 aim,int beat,float wind,float age){
  if(beat>=0&&age>=0)return aim;
  float w=Math.Clamp(wind,0,1);
  return key switch{
   19=>aim-V(0,49+158*(1-w*w)),
   83=>aim+V(0,67+78*(1-Ease(w))),
   _=>aim-V(0,68+292*(1-w*w*w))
  };
 }
 void DescentInk(int key,Vector2 aim,List<Vector2> targets,int beat,int count,float wind,float age){
  if(count<=0||beat>=count||age>=.43f)return;
  bool hit=beat>=0&&age>=0;
  float w=hit?1:Math.Clamp(wind,0,1);
  float t=hit?age:0;
  float alpha=Ease(w/.24f)*(1-Ease((t-.17f)/.26f));
  if(alpha<.003f)return;
  float force=DescentImpact(key,beat,count,age);
  var point=DescentPoint(key,aim,beat,w,age);
  if(key==19)FoldWings(point,w,t,force,alpha,hit);
  if(key==83)AbyssGrip(point,beat,count,w,t,force,alpha);
  if(key==91)HeavenFall(aim,targets,beat,w,t,force,alpha);
 }
 // A negative silhouette closes in front of the observer. The wing roots
 // stay outside the number column, the lowest inner tips meet the target.
 void FoldWings(Vector2 point,float w,float t,float force,float alpha,bool hit){
  fifthPortrait??=Art.Tex("eclipse4");
  if(fifthPortrait==null)return;
  fifthLight??=[new Color[fifthPinions[0].vertices.Length],new Color[fifthPinions[1].vertices.Length]];
  float approach=Ease(w);
  float open=Ease(t/.267f);
  for(int i=0;i<2;i++){
   int side=i*2-1;
   var piece=fifthPinions[i];
   float z=.39f+.13f*approach-.15f*open;
   float turn=side*(.18f+1.03f*approach-.94f*open);
   var root=point+V(side*(74+91*(1-approach)+106*open),-(hit?103:54)-38*open);
   float opacity=alpha*(.77f-.54f*open);
   piece.Light(fifthLight[i],.13f*w+.87f*t,opacity);
   canvas.DrawSetTransform(root,turn,V(z,z));
   try{canvas.DrawPolygon(piece.vertices,fifthLight[i],piece.uv,fifthPortrait);}
   finally{canvas.DrawSetTransform(Vector2.Zero);}
   if(!hit||force<.01f)continue;
   var cutting=root+V(-side*24,36);
   var barb=point+V(-side*(4+25*open),16+28*open);
   var line=(barb-cutting).Normalized();var edge=line.Orthogonal();
   canvas.DrawColoredPolygon([cutting,point+edge*8,barb,point-edge*3],Alpha(riftBlood,force*alpha));
   canvas.DrawLine(cutting,point,Alpha(new Color("ffd8d2"),force*alpha),1.7f,true);
  }
 }
 // Finger chains have fixed phalanx lengths. The knuckles flex before the
 // tips; the thumb opposes the four fingers from the other side of the palm.
 static readonly float[] abyssDigits=[73,97,106,93,86];
 void AbyssGrip(Vector2 point,int beat,int count,float w,float t,float force,float alpha){
  bool hit=beat>=0,last=beat==count-1;
  float progress=hit?(beat+1f)/count:0;
  float crush=last?Ease(t/.063f)*(1-Ease((t-.166f)/.24f)):0;
  float sink=last?Ease((t-.145f)/.28f):0;
  // Keep the opening at floor level while the forearm rises out of it.
  var wrist=V(point.X+18,Math.Min(27,point.Y+183));
  var palm=point+V(-18+9*progress,85-21*force);
  palm.Y=Math.Min(wrist.Y-5,palm.Y);
  palm=palm.Lerp(wrist-V(20,5),sink);
  var soot=new Color("1e111b");
  var coal=new Color("ef7136");
  var edge=new Color("ffb76c");
  var shadow=Alpha(soot,alpha*.92f);
  var cleft=wrist+V(0,-3);
  float mouth=124*w*(1-.87f*sink);
  if(mouth>2){
   var left=cleft-V(mouth,4);var right=cleft+V(mouth*.92f,1);
   canvas.DrawColoredPolygon([left,cleft-V(13,16),right,cleft+V(15,9)],Alpha(riftNight,.78f*alpha));
   canvas.DrawLine(left,cleft-V(13,16),Alpha(coal,.73f*alpha),1.8f,true);
   canvas.DrawLine(right,cleft+V(15,9),Alpha(coal,.61f*alpha),1.4f,true);
  }
  canvas.DrawColoredPolygon([wrist-V(59,0),palm-V(70,15),palm+V(56,-16),wrist+V(61,0)],shadow);
  canvas.DrawLine(wrist+V(61,0),palm+V(56,-16),Alpha(coal,alpha),3,true);
  canvas.DrawColoredPolygon([palm+V(-47,35),palm+V(-78,-34),palm+V(-34,-52),
   palm+V(51,-39),palm+V(72,1),palm+V(34,37)],shadow);
  int pulse=beat<0?-1:(beat*3)%5;
  for(int j=0;j<5;j++){
   bool thumb=j==4;
   var basePt=palm+(thumb?V(54,1):V(-62+j*33,-31-13*Pulse(j/3f)));
   float angle=thumb?-.56f:-2.17f+j*.271f;
   float bend=.18f+.26f*progress+.59f*crush+(pulse==j?.53f*force:0);
   float sign=thumb?-1:1;
   var p=basePt;
   for(int k=0;k<3;k++){
    float flex=bend*(k==0?.23f:k==1?1.28f:2.3f);
    var axis=Vector2.Right.Rotated(angle+sign*flex);
    var normal=axis.Orthogonal()*(thumb?14-k:12-k);
    var q=p+axis*abyssDigits[j]*(k==0?.46f:k==1?.30f:.24f);
    var bevel=normal*.88f;
    canvas.DrawColoredPolygon([p-normal,p+normal,q+bevel,q-bevel],shadow);
    canvas.DrawCircle(q,bevel.Length(),shadow);
    canvas.DrawLine(p-normal*sign,q-bevel*sign,Alpha(j==pulse?edge:coal,alpha*.84f),2,true);
    p=q;
   }
  }
  if(!hit)return;
  if(force<.01f||abyssHeld)return;
  // The fingers close in sequence. Light travels into the contracting
  // palm from one knuckle instead of shooting out in all directions.
  var contact=point-V(0,18);
  var root=contact+V(-85+pulse*39,-63+7*pulse);
  var edgeTip=root.Lerp(contact,force);
  canvas.DrawLine(root,edgeTip,Alpha(coal,.78f*alpha*force),3,true);
  if(last)RiftGate(contact,56*force,alpha*force,progress,true);
 }
 public static Vector2 HeavenPin(Vector2 target,float height,float tilt)=>
  target+V(tilt*Math.Clamp(height,0,1),-426*Math.Clamp(height,0,1));
 // Register the break in the page's clouds and a fan of the silver
 // shoulder feathers independently. No second figure or UI card border.
 static readonly RelicPiece daybreak=new(91,V(76,52),V(2,17),V(44,2),V(197,3),V(211,23),V(227,39),V(198,60),V(218,84),V(173,112),V(108,97),V(71,105),V(55,91),V(8,108));
 static readonly RelicPiece mantle=new(91,V(323,88),V(308,104),V(314,82),V(332,46),V(350,28),V(346,53),V(379,35),V(363,60),V(394,48),V(369,78),V(384,80),V(354,93),V(368,102),V(335,99),V(308,110));
 void HeavenFall(Vector2 aim,List<Vector2> targets,int beat,float w,float t,float force,float alpha){
  int total=targets?.Count??0;
  var center=total==0?aim:targets[0];
  float left=center.X,right=center.X;
  for(int i=1;i<total;i++){
   left=Math.Min(left,targets[i].X);right=Math.Max(right,targets[i].X);
   center.Y=Math.Min(center.Y,targets[i].Y);
  }
  center.X=(left+right)*.5f;
  center.Y-=354;
  float spread=Ease(w/.78f),fold=Ease(t/.29f);
  if(!sceneTextures.TryGetValue(91,out var tex))sceneTextures[91]=tex=Art.Tex("card91");
  if(tex!=null&&spread>.02f){
   try{
    canvas.DrawSetTransform(center+V(-41,18),-.1f,V(1.8f,1.8f));
    InkEdge(daybreak,tex,alpha*.63f*spread,31);
    for(int sign=-1;sign<=1;sign+=2){
     var hinge=center+V(7*sign,7+fold*15);
     float ang=(.49f*(1-spread)+.82f*fold)*sign;
     canvas.DrawSetTransform(hinge,ang,V(1.72f*sign,1.72f));
     InkEdge(mantle,tex,alpha*spread,6);
    }
   }finally{canvas.DrawSetTransform(Vector2.Zero);}
  }
  // The broad penumbra reaches the locked mark only on impact.
  // The taper and a displaced glint preserve the silhouettes of intents.
  for(int i=0;i<Math.Max(total,1);i++){
   var mark=total==0?aim:targets[i];
   var stop=DescentPoint(91,mark,beat,w,t);
   float angle=Math.Clamp(center.X-mark.X+36,-208,208);
   var head=HeavenPin(mark,(mark.Y-stop.Y)/426,angle);
   var tail=HeavenPin(mark,1-Ease((t-.028f)/.23f)*.95f,angle);
   if(tail.Y<head.Y-2){
    float strength=alpha*(.39f+.48f*force+.13f*w);
    var n=(head-tail).Normalized().Orthogonal();
    var clear=Alpha(dawnPearl,0);
    var light=Alpha(dawnGold,strength*.32f);
    var depth=Alpha(dawnPearl,strength*.62f);
    for(int side=-1;side<=1;side+=2){
     var x=n*side*(side==1?1:.72f);
     var upper=tail+x*(12+5*force);
     var lower=head+x*(total>3?29:53);
     canvas.DrawPolygon([tail,upper,lower,head],[clear,clear,clear,light]);
     canvas.DrawPolygon([tail,tail+x*3,head+x*(5+8*force),head],[clear,clear,light,depth]);
    }
    var gleam=tail.Lerp(head,Math.Clamp(.26f+.51f*w,0,1));
    canvas.DrawLine(gleam,head,Alpha(dawnPearl,strength),1.6f+force,true);
   }
   if(beat<0||force<.01f)continue;
   var lit=Alpha(dawnPearl,alpha*force);
   float run=(total>3?50:72)*(1-.73f*force);
   var foot=mark+V(0,6);
   canvas.DrawColoredPolygon([foot-V(run,0),mark-V(1,16*force),foot+V(run*1.46f,0),foot+V(-3,3)],lit);
   ChipSpray(foot,V(.93f,-.35f),t/.255f,dawnGold,alpha,total>3?2:4,91+i,false);
  }
 }
}
