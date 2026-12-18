namespace WhiteHawk;

public sealed partial class Motion {
 // The palm and the contact are separate imprints. Keep the silhouette
 // between them broken, with clear space for BlackSun and RiftClaw.
 public static float FoldRelayOpacity(float age)=>age>=0&&age<.16f?
  1-Ease((age-.039f)/.121f):0;
 public static Vector2 FoldRelayPoint(Vector2 source,Vector2 target,int index,int part,float u){
  var ray=target-source;
  if(!ray.IsFinite()||ray.LengthSquared()<1)return source;
  float length=ray.Length();
  var axis=ray/length;
  float start=Math.Min(32,length*.17f);
  float end=length-Math.Min(index==2?86:63,length*.28f);
  float swing=(index==1?-1:1)*Math.Min(length*.108f,index==2?46:34);
  // Axial intervals never touch even if the camera compresses the shot.
  // The middle shard is displaced across the ray, not a connected zigzag.
  var (x0,x1,y0,y1)=part switch{
   0=>(0f,.295f,0f,.77f),
   1=>(.363f,.604f,-.44f,index==2?-1f:-.18f),
   _=>(.683f,1f,index==2?.46f:.87f,0f)
  };
  float f=Math.Clamp(u,0,1);
  return source+axis*Mathf.Lerp(start,end,Mathf.Lerp(x0,x1,f))
   +axis.Orthogonal()*(swing*Mathf.Lerp(y0,y1,f));
 }
 void FoldRelay(Vector2 source,Vector2 target,int index,float age,bool metal){
  float a=FoldRelayOpacity(age);
  if(a<.005f||!source.IsFinite()||!target.IsFinite()||source.DistanceSquaredTo(target)<84*84)return;
  var rim=metal?riftRim:riftBlood;
  for(int j=0;j<3;j++){
   // A short opening stagger reads from hand to victim. The far slit
   // remains a trace, never a fourth flash on the victim.
   float t=age-.011f*j;
   if(t<0)continue;
   float front=.29f+.71f*Ease(t/.043f);
   float tail=.92f*Ease((t-.049f)/.097f);
   var p=FoldRelayPoint(source,target,index,j,tail);
   var q=FoldRelayPoint(source,target,index,j,front);
   var d=q-p;
   if(d.LengthSquared()<4)continue;
   var n=d.Normalized().Orthogonal();
   var joint=p.Lerp(q,.56f);
   float width=(index==2?6.8f:4.6f)*a*(.68f+.32f*Pulse(t/.083f));
   var upper=joint+n*width;
   var lower=joint-n*(width*.76f);
   canvas.DrawColoredPolygon([p,upper,q,lower],Alpha(riftNight,.92f*a));
   canvas.DrawLine(p,upper,Alpha(riftBlood,.83f*a),1.45f,true);
   canvas.DrawLine(upper,q,Alpha(rim,.92f*a),1.65f,true);
   canvas.DrawLine(lower,q,Alpha(riftBlood,.58f*a),1.15f,true);
   if(j==1){
    var slice=n*(width+3);
    canvas.DrawLine(p+slice,p-slice,Alpha(rim,.72f*a),1.6f,true);
    canvas.DrawLine(q+slice,q-slice,Alpha(riftBlood,.78f*a),1.6f,true);
   }
  }
 }
}
