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
   var glint=tip+V(-34,28)*fade;
   canvas.DrawLine(glint+V(4,-3),glint+V(-13,11),Alpha(OldGold,a*Pulse(t/.53f)),3.2f,true);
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
  EnergyCut(gem,a*Pulse(t),OldGold);
 }
 // The same energy value on both routes, held inside a split metal bezel.
 void EnergyCut(Vector2 gem,float a,Color rim){
  if(a<.006f)return;
  var top=gem+V(1,-17);var foot=gem+V(-1,17);
  var l=gem+V(-12,-2);var r=gem+V(12,2);
  canvas.DrawColoredPolygon([top,r,foot,l],Alpha(new Color("632335"),a));
  canvas.DrawColoredPolygon([top,gem,r],Alpha(new Color("ed753e"),a));
  canvas.DrawColoredPolygon([l,gem,foot],Alpha(new Color("bb4732"),a));
  canvas.DrawPolyline([l,top,r],Alpha(rim,a),2,true);
  canvas.DrawPolyline([gem+V(3,-10),gem-V(4,0),gem+V(4,0),gem+V(-4,10)],Alpha(Colors.White,a),2.4f,true);
 }
 void RickertForge(Vector2 anvil,float u,Color ink,float a,bool empty){
  if(u<.49f){
   if(u>.2f)canvas.DrawLine(anvil-V(13,0),anvil+V(18,0),Alpha(empty?Colors.Gray:ink,a*Ease((u-.2f)/.29f)),3,true);
   return;
  }
  float t=(u-.49f)/.51f;
  if(t<0||t>=1)return;
  // A cold strike when no card can be upgraded. On a real upgrade the
  // metal takes on heat at the hammer face, never a second floating card.
  int chips=empty?2:7;
  for(int j=0;j<chips;j++){
   float v=(t-.013f*j)/.82f;
   if(v<0||v>=1)continue;
   float sign=j%3==0?-1:1;
   var velocity=V(sign*(44+7*j),-54-10*(j%4));
   var at=anvil+velocity*v+V(0,129*v*v);
   if(at.Y>anvil.Y+28)continue;
   var tangent=(velocity+V(0,258*v)).Normalized();
   canvas.DrawLine(at-tangent*(11-8*v),at,Alpha(empty?Colors.Gray:j%3==0?Colors.White:OldGold,a*(1-v)),1+j%2,true);
  }
  if(empty)return;
  float heat=a*(1-Ease(t));
  var h=anvil+V(-19,1);
  var point=anvil+V(32,-4);
  canvas.DrawPolygon([h,point,point-V(11,3),h-V(0,5)],
   [Alpha(ink,heat),Alpha(OldGold,.2f*heat),Alpha(OldGold,.73f*heat),Alpha(Colors.White,heat)]);
  canvas.DrawLine(h,h.Lerp(point,Ease(t/.28f)),Alpha(OldGold,heat),2,true);
 }
 void GastonCall(Vector2 p,float u,Color ink,float a){
  // The native draw has the real card and hand destination. Keep this
  // cue attached to the outstretched hand, outside the card fan.
  float f=Ease((u-.34f)/.51f);
  if(f<=0||f>=1)return;
  var finger=p+V(121,-208);
  for(int i=0;i<3;i++){
   float t=Math.Max(0,f-.089f*i);
   if(t<.02f)continue;
   Vector2 Trace(float v)=>finger+V(27+88*v,-9-16*i-43*v+22*v*v);
   var tip=Trace(t);
   var tail=Trace(Math.Max(t-.48f,0));
   var mid=tip.Lerp(tail,.55f);
   var edge=V(0,3.6f-i*.91f);
   canvas.DrawColoredPolygon([tail,mid-edge,tip,mid+edge*.52f],Alpha(i==1?Colors.White:ink,a*Pulse(t)));
  }
 }
}
