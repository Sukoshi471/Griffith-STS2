namespace WhiteHawk;

public sealed partial class Motion {
 // age starts at confirmed block, independently of the held card and topdeck.
 public static float ReadBladeOpacity(float age)=>age<=0||age>=.46f?0:Ease(age/.019f)*(1-Ease((age-.083f)/.377f));

 // The silver blade meets the edge just beyond its midpoint on contact pose 16.
 // Other forms arrest it at the wing or in front of the cloak / horse's head.
 public static Vector2 ReadBladeContact(int look)=>look switch{
  1=>V(105,-167),2=>V(151,-154),3=>V(101,-112),4=>V(181,-186),
  _=>RapierRoot(16).Lerp(RapierTip(16),.54f)-V(23*Pulse(.32f),0)
 };
 // A curved afterimage with a tangent through the contact, never a second weapon.
 public static Vector2 ReadBladeTrace(int look,float f){
  f=Math.Clamp(f,0,1);
  var p=ReadBladeContact(look);
  float y=2*f-1;
  return look switch{
   1=>p+V(48*y-57*y*y,103*y),
   2=>p+V(77*y-42*y*y,-81*y),
   3=>p+V(34*y-18*y*y,-58*y),
   4=>p+V(83*y-24*y*y,-109*y),
   _=>p+V(92*y-24*y*y,-48*y-48*y*y)
  };
 }
 void ReadBladeInk(float age,int look,bool front){
  float a=ReadBladeOpacity(age);
  if(a<=.001f)return;
  var p=ReadBladeContact(look);
  var rim=look switch{1=>new Color("fe6350"),2=>dawnGold,3=>new Color("e6ba7d"),4=>new Color("96c0ff"),_=>ice};
  var hot=look switch{1=>new Color("ffb6a4"),3 or 4=>gilt,_=>Colors.White};
  float size=look==3?.67f:look==4?1.11f:1;
  if(!front){
   // Sweep and taper behind the body. A second, shorter edge on the light
   // form opens like the primary feathers; the black wing folds down instead.
   float start=.87f*Ease((age-.087f)/.35f);
   float stop=.52f+.48f*Ease(age/.155f);
   var last=ReadBladeTrace(look,start);
   for(int i=1;i<=16;i++){
    float f=i/16f;
    var next=ReadBladeTrace(look,Mathf.Lerp(start,stop,f));
    float w=Pulse(f-.03125f);
    var offset=(next-last).Normalized().Orthogonal()*size;
    canvas.DrawLine(last,next,Alpha(midnight,.67f*a),1+16*size*w,true);
    canvas.DrawLine(last,next,Alpha(rim,.86f*a),1+9*size*w,true);
    canvas.DrawLine(last,next,Alpha(hot,.97f*a),.6f+2*w,true);
    if(look is 1 or 2){
     var d=offset*(look==1?-1:1)*(12+w*9);
     canvas.DrawLine(last+d,next+d,Alpha(rim,.78f*a*w),1+2*w,true);
    }
    last=next;
   }
   return;
  }
  // The first few frames are the bind. Glancing fragments then follow short
  // ballistic paths, all confined to the player's side of the encounter.
  float bind=a*(1-Ease((age-.022f)/.089f));
  if(bind>.005f){
   var axis=(ReadBladeTrace(look,.53f)-ReadBladeTrace(look,.47f)).Normalized();
   var normal=axis.Orthogonal();
   var longRay=axis*(size*(11+39*bind));
   var shortRay=normal*(size*(7+21*bind));
   canvas.DrawColoredPolygon([p-longRay,p+shortRay*.23f,p+longRay,p-shortRay*.23f],Alpha(rim,bind));
   canvas.DrawColoredPolygon([p-shortRay,p-longRay*.07f,p+shortRay,p+longRay*.07f],Alpha(hot,bind));
   canvas.DrawCircle(p,5*size*bind,Alpha(Colors.White,bind));
  }
  int total=look switch{3=>8,4=>14,_=>11};
  for(int i=0;i<total;i++){
   float t=age-.006f*(i%4);
   float life=.234f+.048f*(i%5);
   if(t<=0||t>=life)continue;
   float v=t/life;
   float angle=-1.48f+2.29f*((i*3)%total)/(total-1);
   if(look==1)angle+=.26f;
   if(look==2)angle-=.2f;
   var velocity=Vector2.Right.Rotated(angle)*(size*(180+39*(i*5%7)));
   float gravity=look==2?65:look==1?360:244;
   var q=p+velocity*(t*(1-.72f*t))+V(0,gravity*t*t);
   var tangent=(velocity*(1-1.44f*t)+V(0,2*gravity*t)).Normalized();
   var tail=q-tangent*(2+size*(9+3*(i%3))*(1-v));
   float alpha=a*(1-Ease((v-.42f)/.58f));
   canvas.DrawLine(tail,q,Alpha(i%3==0?hot:rim,alpha),1+1.8f*(1-v),true);
   if(i%3==1)canvas.DrawCircle(q,1.8f*(1-v),Alpha(hot,alpha));
  }
 }
}
