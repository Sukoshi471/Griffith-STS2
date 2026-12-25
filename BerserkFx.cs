namespace WhiteHawk;
public sealed partial class Motion {
 const float ArmorWindup=.374f;
 const float ArmorPlant=.159f;
 static readonly Color ArmorCinder=new("ff4928"),ArmorSteel=new("c0d0df"),ArmorInk=new("190f1a");
 void ArmorHitSound(int beat,bool metal)=>HeavySound(76,beat+1,metal);

 // 112 straight, 113 follow-through, 114 low, 115 rising, 116 recovery.
 public static int BerserkPose(int beat,float age,bool final){
  if(final)return age switch{<.067f=>112,<.12f=>113,<.17f=>114,_=>116};
  if((beat&1)!=0)return age switch{<.058f=>115,<.095f=>110,_=>111};
  return age switch{<.063f=>112,<.107f=>113,<.149f=>114,<.176f=>110,_=>111};
 }
 void BerserkStrike(){
  var q=vanguardCue;
  bool timed=q==null||!q.Valid||q.cuts==null;
  var aim=chase.HasAim?chase.Aim:V(410,-147);
  float speed=timed?1:q.speed;
  float elapsed=(float)(clock-chase.Start)*speed;
  float Age(int i)=>timed?elapsed-LionRig.Hit(i):(float)(clock-q.cuts[i])*speed;
  if(timed?elapsed<LionRig.Contact:q.count==0){
   ArmorLeap(aim,timed?elapsed*ArmorWindup/LionRig.Contact:elapsed,1);
   return;
  }
  int n=timed?chase.Hits:Math.Min(q.count,q.cuts.Length);
  if(n<=0)return;
  int beat=n-1;
  while(beat>0&&Age(beat)<0)beat--;
  float age=Age(beat);
  bool final=beat==(timed||q.complete?n:chase.Hits)-1;
  int frame=BerserkPose(beat,age,final);
  float back=timed||q.complete?Math.Clamp(1+(elapsed-chase.Duration*speed)/(timed?.096f:ReturnSpan),0,1):0;
  var home=GutsHome();
  var root=ArmorStride(home,aim,ArmorWindup,age,final,back);
  float rest=Ease((back-.52f)/.48f),opacity=1-.09f*rest;
  float height=ArmorScale(ArmorWindup,back);
  ArmorShade(V(root.X,home.Y),Math.Clamp((home.Y-root.Y)/105,0,1),rest,opacity);
  if(back>.12f)frame=back<.45f?116:back<.77f?109:108;
  RememberGuts(root);
  ArmorGround(frame,root,height,opacity,rest);
  // A short-lived crossing cut survives the next contact; there are no
  // additional damage events if the target falls before the last strike.
  for(int i=Math.Max(0,beat-1);i<=beat;i++){
   float t=Age(i)/.165f;
   if(t<0||t>=1)continue;
   bool slam=final&&beat==i;
   float angle=slam?1.11f:(i&1)==0?.47f:-.89f;
   var p=aim+V(0,slam?0:(i&1)==0?8:-13);
   float a=opacity*(beat==i?1:.47f);
   SignatureArc(p,angle,slam?226:179,slam?43:25,slam?-31:24,t,ArmorCinder,a);
   var cross=Vector2.Right.Rotated(angle).Orthogonal();
   SignatureArc(p+cross*(slam?45:29),angle,144,5,12,t,ArmorSteel,a*.73f);
   IronSparks(p,t,chase.Metal?ArmorSteel:ArmorCinder,a,slam?17:9);
  }
  if(final&&age>.025f&&age<.264f)ArmorLanding(V(aim.X+32,9),(age-.025f)/.239f,opacity);
  if(final&&age>.087f&&age<.246f)
   ArmorLanding(V(aim.X-164,9),(age-.087f)/.159f,opacity*.59f);
 }
 void ArmorLeap(Vector2 aim,float elapsed,float a){
  var home=StartOfChase(GutsHome());
  float t=Math.Clamp((elapsed-ArmorPlant)/(ArmorWindup-ArmorPlant),0,1);
  var root=ArmorStride(home,aim,elapsed,0,false,0);
  RememberGuts(root);
  float load=Ease(elapsed/ArmorPlant);
  float height=ArmorScale(elapsed,0);
  a*=.91f+.09f*load;
  float flight=4*t*(1-t);
  ArmorShade(V(root.X,home.Y),Math.Max(flight,Math.Clamp((home.Y-root.Y)/105,0,1)),1-load,a);
  if(t<=0){
   SwordWeight(root,height,load,ArmorCinder);
   ArmorGround(elapsed<.061f?108:109,root,height,a,1-load);
   return;
  }
  float sec=Math.Min(elapsed,ArmorWindup);
  var body=ArmorHip(home,aim,sec);
  int key=Math.Min(5,(int)(t*6));
  // Eyes tracked in the six original 512px poses of leap.png.
  Vector2 hip=key switch{0=>V(306,199),1=>V(273,244),2=>V(310,218),3=>V(254,242),4=>V(300,218),_=>V(232,235)};
  Vector2 eye=key switch{0=>V(416,145),1=>V(472,267),2=>V(329,387),3=>V(113,174),4=>V(347,126),_=>V(323,187)};
  float size=key switch{0=>.74f,1=>.78f,2=>.72f,3=>.72f,4=>.68f,_=>.71f};
  size*=height/323;
  var corner=body-hip*size;
  float tail=Math.Min(.079f,sec-ArmorPlant);
  var prev=ArmorHip(home,aim,sec-tail);
  for(int j=1;j<=9;j++){
   float f=j/9f;
   var cur=ArmorHip(home,aim,sec-(1-f)*tail);
   for(int k=0;k<3;k++){
    var offset=V(-12,-40+k*31);
    canvas.DrawLine(prev+offset,cur+offset,Alpha(k==1?ArmorCinder:ArmorInk,a*f),f*(k==1?4:11),true);
   }
   prev=cur;
  }
  canvas.DrawTextureRectRegion(Sheet(20),new Rect2(corner,V(512,512)*size),
    new Rect2(key%3*512,key/3*512,512,512),Alpha(Colors.White,a));
  Noel.Draw(canvas,Noel.Leap+key,new Rect2(corner,V(512,512)*size),a);
  var glare=corner+eye*size;
  canvas.DrawLine(glare-V(47,2),glare,Alpha(ArmorCinder,a),2,true);
 }
 void ArmorLanding(Vector2 center,float t,float a){
  a*=1-Ease(t);
  for(int j=0;j<12;j++){
   float side=(j&1)==0?1:-1;
   var end=center+V(side*(35+Ease(t)*(66+29*(j%6))),-Pulse(t)*(14+(j*17)%71));
   var axis=V(side,-.68f+1.36f*t).Normalized();
   var edge=axis.Orthogonal()*(2+j%4);
   var back=end-axis*(11+j%5*4);
   canvas.DrawColoredPolygon(new[]{back-edge,end,back+edge},Alpha(ArmorInk,a));
   canvas.DrawLine(back-edge,end,Alpha(j%3==0?ArmorSteel:ArmorCinder,a),1.6f,true);
  }
 }
}
