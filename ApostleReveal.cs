namespace WhiteHawk;
public sealed partial class Motion {
 // Each actor transforms in its field slot before resuming its action.
 public static int ApostleFrame(int id,float u)=>id switch{
  7=>u switch{<.125f=>45,<.21f=>60,<.34f=>61,<.48f=>65,<.57f=>66,<.66f=>67,<.86f=>68,_=>66},
  8=>u switch{<.12f=>48,<.26f=>49,<.36f=>50,<.52f=>126,<.68f=>127,<.88f=>128,_=>127},
  9=>u switch{<.14f=>51,<.33f=>52,<.53f=>129,<.64f=>130,<.83f=>131,_=>129},
  10=>u switch{<.16f=>54,<.325f=>55,<.56f=>132,<.87f=>133,_=>132},
  11=>u switch{<.11f=>57,<.21f=>59,<.34f=>58,<.445f=>135,<.54f=>143,<.64f=>142,<.72f=>141,<.84f=>137,<.93f=>136,_=>135},
  _=>-1
 };
 void ApostleReveal(Track t,Vector2 foot,float u,float a){
  int frame=ApostleFrame(t.Id,u);
  if(frame<0||a<=0)return;
  var ink=new Color(t.Clip.Ink);
  switch(t.Id){
   case 7:RevealRoar(frame,foot,u,a,ink);break;
   case 8:RevealScales(frame,foot,u,a,ink);break;
   case 9:RevealLance(frame,foot,u,a,ink);break;
   case 10:RevealBow(frame,foot,u,a,ink);break;
   case 11:RevealMask(frame,foot,u,a,ink);break;
  }
 }
 // A fixed scale per sheet keeps the crouch low and the lance rigid even
 // though the atlas trims each silhouette to a different bounding box.
 public static float FormScale(int frame){
  // Match each sheet to its field pose, independent of the crop around a weapon.
  return frame switch{
   >=45 and <=47 or 60 or 61 or 62=>FieldHeight(7)/352,
   >=63 and <=68=>ParkHeight(7,66,0)/365,
   >=48 and <=50=>FieldHeight(8)/352,
   >=51 and <=53=>FieldHeight(9)/390,
   >=54 and <=56=>FieldHeight(10)/374,
   >=57 and <=59=>FieldHeight(11)/254,
   >=126 and <=128=>ParkHeight(8,127,0)/288,
   >=129 and <=131=>ParkHeight(9,129,0)/364,
   >=132 and <=134=>ParkHeight(10,132,0)/339,
   >=135 and <=143=>ParkHeight(11,135,0)/367,_=>1
  };
 }
 void RevealPose(int frame,Vector2 foot,float a,bool shade=true){
  bool mirror=frame is >=63 and <=68;
  float scale=FormScale(frame);
  float h=scale*(mirror?365:frame is >=45 and <=50?352:Frames.Regions[frame].Size.Y);
  Draw(frame,foot,h,a,shade,mirror);
 }
 void RevealDebris(Vector2 foot,float t,Color edge,float a,int count){
  if(t<=0||t>=1)return;
  for(int i=0;i<count;i++){
   float side=(i&1)==0?-1:1;
   var axis=Vector2.Right.Rotated(i*2.7f+side*t*5)*(4+i%5);
   var p=foot+V(side*(29+(78+i%4*28)*t),-(30+i%3*27)*4*t*(1-t));
   var point=p+axis.Orthogonal()*.83f;
   canvas.DrawColoredPolygon([p-axis,p+axis,point],Alpha(new Color("301e27"),a*(1-t)));
   canvas.DrawLine(p+axis,point,Alpha(edge,a*(1-t)),2,true);
  }
 }
 void RevealRoar(int frame,Vector2 foot,float u,float a,Color ink){
  float leap=Math.Clamp((u-.125f)/.215f,0,1);
  var p=foot+V(-54*Pulse(leap),-88*Pulse(leap));
  if(frame==61){
   for(int i=-1;i<=1;i++){
    var tail=p+V(i*48,-97);
    canvas.DrawLine(tail,tail-V(39,121-22*i),Alpha(ink,.58f*a),3,true);
   }
  }
  if(leap>0&&leap<1)GroundInk(V(p.X,foot.Y),frame,407,a,false,foot.Y-p.Y);
  RevealPose(frame,p,a,leap<=0||leap>=1);
  RevealDebris(foot,(u-.34f)/.39f,ink,a,14);
  // Three pressure fronts radiate from the open jaws, never from the enemy.
  for(int i=0;i<3;i++){
   float t=(u-.66f-i*.053f)/.23f;
   if(t<=0||t>=1)continue;
   var jaw=foot+V(38,-300);
   float radius=18+177*Ease(t);
   canvas.DrawArc(jaw,radius,-1.31f,.46f,26,Alpha(ink,a*(1-t)),8-6*t,true);
   canvas.DrawArc(jaw,radius+6,-1.19f,.34f,25,Alpha(Colors.White,a*(1-t)),1.5f,true);
  }
 }
 void RevealScales(int frame,Vector2 foot,float u,float a,Color ink){
  RevealPose(frame,foot,a);
  RevealDebris(foot,(u-.26f)/.34f,ink,a,10);
  // The shield plants first. Faceted plates interlock over the curled dragon,
  // then split away from its neck. Only the outer edge catches the light.
  for(int j=-3;j<=3;j++){
   float t=(u-.19f-.023f*Math.Abs(j))/.5f;
   if(t<=0||t>=1)continue;
   float rise=Ease(t/.33f),split=Ease((t-.44f)/.56f);
   float opacity=rise*(1-split)*a;
   var basePt=foot+V(j*(38+27*split),-16*split);
   var top=basePt+V(j*12,(Math.Abs(j)*27-303)*rise);
   var left=basePt+V(-28,-113*rise);
   var right=basePt+V(28,-119*rise);
   canvas.DrawColoredPolygon([basePt,left,top],Alpha(new Color("631f27"),opacity));
   canvas.DrawColoredPolygon([basePt,right,top],Alpha(new Color("bc4930"),opacity));
   canvas.DrawLine(top,right,Alpha(new Color("ffdea4"),opacity),3,true);
  }
 }
 void RevealLance(int frame,Vector2 foot,float u,float a,Color ink){
  float charge=Ease((u-.48f)/.17f);
  var p=foot+V(-42*Ease((u-.12f)/.22f)+87*charge-45*Ease((u-.82f)/.18f),0);
  float moon=Pulse((u-.09f)/.71f);
  if(moon>.01f){
   var center=foot-V(14,186);
   canvas.DrawCircle(center,139*moon,Alpha(new Color("344667"),a*.56f*moon));
   canvas.DrawArc(center,140*moon,-2.9f,-.3f,44,Alpha(ink,a*moon),4,true);
  }
  if(u>.53f&&u<.86f){
   for(int j=2;j>=1;j--){
    var echo=p-V(j*41,0);
    RevealPose(130,echo,.19f*a*(1-Ease((u-.65f)/.21f)),false);
   }
  }
  RevealPose(frame,p,a);
  if(frame==131){
   float t=(u-.64f)/.19f;
   var tip=p+V(161,-143);
   canvas.DrawLine(tip-V(166,0),tip+V(38*Pulse(t),0),Alpha(Colors.White,a*Pulse(t)),3,true);
   canvas.DrawLine(tip-V(0,19),tip+V(0,19),Alpha(ink,a*Pulse(t)),2,true);
  }
  RevealDebris(p,(u-.59f)/.32f,ink,a,7);
 }
 void RevealBow(int frame,Vector2 foot,float u,float a,Color ink){
  // Two currents fold back towards the nock. Hold the draw until the real
  // action begins; frame 134 already contains a free-flying arrow.
  var nock=foot+V(8,-196);
  for(int j=0;j<2;j++){
   float t=(u-.12f-j*.105f)/.62f;
   if(t<=0||t>=1)continue;
   float sign=j==0?1:-1;
   var last=nock;
   for(int i=0;i<=16;i++){
    float k=Math.Max(0,t-(16-i)*.032f);
    var pos=nock+V(sign*163*MathF.Sin(k*MathF.PI*1.45f)*(1-k),222*(1-k)-132*Pulse(k));
    if(i>0&&k>0)canvas.DrawLine(last,pos,Alpha(ink,a*(i/16f)*Pulse(t)),1+i*.19f,true);
    last=pos;
   }
  }
  RevealPose(frame,foot,a);
  if(frame!=133)return;
  float glint=Pulse((u-.56f)/.4f);
  canvas.DrawCircle(nock,16*glint,Alpha(ink,.36f*a*glint));
  canvas.DrawLine(nock-V(24,0),nock+V(64,0),Alpha(Colors.White,a*glint),2,true);
  canvas.DrawLine(nock-V(0,12),nock+V(0,12),Alpha(ink,a*glint),2,true);
 }
 void RevealMask(int frame,Vector2 foot,float u,float a,Color ink){
  float change=Ease((u-.32f)/.26f);
  var p=foot+V(-51*Pulse(u)+92*change*(1-Ease((u-.65f)/.35f)),-33*Pulse(u));
  GroundInk(V(p.X,foot.Y),frame,366,a,false,foot.Y-p.Y);
  // Separate near/far strips. The mask itself never stretches or rotates.
  for(int side=-1;side<=1;side+=2){
   if(side==1)RevealPose(frame,p,a,false);
   float t=(u-.07f)/.85f;
   if(t<=0||t>=1)continue;
   float strength=Pulse(t);
   var previous=Vector2.Zero;
   for(int i=0;i<=18;i++){
    float k=i/18f;
    float phase=k*5+u*7;
    var q=foot+V(side*(122-252*k),-47-192*k+side*44*MathF.Sin(phase));
    if(i>0){
     float w=2+21*Pulse(k)*strength;
     canvas.DrawLine(previous,q,Alpha(new Color("20172f"),a*strength),w,true);
     var rim=V(0,-w*.42f);
     canvas.DrawLine(previous+rim,q+rim,Alpha(ink,a*strength*.77f),1.65f,true);
    }
    previous=q;
   }
  }
 }
}
