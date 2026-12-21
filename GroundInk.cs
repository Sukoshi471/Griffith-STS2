namespace WhiteHawk;
public sealed partial class Motion {
 // Draw on the battle plane before any tilt, mirroring or airborne displacement.
 // The broad shadow diffuses with height. The boot marks vanish on takeoff.
 void GroundInk(Vector2 ground,int pose,float h,float opacity,bool mirror=false,float lift=0){
  if(opacity<=0)return;
  // Painted sole centres, expressed in field units at each pose's park height.
  (float l,float r,float pad,float nominal)=pose switch{
   -4=>(-122,99,31,339),
   26=>(3,99,31,339),27=>(-18,86,24,278),30=>(-33,76,22,275),
   162=>(-25,37,30,362),36=>(-46,37,21,296),39=>(-64,55,32,201),42=>(-48,38,23,292),
   45=>(-102,130,41,407),48=>(-128,49,42,412),51=>(-3,69,25,345),
   54=>(-40,34,25,315),57=>(-73,79,56,300),
   66=>(-82,170,54,518),127=>(-146,70,62,363),129=>(-92,46,38,421),
   132=>(-175,123,43,383),135=>(-24,4,18,366),113=>(-206,86,49,550),
   >=90 and <=92=>(-22,50,23,310),>=96 and <=98=>(-5,35,21,310),
   -2=>(-40,48,44,214),-3=>(-103,70,32,319),
   _=>(-h*.145f,h*.145f,Math.Clamp(h*.094f,19,46),h)
  };
  float scale=h/Math.Max(1,nominal);
  float center=(l+r)*.5f*scale*(mirror?-1:1);
  float half=(r-l)*.5f*scale;
  float radius=Math.Max(74,half+pad*scale+29);
  float air=Math.Clamp(lift/60,0,1);
  float a=opacity*(1-.54f*air);
  void Spot(float x,float width,float depth,float strength){
   canvas.DrawSetTransform(ground+V(x,0),0,V(1,depth/width));
   canvas.DrawCircle(Vector2.Zero,width,Alpha(Colors.Black,strength));
  }
  Spot(center-10,radius*1.28f,19,a*.085f);
  Spot(center-5,radius*1.09f,14,a*.12f);
  Spot(center,radius*.92f,10,a*.18f);
  float contact=a*(1-Math.Clamp(lift/14,0,1));
  if(contact>0){
   Spot(center-half,pad*scale+5,5,contact*.46f);
   Spot(center+half,pad*scale+5,5,contact*.46f);
  }
  canvas.DrawSetTransform(Vector2.Zero);
 }
}
