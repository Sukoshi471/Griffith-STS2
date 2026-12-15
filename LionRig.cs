namespace WhiteHawk;

// Precompute the short ink-silhouette passage between the two painted poses.
// Positions are in body space around the hips. Y increases towards the ground.
public static class LionRig {
 public const float Takeoff=.070f, Contact=.350f, Beat=.115f, Duration=.56f;
 public const int Samples=18;
 public record Panel(Vector2[] Points,Color Ink);
 public record Pose(Panel[] Art,Vector2 Head,Vector2 Hand,Vector2 Tip,Vector2 Knee);
 public static readonly Pose[] Keys=Enumerable.Range(0,Samples+1).Select(i=>Build(i/(float)Samples)).ToArray();
 public sealed class Batch {
  public readonly int[] Indices;
  public readonly Vector2[] Points;
  public readonly Color[] Colors;
  public Batch(Pose pose){
   List<int> triangles=new();
   List<Vector2> vertices=new();
   List<Color> colors=new();
   foreach(var panel in pose.Art){
    int first=vertices.Count;
    for(int i=0;i<panel.Points.Length;i++){
     vertices.Add(panel.Points[i]);colors.Add(panel.Ink);
     if(i>=2){triangles.Add(first);triangles.Add(first+i-1);triangles.Add(first+i);}
    }
   }
   Indices=triangles.ToArray();Points=vertices.ToArray();Colors=colors.ToArray();
  }
 }
 public static readonly Batch[] Meshes=Keys.Select(k=>new Batch(k)).ToArray();
 public static float Hit(int i)=>Contact+i*Beat;
 public static int LandingPose(float sec,int hits){
  float beat=Math.Max(0,sec-Contact)/Beat;
  if(beat>=hits+.28f)return 116;
  if(beat>=hits-.32f)return 114;
  float local=beat-MathF.Floor(beat);
  return local<.32f||local>.96f?112:local<.68f?113:115;
 }
 public static Vector2 LandingFoot(float sec,int hits,Vector2 aim){
  float t=Math.Clamp((sec-Hit(hits-1)-.038f)/.095f,0,1);
  return new Vector2(aim.X-142,Mathf.Lerp(aim.Y+141,10,t*t*(3-2*t)));
 }
 // Negative frame numbers encode airborne key n as -1-n. All positions are canvas-local.
 public static int Frame(float sec,int hits)=>sec<Takeoff?(sec<.04f?108:109):
  sec<Contact?-1-Index(Phase(sec)):LandingPose(sec,hits);
 public static Vector2 Anchor(float sec,int hits,Vector2 aim)=>sec<Takeoff?new(48,10):
  sec<Contact?Center(sec,aim):LandingFoot(sec,hits,aim);
 public static float Phase(float sec)=>Math.Clamp((sec-Takeoff)/(Contact-Takeoff),0,1);
 public static float Lift(float t)=>4*149*t*(1-t);
 public static int Index(float t)=>Math.Clamp((int)MathF.Round(t*Samples),0,Samples);
 public static Vector2 Center(float sec,Vector2 aim){
  float t=Phase(sec);
  float advance=t*(1.2f-.2f*t);
  return new Vector2(Mathf.Lerp(48,aim.X-142,advance),Mathf.Lerp(-104,aim.Y+8,t)-Lift(t));
 }
 static Vector2 Dir(float a)=>new(MathF.Cos(a),MathF.Sin(a));
 static Pose Build(float t){
  var art=new List<Panel>(92);
  float tuck=MathF.Sin(Mathf.Pi*t);
  // Extension at both ends slows the roll. The tucked knees speed it up near the apex.
  float spin=Mathf.Tau*(t-.065f*MathF.Sin(Mathf.Tau*t));
  Vector2 R(float x,float y)=>new Vector2(x,y).Rotated(spin);
  Vector2 Axis(float a)=>Dir(spin+a);
  Color black=new("0d0b11"),shadow=new("231c23"),steel=new("40383e"),rim=new("897779"),hot=new("ff542f");
  void Shape(Color ink,params Vector2[] pts)=>art.Add(new(pts,ink));
  void Segment(Vector2 a,Vector2 b,float w,float end,Color ink){
   Vector2 side=(b-a).Normalized().Rotated(Mathf.Pi*.5f);
   Shape(ink,a+side*w,a-side*w,b-side*end,b+side*end);
  }
  void Armor(Vector2 a,Vector2 b,float w,int plates){
   Segment(a,b,w+2,w*.6f,black);
   for(int j=0;j<plates;j++){
    float u=j/(float)plates;
    Vector2 start=a.Lerp(b,u),end=a.Lerp(b,u+.86f/plates);
    float width=w*(1-.38f*u);
    Segment(start,end,width,width*.8f,j%2==0?shadow:steel);
    Segment(start,start.Lerp(end,.17f),width,width*.92f,rim);
    Segment(start,end,width*.56f,width*.35f,black);
   }
  }
  Vector2 hip=R(0,0),neck=R(21+24*tuck,-78+24*tuck),head=neck+R(16,-17);
  // The ragged cape follows the shoulder with a delayed arc and trails opposite the dash.
  for(int j=0;j<6;j++){
   Vector2 root=neck+R(-10,j*5);
   Vector2 mid=root+Dir(spin-.52f+2.67f-j*.13f)*52+new Vector2(-31,2);
   Vector2 end=mid+Dir(spin-1.2f+2.6f-j*.22f)*46+new Vector2(-63,j*8-21);
   Segment(root,mid,16,13,j%2==0?shadow:black);
   Segment(mid,end,13,0,j%2==0?shadow:black);
   Segment(mid,end,1,0,j%2==0?steel:shadow);
  }
  Vector2 knee=default;
  for(int side=-1;side<=1;side+=2){
   float flex=side>0?-.16f-.59f*tuck:1.83f-1.63f*tuck;
   Vector2 top=hip+R(side*9,0);
   Vector2 joint=top+Axis(flex)*55;
   Vector2 ankle=joint+Axis(flex+1.87f+.57f*tuck)*59;
   if(side==1)knee=joint;
   Armor(top,joint,19,3);Armor(joint,ankle,14,3);
   Shape(black,joint+R(0,-16),joint+R(21,-8),joint+R(5,14),joint+R(-15,5));
   Shape(steel,joint+R(-8,-10),joint+R(18,-7),joint+R(4,1));
   Segment(ankle,ankle+Axis(flex+.55f)*31,11,4,black);
  }
  Armor(hip,neck,31,5);
  for(int j=0;j<4;j++){
   var basePt=neck+R(-20,10+j*7);
   Shape(black,basePt+R(-36,5+j*3),basePt+R(14,-8),basePt+R(12,13));
   Shape(steel,basePt+R(-36,5+j*3),basePt+R(14,-8),basePt+R(10,-4));
  }
  Vector2 H(float x,float y)=>head+R(x,y);
  Shape(black,H(-36,-35),H(13,-18),H(40,4),H(19,24),H(-12,18));
  Shape(steel,H(-30,-30),H(7,-17),H(33,1),H(3,-6));
  for(int j=0;j<5;j++)Shape(rim,H(17+j*4,10),H(20+j*4,9),H(19+j*4,16-j));
  Vector2 shoulder=neck+R(-9,12);
  // Grip is solved with a two-link arm. Keep the blade outside the torso through the roll.
  float reach=72-21*tuck;
  // Turn toward the viewer on extension. Match the foreshortened painted contact pose.
  float drop=Math.Clamp((t-.72f)/.28f,0,1);
  drop=drop*drop*(3-2*drop);
  float projection=1-.34f*drop;
  Vector2 Project(Vector2 v)=>new(v.X*projection,v.Y);
  Vector2 hand=shoulder+Project(Axis(-1.49f+1.66f*t*t+.44f*drop)*reach);
  float angle=-2.89f+2.94f*MathF.Pow(t,4)+.037f*drop;
  Vector2 along=Axis(angle),normal=along.Rotated(Mathf.Pi*.5f);
  Vector2 B(float x,float y)=>hand+Project(along*x+normal*y);
  Segment(B(-39,0),B(28,0),5,5,black);
  Segment(B(18,-21),B(18,21),5,4,rim);
  Shape(black,B(23,-19),B(165,-14),B(193,0),B(165,14),B(23,19));
  Shape(steel,B(25,-16),B(165,-12),B(190,0),B(25,0));
  Shape(rim,B(25,12),B(187,0),B(165,10),B(25,16));
  Segment(B(26,-16),B(166,-12),1.5f,1,t>.66f?hot:rim);
  for(int j=0;j<2;j++){
   Vector2 start=shoulder+R(10-j*13,0),grip=B(9-j*19,0);
   Vector2 dir=grip-start;
   Vector2 elbow=(start+grip)*.5f+dir.Normalized().Rotated(Mathf.Pi*.5f)*MathF.Sqrt(Math.Max(0,47*47-dir.LengthSquared()*.25f));
   Armor(start,elbow,15,2);Armor(elbow,grip,12,3);
  }
  Shape(hot,H(2,-4),H(29,5),H(12,4));
  Shape(Colors.White,H(11,-1),H(23,3),H(12,2));
  return new(art.ToArray(),head,hand,B(193,0),knee);
 }
}
