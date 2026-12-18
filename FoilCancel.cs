namespace WhiteHawk;

public sealed partial class Motion {
 public static float FoilCancelOpacity(float t,bool locked)=>t>0&&t<1?
  (locked?.94f:.64f)*Ease(t/.102f)*(1-Ease((t-.735f)/.265f)):0;
 public static Vector2 FoilCancelPoint(Vector2 root,Vector2 tip,float t,bool locked){
  var blade=tip-root;
  if(!blade.IsFinite()||blade.LengthSquared()<.01f||!float.IsFinite(t)||t>=1)return root;
  float reach=locked?1:.58f;
  if(t<=0)return locked?tip:root.Lerp(tip,reach);
  // The axial distance only decreases. The crosswise motion tightens into
  // the cup, even if the underlying pose is lowering the sword at the time.
  float q=Ease(t);
  float phase=(locked?1.48f:.9f)*Mathf.Tau*q;
  float curl=(locked?6.8f:3.5f)*Pulse(t)*(1-q)*MathF.Sin(phase);
  return root+blade*(reach*(1-q))+blade.Orthogonal().Normalized()*curl;
 }
 void FoilCancel(Vector2 root,Vector2 tip,float t,bool locked){
  float a=FoilCancelOpacity(t,locked);
  var blade=tip-root;
  if(a<.003f||!blade.IsFinite()||blade.LengthSquared()<.01f)return;
  var d=blade.Normalized();
  var cross=d.Orthogonal();
  var p=FoilCancelPoint(root,tip,t,locked);
  // Keep just the last few pixels of the moving reflection. Never redraw
  // the sword or leave a persistent path to the abandoned target.
  float limit=locked?17:10;
  var prev=p;
  for(int i=1;i<=4;i++){
   float u=Math.Max(0,t-i*.018f);
   var tail=FoilCancelPoint(root,tip,u,locked);
   bool stop=tail.DistanceSquaredTo(p)>limit*limit;
   if(stop)tail=p+(tail-p).Normalized()*limit;
   canvas.DrawLine(prev,tail,Alpha(ice,a*(1-.19f*i)),2.2f-.32f*i,true);
   if(stop||u<=0)break;
   prev=tail;
  }
  float size=(locked?6.5f:4.5f)*a;
  var ray=cross.Rotated(.33f-.62f*Ease(t));
  canvas.DrawLine(p-ray*size,p+ray*size,Alpha(dawnPearl,a),1.35f,true);
  canvas.DrawCircle(p,1.75f*a,Alpha(Colors.White,a));
 }
}
