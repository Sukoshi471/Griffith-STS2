namespace WhiteHawk;

public sealed partial class Motion {
 // Relative to the torso, outside the vertical intent/health strip. This is
 // a preview only. Nothing travels from the icon to the target on hover.
 public static Vector2 TrapSightAnchor(int key,float age){
  int focus=TrapFocus(key);
  if(focus<0)return Vector2.Zero;
  float free=1-Ease(age/.132f);
  return V(focus==0?103+15*free:-68-15*free,-5+3*free);
 }
 public static Vector2 TrapSightMark(int key,bool twice,int index,float age){
  if(TrapFocus(key)<0||index<0||index>(twice?1:0))return Vector2.Zero;
  return TrapSightAnchor(key,age)+V(twice?(index==0?-8:8):0,26);
 }
 void TrapSight(int key,Vector2 point,float age,float alpha,bool twice){
  int focus=TrapFocus(key);
  if(focus<0||!point.IsFinite()||!float.IsFinite(age)||!float.IsFinite(alpha))return;
  float a=Math.Clamp(alpha,0,1);
  if(a<.002f)return;
  age=Math.Max(0,age);
  var p=point+TrapSightAnchor(key,age);
  var ink=Alpha(trapNavy,.94f*a);
  var paper=Alpha(trapPaper,a);
  var hue=key switch{6 or 46=>trapRust,29=>trapViolet,1 or 66 or 71 or 73=>trapBlue,_=>trapGold};
  var line=Alpha(hue,a);
  float wave=MathF.Sin(age*4.7f);
  float open=Ease(age/.15f);
  float facing=focus==0?-1:1;
  Vector2 At(float x,float y)=>p+V(x,y);
  // An open-backed enamel seal, pointed at the subject. The all-enemy
  // version has opposed terminals so a wide attack reads on a lone enemy.
  canvas.DrawCircle(p,19,ink);
  float turn=focus==0?Mathf.Pi:0;
  for(int s=-1;s<=1;s+=2){
   float begin=turn+s*(.36f+.19f*(1-open));
   float end=turn+s*(focus==2?2.78f:3.13f);
   float lo=Math.Min(begin,end),hi=Math.Max(begin,end);
   canvas.DrawArc(p,19,lo,hi,17,ink,5,true);
   canvas.DrawArc(p,19,lo,hi,17,line,1.55f,true);
  }
  for(int i=0;i<(focus==2?2:1);i++){
   float d=i==0?facing:-facing;
   var tip=At(d*(29-open*3+wave),0);
   var basePt=At(20*d,0);
   canvas.DrawPolyline([basePt-V(0,6),tip,basePt+V(0,6)],ink,5,true);
   canvas.DrawPolyline([basePt-V(0,6),tip,basePt+V(0,6)],paper,2,true);
  }
  if(key is 1 or 36 or 73){
   // Shared block outline; the inlay identifies the exact source card.
   canvas.DrawPolyline([At(0,-13),At(11,-9),At(9,4),At(0,13),At(-9,4),At(-11,-9),At(0,-13)],line,2,true);
  }
  switch(key){
   case 1:
    canvas.DrawPolyline([At(-6,1),At(0,-6),At(6,1)],paper,2,true);
    canvas.DrawLine(p,At(0,7),paper,2,true);
    break;
   case 3:{
    var hilt=At(-6,5);
    var tip=At(10+open,-10);
    canvas.DrawLine(At(-10,9),hilt,line,3,true);
    canvas.DrawLine(At(-10,1),At(-2,9),line,2,true);
    canvas.DrawColoredPolygon([At(-7,2),tip,At(-3,6)],paper);
    break;
   }
   case 6:
    for(int s=-1;s<=1;s+=2){
     var seam=At(s*(2+open),0);
     canvas.DrawPolyline([seam-V(0,12),At(12*s,-8),At(10*s,5),seam+V(0,12)],line,2.4f,true);
    }
    canvas.DrawPolyline([At(1,-10),At(-3,0),At(2,-1),At(-1,9)],paper,1.7f,true);
    break;
   case 13:{
    var tail=At(12,-10+2*wave);
    canvas.DrawLine(At(-7,-13),At(-7,12),paper,2,true);
    canvas.DrawColoredPolygon([At(-6,-10),tail,At(5,-4),tail+V(0,13),At(-6,3)],line);
    canvas.DrawCircle(At(-7,-12),2.5f,line);
    break;
   }
   case 29:
    canvas.DrawLine(At(-8,-12),At(8,3),line,3,true);
    canvas.DrawLine(At(-9,-4),At(-1,-12),paper,2,true);
    canvas.DrawPolyline([At(-9,4),At(0,11+wave),At(9,4)],line,2.8f,true);
    break;
   case 36:
    canvas.DrawColoredPolygon([At(-6,2),At(-3,-4),At(0,-2),At(1+wave,-9),At(6,2),At(0,8)],Alpha(trapRust,a));
    canvas.DrawLine(At(0,6),At(0,1),paper,2.4f,true);
    break;
   case 46:
    for(int i=-1;i<=1;i++){
     var tip=At(11,8*i);
     canvas.DrawLine(At(-11,3*i),tip,line,2,true);
     canvas.DrawColoredPolygon([tip+V(2,0),tip-V(6,3),tip+V(-6,3)],paper);
    }
    break;
   case 66:
    for(int i=0;i<2;i++){
     float angle=i*Mathf.Pi+.23f*wave;
     canvas.DrawArc(p,12,angle,angle+2.53f,16,line,2.7f,true);
     var tip=Vector2.Right.Rotated(angle+2.53f);
     canvas.DrawColoredPolygon([p+tip*13,p+tip*6,p+tip.Rotated(.5f)*10],paper);
    }
    break;
   case 71:
    TrapBack(At(-3,0),-.13f,6.4f,a,trapPaper);
    canvas.DrawLine(At(10,7),At(10,-7),line,1.8f,true);
    canvas.DrawPolyline([At(6,-2),At(10,-7),At(14,-2)],line,1.8f,true);
    break;
   case 73:
    canvas.DrawArc(At(0,5),6,Mathf.Pi,Mathf.Tau,12,paper,2,true);
    for(int j=-1;j<=1;j++)canvas.DrawLine(At(j*5,-7),At(j*5,-4),paper,2.4f,true);
    break;
  }
  // One independent gold notch per actual ambush, not per damage hit.
  for(int j=0;j<(twice?2:1);j++){
   var q=point+TrapSightMark(key,twice,j,age);
   var x=V(5,0);var y=V(0,5);
   canvas.DrawPolyline([q-y,q+x,q+y,q-x,q-y],ink,5,true);
   canvas.DrawColoredPolygon([q-y,q+x,q+y,q-x],Alpha(trapGold,a));
   canvas.DrawLine(q-y,q-x,paper,1.5f,true);
  }
 }
}
