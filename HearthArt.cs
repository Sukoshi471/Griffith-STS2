namespace WhiteHawk;
public static partial class Camp {
 static readonly Texture2D[] sheets=new Texture2D[7],portraits=new Texture2D[16];
 static Texture2D Sheet(int n){
  if(sheets[n]!=null)return sheets[n];
  using var stream=typeof(Camp).Assembly.GetManifestResourceStream($"hearth{n}.png");
  if(stream==null)return null;
  using var data=new System.IO.MemoryStream();stream.CopyTo(data);
  using var im=new Godot.Image();
  return im.LoadPngFromBuffer(data.ToArray())==Error.Ok?sheets[n]=ImageTexture.CreateFromImage(im):null;
 }
 public static int RestLook(bool defiant,int look)=>defiant?14:look==2?15:look==1?13:12;
 static Texture2D Seated(int id){
  if(portraits[id]!=null)return portraits[id];
  var sheet=Sheet(id==0?5:id==7?6:id/4);
  if(sheet==null)return Art.Tex("camp"+Math.Min(id,14));
  if(id==7)return portraits[id]=sheet;
  int x=(id&1)*627,y=((id>>1)&1)*627;
  return portraits[id]=new AtlasTexture{Atlas=sheet,Region=id switch {0=>new Rect2(0,20,1024,714),_=>new Rect2(x,y,627,627)},FilterClip=true};
 }
 // Anchor the hips over the shadow while the blade projects toward the fire.
 static float SeatOffset(int id)=>id==0?39:0;
 static Texture2D zoddFace;
 internal static Texture2D PortraitIcon(int id){
  if(id!=7||Sheet(6) is not {} z)return Art.Tex("ally"+id);
  return zoddFace??=new AtlasTexture{Atlas=z,Region=new Rect2(505,0,380,402),FilterClip=true};
 }
 static void Ground(Node2D c){
  c.DrawSetTransform(new(0,-9),0,new(1,.15f));
  for(int i=0;i<6;i++)c.DrawCircle(Vector2.Zero,154-14*i,new Color(.028f,.018f,.026f,.12f));
  c.DrawSetTransform(Vector2.Zero);
 }
 static float Glow(int id,float t)=>id<7?BandHeat(id,t):id==15?.45f+.25f*MathF.Sin(t*MathF.PI):NightHeat(id,t);
 static void FireDetail(Node2D c,int id,float t){
  // Local coordinates in each 296-high seated portrait.
  Vector2 p=id switch {
   0=>new(116,-54),1=>new(39,-153),2=>new(74,-233),3=>new(38,-114),
   4=>new(62,-200),5=>new(56,-126),6=>new(32,-147),7=>new(154,-48),
   8=>new(49,-140),9=>new(61,-122),10=>new(64,-164),11=>new(54,-229),
   12=>new(44,-202),13=>new(19,-259),14=>new(-5,-243),_=>new(54,-249)};
  if(id is 1 or 3){
   for(int i=0;i<3;i++){
    float u=NightPhase(t*.52f+i/3f);
    for(int j=0;j<10;j++){
     float a=u+j*.012f;
     c.DrawCircle(p+new Vector2(5*MathF.Sin(12*a+i),-57*a),1+3*a,new Color(1,.91f,.79f,.06f*NightPulse(u)));
    }
   }
  }else{
   float a=NightPulse(NightPhase(t*.5f)/.33f);
   NightSpark(c,p,id is 12 or 13?nightEmber:nightGold,a,id==12?14:8);
  }
 }
}
