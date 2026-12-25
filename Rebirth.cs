namespace WhiteHawk;
public sealed partial class Motion {
 static readonly string[] RebirthNames=["femto.png","light.png","seated.png","mounted.png"];
 static readonly Texture2D[] rebirthSheets=new Texture2D[4];
 static Texture2D RebirthSheet(int variant){
  if(rebirthSheets[variant]!=null)return rebirthSheets[variant];
  using var stream=typeof(Motion).Assembly.GetManifestResourceStream(RebirthNames[variant]);
  if(stream==null)return null;
  using var buf=new System.IO.MemoryStream();stream.CopyTo(buf);
  using var image=new Godot.Image();
  if(image.LoadPngFromBuffer(buf.ToArray())!=Error.Ok||image.GetWidth()!=1536||image.GetHeight()!=1024)return null;
  return rebirthSheets[variant]=ImageTexture.CreateFromImage(image);
 }
 // Source extent and the point attached to the stage. The extended blade
 // occupies the top of the neighbouring cell, above the guard's cape.
 static readonly int[][] lightPoses=[
  [0,0,500,490,302,486],[500,0,468,490,780,486],[968,0,568,490,1228,480],
  [0,510,508,514,338,962],[550,490,420,534,797,984],[980,510,556,514,1264,975]];
 static readonly int[] darkX=[312,800,1311,294,779,1342],darkY=[497,496,495,998,998,995],horseY=[467,468,461,1002,997,992];
 static readonly int[][][] framesByForm=Enumerable.Range(0,4).Select(v=>Enumerable.Range(0,6).Select(i=>{
  if(v==1)return lightPoses[i];
  int x=i%3*512,y=i/3*512;
  return new int[]{x,y,512,512,v==0?darkX[i]:x+256,v==0?darkY[i]:v==3?horseY[i]:i<3?490:997};
 }).ToArray()).ToArray();
 internal static Texture2D RebirthFace(int form){
  if(form is <1 or >3)return null;
  var sheet=RebirthSheet(form-1);if(sheet==null)return null;
  Rect2 face=form switch{1=>new(277,14,112,112),2=>new(244,6,116,116),_=>new(1239,8,126,126)};
  return new AtlasTexture{Atlas=sheet,Region=face,FilterClip=true};
 }
 internal static Texture2D RebirthIdle(int v,int pose=0){
  var sheet=RebirthSheet(v);if(sheet==null)return null;
  var r=framesByForm[v][pose];
  return new AtlasTexture{Atlas=sheet,Region=new Rect2(r[0],r[1],r[2],r[3]),FilterClip=true};
 }
 bool DrawReborn(int idx,Vector2 foot,float height,float alpha,bool shade,bool mirror){
  int variant=idx is >=12 and <=17 or >=96 and <=98 or >=105 and <=107?1:0;
  var sheet=RebirthSheet(variant);
  if(sheet==null)return false;
  var floor=foot;
  int pose=idx switch{9=>1,10=>3,11=>2,12=>2,13=>3,14 or 17=>1,16=>4,>=102=>5,_=>0};
  if(idx<102){
   if(clock-hurt<.32)pose=blocked?4:5;
   else if(main.Clip!=null&&main.Id==1&&IsGuard(main.CardKey)&&U(main) is >.22f and <.76f)pose=4;
   else if(idx>=93)foot.Y-=variant==0?6+5*MathF.Sin((float)clock*2):0;
  }
  var r=framesByForm[variant][pose];
  float k=height/(variant==1&&pose==3?432:475);
  if(shade)GroundInk(floor,idx,height,alpha,mirror,variant==0?24:0);
  if(mirror)canvas.DrawSetTransform(V(foot.X*2,0),0,V(-1,1));
  void Part(int x,int y,int w,int h){
   var source=new Rect2(x,y,w,h);
   canvas.DrawTextureRectRegion(sheet,new Rect2(foot+V(x-r[4],y-r[5])*k,source.Size*k),source,Alpha(Colors.White,alpha));
  }
  if(variant==1&&pose==4){Part(616,490,354,210);Part(550,700,420,324);}
  else{
   Part(r[0],r[1],r[2],r[3]);
   if(variant==1&&pose==3)Part(508,630,108,70);
  }
  if(variant==1&&pose==0&&idx>=96){
   float t=(float)(clock%3.7)/.88f;
   if(t<1){
    var shine=foot+V(-45-53*t,-197+191*t)*k;
    float a=alpha*Pulse(t);
    canvas.DrawLine(shine-V(8,0),shine+V(8,0),Alpha(Colors.White,a),1.5f,true);
    canvas.DrawCircle(shine,3,Alpha(new Color("fff0ce"),a*.8f));
   }
  }
  Noel.Draw(canvas,Noel.Reborn+6*variant+pose,new Rect2(foot+V(r[0]-r[4],r[1]-r[5])*k,V(r[2],r[3])*k),alpha);
  if(mirror)canvas.DrawSetTransform(Vector2.Zero);
  return true;
 }
}

