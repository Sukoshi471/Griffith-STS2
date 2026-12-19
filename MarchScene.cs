namespace WhiteHawk;
public sealed partial class Motion {
 public static float MarchOpacity(float wind,float age)=>age<0?Ease(wind/.58f)*(.7f+.3f*Ease((wind-.6f)/.4f)):1-Ease((age-.36f)/.22f);
 public static Vector2 MarchFocus(int key,float wind,float age){
  float u=age<0?Ease(wind):1,t=Ease(age/.58f);
  return key switch{
   21=>V(130-40*u-130*t,-187-28*u-28*t),
   36=>V(182-32*u-12*t,-106-9*u-17*t),
   39=>V(154,-210-74*u-51*t),
   72=>V(352-64*u-308*t,-180-77*u-106*Pulse(t)+54*t),
   _=>Vector2.Zero
  };
 }
 static readonly RelicPiece moonPass=new(72,V(229,174),
  V(8,131),V(89,64),V(77,82),V(163,8),V(266,1),V(365,9),V(344,83),V(407,47),V(457,105),
  V(407,216),V(471,175),V(423,273),V(438,312),V(318,288),V(372,349),V(221,295),V(104,323),V(133,272),V(31,213),V(63,180));
 void MarchScene(int key,float wind,float age,bool ready){
  float a=MarchOpacity(wind,age);
  if(a<.01f)return;
  switch(key){
   case 21:
    PrintCut(key,age<0?wind:1,age,a);
    break;
   case 36:case 39:
    HillLight(key,wind,age,a,key==39||ready);
    break;
   case 72:{
    var origin=V(-191,-468);
    const float z=.95f;
    Relief(moonPass,origin,z,a);
    if(age<0)break;
    // Wind cuts across the painted mane, then breaks on the bare bough.
    for(int i=0;i<5;i++){
     float u=(age-.047f*i)/.29f;
     if(u<=0||u>=1)continue;
     var d=V(1,.37f-i*.042f);
     var start=origin+(V(185+i*13,127+i*19)-V(229,174))*z;
     var tip=start+d*((104+i*14)*u)-V(0,10*Pulse(u));
     var tail=tip-d*(18*Pulse(u)+4);
     var ink=i%2==0?dawnSteel:RearSky;
     canvas.DrawLine(tail,tip,Alpha(ink,a*Pulse(u)*.85f),i==2?2.6f:1.4f,true);
    }
    break;
   }
  }
 }
}
