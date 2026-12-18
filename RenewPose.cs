namespace WhiteHawk;

public sealed partial class Motion {
 // Age starts at the arrival of the overhead diamond. Return an additive
 // offset and angle: the field slot, breathing and facing remain the caller's.
 public static (int pose,float tilt,Vector2 offset) RenewPose(int id,bool beast,bool armored,float age){
  int pose=WaitingPose(id,beast,armored);
  if(id<0||id>11||!(age>0&&age<.46f))return(pose,0,Vector2.Zero);
  // Each cue keeps its waiting cel: several neighboring frames are actual
  // attacks and even one frame of them would imply an extra action.
  (float dip,float bend,float settle,float weight)=id switch{
   0 when armored=>(.165f,.031f,.23f,3.3f),
   0=>(.136f,.043f,.27f,2.6f),
   1=>(.104f,.042f,.42f,1.8f),
   2=>(.084f,.032f,.46f,1.3f),
   3=>(.202f,.025f,.14f,3.8f),
   4=>(.154f,.036f,.3f,1.9f),
   5=>(.113f,.047f,.23f,1.5f),
   6=>(.119f,.039f,.33f,2.2f),
   7 when beast=>(.19f,.024f,.24f,3.6f),
   7=>(.14f,.036f,.37f,2.8f),
   8=>(.196f,.021f,.14f,3.2f),
   9=>(.122f,.029f,.29f,2.3f),
   10=>(.091f,.032f,.32f,1.6f),
   _=>(.147f,-.032f,.36f,-3.8f)
  };
  float lift=beast&&id>=8?.88f:1;
  float recover=dip+(.46f-dip)*.59f;
  float down=Ease(age/dip)*(1-Ease((age-dip)/(recover-dip)));
  float rebound=Ease((age-dip)/(recover-dip))*(1-Ease((age-recover)/(.46f-recover)));
  float tilt=bend*(down-settle*rebound)*lift;
  // A tiny countershift anchors the near boot. The shroud floats up
  // instead, following its trailing fabric with a slower second motion.
  float dy=weight*(down-.28f*rebound);
  return(pose,tilt,V(-tilt*37,dy));
 }

 void RenewDust(int id,Vector2 foot,float age){
  if(id<0||id>11||!(age>0&&age<.46f))return;
  bool beast=(knownForms&(1<<id))!=0;
  bool heavy=id is 3 or 7 or 8||id==0&&fieldArmor;
  if(id==11){
   // Rakshas is suspended above the ground. Two loose threads curl
   // back into the robe instead of producing a footfall.
   float u=age/.46f;
   for(int side=-1;side<=1;side+=2){
    var p=foot+V(-33+side*18,-9-u*36);
    var q=p+V(-21-22*Pulse(u),12*side);
    canvas.DrawLine(p,q,Alpha(riftRim,.56f*Pulse(u)),1.6f,true);
   }
   return;
  }
  if(heavy){
   float t=(age-(id==7&&!beast?.119f:.16f))/.279f;
   if(t<=0||t>=1)return;
   float fade=Pulse(t);
   for(int s=-1;s<=1;s+=2){
    var toe=foot+V(s*(id==3?23:51),-3);
    var edge=toe+V(s*24*Ease(t),0);
    canvas.DrawLine(toe,edge,Alpha(linkGold,.47f*fade),1.4f,true);
    for(int i=0;i<2;i++){
     var p=toe+V(s*(9+17*i)*t,-(6+i*5)*fade);
     canvas.DrawCircle(p,1.6f-.7f*t,Alpha(linkGold,.64f*fade));
    }
   }
   return;
  }
  // On lighter characters the reflected glint travels back toward the
  // grip, never out toward the enemy. Anchors are local to the idle art.
  var from=id switch{
   0=>V(-99,-8),1=>V(40,-68),2=>V(-36,-42),
   4=>V(21,-78),5=>V(63,-51),6=>V(39,-116),
   9=>beast?V(56,-79):V(41,-166),
   _=>beast?V(-35,-96):V(37,-89)
  };
  var to=id switch{
   0=>V(-9,-92),1=>V(-2,-119),2=>V(-25,-112),
   4=>V(0,-121),5=>V(39,-60),6=>V(13,-128),
   9=>beast?V(13,-107):V(38,-121),
   _=>beast?V(-17,-114):V(9,-105)
  };
  float q1=(age-.028f)/.319f;
  if(q1<=0||q1>=1)return;
  var v=foot+from.Lerp(to,Ease(q1));
  float a=Pulse(q1);
  canvas.DrawCircle(v,6*a,Alpha(linkGold,.21f*a));
  canvas.DrawLine(v-V(4*a,0),v+V(4*a,0),Alpha(linkIce,.89f*a),1.7f,true);
  canvas.DrawLine(v-V(0,8*a),v+V(0,8*a),Alpha(linkGold,a),1.2f,true);
 }
}
