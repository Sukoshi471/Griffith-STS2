namespace WhiteHawk;

// Cuff centre and brim width in percent of each source crop. Slots below 200
// are stable Frames IDs. Each custom action atlas gets its own span.
internal static class Noel {
 internal const int Hawk=200, Reborn=220, Rest=250, Selection=270, Recruit=280,
  Lift=300, Recovery=302, Low=306, Leap=330, Sweep=340, Turn=352, Call=358,
  Pas=376, Flag=382, Salute=388, Reply=400, Yield=450;
 readonly record struct Fit(float X,float Y,float Width);
 static readonly Fit[] fits=Create();
 static Fit[] Create(){
  var rows=new Fit[482];
  void Row(int start,params Fit[] cells)=>cells.CopyTo(rows,start);
  Row(18,new Fit(93,6,16),new Fit(69,13,16),new Fit(64,20,14),new Fit(54,28,15),new Fit(52,6,14),new Fit(62,13,15),new Fit(74,7,15),new Fit(39,25,14),new Fit(68,9,17));
  Row(27,new Fit(66,6,21),new Fit(60,6,20),new Fit(54,5,17),new Fit(65,6,24),new Fit(60,10,20),new Fit(64,6,17),new Fit(48,8,21),new Fit(51,14,24),new Fit(49,21,24));
  Row(36,new Fit(48,6,36),new Fit(58,6,35),new Fit(26,12,31),new Fit(51,11,32),new Fit(51,20,32),new Fit(58,10,31),new Fit(64,6,26),new Fit(37,6,24),new Fit(39,6,24));
  Row(45,new Fit(84,6,21),new Fit(43,6,16),new Fit(61,21,18),new Fit(38,6,27),new Fit(72,7,24),new Fit(74,9,24),new Fit(69,15,21),new Fit(51,25,18),new Fit(48,10,17));
  Row(54,new Fit(49,7,35),new Fit(46,14,33),new Fit(49,15,35),new Fit(84,15,19),new Fit(94,6,15),new Fit(71,13,14),new Fit(62,6,20),new Fit(69,25,17),new Fit(47,16,17));
  Row(63,new Fit(59,13,27),new Fit(39,11,27),new Fit(27,37,23),new Fit(29,21,24),new Fit(46,12,28),new Fit(42,10,26));
  Row(72,new Fit(65,65,51),new Fit(51,11,47),new Fit(33,58,48),new Fit(45,9,37),new Fit(46,9,37),new Fit(47,7,31),new Fit(48,10,55),new Fit(51,9,42),new Fit(49,11,43));
  Row(81,new Fit(41,9,46),new Fit(41,7,41),new Fit(46,7,40),new Fit(51,7,38),new Fit(54,7,38),new Fit(54,7,38));
  Row(90,new Fit(73,12,14),new Fit(73,12,14),new Fit(75,9,14),new Fit(75,7,24),new Fit(75,7,24),new Fit(75,7,24),new Fit(55,13,15),new Fit(55,13,15),new Fit(55,13,15));
  Row(99,new Fit(48,11,14),new Fit(76,21,15),new Fit(73,28,15),new Fit(44,7,25),new Fit(83,23,17),new Fit(75,23,19),new Fit(45,12,15),new Fit(74,21,15),new Fit(73,32,15));
  Row(108,new Fit(88,26,18),new Fit(85,19,17),new Fit(80,19,17),new Fit(64,25,20),new Fit(46,14,17),new Fit(48,20,18),new Fit(64,24,21),new Fit(48,29,19),new Fit(78,27,20));
  Row(126,new Fit(85,49,21),new Fit(87,16,19),new Fit(85,13,18),new Fit(61,15,13),new Fit(65,17,12),new Fit(59,18,14));
  Row(132,new Fit(49,21,14),new Fit(42,26,12),new Fit(28,27,12),new Fit(88,6,17),new Fit(67,9,14),new Fit(69,20,14));
  Row(138,new Fit(68,17,15),new Fit(70,21,16),new Fit(62,23,15),new Fit(78,14,15),new Fit(73,11,15),new Fit(81,8,17));
  Row(144,new Fit(46,7,16),new Fit(46,7,16),new Fit(46,7,16),new Fit(32,9,15),new Fit(15,10,15),new Fit(26,9,15),new Fit(34,24,13),new Fit(39,17,13),new Fit(30,23,14));
  Row(153,new Fit(26,19,16),new Fit(32,11,16),new Fit(50,5,13),new Fit(55,15,12),new Fit(41,6,12),new Fit(34,15,13),new Fit(40,31,13),new Fit(51,30,11),new Fit(42,25,13));
  Row(162,new Fit(56,6,47),new Fit(55,6,27),new Fit(61,6,26),new Fit(58,6,25),new Fit(62,6,22),new Fit(57,6,23));
  Row(200,new Fit(66,7,17),new Fit(58,18,14),new Fit(61,33,14),new Fit(74,31,14),new Fit(57,28,13),new Fit(54,31,14),new Fit(57,24,14),new Fit(52,17,13),new Fit(60,41,14));
  Row(209,new Fit(49,8,15),new Fit(52,12,15),new Fit(52,16,15),new Fit(47,11,15),new Fit(51,24,15),new Fit(57,25,15),new Fit(60,30,15),new Fit(63,41,15),new Fit(55,20,15));
  Row(220,new Fit(64,9,17),new Fit(61,12,16),new Fit(64,13,16),new Fit(59,11,16),new Fit(59,11,16),new Fit(50,10,16));
  Row(226,new Fit(61,7,14),new Fit(60,7,14),new Fit(65,24,13),new Fit(65,24,14),new Fit(65,14,14),new Fit(50,14,13));
  Row(232,new Fit(68,25,18),new Fit(59,16,21),new Fit(53,12,22),new Fit(66,13,22),new Fit(66,20,17),new Fit(37,25,19));
  Row(238,new Fit(58,16,13),new Fit(53,10,13),new Fit(61,14,13),new Fit(53,13,13),new Fit(59,28,12),new Fit(57,26,13));
  Row(250,new Fit(37,8,18),new Fit(49,10,30),new Fit(48,10,31),new Fit(48,8,27),new Fit(46,9,29),new Fit(51,11,33),new Fit(49,10,31),new Fit(49,9,27));
  Row(258,new Fit(46,8,31),new Fit(52,9,27),new Fit(44,9,39),new Fit(64,14,22),new Fit(48,10,23),new Fit(56,11,22),new Fit(46,12,32),new Fit(49,10,24));
  Row(270,new Fit(65,7,24));
  Row(280,new Fit(61,9,13),new Fit(54,6,16),new Fit(57,6,18),new Fit(48,6,27),new Fit(51,9,28),new Fit(47,19,31),new Fit(61,10,29),new Fit(51,8,25),new Fit(48,6,30));
  Row(289,new Fit(65,11,22),new Fit(47,17,35),new Fit(70,13,13));
  Row(300,new Fit(72,17,13),new Fit(70,46,14),new Fit(54,7,14),new Fit(53,20,14),new Fit(60,35,14));
  Row(305,new Fit(59,24,14),new Fit(40,29,10),new Fit(44,25,10),new Fit(40,29,10),new Fit(44,25,10));
  Row(330,new Fit(80,26,10),new Fit(90,46,10),new Fit(75,71,12),new Fit(20,55,10),new Fit(65,21,11),new Fit(60,35,11));
  Row(340,new Fit(61,24,16),new Fit(72,30,16),new Fit(68,36,17),new Fit(46,23,14),new Fit(51,25,14),new Fit(57,25,15));
  Row(346,new Fit(59,25,16),new Fit(75,29,16),new Fit(68,35,18),new Fit(47,24,15),new Fit(51,25,15),new Fit(55,24,17));
  Row(352,new Fit(80,24,16),new Fit(70,27,16),new Fit(68,27,17),new Fit(79,24,17),new Fit(70,27,17),new Fit(68,27,16));
  Row(358,new Fit(69,22,16),new Fit(55,14,15),new Fit(54,15,16),new Fit(57,22,16),new Fit(46,17,15),new Fit(49,16,16));
  Row(364,new Fit(50,14,12),new Fit(41,14,12),new Fit(47,14,12),new Fit(43,20,12),new Fit(50,12,12),new Fit(45,14,12));
  Row(370,new Fit(74,26,16),new Fit(57,18,16),new Fit(53,20,16),new Fit(55,25,17),new Fit(48,19,16),new Fit(50,18,16));
  Row(376,new Fit(61,21,14),new Fit(46,13,13),new Fit(48,10,13),new Fit(64,24,11),new Fit(44,7,10),new Fit(54,18,12));
  Row(382,new Fit(55,52,13),new Fit(46,31,11),new Fit(51,26,12),new Fit(58,37,11),new Fit(50,25,11),new Fit(47,25,11));
  Row(388,new Fit(54,22,14),new Fit(49,23,14),new Fit(48,27,13),new Fit(54,22,14),new Fit(49,23,14),new Fit(48,27,13));
  Row(400,new Fit(55,9,17),new Fit(52,17,19),new Fit(43,9,17),new Fit(52,8,17),new Fit(56,13,18),new Fit(46,7,17),new Fit(49,8,18),new Fit(52,7,20),new Fit(46,8,19));
  Row(409,new Fit(48,10,17),new Fit(68,17,22),new Fit(43,15,21),new Fit(60,13,21),new Fit(61,17,21),new Fit(46,10,22),new Fit(56,9,20),new Fit(62,12,20),new Fit(47,8,20));
  Row(418,new Fit(66,15,17),new Fit(52,15,17),new Fit(47,7,17),new Fit(47,9,19),new Fit(54,17,20),new Fit(47,8,20),new Fit(53,15,15),new Fit(51,23,16),new Fit(48,13,15));
  Row(427,new Fit(53,10,25),new Fit(48,23,26),new Fit(41,9,23),new Fit(47,18,18),new Fit(71,41,15),new Fit(68,9,15),new Fit(43,30,23),new Fit(50,18,22),new Fit(50,12,22));
  Row(436,new Fit(78,36,22),new Fit(79,51,24),new Fit(78,22,23),new Fit(57,22,12),new Fit(64,30,11),new Fit(52,21,11),new Fit(40,28,13),new Fit(37,33,13),new Fit(33,29,13));
  Row(450,new Fit(68,22,17),new Fit(66,46,20),new Fit(62,22,17),new Fit(68,15,23),new Fit(70,39,22),new Fit(62,15,24),new Fit(70,13,22),new Fit(73,40,21),new Fit(64,15,21));
  Row(459,new Fit(62,13,24),new Fit(65,44,23),new Fit(60,13,23),new Fit(68,11,21),new Fit(69,36,21),new Fit(65,9,22));
  Row(470,new Fit(41,10,17),new Fit(43,10,17),new Fit(42,10,17),new Fit(46,9,18),new Fit(35,14,17),new Fit(46,8,17));
  Row(476,new Fit(48,10,17),new Fit(47,10,17),new Fit(47,10,17),new Fit(47,10,17),new Fit(47,10,17),new Fit(47,10,17));
  Row(271,new Fit(50,19,67));
  return rows;
 }
 internal static bool Has(int i)=>i>=0&&i<fits.Length&&fits[i].Width>0;
 static ImageTexture texture;
 static bool failed;
 internal static ImageTexture Cap(){
  if(texture!=null||failed)return texture;
  try{
   using var source=typeof(Noel).Assembly.GetManifestResourceStream("yule.png");
   using var data=new System.IO.MemoryStream();
   source.CopyTo(data);
   using var image=new Godot.Image();
   if(image.LoadPngFromBuffer(data.ToArray())!=Error.Ok)throw new InvalidOperationException("yule.png");
   image.FixAlphaEdges();
   image.Resize(384,256,Godot.Image.Interpolation.Lanczos);
   image.GenerateMipmaps();
   return texture=ImageTexture.CreateFromImage(image);
  }catch(Exception ex){
   failed=true;GD.PushWarning("[Griffith] Santa hat "+ex.Message);return null;
  }
 }
 // Preserve the body's transform, including the turn, pitch and opacity.
 internal static void Draw(CanvasItem canvas,int id,Rect2 box,float alpha=1){
  if(!HawkOptions.圣诞帽彩蛋||alpha<=0||!Has(id)||Cap() is not {} hat)return;
  var p=fits[id];
  var centre=box.Position+box.Size*new Vector2(p.X,p.Y)*.01f;
  float scale=box.Size.X*p.Width/122000f;
  canvas.DrawTextureRect(hat,new Rect2(centre-new Vector2(900,837)*scale,new Vector2(1536,1024)*scale),false,new Color(1,1,1,alpha));
 }
 // Children inherit seat motion and shop offsets without handling input.
 static event System.Action Changed;
 internal static void Refresh()=>Changed?.Invoke();
 static void Watch(CanvasItem node,System.Action update){
  if(node.IsInsideTree())Changed+=update;
  node.TreeEntered+=()=>Changed+=update;
  node.TreeExiting+=()=>Changed-=update;
 }
 internal static void Portrait(TextureRect face,Func<int> pose=null){
  Watch(face,face.QueueRedraw);
  face.Draw+=()=>{
   if(face.Texture==null||!HawkOptions.圣诞帽彩蛋)return;
   var size=face.Texture.GetSize();
   if(size.X<=0||size.Y<=0)return;
   size*=Math.Min(face.Size.X/size.X,face.Size.Y/size.Y);
   Draw(face,pose?.Invoke()??271,new Rect2((face.Size-size)*.5f,size));
  };
 }
 // Use the procession shader's own deformed coordinates. The shared shader
 // and all packed artwork stay untouched, including other character screens.
 internal static void Procession(TextureRect scene){
  if(scene?.Material is not ShaderMaterial mat||mat.Shader==null)return;
  const string line="hero.rgb=casque(hero.rgb,q,a,px);";
  string code=mat.Shader.Code;
  if(!code.Contains(line)||code.Contains("noel_hat"))return;
  ShaderMaterial local=null;
  void Apply(){
   if(!HawkOptions.圣诞帽彩蛋){
    if(local!=null&&scene.Material==local)scene.Material=mat;
    return;
   }
   if(scene.Material!=mat)return;
   if(local!=null){scene.Material=local;return;}
   if(Cap() is not {} cap)return;
   local=(ShaderMaterial)mat.Duplicate();
   local.Shader=new Shader{Code=code.Replace(line,line+@"
     vec2 hat_uv=(q-vec2(577.,100.))/vec2(-.102,.102)+vec2(900.,837.);
     if(box(hat_uv,vec2(0.),vec2(1535.,1023.))>.5){
      vec4 cap=texture(noel_hat,hat_uv/vec2(1536.,1024.));
      hero.rgb=mix(hero.rgb,cap.rgb,cap.a);
      hero.a=max(hero.a,cap.a);
     }").Replace("uniform sampler2D rider","uniform sampler2D noel_hat : source_color, filter_linear_mipmap, repeat_disable;\nuniform sampler2D rider")};
   foreach(string key in new[]{"city","rider","helm","crowd_contour"})
    local.SetShaderParameter(key,mat.GetShaderParameter(key));
   local.SetShaderParameter("noel_hat",cap);
   scene.Material=local;
  }
  Watch(scene,Apply);
  scene.TreeEntered+=Apply;
  Apply();
 }
 internal static void Dress(Sprite2D actor,int id){
  var trim=actor.GetNodeOrNull<Node2D>("HawkNoel");
  if(trim==null){
   trim=new Node2D{Name="HawkNoel"};
   actor.AddChild(trim);
   Watch(trim,trim.QueueRedraw);
   trim.Draw+=()=>Draw(trim,trim.GetMeta("pose").AsInt32(),actor.GetRect());
  }
  trim.SetMeta("pose",id);
  trim.Visible=Has(id);
  trim.QueueRedraw();
 }
}
