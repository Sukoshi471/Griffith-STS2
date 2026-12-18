namespace WhiteHawk;

public sealed partial class Motion {
 public static float SortieOpacity(float age)=>age<=0||age>=.38f?0:Ease(age/.037f)*(1-Ease((age-.154f)/.226f));
 // The stamp stays at the vacated seat. Reserve 75 units per flank so
 // simultaneous orders remain distinct even in adjacent right-hand slots.
 public static Vector2 SortieFoot(int slot)=>slot is >=0 and <3?FieldPosition(slot)-V(0,9):Vector2.Zero;
 static readonly Color sortieCoal=new("181423"),sortieIvory=new("fff3d8"),sortieGold=new("ffcd66");
 void SortieInk(int id,int slot,bool extra,bool beast,float age){
  if(id is <0 or >12||slot is <0 or >2||!float.IsFinite(age))return;
  float a=SortieOpacity(age);
  if(a<.001f)return;
  var center=SortieFoot(slot)+RankShift(slot);
  bool released=beast&&id is >=7 and <=11;
  var metal=new Color((released?Clips.Ascended[id-7]:Clips.Allies[id]).Ink);
  float outwards=Ease(age/.21f);
  float strike=Pulse(age/.23f);
  float xScale=(.54f+.46f*outwards)*(released?1.08f:1);
  float yScale=.63f+.37f*strike;
  Vector2 P(float x,float y)=>center+V(x*xScale,y*yScale);
  var steel=Alpha(metal,a);
  var hot=Alpha(sortieIvory,a);
  var dark=Alpha(sortieCoal,a*.91f);
  void Cut(Vector2 from,Vector2 to,Color tint,float width=2){
   canvas.DrawLine(from,to,dark,width+2.8f,true);
   canvas.DrawLine(from,to,tint,width,true);
  }
  // An extra action leaves twin golden heel marks. A normal action leaves
  // only the unit's own weapon trace, regardless of the resulting reward.
  if(extra){
   for(int i=0;i<2;i++){
    float x=-62+i*12+6*Ease((age-i*.044f)/.17f);
    var tip=P(x+8,-2);
    Cut(P(x,-12),tip,Alpha(sortieGold,a),2.8f);
    Cut(tip,P(x-1,9),Alpha(sortieGold,a),2.8f);
   }
  }
  switch(id){
   case 0:case 12:{
    // The slab's flat bevel drags, then the leading corner bites.
    var tip=P(24+38*outwards,-13*strike);
    var heel=P(-34,5);
    canvas.DrawColoredPolygon([heel,P(-27,-6),tip,P(29+18*outwards,4)],dark);
    Cut(heel,tip,steel,5);
    canvas.DrawLine(heel,tip,hot,1.3f,true);
    if(id==12||fieldArmor)Cut(P(4,-19),P(27,10),Alpha(ArmorCinder,a),3);
    break;
   }
   case 1:{
    // Two halves of the captain's crossed guard close at the center.
    for(int s=-1;s<=1;s+=2){
     var tip=P(6+s*(9-7*outwards),9);
     var corner=P(6+s*34,-6);
     Cut(P(6+s*27,-21*strike-2),corner,hot);
     Cut(corner,tip,steel,3);
    }
    break;
   }
   case 2:{
    float x=-7+46*outwards;
    var tip=P(x+19,-12);
    var grip=P(x-8,1);
    Cut(P(x-22,8),grip,steel,3);
    canvas.DrawColoredPolygon([P(x-11,-3),tip,P(x-4,6)],hot);
    canvas.DrawLine(grip,tip,steel,2,true);
    canvas.DrawArc(P(x-22,8),4,0,Mathf.Tau,10,steel,1.5f,true);
    break;
   }
   case 3:{
    // Heavy mace butt, with staggered stone chips.
    float y=8-15*(1-Ease(age/.077f));
    Cut(P(-13,y),P(23,y),steel,6);
    Cut(P(5,y-16),P(5,y),hot,3);
    for(int i=0;i<6;i++){
     float t=Ease((age-.056f-.011f*i)/.23f);
     var q=P(5+(i%2==0?-1:1)*(14+i*5)*t,6-21*Pulse(t));
     canvas.DrawLine(q,q+V(4,-2),steel,2,true);
    }
    break;
   }
   case 4:{
    var corner=P(10,-4);
    Cut(P(-31,3),corner,steel,3);
    Cut(corner,P(-2,6),hot);
    Cut(P(-2,6),P(27+29*outwards,-7-11*strike),steel,3);
    break;
   }
   case 5:{
    Cut(P(-20,7),P(32,7),steel,4);
    for(int i=0;i<7;i++){
     float t=Ease((age-.013f*i)/.26f);
     var q=P(4+(i-3)*12*t,5-(12+i%3*8)*Pulse(t));
     canvas.DrawLine(q,q+V(2,3),i%2==0?hot:steel,2,true);
    }
    break;
   }
   case 6:{
    var staff=P(36,-23);
    Cut(staff,P(36,8),hot);
    var tail=P(-32,2-10*strike);
    canvas.DrawColoredPolygon([staff,P(35,-7),tail+V(2,5),P(-13,-8),tail-V(0,7)],dark);
    canvas.DrawLine(staff,tail-V(0,7),steel,3,true);
    canvas.DrawLine(P(35,-7),tail+V(2,5),steel,2,true);
    break;
   }
   case 7:{
    int n=released?3:1;
    for(int j=0;j<n;j++){
     float x=17*j;
     var bend=P(x-7,6);
     Cut(P(x-30,-15),bend,steel,3);
     Cut(bend,P(x+27,-5-17*strike),j==0?hot:steel,2.7f);
    }
    break;
   }
   case 8:{
    for(int j=-2;j<=2;j++){
     float x=8+j*16;
     float lift=Ease((age-.024f*Math.Abs(j))/.14f);
     var peak=P(x+5,-(released?29:22)*lift+Math.Abs(j)*5);
     var l=P(x-7,10);var r=P(x+7,10);
     if(lift<.01f)continue;
     canvas.DrawColoredPolygon([l,peak,r],dark);
     canvas.DrawLine(l,peak,steel,3,true);
     canvas.DrawLine(peak,r,hot,1.6f,true);
    }
    break;
   }
   case 9:{
    float x=18+45*outwards;
    Cut(P(x-55,6),P(x,-11),steel,3);
    canvas.DrawColoredPolygon([P(x-23,-11),P(x,-11),P(x-18,0)],hot);
    if(released)canvas.DrawLine(P(x-49,12),P(x-7,2),steel,2,true);
    break;
   }
   case 10:{
    var nock=P(-26+27*outwards,0);
    for(int s=-1;s<=1;s+=2){
     var tip=P(1,s*16);
     canvas.DrawLine(tip,nock,hot,1,true);
     Cut(tip,P(16,0),steel,2.5f);
    }
    var head=P(35+23*outwards,0);
    Cut(nock,head,hot);
    canvas.DrawLine(head-V(9,5),head,steel,2,true);
    canvas.DrawLine(head+V(-9,5),head,steel,2,true);
    break;
   }
   case 11:{
    for(int s=-1;s<=1;s+=2){
     var prev=P(-34,0);
     for(int j=1;j<=11;j++){
      float f=j/11f;
      var next=P(-34+88*f,s*(released?14:10)*MathF.Sin(6.28f*f-3*outwards)*Pulse(f));
      canvas.DrawLine(prev,next,s>0?steel:hot,1.4f+2.3f*Pulse(f),true);
      prev=next;
     }
    }
    break;
   }
  }
 }
}
