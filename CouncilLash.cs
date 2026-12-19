namespace WhiteHawk;
public sealed partial class Motion {
 // The line sits above both front ranks. At impact its tip is exactly at
 // the actual damage receiver. Pull it back before the next distinct hit.
 public static Vector2 LashPoint(Vector2 source,Vector2 tip,int stroke,float travel,float age){
  float s=Math.Clamp(travel,0,1);
  if(s==0)return source;
  if(s==1)return tip;
  float flip=(stroke&1)==0?1:-1;
  float d=4*s*(1-s);
  float wave=MathF.Sin(6.28f*(s+age*.32f)+.43f*stroke);
  float sag=flip*39*wave-168+(stroke%3)*24;
  return source.Lerp(tip,s)+V(flip*22*d*wave,d*(sag-age*62));
 }
 public static float LashLength(float t)=>1-Ease((t-.11f)/.88f);
 readonly Vector2[] lashBody=new Vector2[54],lashLip=new Vector2[27];
 readonly Color[] lashColors=new Color[54];
 static readonly int[] lashMesh=Weave();
 static int[] Weave(){
  var ix=new int[26*6];
  for(int i=0;i<26;i++){
   int k=i*2;
   ix[6*i]=k;ix[6*i+1]=k+1;ix[6*i+2]=k+2;
   ix[6*i+3]=k+2;ix[6*i+4]=k+1;ix[6*i+5]=k+3;
  }
  return ix;
 }
 void CouncilLash(Vector2 src,Vector2 dst,int stroke,float length,float t,float intensity){
  if(length<=.019f||intensity<.012f||Math.Abs(dst.X-src.X)<100)return;
  Color wine=new("48213f"),silk=new("ebb2d6"),night=new("120e1b");
  float fade=intensity*(1-Ease((t-.34f)/.66f));
  if(fade<.006f)return;
  for(int i=0;i<=26;i++){
   float u=i/26f,q=length*u;
   var p=LashPoint(src,dst,stroke,q,t);
   var tangent=LashPoint(src,dst,stroke,q+.013f,t)-LashPoint(src,dst,stroke,q-.013f,t);
   var n=tangent.Normalized().Orthogonal();
   float width=(2+6*(1-u)+3*MathF.Sin(Mathf.Pi*u))*(1-.76f*Ease((u-.84f)/.16f));
   float lit=.24f+.72f*Pulse((u-.40f+t*.52f)/.72f);
   lashLip[i]=lashBody[2*i]=p+n*width;
   lashBody[2*i+1]=p-n*width;
   lashColors[2*i]=Alpha(wine.Lerp(silk,lit),fade);
   lashColors[2*i+1]=Alpha(night,fade);
  }
  RenderingServer.CanvasItemAddTriangleArray(canvas.GetCanvasItem(),lashMesh,lashBody,lashColors);
  canvas.DrawPolyline(lashLip,Alpha(silk,.75f*fade),1.7f,true);
 }
 Vector2 LashRoot()=>courtPins[2];
}
