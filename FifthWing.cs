namespace WhiteHawk;

public sealed partial class Motion {
 // Both wings are traced in the 1024 x 508 eclipse print. Turn back
 // inside its crop to finish each outer scallop. The joints remain
 // behind the actor and the two cuts stop short of the painted hands.
 sealed class FifthPinion {
  public readonly Vector2[] vertices,uv;
  readonly float[] delay;
  public FifthPinion(Vector2 anchor,int horn,int tip,params Vector2[] outline){
   vertices=Array.ConvertAll(outline,p=>p-anchor);
   uv=Array.ConvertAll(outline,p=>p/V(1024,508));
   delay=new float[outline.Length];
   Array.Fill(delay,-1);
   float arc=0;
   delay[horn]=0;
   for(int i=horn+1;i<=tip;i++){
    arc+=outline[i].DistanceTo(outline[i-1]);
    delay[i]=arc;
   }
   for(int i=horn;i<=tip;i++)delay[i]=.067f+.196f*delay[i]/arc;
  }
  public void Light(Color[] colors,float age,float ink){
   // Warm the engraved membrane as its crest clears the folded wing.
   // Texture and its dark hatching stay visible through the entire pass.
   for(int j=0;j<vertices.Length;j++){
    float glint=delay[j]<0?0:Pulse((age-delay[j])/.188f);
    colors[j]=new Color(1+.96f*glint,1+.50f*glint,1+.39f*glint,ink);
   }
  }
 }
 static readonly FifthPinion[] fifthPinions=[
  new(V(363,191),13,28,
   V(362,192),V(348,189),V(333,182),V(320,173),V(306,157),V(295,142),
   V(286,123),V(280,103),V(277,85),V(279,63),V(284,47),V(293,27),
   V(303,16),V(316,6),V(298,3),V(273,4),V(242,7),V(214,14),
   V(188,21),V(154,32),V(117,46),V(88,58),V(65,69),V(45,82),
   V(31,98),V(20,116),V(12,137),V(6,162),V(3,190),V(12,177),
   V(19,173),V(26,174),V(32,181),V(34,195),V(31,215),V(24,239),
   V(15,261),V(4,295),V(12,283),V(19,280),V(26,286),V(32,301),
   V(35,320),V(33,352),V(26,411),V(33,382),V(44,358),V(60,341),
   V(77,328),V(98,319),V(117,314),V(132,313),V(148,315),V(163,323),
   V(175,334),V(185,351),V(190,371),V(193,396),V(194,438),V(197,414),
   V(205,393),V(211,357),V(216,317),V(222,289),V(231,272),V(247,261),
   V(273,252),V(298,247),V(312,237),V(333,221)),
  new(V(630,209),13,28,
   V(630,207),V(647,204),V(664,199),V(681,188),V(696,173),V(710,154),
   V(722,131),V(730,108),V(733,88),V(731,66),V(727,46),V(720,31),
   V(710,17),V(695,5),V(713,3),V(744,4),V(770,6),V(798,10),
   V(830,19),V(862,26),V(891,36),V(917,47),V(941,57),V(962,66),
   V(979,76),V(993,88),V(1006,109),V(1016,132),V(1021,173),V(1012,162),
   V(1003,158),V(995,159),V(989,165),V(981,179),V(975,202),V(974,228),
   V(979,253),V(991,282),V(1007,307),V(990,312),V(977,314),V(967,321),
   V(960,332),V(956,355),V(954,399),V(948,371),V(935,353),V(920,339),
   V(899,326),V(881,320),V(864,319),V(845,323),V(828,332),V(811,346),
   V(800,365),V(794,391),V(789,441),V(785,401),
   V(781,354),V(779,326),V(775,302),V(765,286),V(739,276),V(709,268),
   V(681,254),V(652,239))
 ];
 Color[][] fifthLight;
 Texture2D fifthPortrait;
 public static float FifthOpacity(float age,bool first){
  if(age<=0||age>=(first?1.05f:.45f))return 0;
  return first?Ease(age/.13f)*(1-Ease((age-.88f)/.17f)):Ease(age/.056f)*(1-Ease((age-.305f)/.145f));
 }
 public static float FifthArrival(bool first,int index)=>first?.79f+.08f*index:.235f+.055f*index;
 void FifthWing(float age,int gained,bool first,bool front){
  float a=FifthOpacity(age,first);
  if(gained<=0||a<.003f)return;
  if(!front){
   if(!first)return;
   fifthPortrait??=Art.Tex("eclipse4");
   float spread=Ease((age-.055f)/.215f);
   float drift=Ease((age-.27f)/.57f);
   float recoil=Pulse((age-.26f)/.16f);
   float hush=PalmOnStage?1-.78f*Pulse((age-.27f)/.42f):1;
   float tint=a*hush*(1-Ease((age-.59f)/.38f));
   BlackSun(V(-13,-314),27+51*spread-28*drift,tint*.75f,age*4,riftBlood);
   if(fifthPortrait==null||tint<.01f)return;
   for(int i=0;i<2;i++){
    int s=i*2-1;
    var wing=fifthPinions[i];
    float z=.48f+.34f*spread-.19f*drift;
    float turn=s*(.55f*(1-spread)-.09f*recoil+.16f*drift);
    var joint=V(s*(49+21*spread),-197-34*spread+26*drift);
    float ink=tint*(i==1&&PalmOnStage?.46f:.89f);
    canvas.DrawSetTransform(joint,turn,V(z,z));
    try{
     fifthLight??=[new Color[fifthPinions[0].vertices.Length],new Color[fifthPinions[1].vertices.Length]];
     wing.Light(fifthLight[i],age,ink);
     canvas.DrawPolygon(wing.vertices,fifthLight[i],wing.uv,fifthPortrait);
    }finally{canvas.DrawSetTransform(Vector2.Zero);}
   }
   return;
  }
  // Keep the actual grants on the left flank, outside the cheek hit.
  for(int i=0;i<Math.Min(gained,2);i++){
   float arrival=FifthArrival(first,i);
   float q=(age-arrival)/(first?.25f:.185f)+1;
   if(q<=0)continue;
   var end=V(-154-36*i,-169-26*i);
   var from=first?V(-263+35*i,-310-45*i):end-V(69,108);
   float impact=Pulse((age-arrival)/.154f);
   Color line=i==0?riftBlood:riftRim;
   Vector2 Path(float u){
    u=Math.Clamp(u,0,1);
    return from.Lerp(end,u)+V(-52-23*i,16-43*i)*(4*u*(1-u));
   }
   var head=Path(q);
   for(int j=1;j<=7;j++){
    float tail=q-.063f*j;
    if(tail>=1||tail<=-.063f)continue;
    var p=Path(tail);
    var r=Path(tail+.063f);
    canvas.DrawLine(p,r,Alpha(line,a*(1-j*.12f)),9-j,true);
    canvas.DrawLine(p,r,Alpha(dawnPearl,a*(1-j*.13f)),1.8f,true);
   }
   float shine=a*Ease(q*5)*(1-Ease((age-arrival)/.147f));
   var glide=(head-Path(q-.08f)).Normalized();
   if(glide.LengthSquared()<.5f)glide=(end-Path(.92f)).Normalized();
   var edge=glide.Orthogonal();
   // A shed barb from the wing, drawn point first along its actual path.
   canvas.DrawColoredPolygon([head+glide*6,head-glide*10+edge*5,head-glide*27,head-glide*12-edge*3],Alpha(line,shine));
   canvas.DrawLine(head-glide*18,head+glide*6,Alpha(dawnPearl,shine),1.4f,true);
   if(impact>.001f){
    var d=V(4,-14-18*impact);
    canvas.DrawColoredPolygon([end+d,end+V(5,1),end-d,end-V(5,1)],Alpha(dawnPearl,a*impact));
   }
  }
 }
}
