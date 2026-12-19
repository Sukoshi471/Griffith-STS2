namespace WhiteHawk;
public sealed partial class Motion {
 // Conrad drives two waves down the ridge. Each local rat surfaces at a
 // fissure, covers a few body lengths on foot and dives. It never travels
 // the entire distance in a single stride or spawns from the victim.
 PlateLoad verminRequest;
 Texture2D verminSheet;
 double firstBurrow=-80;
 public static int RatCel(float stride){
  if(stride<0||stride>=1)return -1;
  return stride switch{<.15f=>0,<.32f=>1,<.52f=>2,<.67f=>3,<.8f=>4,_=>5};
 }
 static readonly Vector2[] ratPins=[new(202,282),new(696,257),new(1237,281),new(216,591),new(741,594),new(1269,594)];
 static readonly Rect2[] ratBoxes=[
  new(8,78,495,218),new(513,71,498,218),new(1026,71,508,224),
  new(3,367,506,243),new(520,361,491,249),new(1025,363,509,247)
 ];
 void DrawScurry(Vector2 basePoint,float u,float z,float opacity){
  int cell=RatCel(u);
  if(cell<0)return;
  var src=ratBoxes[cell];
  var p=ratPins[cell];
  // Paw-to-ground registration. Two exposed strides have a brief flight.
  float arc=Pulse((u-.02f)/.425f)+.68f*Pulse((u-.694f)/.306f);
  float hop=29*z*arc;
  float alpha=opacity*Hold(u,0,.123f,.855f,1);
  float s=z*.281f;
  var origin=basePoint-V(0,hop);
  var box=new Rect2(origin+(src.Position-p)*s,src.Size*s);
  canvas.DrawLine(basePoint-V(21*z,0),basePoint+V(23*z,0),Alpha(ironBlack,.84f*alpha*(1-.33f*arc)),5*z,true);
  // The silver edge separates runners from the blue rubble and boots.
  // Catch the upper contour only. Keep the belly dark and grounded.
  var edge=new Rect2(box.Position+V(-.5f,-1.65f*z),box.Size);
  canvas.DrawTextureRectRegion(verminSheet,edge,src,Alpha(new Color(2.42f,2.35f,2.18f),alpha*.78f));
  canvas.DrawTextureRectRegion(verminSheet,box,src,Alpha(new Color(1.31f,1.22f,1.13f),alpha));
 }
 void RockLip(Vector2 origin,int cel,float scale,float lifted,float alpha){
  if(lifted<.04f)return;
  // Reveal the original cutout behind the earth line. A rising slab
  // keeps its height and rake, even when only the upper edge is seen.
  float height=cel==1?278:202;
  float show=height*lifted;
  var src=new Rect2(5+512*cel,958-show,502,show);
  var box=new Rect2(origin-V(src.Size.X*.53f,show)*scale,src.Size*scale);
  canvas.DrawTextureRectRegion(verminSheet,box,src,Alpha(Colors.White,alpha));
 }
 public static float BreachStride(int wave,int gap,float time){
  float delay=wave==0?.073f+.042f*gap:.006f+.031f*gap;
  return (time-delay)/(wave==0?.254f:.202f);
 }
 void BreachRun(Vector2 start,Vector2 end,int wave,float lead,float alpha){
  if(verminSheet==null||lead<=.013f||start.X<=end.X+120)return;
  float age=wave==0?AfterPalm:(float)(clock-firstBurrow);
  float span=start.X-end.X;
  float depth=wave==0?-9:8;
  // Open the whole seam behind the animals before painting the nearest
  // silhouettes. A later slab must never cut through a runner's skull.
  for(int layer=0;layer<(CourtProof?1:2);layer++)
  for(int j=0;j<5;j++){
   if(layer==1&&j%2!=wave)continue;
   float t=BreachStride(wave,j,age);
   if(t<0||t>=1.21f)continue;
   int seed=114*j+1432*wave;
   float grain=Grain(seed+6);
   float slot=(j+.31f+wave*.25f)*.168f;
   if(slot>lead)continue;
   float z=.87f+grain*.27f;
   var root=start.Lerp(end,slot)+V(0,depth+grain*9);
   // Accelerate over the first leap, then gather and disappear into
   // the next shelf. Stay behind the leading edge of the actual crack.
   float r=Math.Min(.899f,Math.Min(lead,slot+.198f*(t*.68f+Ease(t)*.32f)));
   var pos=start.Lerp(end,r)+V(0,depth+grain*9);
   float height=Hold(t,0,.24f,.51f,1.1f);
   if(layer==1){
    DrawScurry(pos+V(0,wave==0?8:12),t,z,alpha);
    continue;
   }
   RockLip(root+V(12,3),(wave+j)%3,(wave==0?.177f:.148f)*z,height,alpha*.84f);
   if(!CourtProof&&t<.84f){
    float a=t/.84f;
    // Individual shards go up and then fall back under gravity.
    for(int n=0;n<3;n++){
     float v=Grain(seed+n+34);
     float h=(34+42*v)*4*a*(1-a);
     var p=root-V((22+47*v)*a+8*n,h);
     var e=V(1.7f+3.5f*v,0).Rotated(a*(4.5f+n*1.7f));
     var g=e.Orthogonal()*.53f;
     canvas.DrawColoredPolygon([p-e,p+g,p+e,p-g],Alpha(bladeBlue,alpha));
     canvas.DrawLine(p-e,p-g,Alpha(bladeSilver,alpha*.73f),1f,true);
    }
   }
  }
  // Do not open the last slab under the player until the corresponding
  // receipt. Early death can leave the second wave entirely absent.
  if(enemyCount<=wave)return;
  float since=wave==0?(float)(clock-firstBurrow):AfterClash;
  float recoil=1-Ramp(since,.092f,.245f);
  float rise=(.8f+.2f*Pulse(since/.153f))*recoil;
  var lip=end+V(Math.Min(63,span*.095f),wave==0?-5:5);
  RockLip(lip,1,.281f,rise,alpha);
 }
}
