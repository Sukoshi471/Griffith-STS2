namespace WhiteHawk;

public sealed partial class Motion {
 // Key 30 leaves three low, nearly parallel vanes in the direction of
 // travel. Key 35 opens a tall fork behind the shoulder before it shuts.
 public static int DarkMantleRibs(int key)=>key switch{30=>3,35=>2,_=>0};
 public static Vector2 DarkMantleEdge(int key,int rib,float drift,float u){
  if(rib<0||rib>=DarkMantleRibs(key))return Vector2.Zero;
  float t=Math.Clamp(u,0,1);
  float f=Math.Clamp(drift,0,1);
  float open=Ease(f);
  var joint=key==30?V(-25,-221+26*rib):V(-32,-204+15*rib);
  float span=key==30?141+86*open-24*rib:129+42*open+18*rib;
  float rise=key==30?(-32+25*rib)*open:(rib==0?-1:1)*(37+97*open);
  float bend=key==30?-17+5*rib:rib==0?-42:26;
  // Strictly decreasing X keeps the edge and membrane strips simple.
  return joint+V(-span*t,rise*t+bend*4*t*(1-t));
 }
 void DarkMantle(Vector2 root,int key,float drift,bool linked){
  int n=DarkMantleRibs(key);
  if(n==0||!float.IsFinite(drift)||drift<=.01f)return;
  float a=Math.Min(1,drift);
  var seam=linked?riftBlood:riftRim;
  var shade=new Color("322043");
  for(int rib=n-1;rib>=0;rib--){
   int sign=key==35&&rib==1?-1:1;
   float width=(key==30?22:38)*(.52f+.48f*a);
   // Float the severed outer blade of the wing away from its inner rib.
   // Both halves use the same curved edge but the cuts never join.
   for(int slice=0;slice<2;slice++){
    float cut=.50f+.055f*rib;
    float from=slice==0?0:cut+.046f;
    float to=slice==0?cut:1;
    var offset=slice==0?root:root+V(-9*a,sign*(key==30?9:18)*a);
    var left=offset+DarkMantleEdge(key,rib,a,from);
    var right=offset+DarkMantleEdge(key,rib,a,to);
    var mid=offset+DarkMantleEdge(key,rib,a,(from+to)*.5f);
    var heel=left+V(0,sign*width);
    var web=mid+V(0,sign*width*.32f);
    // Scalloped trailing edge: a long tooth at each knuckle which
    // stretches thin in the middle of the web and tapers at the tip.
    canvas.DrawColoredPolygon([left,mid,right,web,heel],Alpha(riftNight,.91f*a));
    canvas.DrawColoredPolygon([left,mid,web],Alpha(shade,.86f*a));
    canvas.DrawLine(left,mid,Alpha(seam,.76f*a),2.1f,true);
    canvas.DrawLine(mid,right,Alpha(riftRim,.6f*a),1.2f,true);
    canvas.DrawLine(web,right,Alpha(shade,a),1.7f,true);
    if(slice==1){
     canvas.DrawLine(left,heel,Alpha(seam,.58f*a),1.5f,true);
     var barb=right+V(-21*a,sign*4);
     canvas.DrawLine(right-V(7,0),barb,Alpha(seam,.72f*a),1.25f,true);
    }
   }
  }
 }
}
