namespace WhiteHawk;

public sealed partial class Motion {
 static readonly Color heelShade=new("171421"),heelRock=new("655764"),heelEdge=new("dfc79e"),
  heelSteel=new("bde6f2"),heelRust=new("f37c49");

 public static float HeelOpacity(int id,float entry,float age,float back){
  if(id is not (0 or 7)||!float.IsFinite(entry+age+back))return 0;
  float stay=1-Ease(back/.23f);
  if(age<0)return id==0&&entry>.49f&&entry<.86f?stay*.84f*Math.Max(0,Pulse((entry-.49f)/.37f)):0;
  return stay*(1-Ease(age/(id==0?.15f:.218f)));
 }

 // Ballistic paths relative to the boot. Zodd displaces stone to both sides.
 public static Vector2 HeelChip(int id,bool beast,int index,float t){
  t=Math.Clamp(t,0,1);
  int n=Math.Abs(index%19);
  float sign=id==0||n%2==0?-1:1;
  float scale=id==0?.72f:beast?1:.84f;
  float reach=(47+n*29%67)*scale,height=(14+n*17%44)*scale;
  return V((id==0?-8:sign*9)+sign*reach*t,2-n%5-4*t*(1-t)*height);
 }

 void HeelInk(Vector2 foot,int id,bool beast,float entry,float age,float back,bool metal){
  float a=HeelOpacity(id,entry,age,back);
  if(a<.002f)return;
  bool brace=age<0,heavy=id==7;
  float t=brace?(entry-.49f)/.37f:age/(heavy?.218f:.15f);
  Color rim=brace?heelEdge:metal?heelSteel:beast?heelRust:heelEdge;
  if(!heavy){
   float drag=Ease(t*3.2f);
   for(int i=0;i<3;i++){
    Vector2 toe=foot+V(12-i*13,1+i*2);
    Vector2 end=toe-V((106-17*i)*drag,2-i);
    canvas.DrawLine(toe,end,Alpha(heelShade,.86f*a),3,true);
    canvas.DrawLine(toe,end,Alpha(rim,.68f*a),1,true);
   }
  }else{
   float reach=(beast?114:89)*(.22f+.78f*Ease(t*3));
   for(int i=0;i<6;i++){
    float side=i%2==0?-1:1,lane=i/2-1;
    Vector2 root=foot+V(side*10,0),step=V(side*reach*(1-.21f*MathF.Abs(lane)),lane*6);
    Vector2 elbow=root+step*.39f+V(0,2),joint=root+step*.56f-V(0,2);
    canvas.DrawPolyline([root,elbow,joint,root+step],Alpha(heelShade,a),3,true);
    canvas.DrawLine(elbow,elbow+step*.29f+V(0,3),Alpha(heelShade,a),1.4f,true);
    canvas.DrawLine(root,elbow,Alpha(rim,a*(1-t)),1.1f,true);
   }
  }
  int chips=heavy?(beast?14:10):6;
  for(int i=0;i<chips;i++){
   float phase=t*(1+i%3*.12f);
   if(phase>=1)continue;
   Vector2 offset=HeelChip(id,beast,i,phase);
   if(brace)offset.Y*=.52f;
   Vector2 pos=foot+offset;
   float size=(heavy?4.3f:3.2f)*(1-i%3*.17f);
   Vector2 edge=V(size,0).Rotated(i*2.7f+phase*(i%2==0?5:-6));
   Vector2 tip=pos+edge.Orthogonal()*.83f;
   float opacity=a*(1-Ease((phase-.74f)/.26f));
   canvas.DrawColoredPolygon([pos-edge,tip,pos+edge,pos-edge.Orthogonal()*.51f],Alpha(i%2==0?heelShade:heelRock,opacity));
   canvas.DrawLine(tip,pos+edge,Alpha(rim,opacity),1.35f,true);
  }
 }
}
