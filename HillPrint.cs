namespace WhiteHawk;
public sealed partial class Motion {
 // Four landscape proofs share a fixed UV lattice, not a scrolling texture.
 // Illumination moves in the painting's own coordinate system. The lowest
 // torn paper fibre clears the shoulder line even at the end of the trace.
 sealed class Landscape {
  const int nx=44,ny=22,stride=nx+1,n=(ny+1)*stride;
  readonly int[] indices=new int[6*nx*ny];
  readonly Vector2[] points=new Vector2[n],uv=new Vector2[n];
  readonly Color[] rgba=new Color[n];
  public Landscape(){
   int j=0;
   for(int y=0;y<ny;y++)for(int x=0;x<nx;x++){
    int i=x+y*stride;
    indices[j++]=i;indices[j++]=i+1;indices[j++]=i+stride;
    indices[j++]=i+stride;indices[j++]=i+1;indices[j++]=i+1+stride;
   }
  }
  public void Paint(Node2D surface,Texture2D tex,int key,float wind,float age,float a,bool ready){
   float cast=age<0?Ease(wind):1;
   float after=Ease(age/.34f);
   var frame=HillFrame(key);
   float width=frame.Z, height=width*359/472;
   var origin=V(frame.X-width*.5f,frame.Y-height*frame.W);
   for(int x=0;x<=nx;x++){
    float u=x/(float)nx;
    float edge=Math.Min(u,1-u);
    float d=Math.Abs(u-.505f);
    float hill=key switch{18=>d*56,36=>41*(u-.5f),38=>7-46*d,_=>-17*(u-.5f)};
    float half=(key switch{18=>102-64*d,36=>85-43*d,38=>112-121*d,_=>84-36*d})*(.45f+.55f*Ease(edge/.12f));
    float y0=frame.Y-half+hill*.36f+4*MathF.Sin(57*u)+6*MathF.Cos(119*u);
    float y1=frame.Y+half+hill*.36f+5*MathF.Cos(81*u);
    for(int y=0;y<=ny;y++){
     int i=x+stride*y;
     float r=y/(float)ny;
     var p=V(origin.X+width*u,Mathf.Lerp(y0,y1,r));
     points[i]=p;
     var sample=(p-origin)/V(width,height);
     uv[i]=V(u,Math.Clamp(sample.Y,.001f,.999f));
     float v=sample.Y;
     float path=key switch{
      18=>Math.Clamp(.82f*v+.39f*d,0,1),
      36=>Math.Abs(u-.255f)*.92f+Math.Abs(v-.67f)*.56f,
      38=>Math.Abs(u-.469f)*.51f+.93f*(.84f-v),
      _=>.54f*v+.72f*Math.Abs(u-.52f)};
     float lip=Math.Min(Math.Min(edge*13,r*6),(1-r)*4.6f);
     float reveal=Ease((cast-path*.57f)/.4f);
     float fade=1-Ease((age-.29f-path*.094f)/.16f);
     float glow=ready?Pulse((age-.265f*path)/.148f):0;
     float ink=Ease(lip)*reveal*fade;
     float hot=key switch{
      18=>Ease((.076f-d)*17),
      36=>Ease((v-.26f)*9)*Ease((u-.31f)*7),
      38=>Ease((.34f-d)*6),
      _=>Ease((.25f-MathF.Abs(v-.26f-after*.19f))*6)};
     // Lighten only the road, fires or sunlit formation. Keep deep hatching.
     float ray=hot*glow;
     rgba[i]=new Color(.76f+.23f*ink+.68f*ray,.74f+.22f*ink+.44f*ray,.89f+.10f*ink+.17f*ray,a*ink);
    }
   }
   RenderingServer.CanvasItemAddTriangleArray(surface.GetCanvasItem(),indices,points,rgba,uv,texture:tex.GetRid());
  }
 }
 Landscape hillSheet;
 public static Vector4 HillFrame(int key)=>key switch{
  18=>new(31,-477,439,.47f),36=>new(10,-453,458,.516f),
  38=>new(44,-493,330,.464f),_=>new(15,-463,443,.281f)
 };
 void HillLight(int key,float wind,float age,float a,bool ready){
  if(a<=.01f||age>=.54f)return;
  if(!sceneTextures.TryGetValue(key,out var tex))sceneTextures[key]=tex=Art.Tex("card"+key);
  if(tex==null)return;
  (hillSheet??=new()).Paint(canvas,tex,key,wind,age,a,ready);
  if(age<0||!ready)return;
  var dim=HillFrame(key);
  Vector2 Pin(float u,float v)=>V(dim.X+(u-.5f)*dim.Z,dim.Y+(v-dim.W)*dim.Z*359/472);
  // Match the individual watch fires on the far bank. The first one to
  // catch is immediately beyond the tree, not an arbitrary point in space.
  if(key==36){
   ReadOnlySpan<Vector2> spots=[new(.42f,.61f),new(.487f,.63f),new(.545f,.54f),new(.606f,.654f),new(.655f,.531f),new(.745f,.55f),new(.782f,.61f),new(.816f,.48f),new(.874f,.543f)];
   foreach(var spot in spots){
    float q=(age-.32f*(spot.X-.31f)-.05f)/.17f;
    if(q<=0||q>=1)continue;
    var p=Pin(spot.X,spot.Y);
    float hot=Pulse(q);
    canvas.DrawLine(p+V(-4,0),p+V(5,-1),Alpha(EmberRust,.61f*a*hot),5,true);
    canvas.DrawLine(p,p-V(2*hot,5*hot),Alpha(EmberHoney,a*hot),2.1f,true);
   }
  }else if(key==38){
   for(int i=0;i<7;i++){
    float q=(age-.034f*i)/.213f;
    if(q<=0||q>=1)continue;
    var p=Pin(.43f+.052f*MathF.Sin(4*i),.42f-.035f*i)+V(17*q*q,-(48+4*i)*q);
    canvas.DrawLine(p,p+V(1-5*q,3+i%3),Alpha(EmberHoney,a*Pulse(q)),1.6f,true);
   }
  }else if(key==18){
   var bottom=Pin(.507f,.68f);
   float q=Ease(age/.27f);
   var lit=Pin(.506f,.23f).Lerp(bottom,q);
   float pulse=a*Pulse(age/.35f);
   canvas.DrawColoredPolygon([lit-V(0,35),lit+V(7*q,0),lit+V(0,6),lit-V(6*q,0)],Alpha(dawnPearl,pulse*.72f));
  }
 }
}
