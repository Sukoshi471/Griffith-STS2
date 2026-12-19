namespace WhiteHawk;
public sealed partial class Motion {
 // Only Band.AfterPlayerTurnStart, after a positive GainBlock, starts this clock.
 public static float DawnGuardOpacity(float age)=>age<=0||age>=1.12f?0:Ease(age/.11f)*(1-Ease((age-.83f)/.29f));
 public static float DawnGuardLatch(int slot)=>slot switch{0=>.190f,1=>.263f,2=>.337f,_=>.470f};
 public static float DawnGuardWeight(float age,int slot){
  if(slot is < -1 or >2)return 0;
  float t=age-DawnGuardLatch(slot);
  float a=DawnGuardOpacity(age)*Ease((t+.184f)/.115f);
  // The line catches the light first. The recipient is the last to lose it.
  return slot<0?a:a*(1-Ease((age-.56f-.034f*slot)/.295f));
 }
 public static Vector2 DawnGuardAnchor(float age,int slot,bool mounted){
  float side=slot==1?-1:1;
  bool own=slot<0;
  // The grounded swordsman's shin sat under the old shield at x + 74.
  // Keep the blade-side rim out ahead of the leg.
  float reach=slot switch{0=>144,1=>104,_=>82};
  var stop=own?(mounted?V(139,-119):V(108,-99)):FieldPosition(slot)+V(reach*side,-116);
  float t=age-DawnGuardLatch(slot);
  float step=Math.Clamp(1+t/.184f,0,1);
  float recoil=Pulse(t/.11f);
  return stop+V(side*((1-Ease(step))*(own?36:22)-2*recoil),
                 (step*step-1)*(own?25:19)-4*recoil+1.3f*Pulse((t-.11f)/.13f));
 }
 public static Vector2 DawnPoleTip(float age,bool mounted,bool rear){
  float rise=Ease(age/.19f);
  float fly=Pulse((age-.19f)/.29f);
  float height=rear?530:mounted?419:351;
  return V((mounted?-135:-98)-17*(1-rise)+6*fly,-height+(rear?19:63)*(1-rise)-5*fly);
 }

 // All source coordinates are from the existing DAWN illustration (1780 x 883).
 // The seams, the inked feathers and the scratches are those of the event itself.
 sealed class DawnStandard {
  static readonly Vector2 SheetSize=V(1780,883);
  static readonly Vector2[] Crown=[
   V(81,7),V(88,6),V(92,9),V(94,14),V(93,19),V(91,22),
   V(91,28),V(89,31),V(90,35),V(89,41),V(86,44),V(85,51),
   V(87,55),V(88,61),V(68,61),V(70,55),V(74,52),V(74,43),
   V(72,40),V(72,35),V(75,31),V(75,23),V(77,21),V(75,16),V(77,10)
  ];
  static readonly Vector2[] CrownUV=Array.ConvertAll(Crown,p=>p/SheetSize);
  static readonly Vector2[] Cloth=[
   V(87,65),V(108,76),V(135,90),V(144,105),V(171,128),V(190,144),
   V(206,151),V(219,160),V(240,169),V(232,168),V(253,184),V(292,194),
   V(318,199),V(339,208),V(318,204),V(302,201),V(315,217),V(290,202),
   V(262,193),V(288,214),V(308,238),V(325,260),V(345,301),V(369,318),
   V(405,325),V(444,355),V(408,334),V(388,332),V(415,371),V(379,342),
   V(356,337),V(346,327),V(331,325),V(318,311),V(309,319),V(322,341),
   V(306,333),V(292,335),V(307,352),V(284,336),V(269,349),V(288,386),
   V(300,399),V(291,395),V(314,427),V(341,442),V(392,498),V(353,460),
   V(345,462),V(307,424),V(287,420),V(290,430),V(279,424),V(271,437),
   V(255,414),V(245,417),V(234,405),V(228,411),V(240,451),V(223,416),
   V(209,393),V(207,379),V(189,367),V(194,389),V(172,359),V(166,346),
   V(148,327),V(154,351),V(138,344),V(124,329),V(113,292),V(102,286),
   V(105,299),V(95,292),V(80,300),V(59,298),V(45,302),V(62,284),
   V(86,270),V(100,256),V(96,228),V(87,236),V(77,215),V(64,207),
   V(68,194),V(78,130),V(81,122),
   // Sixteen interior knots keep the bird on the moving fabric.
   V(106,137),V(128,175),V(167,175),V(145,213),V(184,213),V(223,213),
   V(128,251),V(167,251),V(206,251),V(245,251),V(145,289),V(184,289),
   V(223,289),V(262,289),V(206,327),V(245,327)
  ];
  // Triangulated once against the 87-point tattered outline. Keeping short
  // interior edges prevents folds across the long, narrow torn tips.
  static readonly int[] Weave=[
   86,0,1, 87,86,1, 1,2,87, 2,3,87, 3,4,87, 88,87,4,
   89,5,6, 4,5,89, 7,8,9, 6,7,89, 15,11,12, 18,10,11,
   12,13,14, 12,14,15, 15,16,17, 11,15,17, 7,9,92, 11,17,18,
   91,89,7, 10,18,92, 9,10,92, 20,21,100, 24,25,26, 27,23,24,
   24,26,27, 31,22,23, 27,28,29, 30,31,23, 23,27,29, 29,30,23,
   22,31,32, 92,96,95, 34,36,37, 96,100,99, 41,42,43, 102,40,61,
   95,99,98, 45,46,47, 48,44,45, 45,47,48, 44,48,49, 43,44,49,
   99,102,101, 52,53,54, 40,41,54, 54,55,56, 41,43,54, 57,58,59,
   57,59,60, 56,57,60, 60,61,56, 94,98,97, 101,61,62, 62,63,64,
   79,80,93, 66,67,68, 97,66,69, 66,68,69, 71,72,73, 78,71,73,
   78,73,74, 75,76,77, 74,75,77, 74,77,78, 93,70,71, 71,78,79,
   71,79,93, 69,70,97, 90,93,80, 80,81,82, 82,83,84, 82,84,88,
   88,80,82, 96,92,18, 7,92,91, 94,90,91, 84,85,87, 85,86,87,
   18,19,96, 101,98,99, 43,49,50, 80,88,90, 21,33,100, 33,34,100,
   90,88,89, 100,96,20, 4,89,88, 19,20,96, 70,93,97, 98,65,66,
   87,88,84, 56,61,40, 54,56,40, 93,90,94, 34,37,39, 37,38,39,
   99,95,96, 21,22,33, 32,33,22, 95,91,92, 64,65,101, 101,62,64,
   66,97,98, 43,50,52, 50,51,52, 100,39,102, 91,95,94, 102,99,100,
   39,100,34, 34,35,36, 89,91,90, 65,98,101, 97,93,94, 43,52,54,
   39,40,102, 61,101,102, 98,94,95
  ];
  static readonly Vector2[] ClothUV=Array.ConvertAll(Cloth,p=>p/SheetSize);
  // The upright shield immediately to the right of the swordsman. Each row
  // runs from the outer lip to the ridge to the opposite lip. Last is the toe.
  static readonly Vector2[] PlateUV=Array.ConvertAll(new[]{
   V(1255,670),V(1275,666),V(1298,672),
   V(1253,691),V(1271,691),V(1294,692),
   V(1252,714),V(1268,714),V(1288,714),
   V(1257,736),V(1265,736),V(1276,737),V(1264,751)
  },p=>p/SheetSize);
  static readonly Vector2[] Profile=[
   V(-28,-35),V(0,-41),V(28,-35),
   V(-27,-15),V(0,-16),V(27,-15),
   V(-22,7),V(0,7),V(22,7),
   V(-11,28),V(0,28),V(11,28),V(0,43)
  ];
  static readonly int[] Facets=[
   0,1,4,0,4,3,1,2,5,1,5,4,3,4,7,3,7,6,4,5,8,4,8,7,
   6,7,10,6,10,9,7,8,11,7,11,10,9,10,12,10,11,12
  ];
  static readonly int[] Lip=[1,2,5,8,11,12,9,6,3,0,1];
  static readonly Color Bronze=new("ac6637"),Gold=new("f7bb71"),Pearl=new("fff0cc"),Edge=new("211612");
  readonly Texture2D print=Art.Tex("eclipse5");
  readonly Vector2[] cap=new Vector2[Crown.Length];
  readonly Vector2[] points=new Vector2[Cloth.Length];
  readonly Color[] colors=new Color[Cloth.Length];
  readonly Vector2[] plate=new Vector2[13],edge=new Vector2[Lip.Length];
  readonly Color[] patina=new Color[13];

  public bool Ready=>GodotObject.IsInstanceValid(print);
  public void Raise(Node2D canvas,float age,float a,bool mounted,bool rear){
   var top=DawnPoleTip(age,mounted,rear);
   var foot=V(mounted?-112:-70,-16);
   var down=(foot-top).Normalized();
   var wind=V(-down.Y,down.X);
   // A single staff behind the party. Its finial, bindings and pole are
   // cut from the attached side of the same standard.
   var pivot=top+down*22;
   var tail=foot+down*3;
   canvas.DrawLine(pivot,tail,Alpha(Edge,a),9,true);
   canvas.DrawPolygon(new Vector2[]{pivot+wind*4,pivot-wind*4,tail-wind*4,tail+wind*4},
    new Color[]{Alpha(Colors.White,a)},new Vector2[]{V(75,34)/SheetSize,V(87,34)/SheetSize,V(13,465)/SheetSize,V(3,465)/SheetSize},print);
   for(int n=0;n<Crown.Length;n++){
    var c=Crown[n];
    cap[n]=top+down*((c.Y-5)*.430f)+wind*((c.X-86+.16f*c.Y)*.65f);
   }
   canvas.DrawPolygon(cap,new Color[]{new(1.62f,1.48f,1.36f,a)},CrownUV,print);
   float scale=rear?.397f:mounted?.461f:.442f;
   for(int n=0;n<Cloth.Length;n++){
    var p=Cloth[n];
    float span=Math.Max(0,p.X-(90-.17f*p.Y));
    float x=span/430f,y=(p.Y-62)/340f;
    float lift=Ease((age-.085f*x)/.21f);
    float wave=age*6.6f-5.8f*x+.58f*y;
    float along=span*scale*(.79f+.21f*lift);
    float sag=scale*(p.Y-62-.34f*span)+x*(26*(1-lift)+12*MathF.Sin(wave));
    points[n]=pivot+wind*along+down*sag;
    float light=.95f+.10f*x*MathF.Cos(wave)+.19f*Pulse((age-.13f-.16f*x)/.25f);
    colors[n]=new Color(light,light*1.04f,light*1.08f,a*.98f);
   }
   RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(),Weave,points,colors,ClothUV,texture:print.GetRid());
  }
  // An embossed bird on the main shield alone. Its shoulders, short head
  // and separate tail feathers repeat the device on the broken standard.
  static readonly Vector2[] Bird=[
   V(-2,-10),V(-1,-15),V(-4,-15),V(-2,-18),V(2,-18),V(4,-12),V(3,-8),
   V(8,-12),V(11,-18),V(18,-23),V(17,-17),V(12,-12),V(17,-14),
   V(16,-10),V(11,-7),V(15,-8),V(13,-4),V(8,-3),V(11,-2),
   V(8,1),V(4,1),V(2,5),V(7,13),V(4,14),V(1,8),V(2,16),V(-2,16),
   V(-1,8),V(-4,14),V(-7,13),V(-2,5),V(-4,1),V(-8,1),V(-11,-2),
   V(-8,-3),V(-13,-4),V(-15,-8),V(-11,-7),V(-16,-10),V(-17,-14),
   V(-12,-12),V(-17,-17),V(-18,-23),V(-11,-18),V(-8,-12),V(-3,-8)
  ];
  readonly Vector2[] seal=new Vector2[Bird.Length];
  readonly Color[] gilding=new Color[Bird.Length];
  public void Catch(Node2D canvas,Vector2 center,int slot,float age,float a,bool mounted){
   bool own=slot<0;
   float t=age-DawnGuardLatch(slot);
   float close=Ease(1+t/.184f);
   float hand=slot==1?-1:1;
   float angle=hand*(.205f*(1-close)-.046f-.058f*Pulse(t/.15f));
   float size=own?(mounted?2.06f:1.81f):1.84f;
   var y=Vector2.Down.Rotated(angle)*size;
   var x=Vector2.Right.Rotated(angle)*(size*(.50f+.50f*close));
   float strike=Pulse((t+.041f)/.20f);
   for(int n=0;n<plate.Length;n++){
    var p=Profile[n];
    float side=p.X<0?-1:p.X>0?1:0;
    float fall=(p.Y+41)/84;
    float catchLight=Pulse((t+.073f-.135f*fall+.012f*side)/.16f);
    float glaze=(1-.24f*fall)+(.65f-.32f*side)*catchLight;
    float r=side<0?1.21f:side>0?.58f:1.5f;
    float g=side<0?1.23f:side>0?.88f:1.38f;
    float b=side<0?1.18f:side>0?1.26f:1.19f;
    patina[n]=new Color(r*glaze,g*glaze,b*glaze,a);
    plate[n]=center+x*(p.X+(side==0?3*(1-fall)*hand:0))+y*p.Y;
   }
   for(int n=0;n<Lip.Length;n++)edge[n]=plate[Lip[n]];
   canvas.DrawPolyline(edge,Alpha(Edge,a),4.0f*size,true);
   RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(),Facets,plate,patina,PlateUV,texture:print.GetRid());
   // The light has no independent path. It stays on this tilted shield's
   // real crown, rolled rim and centre rib, then leaves with the rotation.
   for(int n=1;n<Lip.Length;n++){
    int k=Math.Min(n-1,Lip.Length-1-n);
    float w=Pulse((t+.06f-k*.032f+(n<6?0:.035f))/.153f);
    var hue=(n<6?Bronze:Gold).Lerp(Pearl,w);
    canvas.DrawLine(edge[n-1],edge[n],Alpha(hue,a*(.58f+.41f*w)),(.9f+1.7f*w)*size,true);
   }
   canvas.DrawLine(plate[1],plate[12],Alpha(Pearl,a*(.28f+.64f*strike)),size,true);
   if(!own)return;
   float shine=Pulse((t+.03f)/.32f);
   for(int n=0;n<Bird.Length;n++){
    var p=Bird[n];
    seal[n]=center+x*(.88f*p.X+1.65f)+y*(p.Y*.88f+3.8f);
    float relief=Math.Clamp(.32f+.49f*shine-p.Y*.011f-p.X*.009f,0,1);
    gilding[n]=Alpha(Bronze.Lerp(Pearl,relief),a*(.78f+.18f*shine));
   }
   canvas.DrawColoredPolygon(seal,Alpha(Edge,a*.92f));
   for(int n=0;n<seal.Length;n++)seal[n]-=y*1.35f;
   canvas.DrawPolygon(seal,gilding);
  }
 }
 DawnStandard dawnStandard;
 void DawnGuard(float age,int mask,bool mounted,bool front){
  float opacity=DawnGuardOpacity(age);
  if(opacity<=.001f)return;
  dawnStandard??=new DawnStandard();
  if(!front){
   if(dawnStandard.Ready){
    bool rear=System.Numerics.BitOperations.PopCount((uint)mask)>1;
    dawnStandard.Raise(canvas,age,opacity,mounted,rear);
   }
   return;
  }
  // In the first OmenPaint pass bodies would hide the shields. Paint each one
  // below the waist in the foreground, outside the adjacent actor's leg.
  void Cover(int slot){
   float a=DawnGuardWeight(age,slot);
   if(a<=.003f)return;
   var center=DawnGuardAnchor(age,slot,mounted)+RankShift(slot);
   if(slot>=0)center+=V(DawnStep(slot,mounted)*DawnBrace(age,slot),0);
   if(dawnStandard.Ready)dawnStandard.Catch(canvas,center,slot,age,a,mounted);
   else KitePlate(center,slot<0?.81f:.57f,new Color("d5a36a"),a,0,true);
  }
  for(int id=0;id<12;id++){
   int slot=FieldSlot(mask,id);
   if(slot is >=0 and <3&&!FieldActive(id))Cover(slot);
  }
  Cover(-1);
 }
}
