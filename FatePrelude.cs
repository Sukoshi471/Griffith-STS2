namespace WhiteHawk;
public static partial class FateInk {
 static readonly Color corona=new("ff6d35"),sunTip=new("ffefb9"),coldDawn=new("c0e4ff");
 public static Vector2 SunCenter(int page)=>page switch{1=>new(157,58),2=>new(649,51),_=>new(726,59)};
 public static float PreludeBeat(int page)=>page switch{1=>.24f,2=>.51f,_=>.32f};
 static float FadeSun(float t)=>MathF.Sin(MathF.PI*Math.Clamp(t,0,1));
 static void Prelude(CanvasItem c,int page,float t,float bias){
  float beat=PreludeBeat(page),blaze=Math.Max(0,1-Math.Abs(t-beat)/.22f);
  float a=DawnRamp(t/.15f)*(page==3?1:1-DawnRamp((t-1)/.5f));
  if(a<.002f)return;
  var sun=SunCenter(page);
  float r=page switch{1=>19,2=>26,_=>74};
  float fire=.26f+.52f*blaze+.22f*Math.Max(0,bias);
  Color Lit(Color col,float alpha)=>new(col.R,col.G,col.B,Math.Clamp(alpha*a,0,1));
  for(int i=0;i<24;i++){
   float phase=i*Mathf.Tau/24;
   var dir=Vector2.Right.Rotated(phase+.08f*MathF.Sin(2*t+i));
   float reach=(.58f+.38f*MathF.Sin(6*t+i*31))*(15+48*fire);
   var p=sun+dir*r;
   var tail=p+dir*reach;
   c.DrawLine(p,tail,Lit(corona,fire*.48f),3,true);
   c.DrawLine(p,p.Lerp(tail,.55f),Lit(sunTip,fire*.7f),1,true);
  }
  c.DrawArc(sun,r,0,Mathf.Tau,72,Lit(sunTip,fire),1.6f,true);
  if(page==1){
   // Sparks lift on either side of the pair.
   for(int i=0;i<32;i++){
    float u=(t-i%7*.064f)/.96f;
    if(u<=0||u>=1)continue;
    var p=new Vector2((i%2==0?6:762)+i*47%190+15*MathF.Sin(i+u*4),428-(62+i*31%260)*u);
    c.DrawLine(p,p+new Vector2(2,4+i%7),Lit(sunTip,.86f*FadeSun(u)),1.7f,true);
   }
   for(int j=0;j<2;j++){
    var eye=j==0?new Vector2(338,233):new Vector2(378,226);
    float w=FadeSun((t-.19f-j*.027f)/.47f);
    if(w>0)c.DrawLine(eye-new Vector2(9*w,0),eye+new Vector2(9*w,0),Lit(sunTip,.93f*w),2,true);
   }
  }else if(page==2){
   // The vacant fifth finger pulls motes out of the four occupied seats.
   for(int i=0;i<48;i++){
    var start=(i%4) switch{0=>new Vector2(154,198),1=>new Vector2(318,192),2=>new Vector2(504,187),_=>new Vector2(663,196)};
    float u=(t-i%12*.043f)/.86f;
    if(u<=0||u>=1)continue;
    var p=start.Lerp(new Vector2(864,222),DawnRamp(u))+new Vector2(0,(88+i*29%163)*FadeSun(u));
    c.DrawLine(p,p+new Vector2(-11,6*(u-.5f)),Lit(corona,.87f*FadeSun(u)),1+i%3,true);
   }
   c.DrawArc(new Vector2(864,315),97,-2.7f,-.63f,36,Lit(sunTip,.75f*blaze),3,true);
  }else{
   // Choice emphasis follows focus only. No event action is invoked by the overlay.
   float red=Math.Max(0,bias),blue=Math.Max(0,-bias);
   for(int j=0;j<16;j++){
    float u=(t*.72f+j*.191f)%1;
    if(red>.001f){
     var dir=Vector2.Right.Rotated(j*.175f+.24f);
     var p=sun+dir*(r+226*(1-u));
     c.DrawLine(p,p+dir*23,Lit(corona,red*FadeSun(u)),2,true);
    }
    if(blue>.001f){
     var p=new Vector2(9+j*31,540).Lerp(new Vector2(210,339),u)+new Vector2(36*FadeSun(u),0);
     c.DrawLine(p,p+new Vector2(4,10),Lit(coldDawn,blue*FadeSun(u)),2,true);
    }
   }
   if(blue>.001f){
    c.DrawPolyline([new(139,143),new(147,119),new(171,103),new(192,108),new(208,129),new(246,210)],Lit(coldDawn,.68f*blue),2,true);
    c.DrawPolyline([new(349,381),new(403,349),new(437,346),new(461,359),new(474,380)],Lit(coldDawn,.68f*blue),2,true);
   }
  }
 }
}
