namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color OldGold=new("ffd677"),OldNight=new("202333");
 public static int BandFrame(int id,float u)=>id switch{
  4=>u<.19f||u>.91f?36:u<.44f||u>.79f?37:38,
  5=>u<.20f||u>.90f?39:u<.49f?40:41,
  6=>u<.18f?42:u<.46f||u>.86f?43:44,
  _=>-1
 };
 void OldBandSupport(int id,Vector2 station,float height,float u,Color ink,float a,bool sworn,bool noUpgrade){
  int frame=BandFrame(id,u);
  // bandB is trimmed unevenly around the sword, hammer and outstretched arm.
  // Register on the planted boot or the anvil, and keep one scale per row.
  float scale=height/(id==4?421:id==5?347:408);
  float register=frame switch{36=>0,37=>-8,38=>36,39=>-4,40=>0,41=>5,42=>0,43=>42,_=>56};
  var foot=station+V(register*scale,0);
  if(id!=5)foot.X-=31*(1-Ease(u/.17f));
  if(sworn){
   // An oath is a bond, not a second reward. Draw its feathers behind the actor.
   float lift=Ease(u/.66f);
   for(int i=0;i<3;i++){
    var root=station+V(-32-i*9,-27-i*12);
    var tip=root+V(-42-i*11,-height*(.37f+.13f*i))* (.28f+.72f*lift);
    var mid=root.Lerp(tip,.68f);
    canvas.DrawColoredPolygon([root,mid+V(-7,0),tip,mid+V(6,0)],Alpha(OldGold,a*.48f));
    canvas.DrawLine(root,tip,Alpha(Colors.White,a*.84f),1.6f,true);
   }
  }
  Draw(frame,foot,Frames.Regions[frame].Size.Y*scale,a);
  switch(id){
   case 4:CorkusBargain(station,u,ink,a);break;
   case 5:RickertForge(station+V(42,-58),u,ink,a,noUpgrade);break;
   case 6:if(!noUpgrade)GastonCall(station,u,ink,a);break;
  }
 }
 void CorkusBargain(Vector2 p,float u,Color ink,float a){
  var tip=p+V(98,-243);
  if(u<.44f){
   if(u>.19f){
    float v=Ease((u-.19f)/.25f);
    var edge=p+V(-21,-126)+V(58,69)*v;
    canvas.DrawLine(edge-V(7,8),edge,Alpha(Colors.White,a),3,true);
   }
   return;
  }
  float t=(u-.44f)/.56f;
  // Redirect the glint toward the player, never toward an enemy.
  if(t<.53f){
   float fade=1-Ease(t/.53f);
   canvas.DrawLine(p+V(41,-195),tip,Alpha(Colors.White,fade*a),2.4f,true);
   IronSparks(tip,t/.53f,ink,a,5);
  }
  float f=Ease(t);
  var gem=tip.Lerp(V(0,-128),f)-V(0,56*Pulse(f));
  for(int j=0;j<6;j++){
   float prev=Math.Max(0,f-(j+1)*.045f);
   var tail=tip.Lerp(V(0,-128),prev)-V(0,56*Pulse(prev));
   canvas.DrawLine(gem,tail,Alpha(OldGold,a*(6-j)*.15f),4-j*.6f,true);
   gem=tail;
  }
  gem=tip.Lerp(V(0,-128),f)-V(0,56*Pulse(f));
  float r=10+4*Pulse(t);
  canvas.DrawCircle(gem,r+3,Alpha(OldNight,a));
  canvas.DrawCircle(gem,r,Alpha(new Color("ac361d"),a));
  canvas.DrawArc(gem,r,0,Mathf.Tau,18,Alpha(OldGold,a),2,true);
  canvas.DrawPolyline([gem+V(4,-9),gem-V(4,0),gem+V(4,0),gem+V(-4,9)],Alpha(Colors.White,a),3,true);
 }
 void RickertForge(Vector2 anvil,float u,Color ink,float a,bool empty){
  if(u<.49f){
   if(u>.2f)canvas.DrawLine(anvil-V(13,0),anvil+V(18,0),Alpha(empty?Colors.Gray:ink,a*Ease((u-.2f)/.29f)),3,true);
   return;
  }
  float t=(u-.49f)/.51f;
  if(empty){
   // A hammer can land with no eligible card. No upgrade symbol in this case.
   if(t<.52f)IronSparks(anvil,t/.52f,Colors.Gray,a*.56f,3);
   return;
  }
  for(int j=0;j<12;j++){
   float v=Ease(t);
   var speed=V((j%2==0?1:-1)*(32+j*7),-48-j*8);
   var end=anvil+speed*v+V(0,98*t*t);
   var axis=(speed+V(0,196*t)).Normalized();
   canvas.DrawLine(end-axis*(13-11*t),end,Alpha(j%3==0?Colors.White:ink,a*(1-v)),1+j%3,true);
  }
  var stamp=anvil+V(40*Ease(t),-102*Ease(t/.8f));
  BandCard(stamp,.59f*(1-Ease(t/.56f)),ink,a*Ease(t/.21f),true);
 }
 void GastonCall(Vector2 p,float u,Color ink,float a){
  if(u<.46f){
   var origin=p+V(33,-209);
   for(int i=0;i<3;i++){
    float t=(u-.085f*i)/.29f;
    if(t<0||t>=1)continue;
    canvas.DrawArc(origin,19+65*t,-.65f,.55f,17,Alpha(ink,a*Pulse(t)),3-i*.6f,true);
   }
   return;
  }
  float f=Ease((u-.46f)/.54f);
  var finger=p+V(123,-204);
  var dest=V(0,-102);
  var card=finger.Lerp(dest,f)-V(0,88*Pulse(f));
  for(int j=-1;j<=1;j++){
   float v=Math.Max(0,f-.12f);
   var tail=finger.Lerp(dest,v)-V(0,88*Pulse(v));
   canvas.DrawLine(tail+V(0,j*9),card+V(0,j*9),Alpha(ink,a*.65f),2,true);
  }
  BandCard(card,.38f-.62f*f,ink,a,false);
 }
 void BandCard(Vector2 center,float angle,Color ink,float a,bool upgrade,bool down=false){
  var x=Vector2.Right.Rotated(angle)*(down?18:16);
  var y=x.Orthogonal()*1.36f;
  if(!down)y=-y;
  var p=center-x-y;var q=center+x-y;var r=center+x+y;var s=center-x+y;
  canvas.DrawColoredPolygon([p,q,r,s],Alpha(OldNight,a));
  canvas.DrawPolyline([p,q,r,s,p],Alpha(ink,a),2.4f,true);
  if(upgrade){
   canvas.DrawLine(center-x*.62f,center+x*.62f,Alpha(OldGold,a),3,true);
   canvas.DrawLine(center-y*.51f,center+y*.51f,Alpha(OldGold,a),3,true);
  }else{
   canvas.DrawPolyline([center-x*.67f+y*.25f,center,center+x*.67f+y*.25f],Alpha(ink,a),3,true);
   canvas.DrawLine(center,center-y*.55f,Alpha(Colors.White,a),2,true);
  }
 }
}
