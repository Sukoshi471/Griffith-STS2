namespace WhiteHawk;

public sealed partial class Motion {
 static readonly Color foilSky=new("acdfff"),foilSun=new("ffcc75"),foilIvory=new("fffbe8");

 public static Vector2 FoilRidge(Vector2 root,Vector2 tip,float phase)=>
  root.Lerp(tip,.06f+.88f*Ease(phase));

 // The painted guard ends at root. Its rounded lip curves back toward the hand.
 public static Vector2 FoilLip(Vector2 root,Vector2 tip,float phase){
  Vector2 axis=(tip-root).Normalized();
  float u=2*Math.Clamp(phase,0,1)-1;
  return root-axis*(1+5*u*u)+axis.Orthogonal()*(u*10);
 }

 void FoilInk(Vector2 root,Vector2 tip,float strength,bool linked,float phase){
  if(!(phase>0&&phase<1&&strength>0)||!root.IsFinite()||!tip.IsFinite())return;
  float length=root.DistanceTo(tip);
  if(length<12)return;
  Vector2 axis=(tip-root)/length,side=axis.Orthogonal();
  Color tint=linked?foilSun:foilSky;
  float power=Math.Min(1,strength),lip=Math.Min(1,phase/.39f);
  if(lip<1){
   float a=power*Pulse(lip);
   Vector2 p=FoilLip(root,tip,lip),left=FoilLip(root,tip,lip-.18f),right=FoilLip(root,tip,lip+.18f);
   canvas.DrawPolyline([left,p,right],Alpha(tint,.52f*a),2.1f,true);
   canvas.DrawCircle(p,1.25f,Alpha(foilIvory,.94f*a));
  }
  // Two short travelling reflections on a linked thrust, never a second sword.
  for(int i=0;i<(linked?2:1);i++){
   float t=(phase-.09f-i*.24f)/(linked?.67f:.91f);
   if(t<=0||t>=1)continue;
   float a=power*Pulse(t)*(i==0?1:.54f);
   Vector2 p=FoilRidge(root,tip,t);
   float span=Math.Min(length*.053f,i==0?11:6)*(1+.65f*Pulse(t));
   float width=(i==0?1.42f:.88f)*(1-.76f*Ease(t));
   canvas.DrawColoredPolygon([p-axis*span,p+side*width,p+axis*span,p-side*width],Alpha(tint,.71f*a));
   canvas.DrawLine(p-axis*span*.45f,p+axis*span*.4f,Alpha(foilIvory,.94f*a),1,true);
   if(i==0){
    float flash=Pulse((t-.48f)/.29f);
    if(flash>.01f){
     Vector2 ray=(side+axis*.29f)*flash*(linked?5.6f:3.4f);
     canvas.DrawLine(p-ray,p+ray,Alpha(foilIvory,a*flash*.78f),1,true);
    }
   }
  }
 }
}
