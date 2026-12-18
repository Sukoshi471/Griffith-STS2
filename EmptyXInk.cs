namespace WhiteHawk;

public sealed partial class Motion {
 // The caller has already included the companion block, sortie bonus and
 // exhaust bonus. No target, hit stop, block stamp or payment is emitted.
 public static float EmptyXOpacity(float age){
  if(age<=0||age>=.38f)return 0;
  return Ease(age/.04f)*(1-Ease((age-.215f)/.165f));
 }
 public static Vector2 EmptyXAnchor(int look)=>look switch{
  1=>V(179,-211),2=>V(169,-216),3=>V(147,-142),
  4=>V(245,-217),_=>V(156,-184)
 };
 void EmptyXInk(int key,float age,int look){
  float a=EmptyXOpacity(age);
  if(a<.005f)return;
  float close=Ease((age-.042f)/.285f);
  var root=EmptyXAnchor(look);
  var edge=look switch{1=>riftRim,2=>dawnGold,3=>new Color("bda992"),4=>dawnPearl,_=>GuardRim};
  switch(key){
   case 10:{
    // Wind the unpaid preview arc back from its open end. The two sides
    // turn edge-on separately, without ever forming a closed guard.
    var pivot=GuardPin(10,-1,1,0,false)+V(-93,123);
    float arc=.97f*(1-Ease(age/.198f));
    if(arc>.004f)canvas.DrawArc(pivot,152,-1.48f,-1.48f+arc,18,Alpha(edge,a*.66f),1.8f,true);
    var hinge=root+V(31*(1-close),-37+68*close);
    for(int s=-1;s<=1;s+=2){
     float fold=Ease((age-(s<0?.012f:.067f))/.214f);
     float width=s*(5+29*(1-fold));
     var crown=hinge+V(width*.27f,-34);
     var lip=hinge+V(width,-23);
     var rim=hinge+V(width*.82f,9);
     var tip=hinge+V(width*.27f,30);
     canvas.DrawPolyline([crown,lip,rim,tip],Alpha(GuardSlate,a*.81f),5,true);
     canvas.DrawPolyline([crown,lip,rim,tip],Alpha(edge,a*(.8f-.4f*fold)),1.65f,true);
    }
    break;
   }
   case 58:{
    // A broad back retreats into its mouthpiece. Only the exposed length
    // changes, so the bevel keeps its width until it disappears.
    var steel=fieldArmor?ArmorSteel:GuardRim;
    var pin=root+V(24-21*close,1+78*close);
    var axis=Vector2.Up.Rotated(.47f-.62f*close);
    var n=axis.Orthogonal();
    float left=104*(1-Ease((age-.032f)/.25f));
    if(left>.5f){
     var crown=pin+axis*left;
     float taper=Math.Min(left*.55f,18);
     var bevel=crown-axis*taper;
     var w=n*Math.Min(10,left*.44f);
     canvas.DrawColoredPolygon([pin-w,bevel-w,crown,bevel+w,pin+w],Alpha(GuardSlate,a*.89f));
     canvas.DrawPolyline([pin-w,bevel-w,crown,bevel+w],Alpha(steel,a*.81f),1.8f,true);
     canvas.DrawLine(pin,crown,Alpha(edge,a*.46f),1.4f,true);
    }
    canvas.DrawLine(pin-n*15,pin+n*15,Alpha(GuardSlate,a),6,true);
    canvas.DrawLine(pin-n*15,pin+n*15,Alpha(fieldArmor?ArmorCinder:GuardBrass,a*.81f),2,true);
    canvas.DrawLine(pin-axis*3,pin-axis*26,Alpha(GuardSlate,a*.84f),9,true);
    for(int i=0;i<4;i++){
     var knot=pin-axis*(5+5*i);
     canvas.DrawLine(knot-n*4,knot+n*4+axis*2,Alpha(steel,a*.69f),1.3f,true);
    }
    break;
   }
   case 83:{
    // A quiet implosion by the caster's side. Nothing reaches the enemy.
    var pupil=root+V(38*(1-close),39*close);
    float radius=22*(1-close);
    if(radius>.45f){
     canvas.DrawCircle(pupil,radius,Alpha(riftNight,a*.87f));
     canvas.DrawArc(pupil,radius,-2.65f+close*2,.86f+close*2,17,Alpha(riftBlood,a*.87f),2,true);
    }
    for(int i=0;i<5;i++){
     float curl=Ease((age-i*.016f)/.279f);
     if(curl>.987f)continue;
     var dir=Vector2.Right.Rotated(i*Mathf.Tau/5-1.36f*curl);
     var basePt=pupil+dir*(radius+2);
     var joint=basePt+dir.Rotated(.36f+curl)*17*(1-curl);
     var tip=joint+dir.Rotated(.83f+curl)*14*(1-curl);
     canvas.DrawPolyline([basePt,joint,tip],Alpha(riftNight,a*.81f),4,true);
     canvas.DrawLine(joint,tip,Alpha(i==0?edge:riftBlood,a*.71f),1.6f,true);
    }
    break;
   }
  }
 }
}
