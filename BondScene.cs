namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color bondNight=new("10192c"),bondAsh=new("36475e"),bondMist=new("a3c2dd"),
  bondRed=new("842c2d"),bondEmber=new("ff934d"),bondLight=new("ffe2a1"),bondIvory=new("fff6df");
 public static bool BondReady(int key,int mask){
  int n=System.Numerics.BitOperations.PopCount((uint)(mask&0xfff));
  return key switch{9=>n>=2,47 or 62 or 69=>n>0,_=>false};
 }
 public static float BondOpacity(float wind,float age)=>age<0?
  Ease(wind/.54f)*(.57f+.43f*Ease((wind-.6f)/.4f)):1-Ease((age-.32f)/.26f);
 void BondScene(int key,float wind,float age,int mask){
  float a=BondOpacity(wind,age);
  if(a<.005f)return;
  float t=Math.Max(0,age);
  float rise=age<0?Math.Clamp(wind,0,1):1;
  bool ready=BondReady(key,mask);
  float answer=ready?Pulse(t/.58f):0;
  // Hold the scene while choosing a target. Fire, rain and hanging ribbons
  // continue moving even when the player's hand has stopped.
  float time=(float)(clock%1000);
  switch(key){
   case 9:BondCamp(time,rise,a,answer);break;
   case 47:BondRequest(time,rise,t,a,answer);break;
   case 62:BondStairs(time,rise,t,a,answer);break;
   case 69:BondRain(time,rise,t,a,answer);break;
   default:return;
  }
  // One mark per person, not one per attack or reward. Never replay the
  // support pose here: actors remain owned by their own motion tracks.
  for(int id=0;id<12;id++){
   if((mask&(1<<id))==0)continue;
   int slot=FieldSlot(fieldMask,id);
   if(slot<0)slot=FieldSlot(mask,id);
   if(slot>=3)continue;
   var from=StationFoot(slot)-V(0,239+12*slot);
   var end=key switch{9=>V(106,-214),47=>V(116,-336),62=>V(128,-410),_=>from-V(0,44)};
   float join=Ease((t-.024f*slot)/.28f);
   var tint=new Color(Clips.Allies[id].Ink);
   float light=a*(ready?1:.68f);
   if(key==69){
    var lamp=from-V(0,37+17*join);
    canvas.DrawCircle(lamp,19+14*answer,Alpha(bondEmber,.32f*light));
    canvas.DrawCircle(lamp,6,Alpha(bondLight,light));
    canvas.DrawArc(lamp+V(0,14),27+11*answer,3.45f,6.00f,16,Alpha(tint,light),3,true);
    continue;
   }
   var p=from.Lerp(end,join)-V(0,80*Pulse(join));
   if(join>.005f&&join<.995f){
    float back=Math.Max(0,join-.14f);
    var tail=from.Lerp(end,back)-V(0,80*Pulse(back));
    canvas.DrawLine(tail,p,Alpha(tint,light),2.3f,true);
   }
   canvas.DrawCircle(p,11+5*answer,Alpha(tint,.30f*light));
   canvas.DrawColoredPolygon([p-V(0,9),p+V(5,0),p+V(0,9),p-V(5,0)],Alpha(bondIvory,light));
  }
 }
 void BondCamp(float time,float rise,float a,float answer){
  var moon=V(108,-412);
  canvas.DrawCircle(moon,23,Alpha(bondLight,a));
  canvas.DrawCircle(moon-V(9,5),22,Alpha(bondNight,a));
  for(int i=0;i<12;i++){
   var p=V(-164+i*48,-376-(i*47)%81);
   canvas.DrawCircle(p,1.7f,Alpha(bondIvory,a*(.66f+.33f*MathF.Cos(i+time*4))));
  }
  for(int i=-1;i<=1;i++){
   var top=V(107+i*187,-263-(i==0?55:0)+32*(1-rise));
   var rim=top+V(0,66);
   var basePt=rim+V(0,99);
   var side=V(71,0);
   canvas.DrawColoredPolygon([rim-side,top,rim+side,basePt+side,basePt-side],Alpha(bondAsh,a*.82f));
   canvas.DrawColoredPolygon([rim-side,top,rim+V(17,0)],Alpha(bondMist,a*.41f));
   canvas.DrawLine(rim-side,rim+side,Alpha(bondNight,a),5,true);
   canvas.DrawColoredPolygon([rim,basePt+V(29,0),basePt-V(29,0)],Alpha(bondEmber,a*(.53f+.35f*answer)));
   canvas.DrawLine(top,top-V(0,29),Alpha(bondNight,a),3,true);
  }
  var fire=V(106,-99);
  canvas.DrawCircle(fire-V(0,43),93+57*answer,Alpha(bondEmber,a*(.19f+.19f*answer)));
  for(int i=-3;i<=3;i++){
   float sway=MathF.Sin(time*12+i*1.84f);
   var at=fire+V(i*14,0);
   var peak=at+V(17*sway,(-126+20*Math.Abs(i)-41*answer+16*sway)*rise);
   var mid=at.Lerp(peak,.42f)+V(10-sway*16,0);
   canvas.DrawColoredPolygon([at-V(17,0),mid-V(13,0),peak,mid+V(13,0),at+V(17,0)],
    Alpha(i%2==0?bondEmber:bondLight,.89f*a));
   float ember=(time*1.42f+(i+3)*.31f)%1;
   var spark=peak-V(18*sway,89*ember);
   canvas.DrawLine(spark,spark+V(2,8),Alpha(bondLight,a*(1-ember)),2,true);
  }
 }
 void BondRequest(float time,float rise,float t,float a,float answer){
  // A folded request carries the two colours of the Band. The seal stays
  // intact on a cancelled play and lifts only when the order resolves.
  float unfold=Ease(t/.24f);
  var seal=V(116,-336);
  var side=V(63+24*rise,0);
  var bottom=seal+V(0,40);
  var top=seal-V(0,49);
  for(int s=-1;s<=1;s+=2){
   var end=seal+V(s*(114+137*rise),43+15*MathF.Sin(time*4+s));
   var bend=seal.Lerp(end,.52f)-V(0,53+s*11);
   var color=s<0?bondRed:bondAsh;
   canvas.DrawColoredPolygon([seal,bend-V(0,14),end-V(0,15),end+V(0,14),bend+V(0,13)],Alpha(color,a));
   canvas.DrawPolyline([seal,bend-V(0,14),end-V(0,15)],Alpha(bondLight,a),2,true);
  }
  canvas.DrawColoredPolygon([top-side,top+side,bottom+side,bottom-side],Alpha(bondLight,a));
  canvas.DrawPolyline([bottom-side,seal,bottom+side],Alpha(new Color("9d6040"),a),2,true);
  float flap=60-119*unfold;
  if(Math.Abs(flap)>1)
   canvas.DrawColoredPolygon([top-side,top+side,top+V(0,flap)],Alpha(bondIvory,a));
  var wax=seal-V(0,22*unfold);
  canvas.DrawCircle(wax,19+9*answer,Alpha(bondRed,a));
  canvas.DrawArc(wax,15+9*answer,0,Mathf.Tau,23,Alpha(bondLight,a),2,true);
  for(int s=-1;s<=1;s+=2){
   var wing=wax+V(0,7);
   canvas.DrawColoredPolygon([wing,wing+V(s*(12+12*answer),-16),wing+V(s*4,-12)],Alpha(bondLight,a));
  }
 }
 void BondStairs(float time,float rise,float t,float a,float answer){
  var door=V(128,-410);
  float climb=Ease(t/.58f);
  for(int i=0;i<15;i++){
   var star=door+V((i*131)%483-227,17+(i*53)%188);
   canvas.DrawCircle(star,1.5f,Alpha(bondIvory,a*(.64f+.34f*MathF.Sin(i+time*3))));
  }
  for(int i=0;i<10;i++){
   float d=i/9f;
   float glow=Pulse((climb+.99f*d-.72f)/.54f);
   var p=door+V(-78*d,42+239*d*d+24*(1-rise));
   float width=23+149*d*d;
   var ledge=V(width,0);
   var step=V(0,7+24*d);
   canvas.DrawColoredPolygon([p-ledge,p+ledge,p+ledge+step,p-ledge+step],Alpha(bondNight,a*.78f));
   canvas.DrawLine(p-ledge,p+ledge,Alpha(bondMist.Lerp(bondLight,glow),a),2+glow*3,true);
  }
  float r=26+8*answer;
  canvas.DrawCircle(door,45+26*answer,Alpha(bondLight,a*(.14f+.18f*answer)));
  canvas.DrawArc(door,r,Mathf.Pi,Mathf.Tau,22,Alpha(bondLight,a),3,true);
  for(int s=-1;s<=1;s+=2){
   var post=door+V(s*r,0);
   canvas.DrawLine(post,post+V(0,42),Alpha(bondLight,a),3,true);
   canvas.DrawLine(post,post+V(s*103,104),Alpha(bondLight,a*answer),2,true);
  }
  float gap=3+20*answer;
  canvas.DrawRect(new Rect2(door-V(gap,12),V(2*gap,54)),Alpha(bondIvory,.89f*a));
 }
 void BondRain(float time,float rise,float t,float a,float answer){
  var sky=V(118,-392);
  float flash=Pulse((t-.025f)/.157f);
  canvas.DrawColoredPolygon([sky-V(288,16),sky+V(284,35),sky+V(186,243),sky-V(197,-214)],
   Alpha(bondAsh.Lerp(bondMist,.65f*flash),.73f*a));
  // Broken shelves of rock leave the protected space under the overhang dry.
  for(int i=0;i<3;i++){
   var lip=sky+V(-262+62*i,71*i-11);
   var tip=lip+V(155-24*i,21);
   canvas.DrawColoredPolygon([lip,tip,tip-V(71,-34),lip+V(0,85)],Alpha(bondNight,a));
   canvas.DrawLine(lip,tip,Alpha(bondMist,.64f*a),2,true);
  }
  for(int i=0;i<29;i++){
   float fall=(time*(1.69f+(i%4)*.19f)+i*.384f)%1;
   var p=sky+V((i*71)%476-173-62*fall,fall*252);
   if(p.X<-34&&p.Y>-304)continue;
   canvas.DrawLine(p,p+V(-9,31+9*rise),Alpha(bondMist,a*.79f*Pulse(fall)),i%3==0?2:1,true);
  }
  if(flash>.01f){
   var fork=sky+V(93,24);
   canvas.DrawPolyline([fork,fork+V(-31,41),fork+V(-9,34),fork+V(-71,115)],Alpha(bondIvory,a*flash),3,true);
  }
  var shelter=V(-68,-243);
  canvas.DrawCircle(shelter,41+23*answer,Alpha(bondEmber,a*(.19f+.24f*answer)));
  canvas.DrawArc(shelter,31,Mathf.Pi,Mathf.Tau,22,Alpha(bondLight,a*.81f),3,true);
 }
}
