namespace WhiteHawk;
public sealed partial class Motion {
 // 45 rides through the formation and meets the second volley from the far
 // side. 64 has one heavy lance, then a different lane for each ally.
 public static int CavalryPass(int key,int beat)=>beat<0?-1:key==45?beat%2:beat==0?0:1+(beat-1)%3;
 static int ChargeSide(int key,int pass)=>key==45&&pass==1||key==64&&pass==2?-1:1;
 static Vector2 ChargeMark(Vector2 aim,List<Vector2> targets,int side){
  if(targets==null||targets.Count==0)return aim;
  var mark=targets[0];
  foreach(var p in targets)if(side*(p.X-mark.X)<0)mark=p;
  return mark;
 }
 public static Vector2 CavalryTip(int key,Vector2 aim,List<Vector2> targets,int beat,float wind,float age){
  int pass=CavalryPass(key,beat),side=ChargeSide(key,pass);
  var first=key==45?ChargeMark(aim,targets,side):aim;
  if(beat<0){
   float stride=Math.Clamp(wind,0,1);
   float reach=Math.Clamp(first.X-110,210,570);
   return first-V(side*(16+reach*(1-stride*stride)),(key==45?88:52)*(1-Ease(stride)));
  }
  var last=key==45?ChargeMark(aim,targets,-side):aim;
  float run=Math.Clamp(age/.38f,0,1);
  // The return command may arrive at 195 ms; clear the last rank before then.
  return first.Lerp(last,Ease(run/.46f))+V(side*run*(key==45?454:347),-68*run*run);
 }
 // Only the horse and tack in the first rider-motion cell. The mask stops
 // below the rider's wrist. The commanding character stays on the main layer.
 static readonly Vector2[] HorseNeck=[
  new(251,95),new(299,45),new(391,29),new(397,179),new(358,183),
  new(348,243),new(330,248),new(329,297),new(266,295),new(239,182),
  new(233,164),new(275,153),new(269,111)];
 static readonly Vector2[] NeckUV=Array.ConvertAll(HorseNeck,p=>p/1254f);
 static readonly Color ChargeBlack=new("15131e"),ChargeIvory=new("fff2c4");
 // Independent lead and trailing hoof phases keep the gallop asymmetric.
 public static Vector2 CavalryHoof(int leg,float stride){
  float phase=stride+(leg switch{0=>0f,1=>.19f,2=>.51f,_=>.63f});
  float f=phase-MathF.Floor(phase);
  const float stance=98f/316f;
  float lift=Math.Clamp((f-stance)/(1-stance),0,1);
  float x=f<stance?49-98*f/stance:Mathf.Lerp(-49,49,Ease(lift));
  return V((leg<2?256:96)+x,390-(leg<2?71:56)*Pulse(lift));
 }
 void ChargerLeg(int leg,float stride,float bob,Color hue,float a){
  bool fore=leg<2,far=(leg&1)!=0;
  var hoof=CavalryHoof(leg,stride);
  var hip=V(fore?245:107,218+bob);
  var knee=hip.Lerp(hoof,.52f)+V((fore?1:-1)*(13+(390-hoof.Y)*.62f),0);
  var fetlock=hoof-V(13,24);
  var edge=Alpha(far?new Color("393344"):hue,a);
  var black=Alpha(ChargeBlack,a);
  canvas.DrawLine(hip,knee,black,38,true);
  canvas.DrawLine(knee,fetlock,black,23,true);
  canvas.DrawCircle(knee,19,black);
  canvas.DrawLine(fetlock,hoof,black,18,true);
  canvas.DrawColoredPolygon([hoof-V(14,16),hoof+V(7,-19),hoof+V(19,0),hoof-V(11,0)],black);
  canvas.DrawLine(hip+V(11,0),knee+V(11,0),edge,7,true);
  canvas.DrawLine(knee+V(7,0),fetlock+V(6,0),edge,3,true);
  canvas.DrawLine(hoof+V(6,-18),hoof+V(19,0),edge,3,true);
 }
 void ChargePlate(Vector2 p,Vector2 q,float radius,Color baseInk,Color rim,float a){
  var side=(q-p).Normalized().Orthogonal();
  var n=side*radius;
  canvas.DrawColoredPolygon([p-n,p+n,q+n*.71f,q-n*.71f],Alpha(baseInk,a));
  canvas.DrawLine(p+n,q+n*.71f,Alpha(rim,a),4,true);
  canvas.DrawLine(p-n,q-n*.71f,Alpha(ChargeBlack,a),5,true);
 }
 void CavalryInk(int key,Vector2 aim,List<Vector2> targets,int beat,float wind,float age){
  bool rhino=key==64;
  int pass=CavalryPass(key,beat),side=ChargeSide(key,pass);
  float a=beat<0?Ease(wind/.2f):1-Ease((age-.214f)/.166f);
  if(a<.012f)return;
  var tip=CavalryTip(key,aim,targets,beat,wind,age);
  var edge=rhino?new Color("d5b1ff"):new Color("fff2cf");
  var metal=rhino?new Color("765097"):new Color("91a7c3");
  var cloth=rhino?new Color("47205d"):new Color("2a416b");
  float scale=rhino?pass switch{1=>.56f,2=>.64f,3=>.58f,_=>.76f}:.68f;
  float lane=rhino?pass switch{1=>-42,2=>15,3=>-18,_=>4}:pass==1?-27:9;
  var root=V(tip.X-side*372*scale,lane);
  float stride=root.X*side/(scale*316);
  float bounce=MathF.Cos(stride*Mathf.Tau);
  float bob=bounce*10;
  float lean=beat<0?Ease(wind):1-Ease(age/.31f);
  // The shaft is in the same space as the gauntlet; its point is pinned to
  // the actual command target even on elevated or unusually short monsters.
  var point=V(562,390+(tip.Y-lane)/scale);
  var zoom=V(side*scale,scale);
  var basePt=root-V(190,390)*zoom;
  for(int j=0;j<9;j++){
   float f=Mathf.PosMod(stride*.92f+j*.618f,1);
   var dust=root-V(side*(62+(92+11*j)*f),Pulse(f)*(9+6*(j%4)));
   canvas.DrawLine(dust,dust-V(side*(11+24*f),5),Alpha(j%3==0?edge:metal,a*(1-f)),1+j%3,true);
  }
  canvas.DrawSetTransform(root,0,V(1,.11f));
  canvas.DrawCircle(Vector2.Zero,151*scale,Alpha(Colors.Black,.5f*a));
  canvas.DrawSetTransform(basePt,0,zoom);
  try{
   ChargerLeg(1,stride,bob,metal,a);ChargerLeg(3,stride,bob,metal,a);
   var saddle=V(171,161+bob);
   for(int j=0;j<4;j++){
    var tail=saddle+V(-88,22+8*j);
    var end=tail+V(-112-j*14,37+17*MathF.Sin(stride*6+j));
    canvas.DrawColoredPolygon([tail,tail+V(0,32),end,tail+V(-63,1)],Alpha(j%2==0?cloth:ChargeBlack,a));
   }
   canvas.DrawCircle(saddle+V(-62,50),64,Alpha(ChargeBlack,a));
   canvas.DrawCircle(saddle+V(62,48),67,Alpha(ChargeBlack,a));
   ChargePlate(saddle+V(-61,51),saddle+V(77,51),62,ChargeBlack,metal,a);
   ChargerLeg(0,stride,bob,metal,a);ChargerLeg(2,stride,bob,metal,a);
   canvas.DrawSetTransform(basePt+V(0,bob*scale),0,zoom);
   var horse=HorseDetail();
   if(horse!=null)canvas.DrawPolygon(HorseNeck,new Color[]{Alpha(rhino?new Color("cfaee8"):Colors.White,a)},NeckUV,horse);
   // One continuous, rigid chamfron and a raised rhinoceros horn.
   ChargePlate(V(351,68),V(380,138),15,cloth,edge,a);
   if(rhino){
    canvas.DrawColoredPolygon([V(364,101),V(441,50),V(391,124)],Alpha(metal,a));
    canvas.DrawLine(V(441,50),V(391,124),Alpha(edge,a),3,true);
   }
   canvas.DrawSetTransform(basePt,0,zoom);
   var shoulder=saddle+V(21+34*lean,-81+22*lean);
   var helm=shoulder+V(19,-43);
   var glove=shoulder+V(60,39);
   for(int j=0;j<4;j++){
    var neck=shoulder+V(-12,12*j);
    var peak=neck+V(-116,25+13*MathF.Sin(stride*6+j));
    var hem=neck+V(-259+j*22,42+19*j+bounce*21);
    canvas.DrawColoredPolygon([neck,peak,hem,peak+V(0,32)],Alpha(j%2==0?cloth:metal,a));
    canvas.DrawLine(peak,hem,Alpha(edge,.7f*a),2,true);
   }
   ChargePlate(saddle,shoulder,48,cloth,metal,a);
   for(int k=0;k<4;k++){
    var plate=saddle.Lerp(shoulder,.18f+k*.14f);
    canvas.DrawPolyline([plate-V(26,6),plate+V(0,6),plate+V(26,-9)],Alpha(metal,a),3,true);
   }
   var kneePt=saddle+V(47,32);
   ChargePlate(saddle,kneePt,27,metal,edge,a);
   ChargePlate(kneePt,saddle+V(21,98),22,cloth,edge,a);
   canvas.DrawCircle(helm,31,Alpha(ChargeBlack,a));
   canvas.DrawColoredPolygon([helm-V(29,5),helm-V(9,32),helm+V(20,-23),helm+V(37,6),helm+V(14,34),helm-V(21,-19)],Alpha(metal,a));
   canvas.DrawLine(helm+V(1,2),helm+V(34,3),Alpha(ChargeBlack,a),9,true);
   canvas.DrawLine(helm+V(11,2),helm+V(27,3),Alpha(ChargeIvory,a),2,true);
   canvas.DrawLine(helm+V(19,-23),helm+V(36,4),Alpha(edge,a),3,true);
   if(rhino){
    var spike=helm+V(37,-50);
    canvas.DrawColoredPolygon([helm+V(7,-27),spike,helm+V(26,-14)],Alpha(metal,a));
    canvas.DrawLine(spike,helm+V(26,-14),Alpha(edge,a),3,true);
   }else for(int k=0;k<4;k++){
    var quill=helm+V(-17,-8-k*4);
    var plume=quill-V(38-k*6,12+k*10);
    canvas.DrawColoredPolygon([quill,plume,quill+V(-4,10)],Alpha(ChargeIvory,a));
   }
   var shaft=(point-glove).Normalized();
   var cross=shaft.Orthogonal();
   canvas.DrawLine(glove-shaft*187,point,Alpha(ChargeBlack,a),11,true);
   canvas.DrawLine(glove-shaft*187,point,Alpha(edge,a),3,true);
   var guard=point-shaft*(rhino?102:71);
   canvas.DrawColoredPolygon([point,guard+cross*18,guard-shaft*17,guard-cross*18],Alpha(metal,a));
   canvas.DrawLine(point,guard+cross*18,Alpha(ChargeIvory,a),4,true);
   ChargePlate(shoulder,glove,22,metal,edge,a);
   canvas.DrawCircle(shoulder,32,Alpha(cloth,a));
   for(int j=0;j<3;j++)canvas.DrawArc(shoulder,20+j*6,-3.22f,-.11f,13,Alpha(edge,a),2,true);
   canvas.DrawCircle(glove,12,Alpha(ChargeBlack,a));
  }finally{canvas.DrawSetTransform(Vector2.Zero);}
  if(beat<0||age<0||age>=.226f)return;
  float t=age/.226f;
  if(rhino){
   float angle=pass switch{1=>-.76f,2=>.69f,3=>-1.16f,_=>.066f};
   SignatureArc(aim,angle,pass==0?218:149,pass==0?28:14,pass*9,t,metal,a);
   IronSparks(aim,t,edge,a,pass==0?15:8);
  }else if(targets!=null&&targets.Count>0){
   foreach(var enemy in targets)ChargeSplit(enemy,t,side,edge,a);
  }else ChargeSplit(aim,t,side,edge,a);
 }
 void ChargeSplit(Vector2 point,float t,int dir,Color edge,float a){
  SignatureArc(point,dir*.32f,179,17,-28*dir,t,edge,a);
  SignatureArc(point+V(0,21*dir),dir*.32f,135,4,15*dir,t,dawnGold,a);
  SteelFragments(point,V(dir,.25f),t,dawnGold,dir,a);
 }
}
