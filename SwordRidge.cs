namespace WhiteHawk;
public sealed partial class Motion {
 // One transient drawing surface in the combat room, behind both companies.
 // No exports, no material or texture changes on base-game nodes.
 static readonly Color ridgeDark=new("161526"),ridgePale=new("ffe7bf");
 const float Hollow=-75;
 static float Skyline(float x,float d)=>-177+62*d+MathF.Sin(x*.0063f+1.13f*d)*41+MathF.Sin(x*.024f)*6;
 static float SwordLean(int i,float time,float distance,float rise,int remaining){
  float loose=1-Ramp(time,.064f+distance*.32f,.44f+distance*.33f);
  float swing=MathF.Sin(37*time+5*i)*loose;
  float sag=Pulse((time-.48f-.46f*distance)/.39f);
  float strain=remaining<0?0:Ramp(rise,.26f+distance*.21f,.71f+distance*.23f);
  return .11f*swing+.18f*sag+.49f*strain;
 }
 void Slope(float x1,float y1,float x2,float y2,Color a,Color b){
  ridge.DrawPolygon([V(x1,y1),V(x2,y1),V(x2,y2),V(x1,y2)],[a,a,b,b]);
 }
 // The broken sword is the anchor of the last thread. A single contact
 // point for projected shadow, next-turn slack and the eventual release.
 // Sword feet stay put. Only the haft rotates with the tension. A short,
 // critically damped return is followed by a single visible springback.
 static Vector2 HillRoot(int i)=>i switch{0=>V(-312,36),1=>V(399,11),_=>V(-329,-88)};
 public static float HaftLoad(int i,float rise,int left,int before,float age,float final){
  if(left<0)return 0;
  if(i<left){
   // The far seam lands first. The nearest is the one that lasts.
   float a=rise-.393f-.103f*(2-i);
   return Ramp(a,.119f,.282f)+.076f*Pulse((a-.265f)/.11f);
  }
  if(i>=before)return 0;
  if(final>=0&&i==0)age=final;
  if(age<=0)return 1;
  if(age>=.417f)return 0;
  return 1-Ramp(age,.034f,.205f)-.37f*Pulse((age-.087f)/.194f)+.113f*Pulse((age-.27f)/.147f);
 }
 Vector2 HillHilt(int i){
  var root=HillRoot(i);
  float len=i switch{0=>154,1=>207,_=>146};
  float lean=i switch{0=>-.188f,1=>.182f,_=>.041f};
  float age=(float)(clock-threadChange);
  float doom=IsDoom?KnotAge(i,true,enemyCount,AfterClash,enemyAccepting?0:AfterDoom,age):-1;
  float tension=HaftLoad(i,RiseTime,threads,former,age,doom);
  float ring=.053f*MathF.Sin(45*OpeningTime+1.4f*i)*(1-Ramp(OpeningTime,.11f,.62f));
  lean+=ring+(i switch{0=>.374f,1=>-.392f,_=>.302f})*tension;
  return root+V(MathF.Sin(lean),-MathF.Cos(lean))*len;
 }
 static readonly int[] hiltProngs=[259,768,1276],hiltHeights=[309,309,309];
 PlateLoad hiltRequest;
 Texture2D hiltSheet;
 void DrawHilt(int i){
  var foot=HillRoot(i);var guard=HillHilt(i);
  if(hiltSheet==null){
   NotchedBlade(ridge,foot,guard,i==2?.68f:1,ridgeDark);
   return;
  }
  var d=guard-foot;
  // Pin the crossguard rather than the centre of the texture. Sink the
  // jagged end into the earth. The tilt rotates about a fixed root.
  float scale=d.Length()/(913-hiltHeights[i]);
  var src=new Rect2(i*512+9,6,494,907);
  Color steel=i switch{0=>new("d2d1e9"),1=>new("b6b5cd"),_=>new("9395bc")};
  if(CourtProof)steel=new("57516b");
  if(releasedHill)steel=steel.Lerp(new Color("fff6e6"),DawnLight*.84f);
  var anchor=V(hiltProngs[i],913);
  var dst=new Rect2((src.Position-anchor)*scale,src.Size*scale);
  ridge.DrawSetTransform(foot,d.Angle()+MathF.PI*.5f);
  ridge.DrawTextureRectRegion(hiltSheet,dst,src,steel);
  ridge.DrawSetTransform(Vector2.Zero);
  var side=V(i==2?23:34,0);
  var tip=foot+V(0,3);
  var clear=Alpha(ridgeDark,0);
  ridge.DrawPolygon([foot-side,tip-V(0,7),foot+side,tip+V(0,3)],[clear,ridgeDark,clear,ridgeDark]);
 }
 static void NotchedBlade(Node2D layer,Vector2 root,Vector2 cross,float scale,Color tint){
  var d=(cross-root).Normalized();var n=d.Orthogonal();var m=root.Lerp(cross,.52f);var b=n*scale;
  var steel=tint.Lerp(ridgePale,.24f);
  layer.DrawColoredPolygon([root+b*6,cross+b*9,cross-b*9,m-b*8+d*10,m-b*3,m-b*8-d*11,root-b*7],tint);
  layer.DrawColoredPolygon([root+b*6,cross+b*9,cross+b*5],steel);
  layer.DrawLine(cross,cross+d*(37*scale),tint,10*scale,true);
  layer.DrawLine(cross+b*34,cross-b*34,tint,8*scale,true);
  layer.DrawCircle(cross+d*(39*scale),scale*9,tint);
  layer.DrawLine(cross+b*32+d*4*scale,cross+b*9+d*4*scale,steel,2*scale,true);
 }
 void FingerSpurs(float t){
  // Five sharply separated outcrops. The one at Hollow never bears a body.
  float roll=Ramp(t,FifthFirst?0:.52f,FifthFirst?.66f:1.38f);
  for(int j=0;j<5;j++){
   float x=Hollow+(j-2)*166;
   float length=j switch{0=>177,1=>325,2=>449,3=>347,_=>229};
   float k=Ramp(roll,.08f*Math.Abs(j-2),1);
   if(k<.004f)continue;
   var basePt=V(Hollow+(x-Hollow)*.79f,-129);
   var crown=V(x+(j-2)*k*27,-160-(length-75)*k);
   float w=62-9*Math.Abs(j-2);
   Color value=j==2?new("ffefd1"):new("836674");
   value=Alpha(value,k);
   // Convex segments also when the near edge is almost flat.
   var axis=(crown-basePt).Normalized();var across=V(1,0);
   axis=V(axis.X*.58f,-1);
   Vector2 a=basePt-V(w+83,0),b=basePt+V(w+83,0);
   var l=crown-across*w;var r=crown+across*w;
   var root=basePt+V(0,92);
   ridge.DrawColoredPolygon([a+V(0,92),l,r,b+V(0,92)],value);
   ridge.DrawColoredPolygon([a+V(0,92),l,crown,root],value.Darkened(.17f));
   var cap=crown+axis*w*.79f;
   ridge.DrawColoredPolygon([l,l+axis*w*.4f+across*w*.13f,cap-across*w*.36f,cap+across*w*.36f,r+axis*w*.4f-across*w*.13f,r],value);
   if(k>.82f){
    for(int rib=1;rib<=3;rib++){
     var p=crown.Lerp(basePt,rib*.222f);
     ridge.DrawPolyline([p-V(w-4,11),p+V(0,9),p+V(w-12,0)],value.Darkened(.21f),4);
    }
   }
  }
 }
 void SwordRow(int row,float t){
  float d=row/3f;
  Color ink=row switch{0=>new("8b7278"),1=>new("645466"),2=>new("403750"),_=>new("29263a")};
  int step=11+row*9;
  float previous=0;
  for(int i=-1750;i<820;i+=step){
   float seed=i*51.524f+row*49;
   float jitter=MathF.Sin(seed);
   float x=i+jitter*step*.53f;
   float mound=Pulse((t-1.24f+MathF.Abs(x+175)*.00056f)/.52f)*MathF.Max(0,1-MathF.Abs(x+175)*.003f);
   float y=Skyline(x,d)+mound*32;
   if(i!=-1750)ridge.DrawColoredPolygon([V(i-step-2,previous),V(i+1,y),V(i+1,590),V(i-step-2,590)],ink);
   previous=y;
   var root=V(x,y+5);
   float beta=Ramp(-x,-290,1500);
   float angle=jitter*.22f+SwordLean(i,t,beta,RiseTime,threads)*(x<Hollow?1:-1);
   float h=(25+8*MathF.Sin(seed*.32f))*(.74f+1.72f*d);
   float width=1.6f+2.35f*d;
   var shaft=V(MathF.Sin(angle),-MathF.Cos(angle));
   var guard=shaft.Orthogonal()*h*.159f;
   var point=root+shaft*h;
   ridge.DrawLine(root,point+shaft*h*.24f,ink,width);
   ridge.DrawLine(point-guard,point+guard,ink,width*.88f);
   if(row==3){
    ridge.DrawCircle(point+shaft*h*.24f,3.4f,ink);
    ridge.DrawLine(root+shaft.Orthogonal()*2,point+shaft.Orthogonal()*2,Alpha(ridgePale,.28f),1.3f);
   }
  }
 }
 void AcrossTheSlope(float t){
  // Its shadow climbs the ground first. Each broken segment bends with
  // the underlying hill rather than sliding a full-screen matte.
  float travel=Ramp(t,FifthFirst?.1f:.43f,FifthFirst?.94f:1.26f);
  float amount=Hold(t,0,.53f,1.18f,2.14f);
  if(amount<.01f)return;
  for(int j=0;j<5;j++){
   float q=-90+(j-2)*66;
   float reach=travel*(1000-163*Math.Abs(j-2));
   var p=V(q,-133);var r=V(q-reach,10+(j-2)*28);
   var v=(r-p).Orthogonal().Normalized();
   float w=14+(2-Math.Abs(j-2))*4;
   for(int i=0;i<19;i++){
    var a=p.Lerp(r,i/19f);var b=p.Lerp(r,(i+1)/19f);
    a.Y+=8*MathF.Sin(i*.57f);b.Y+=8*MathF.Sin((i+1)*.57f);
    ridge.DrawColoredPolygon([a+v*w,b+v*w,b-v*w,a-v*w],Alpha(ridgeDark,.6f*amount));
   }
  }
 }
 // Cast light runs along the ground from the actual feet, rather than
 // erecting a vertical slab in the gap. The lower edges are soft. The two
 // halves recoil to opposite ends of the same projection at the break.
 // The reflected sky and the shadow share a single piecewise slope.
 // Height is measured from the actual hooves or folded robe. Reconstruct
 // projection rays from the same atlas region used for the living rider.
 public static float FoldedRoad(float u,float length){
  u=Math.Clamp(u,0,1);
  return (146*u-45*u*u+2.4f*MathF.Sin(u*14)*Pulse(u))*Ramp(length,65,481);
 }
 static Vector2 RoadPoint(Vector2 start,Vector2 end,float u)=>
  start.Lerp(end,u)+V(0,FoldedRoad(u,end.X-start.X));
 public static Vector2 CastOnRoad(Vector2 start,Vector2 end,float u,float side){
  // Saddle and head cast beyond the feet towards the bank, while the
  // lower legs keep the perspective of the party's ground plane.
  // Keep the leg and shoulder rays parallel until the projected length
  // exceeds the half-width. Otherwise a narrow first strip can fold
  // through itself as its right edge races past its left edge.
  float pitch=Ramp(end.X-start.X,147,529);
  return RoadPoint(start,end,u)+V(.77f-.19f*u*pitch,-(.184f+.095f*pitch)*(.82f+.18f*u*pitch))*side;
 }
 void ProjectRider(Vector2 start,Vector2 end,int[] cel,Texture2D image,float force,float cut,bool mounted){
  if(force<=.012f||image==null||end.X-start.X<24)return;
  var tex=image.GetSize();
  float h=cel[5]-cel[1];
  float left=cel[0]+1,right=cel[0]+cel[2]-1;
  float scale=witness.woundHeight/cel[3]*(mounted?.88f:1.24f);
  float x0=(left-cel[4])*scale,x1=(right-cel[4])*scale;
  var black=new Color("070717");
  // Keep the beam on the ground through the snap. Both the near and
  // distant stubs retreat from the break. All moving ends are feathered.
  void Segment(float a,float b){
   if(b-a<.012f)return;
   const int samples=11;
   float Sharp(float u)=>.89f*force*(1-.35f*u)*
     (cut>0?.52f+.48f*Ramp(Math.Min(u-a,b-u),0,.037f):1);
   float Uv(float u)=>(cel[5]-h*u)/tex.Y;
   Vector2 pa=CastOnRoad(start,end,a,x0),pb=CastOnRoad(start,end,a,x1);
   float ya=Uv(a);var ca=Alpha(black,Sharp(a));
   for(int j=1;j<=samples;j++){
    float u=Mathf.Lerp(a,b,(float)j/samples);
    var qa=CastOnRoad(start,end,u,x0);
    var qb=CastOnRoad(start,end,u,x1);
    var color=Alpha(black,Sharp(u));float yb=Uv(u);
    ridge.DrawPolygon([pa,pb,qb,qa],[ca,ca,color,color],
        [V(left/tex.X,ya),V(right/tex.X,ya),V(right/tex.X,yb),V(left/tex.X,yb)],image);
    pa=qa;pb=qb;ya=yb;ca=color;
   }
  }
  if(cut<=0)Segment(0,.996f);
  else{
   Segment(0,.52f*(1-cut));
   Segment(.52f+.476f*cut,.996f);
  }
 }
 void RakingLight(Vector2 start,Vector2 end,float strength,float crest){
  if(end.X-start.X<42||strength<.01f)return;
  const int n=13;
  Color pale=new("c4cde1"),none=Alpha(pale,0);
  var p=start;var w=V(0,55);
  float a=0;
  for(int i=1;i<=n;i++){
   float u=(float)i/n;
   var q=RoadPoint(start,end,u);
   var r=V(0,54+52*Pulse(u)+45*u);
   float b=Ramp(u,0,.21f)*(.14f+.13f*Pulse(u)+.062f*crest)*strength*(1-Ramp(u,.86f,1));
   var l=Alpha(pale,a);var h=Alpha(pale,b);
   ridge.DrawPolygon([p-w,p,q,q-r],[none,l,h,none]);
   ridge.DrawPolygon([p,p+w,q+r,q],[l,none,none,h]);
   p=q;w=r;a=b;
  }
 }
 void TetherShadow(float t){
  if(witness?.wounded==null||t<1.443f||t>=2.64f)return;
  float pull=Ramp(t,1.443f,2.108f),sever=Ramp(t,2.323f,2.64f);
  if(pull<.007f||sever>=1)return;
  var foot=WitnessFoot();
  bool mounted=witness.woundHeight>250;
  float turn=Ramp(pull,.68f,1);
  var ankle=foot.Lerp(V(Hollow+3,-35),pull);
  var cel=WoundRect(mounted,witness.HeldReins(0));
  var plate=RebirthSheet(mounted?3:2);
  var force=Ramp(pull,.039f,.316f);
  RakingLight(foot,ankle,force*(1-Ramp(sever,.17f,1)),turn);
  ProjectRider(foot,ankle,cel,plate,force*(1-Ramp(sever,.49f,1)),sever,mounted);
  if(turn<.01f||plate==null)return;
  // The convex bank catches the crest of the shadow, but never detaches
  // it from the caster while the ground is still connected.
  var spine=new Transform2D(V(.81f,.015f),V(-.209f+.15f*turn,.677f*turn+.179f),ankle+V(2,22-9*turn-15*sever));
  var shadow=new Color(.044f,.038f,.083f,.84f*turn*(1-sever));
  float scale=witness.woundHeight*(mounted?.675f:.91f)/cel[3];
  var pin=V(cel[0]-cel[4],cel[1]-cel[5]+7);
  var box=new Rect2(pin*scale,V(cel[2],cel[3])*scale);
  ridge.DrawSetTransformMatrix(spine);
  ridge.DrawTextureRectRegion(plate,box,new Rect2(cel[0],cel[1],cel[2],cel[3]),shadow);
  ridge.DrawSetTransform(Vector2.Zero);
 }
 void PaintRidge(){
  try{
   if(tree==null||!entered||broken)return;
   float t=OpeningTime;
   if(backdrop!=null)StormHill(t);
   else {
   Slope(-2800,-1400,1550,-700,ridgeDark,ridgeDark);
   Slope(-2800,-700,1550,-145,ridgeDark,new Color("f5c49d"));
   Slope(-2800,-145,1550,900,new Color("f5c49d"),ridgeDark);
   FingerSpurs(t);
   for(int row=0;row<4;row++)SwordRow(row,t);
   Slope(-2800,-18,1550,493,new Color("463c50"),ridgeDark);
   }
   KeepOnRidge();
   LastWrit();
   AcrossTheSlope(t);
   for(int i=0;i<3;i++)DrawHilt(i);
   TetherShadow(t);
  }catch(Exception e){Warn(e);}
 }
}
