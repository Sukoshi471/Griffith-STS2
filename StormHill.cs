namespace WhiteHawk;
public sealed partial class Motion {
 Texture2D backdrop;
 static readonly Color bladeBlue=new("26263b"),bladeSilver=new("bdbcd0"),hillWarm=new("ef9b7e");
 double dawnAt=-80,foldAt=-80;
 float ReleaseAge=>(float)(clock-dawnAt);
 float Redirection=>(float)(clock-foldAt);
 bool releasedHill;
 static void HillTrace(string text){
  if(clawTrace)GD.Print($"[WhiteHawk/hill] {text} frame={Engine.GetProcessFrames()} us={Godot.Time.GetTicksUsec()}");
 }
 internal static void ReleaseOnDeath(Creature actor)=>Try(actor,m=>{
  if(m.form!=5||m.releasedHill||!actor.IsDead)return;
  m.dawnAt=m.clock;m.releasedHill=true;
  m.dead=m.clock;m.next=0;
  m.former=m.threads;m.threadChange=m.clock;m.threads=0;
  m.canvas.QueueRedraw();HillTrace("victory");
 });
 internal static void BendRow(Creature actor)=>Try(actor,m=>{
  if(m.form!=5)return;
  m.foldAt=m.clock;m.next=0;
 });

 float DawnLight=>releasedHill?Ramp(ReleaseAge,.04f,.82f):0;

 void StormHill(float t){
  // Overscan by the same factor along both axes. Track the high summit
  // and the horizon in the painted plate, not window pixel coordinates.
  var inverse=ridge.GetGlobalTransformWithCanvas().AffineInverse();
  var left=inverse*Vector2.Zero;
  var right=inverse*ridge.GetViewportRect().Size;
  var screen=(right-left).Abs();
  float push=Hold(t,.51f,1.47f,1.56f,2.43f);
  float k=Math.Max(screen.X/backdrop.GetWidth(),screen.Y/backdrop.GetHeight());
  var size=backdrop.GetSize()*k*(1.022f+.029f*push);
  var origin=left-(size-screen)*V(.6f,.83f)+V(0,8*push);
  if(clearRoad==null||DawnLight<1)ridge.DrawTextureRect(backdrop,new Rect2(origin,size),false,new Color("e8e5f3"));
  Vector2 Mark(float x,float y)=>origin+size*V(x,y);
  // Same camera, floor and blade positions. Day breaks at the vacant
  // finger first. Nothing crosses the party as a fullscreen overlay.
  if(clearRoad!=null&&DawnLight>=1)ridge.DrawTextureRect(clearRoad,new Rect2(origin,size),false);
  else if(clearRoad!=null&&DawnLight>.001f){
   float O(float x,float y){
    float distance=MathF.Min(1,(V(x,y)-V(.65f,.25f)).Length()*1.45f);
    return Ramp(DawnLight,distance*.48f,.49f+.5f*distance);
   }
   const int nx=12,ny=6;
   for(int i=0;i<nx;i++)for(int j=0;j<ny;j++){
    var a=V(i/(float)nx,j/(float)ny);
    var c=V((i+1)/(float)nx,(j+1)/(float)ny);
    var b=V(c.X,a.Y);var d=V(a.X,c.Y);
    Color Lit(Vector2 p)=>Alpha(Colors.White,O(p.X,p.Y));
    ridge.DrawPolygon([origin+size*a,origin+size*b,origin+size*c,origin+size*d],
      [Lit(a),Lit(b),Lit(c),Lit(d)],[a,b,c,d],clearRoad);
   }
  }
  var sun=Mark(.645f,.115f+.168f*DawnLight);
  var vacancy=V(Hollow,-14);
  // Leave the central spur in the light. The other shadows move in
  // screen depth at the feet of their own occupants.
  for(int i=0;i<5;i++){
   if(i==2)continue;
   var start=i switch{0=>Mark(.518f,.193f),1=>Mark(.585f,.185f),3=>Mark(.706f,.204f),_=>Mark(.78f,.202f)};
   float enter=Ramp(t,.26f+.091f*i,.84f+.14f*i);
   float leave=releasedHill?Ramp(ReleaseAge,.064f*i,.33f+.063f*i):0;
   var end=start.Lerp(V(Hollow+(i-2)*148,-58),enter*(1-leave));
   if(end.DistanceSquaredTo(start)<2)continue;
   Color umbra=new(.066f,.034f,.094f,.44f*enter*(1-leave));
   var feather=Alpha(umbra,0);
   Vector2 m=V(17,0),b=V(68,0);
   ridge.DrawPolygon([start-m,start,end,end-b],[feather,umbra,umbra,feather]);
   ridge.DrawPolygon([start,start+m,end+b,end],[umbra,feather,feather,umbra]);
  }
  float strain=threads<0?0:Ramp(RiseTime,.33f,.76f);
  float lockIn=threads==0?Ramp((float)(clock-threadChange),0,.33f):0;
  float slit=Hold(t,.59f,1.35f,2.4f,2.8f);
  float exposure=Math.Clamp(.09f+.36f*slit+.12f*strain+.3f*DawnLight,0,1);
  var bright=Alpha(threads>=0&&DawnLight<.12f?hillWarm:ridgePale,exposure);
  var mist=Alpha(bright,0);
  float spread=(91+DawnLight*152)*(1-.73f*lockIn*(1-DawnLight));
  Vector2 cap=V(8+DawnLight*34,0),toe=V(spread,0);
  ridge.DrawPolygon([sun-cap,sun,vacancy,vacancy-toe],[mist,Alpha(bright,exposure*.3f),bright,mist]);
  ridge.DrawPolygon([sun,sun+cap,vacancy+toe,vacancy],[Alpha(bright,exposure*.3f),mist,mist,bright]);
  // Broken rows follow the ledge. Leave gaps at the actual hero and boss
  // silhouettes instead of putting a continuous black fence behind them.
  for(int row=0;row<3;row++)DrawSteel(row,t,push);
  if(DawnLight>0){
   var high=Alpha(ridgePale,.22f*DawnLight);var edge=Alpha(high,0);
   var hero=WitnessFoot();
   var ground=hero+V(0,31);
   var soft=Alpha(high,.08f*DawnLight);
   var head=Alpha(high,.062f*DawnLight);
   ridge.DrawPolygon([sun-cap,sun,ground,ground-V(458,0)],[edge,head,high,edge]);
   ridge.DrawPolygon([sun,sun+cap,ground+V(395,0),ground],[head,edge,edge,high]);
   var after=ground+V(-118,150);
   ridge.DrawPolygon([ground-V(458,0),ground,after,after-V(527,0)],[edge,high,soft,edge]);
   ridge.DrawPolygon([ground,ground+V(395,0),after+V(397,0),after],[high,edge,edge,soft]);
  }
 }
 static float Grain(int n){
  uint x=(uint)n*747796405u+2891336453u;
  x=((x>>((int)(x>>28)+4))^x)*277803737u;
  return ((x>>22)^x)/(float)uint.MaxValue;
 }
 void DrawSteel(int row,float t,float shift){
  float d=row*.5f;
  int count=row==0?146:row==1?85:46;
  Color steel=bladeBlue.Lerp(ridgeDark,d);
  steel.A=.45f+.45f*d;
  float rise=RiseTime,mirror=MirrorTension,fold=Redirection;
  for(int i=0;i<count;i++){
   int seed=i*11+521*row;
   float q=Grain(seed+23),j=Grain(seed+96);
   float x=(i+q)*2170/count-1570+shift*(i-count*.5f)*.21f*(1-d);
   if(MathF.Abs(x-Hollow)<49+19*d)continue; // Clear the aisle down to the real blade line.
   float y=-111+35*d+16*MathF.Sin(x*.0095f+row*.74f)+j*14;
   float lift=Ramp(t,.25f+.33f*j,.86f+.14f*j);
   float h=(18+q*q*31)*(1.05f+.96f*d);
   float distance=Math.Clamp((Hollow-x)/1410f,0,1);
   float angle=.55f*(Grain(seed+231)-.5f);
   float tension=SwordLean(i,t,distance,rise,threads);
   float release=releasedHill?Ramp(ReleaseAge,distance*.45f,.2f+distance*.45f):0;
   float strike=Pulse((t-.77f-MathF.Abs(x+175)*.0012f)/.35f);
   float overturn=fold<.58f?BuckleRow(fold,distance):0;
   float reflection=Math.Max(.29f*mirror,overturn)*Hold(distance,0,.13f,.7f,1);
   float sweep=Pulse((t-.17f-.73f*distance)/.19f);
   float heave=GroundWave(x);
   float incline=.25f*heave+tension*(1-release)-.27f*Pulse(release)+strike*.27f-1.35f*reflection;
   angle+=(x>Hollow?-1:1)*incline;
   var root=V(x,y+strike*9-12*heave);
   var shaft=V(MathF.Sin(angle),-MathF.Cos(angle));
   var guard=shaft.Orthogonal()*h*.155f;
   var cross=root+shaft*h;
   float width=1.37f+1.56f*d;
   ridge.DrawLine(root,cross+shaft*h*.244f,steel,width);
   ridge.DrawLine(cross-guard,cross+guard,steel,width*.87f);
   if(d>.75f||sweep>.02f||release>.01f||reflection>.1f){
    float flash=.14f*lift+.46f*sweep+.36f*Pulse(release);
    if(reflection>.1f)flash+=.44f*reflection*(.46f+.54f*q);
    ridge.DrawLine(cross-guard,cross+guard*.74f,Alpha(bladeSilver,flash),1.06f);
    ridge.DrawLine(root,cross,Alpha(bladeSilver,flash*.84f),.76f);
   }
  }
 }
}
