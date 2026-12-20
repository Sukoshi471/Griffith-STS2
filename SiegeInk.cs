namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color SiegeStone=new("cca571"),SiegeShadow=new("2b1b23"),SiegeRed=new("bb392b"),SiegeLight=new("ffe4af");
 bool SiegeZoddActive=>siegeKey is 14 or 57 or 58&&SiegeVisible&&SiegeAge<.43f&&
     !(chase.Id==7&&chase.Clip!=null)&&!ZoddPerforming&&!SkirmishPartnerActive(7)&&reveals[0].Clip==null;
 public static int SiegeZoddFrame(bool beast,int beat,int count,float wind,float age){
  if(beat<0)return beast?wind<.25f?66:wind<.55f?67:63:wind<.26f?45:wind<.6f?60:61;
  if(age>=.345f)return beast?66:45;
  bool end=beat+1>=count;
  if(beast){
   if(end)return age<.048f?64:age<.151f?65:age<.245f?68:66;
   return beat switch{
    0=>age<.062f?64:age<.133f?65:67,
    1=>age<.055f?63:age<.102f?64:66,
    _=>age<.081f?68:age<.146f?67:63
   };
  }
  if(end)return age<.041f?46:age<.111f?47:age<.21f?62:45;
  return beat switch{
   0=>age<.058f?46:age<.139f?47:61,
   1=>age<.067f?47:age<.111f?62:60,
   _=>age<.074f?46:age<.161f?60:61
  };
 }
 // Even if a kill cancels the remaining contacts, finish the retreat from
 // the last confirmed hit. None of the first three beats retreats early.
 public static float SiegeRetreat(int beat,int count,float age){
  if(beat<0)return 0;
  float start=beat+1>=count?.147f:.251f;
  return Ease((age-start)/(.422f-start));
 }
 public static Vector2 SiegeFoot(Vector2 home,Vector2 aim,bool beast,int beat,int count,float wind,float age){
  var plant=V(aim.X-(beast?124:161),Math.Clamp(aim.Y+(beast?159:166),-85,8));
  if(beat<0){
   float travel=Ease((wind-.13f)/.87f);
   return home.Lerp(plant,travel)-V(0,(beast?121:82)*Pulse(travel));
  }
  float back=SiegeRetreat(beat,count,age);
  float rise=beat==2&&count>3?102*Pulse((age-.042f)/.197f):0;
  float drive=(beat%2==0?1:-1)*23*Pulse(age/.154f);
  return (plant+V(drive,-rise)).Lerp(home,back)-V(0,61*Pulse(back));
 }
 void SiegeInk(int key,Vector2 aim,int beat,int count,float wind,float age){
  if(key==48&&siegeOutcome>0&&OutcomeAge>=0&&OutcomeAge<.43f)
   GeneralReward(aim,siegeOutcome,OutcomeAge/.43f);
  if(age>=.43f)return;
  if(beat<0)age=-1;
  else if(age<0)return;
  switch(key){
   case 46:BreachWall(aim,wind,age);break;
   case 48:FallenStandard(aim,wind,age);break;
   case 14:case 57:case 58:SiegeRush(aim,beat,count,wind,age);break;
  }
 }
 void SiegeRush(Vector2 aim,int beat,int count,float wind,float age){
  bool joined=(fieldMask&128)!=0;
  bool beast=form==0&&!joined||(knownForms&128)!=0;
  bool last=beat+1>=count;
  var hue=count==4?new Color("ff4832"):new Color("ff9f60");
  if(SiegeZoddActive){
   var home=BandHome(7);
   if(!joined){
    var left=canvas.GetGlobalTransformWithCanvas().AffineInverse()*Vector2.Zero;
    home=V(Math.Min(left.X-277,-277),16);
   }
   var foot=SiegeFoot(home,aim,beast,beat,count,wind,age);
   int frame=SiegeZoddFrame(beast,beat,count,wind,age);
   float back=SiegeRetreat(beat,count,age);
   float flex=Ease(wind/.61f)*(1-back);
   float height=Mathf.Lerp(225,beast?407:349,flex);
   if(beat<0&&wind>.25f&&wind<.95f){
    float rush=Pulse((wind-.25f)/.7f);
    Draw(frame,foot-V(73,0),height,.19f*rush,false,beast);
    for(int j=0;j<4;j++){
     var end=foot-V(61,76+32*j);
     canvas.DrawLine(end-V(62+19*j,6),end,Alpha(hue,.73f*rush),1+j%2,true);
    }
   }
   if(beast&&(beat<0||last)){
    float spread=beat<0?Pulse(wind):Pulse(age/.24f);
    if(spread>.02f)SiegeWing(foot-V(14,height*.68f),spread,hue);
   }
   AllyPose(frame,foot,height,.91f+.09f*flex);
  }
  // An actor occupied by another action still owns its pose; the contact
  // marks below come only from the card's actual damage callback.
  if(beat<0)return;
  float t=age/(last?.217f:.157f);
  float sign=(beat&1)==0?1:-1;
  if(t<1){
   float angle=last?1.32f:beat==2?-.97f:sign*.58f;
   if(beast){
    for(int j=-1;j<=1;j++){
     var point=aim+Vector2.Right.Rotated(angle).Orthogonal()*j*30;
     SignatureArc(point,angle,154+(last?45:0)-Math.Abs(j)*26,last?19:12,sign*38,t,hue,1);
    }
   }else{
    SignatureArc(aim,angle,last?205:171,last?31:19,sign*51,t,hue,1);
    SignatureArc(aim+V(-18,15),angle,141,4,sign*39,t,SiegeLight,.8f);
   }
   SteelFragments(aim,Vector2.Right.Rotated(angle),t,hue,beat+57,1);
  }
  if(last&&age>=.027f&&age<.298f)ArmorLanding(V(aim.X,9),(age-.027f)/.271f,1);
 }
 void SiegeWing(Vector2 shoulder,float open,Color ink){
  // A single visible wing folds down behind the mane from its bony root.
  var elbow=shoulder+V(-108,-104*open);
  var prev=shoulder;
  for(int j=0;j<5;j++){
   var end=elbow+V(-(87+24*j)*open,(-61+57*j)*open);
   canvas.DrawColoredPolygon([prev,elbow,end],Alpha(SiegeShadow,.91f*open));
   canvas.DrawLine(elbow,end,Alpha(ink,.61f*open),2,true);
   prev=end;
  }
  canvas.DrawLine(shoulder,elbow,Alpha(SiegeShadow,open),13,true);
 }
 // A staggered masonry seam exposes the enemy at the moment of contact.
 void BreachWall(Vector2 p,float wind,float age){
  float t=Math.Clamp(age/.43f,0,1);
  float a=Ease(wind/.49f)*(1-Ease((t-.48f)/.52f));
  if(a<.015f)return;
  for(int j=0;j<18;j++){
   int row=j/3,col=j%3;
   var offset=V((col-1)*55+(row%2==0?13:-13),(row-2.5f)*31);
   var dir=offset.Normalized();
   float blast=age<0?0:Ease((age-.009f*Math.Abs(row-3))/.25f);
   var mid=p+offset+dir*(34*(1-wind)+blast*(68+11*(j%5)))+V(46*blast,172*t*t);
   var x=Vector2.Right.Rotated((j%2==0?1:-1)*blast*(1+j%4))*26;
   var y=x.Orthogonal()*.54f;
   float alpha=a*(age<0?.51f:.85f);
   canvas.DrawColoredPolygon([mid-x-y,mid+x-y,mid+x+y,mid-x+y],Alpha(j%3==1?SiegeShadow:new Color("765345"),alpha));
   canvas.DrawPolyline([mid-x+y,mid-x-y,mid+x-y],Alpha(SiegeStone,a),2,true);
  }
  if(age<0)return;
  SignatureArc(p,.04f,196,24,-12,age/.174f,SiegeLight,a);
  IronSparks(p,t,SiegeStone,a,16);
 }
 void FallenStandard(Vector2 p,float wind,float age){
  float f=Ease(age/.27f);
  float a=Ease(wind/.39f)*(1-Ease((age-.213f)/.217f));
  var pole=p+V(54+83*f,27+61*f);
  var up=Vector2.Up.Rotated(.12f+1.79f*f);
  var top=pole+up*217;
  canvas.DrawLine(pole,top,Alpha(SiegeShadow,a),7,true);
  canvas.DrawLine(pole,top,Alpha(SiegeStone,a),2,true);
  for(int i=0;i<3;i++){
   var start=top-up*(11+21*i);
   var mid=start+V(-74,17*MathF.Sin(wind*5+i*.39f+f*4));
   var end=mid+V(-93-14*i,17+8*i+45*f);
   canvas.DrawPolyline([start,mid,end],Alpha(SiegeRed,.83f*a),20-i*3,true);
   canvas.DrawLine(mid,end,Alpha(SiegeStone,.68f*a),1.4f,true);
  }
  if(age<0)return;
  SignatureArc(p,.77f,222,26,-34,age/.184f,SiegeRed,a);
  SignatureArc(p+V(23,-15),.77f,193,4,-28,age/.165f,SiegeLight,a);
  SteelFragments(p,V(.64f,.77f),age/.228f,SiegeLight,48,a);
  var helm=p+V(139*f,74*f*f-111*Pulse(f));
  var tilt=Vector2.Right.Rotated(f*4.46f);
  var brow=tilt.Orthogonal();
  canvas.DrawCircle(helm,23,Alpha(SiegeShadow,a));
  for(int j=-1;j<=1;j++)canvas.DrawLine(helm+tilt*18+brow*(j*8),helm-tilt*18+brow*(j*8),Alpha(ArmorSteel,a),4,true);
  canvas.DrawArc(helm,22,0,Mathf.Tau,22,Alpha(ArmorSteel,a),3,true);
 }
 void GeneralReward(Vector2 p,int outcome,float t){
  float a=1-Ease((t-.72f)/.28f);
  // These cues are gated on completed Weak/Energy commands, not predicted HP.
  if(outcome==1){
   for(int j=0;j<2;j++){
    var point=p+V(0,59*Ease(t)-59+j*22);
    canvas.DrawPolyline([point-V(33,16),point,point+V(33,-16)],Alpha(SiegeShadow,a),10,true);
    canvas.DrawPolyline([point-V(33,16),point,point+V(33,-16)],Alpha(new Color("bbd593"),a),5,true);
   }
  }else if(outcome==2){
   for(int j=-1;j<=1;j+=2){
    float slide=Ease(t/.92f);
    var gem=p.Lerp(V(13+j*21,-163),slide)+V(0,j*72*Pulse(slide));
    canvas.DrawCircle(gem,16,Alpha(SiegeRed,a));
    canvas.DrawArc(gem,16,0,Mathf.Tau,22,Alpha(SiegeLight,a),2,true);
    canvas.DrawPolyline([gem+V(4,-11),gem-V(4,0),gem+V(4,0),gem+V(-4,11)],Alpha(Colors.White,a),3,true);
   }
  }
 }
}
