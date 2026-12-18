namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color trapPaper=new("fff4d6"),trapGold=new("ffd27a"),trapNavy=new("122039"),
  trapBlue=new("9fe4ff"),trapRust=new("fa6554"),trapViolet=new("caa1ff");
 public static int MusterMarks(int moved,int armed)=>Math.Clamp(armed,0,Math.Clamp(moved,0,3));
 public static float TrapOpacity(float age)=>Ease(age/.028f)*(1-Ease((age-.206f)/.244f));
 public static Vector2 TrapCenter(int key,Vector2 aim,int lane){
  lane=Math.Clamp(lane,0,2);
  // Keep defence beside the torso, away from the oath portraits and the
  // muster readout. The three damage lanes stay inside a small enemy.
  return key switch{
   1 or 36 or 73=>aim+V(89+lane*29,23-41*lane),
   13=>aim+V(97+lane*44,-108),
   71=>aim+V(-83-35*lane,-27+30*lane),
   _=>aim+(lane==0?Vector2.Zero:lane==1?V(-18,-24):V(18,24))
  };
 }
 void TrapBack(Vector2 p,float tilt,float size,float a,Color trim){
  var x=Vector2.Right.Rotated(tilt)*size;
  var y=V(-x.Y,x.X)*1.42f;
  var top=p-y;
  var low=p+y;
  canvas.DrawColoredPolygon([top-x,top+x,low+x,low-x],Alpha(trapNavy,a));
  canvas.DrawPolyline([top-x,top+x,low+x,low-x,top-x],Alpha(trim,a),2,true);
  canvas.DrawColoredPolygon([p-y*.63f,p+x*.44f,p+y*.63f,p-x*.44f],Alpha(trim,a));
 }
 void MusterInk(int moved,int armed,float age){
  if(moved<=0||age<0||age>=.55f)return;
  int n=Math.Min(moved,3),marks=MusterMarks(moved,armed);
  // The card backs show only the number moved. Signal marks are a separate
  // tally, since a result count does not identify which cards were armed.
  for(int i=0;i<n;i++){
   float t=age-i*.041f;
   if(t<=0)continue;
   float fly=Ease(t/.213f),fade=Ease((age-.392f)/.158f);
   float a=Ease(t/.034f)*(1-fade);
   var p=V(-83,-49).Lerp(V(61+(i-(n-1)*.5f)*29,-34),fly)
    +V(31*fade,19*fade-38*Pulse(fly));
   TrapBack(p,-.38f+.46f*fly+.35f*fade,11,a,trapBlue);
  }
  for(int j=0;j<marks;j++){
   float t=age-.165f-.037f*j;
   if(t<=0)continue;
   var p=V(61+(j-(marks-1)*.5f)*20,-53-24*Ease(t/.137f));
   float a=Ease(t/.048f)*(1-Ease((age-.42f)/.13f));
   canvas.DrawPolyline([p+V(-8,7),p,p+V(8,7)],Alpha(trapNavy,a),7,true);
   canvas.DrawPolyline([p+V(-8,7),p,p+V(8,7)],Alpha(trapGold,a),3,true);
  }
 }
 void TrapInk(int key,Vector2 aim,int lane,float age){
  float a=TrapOpacity(age);
  if(a<.006f)return;
  var p=TrapCenter(key,aim,lane);
  float t=age/.45f;
  float snap=Ease(age/.105f);
  float lift=Ease(t);
  switch(key){
   case 1:case 36:case 73:
    TrapGuard(key,p,t,snap,a);
    break;
   case 3: // Short forward thrust, no duplicate hero or full blade animation.
    var d=V(1,-.26f);
    var head=p+d*(14+76*snap);
    var tail=p-d*(103-144*lift);
    canvas.DrawLine(tail,head,Alpha(trapNavy,a),9,true);
    canvas.DrawLine(tail,head,Alpha(trapGold,a),4,true);
    canvas.DrawColoredPolygon([head,head-d*41+V(0,8),head-d*33-V(0,6)],Alpha(trapPaper,a));
    break;
   case 66: // A compact pair of the flexible blades from MoonWire.
    for(int s=-1;s<=1;s+=2){
     var center=p+V(s*(49+15*lift),0);
     float start=(s==1?Mathf.Pi:0)-1.19f+.67f*lift;
     float end=start+.22f+1.86f*snap;
     canvas.DrawArc(center,47+39*lift,start,end,15,Alpha(trapNavy,a),6,true);
     canvas.DrawArc(center,47+39*lift,start,end,15,Alpha(trapBlue,a),2,true);
     canvas.DrawArc(center,54+39*lift,start+.14f,end,13,Alpha(trapPaper,.76f*a),1.2f,true);
    }
    break;
   case 6: // The two halves of a cracked red shield split apart.
    for(int s=-1;s<=1;s+=2){
     var seam=p+V(s*(2+14*snap),s*7*lift-22*lift);
     var corner=seam+V(s*26,-18);
     var lower=seam+V(s*22,12);
     canvas.DrawColoredPolygon([seam-V(0,27),corner,lower,seam+V(0,33)],Alpha(new Color("642430"),a*.85f));
     canvas.DrawPolyline([seam-V(0,27),corner,lower,seam+V(0,33)],Alpha(trapRust,a),4,true);
     canvas.DrawPolyline([seam-V(0,27),seam+V(-s*7,2),seam+V(s*4,-1),seam+V(0,33)],Alpha(trapPaper,a),2,true);
    }
    break;
   case 29: // The deflected sword drops and leaves a violet downward notch.
    var point=p+V(0,44*lift-14);
    var blade=Vector2.Right.Rotated(-.64f+1.49f*snap);
    var grip=point-blade*39;
    var guard=blade.Orthogonal()*12;
    canvas.DrawLine(grip-blade*14,point+blade*31,Alpha(trapNavy,a),9,true);
    canvas.DrawLine(grip,point+blade*31,Alpha(trapViolet,a),4,true);
    canvas.DrawLine(grip-guard,grip+guard,Alpha(trapGold,a),4,true);
    canvas.DrawPolyline([point+V(-29,15),point+V(0,36),point+V(29,15)],Alpha(trapViolet,a),5,true);
    break;
   case 13: // A relay pennant opens towards the allies, without guessing who acted.
    var pole=p+V(18*snap,24-46*snap);
    var flag=pole+V(-67*snap,9*MathF.Sin(8*t));
    canvas.DrawLine(pole,pole+V(0,65),Alpha(trapGold,a),3,true);
    canvas.DrawColoredPolygon([pole,flag,pole+V(0,33)],Alpha(new Color("922f38"),a));
    canvas.DrawLine(pole,flag,Alpha(trapGold,a),2,true);
    for(int i=0;i<2;i++){
     var corner=pole+V(12+17*i+29*lift,19);
     canvas.DrawPolyline([corner-V(10,12),corner,corner+V(-10,12)],Alpha(trapPaper,a),3,true);
    }
    break;
   case 46: // Called per enemy. One burst, five masonry fragments, no full-field overlay.
    if(age<.18f)canvas.DrawCircle(p,6+24*snap,Alpha(trapGold,a*(1-age/.18f)));
    for(int i=0;i<5;i++){
     var axis=Vector2.Right.Rotated(i*Mathf.Tau/5+.4f);
     var rock=p+axis*(11+51*snap+27*lift)+V(0,47*t*t);
     var chip=axis.Rotated(t*5)*(6+i);
     canvas.DrawColoredPolygon([rock-chip,rock+chip.Orthogonal(),rock+chip],Alpha(i%2==0?trapGold:trapRust,a));
    }
    break;
   case 71: // The ambush draws cards; only a manual play throws knives.
    var card=p+V(-23*Pulse(t),71-128*Ease(age/.32f));
    canvas.DrawLine(card+V(5,21),card+V(21,48),Alpha(trapBlue,.68f*a),2,true);
    TrapBack(card,-.5f+.67f*lift,17,a,trapGold);
    break;
  }
 }
 void TrapGuard(int key,Vector2 p,float t,float snap,float a){
  var color=key==36?trapGold:trapBlue;
  float span=26+17*snap;
  var top=p-V(0,span);
  var left=p-V(span*.78f,span*.63f);
  var right=p+V(span*.78f,-span*.63f);
  var bottom=p+V(0,span);
  canvas.DrawColoredPolygon([top,right,bottom,left],Alpha(trapNavy,.7f*a));
  canvas.DrawPolyline([top,right,bottom,left,top],Alpha(color,a),3,true);
  if(key==36){
   var flame=p+V(6*MathF.Sin(t*11),-23);
   canvas.DrawColoredPolygon([p+V(-13,6),flame,p+V(13,8),p+V(0,19)],Alpha(trapRust,a));
   canvas.DrawLine(p+V(0,13),p-V(0,4),Alpha(color,a),5,true);
  }else if(key==73){
   for(int j=-1;j<=1;j++){
    var block=p+V(j*14,-9+12*(1-snap));
    canvas.DrawRect(new Rect2(block-V(6,6),V(12,12)),Alpha(color,a));
   }
   canvas.DrawArc(p+V(0,13),13,Mathf.Pi,Mathf.Tau,9,Alpha(color,a),4,true);
  }else{
   canvas.DrawLine(top+V(0,10),bottom-V(0,10),Alpha(color,a),3,true);
   canvas.DrawLine(left+V(8,11),right+V(-8,11),Alpha(color,a),3,true);
  }
 }
}
