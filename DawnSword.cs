namespace WhiteHawk;
public sealed partial class Motion {
 // forms.png: high guard, thrust, upright sword, quiet, summons, judgement.
 // Phases 0/1 are the hand preview; only phase 4 may make contact.
 public static int DawnSwordFrame(int key,int phase,int beat=0){
  int select(int lift,int lockOn,int brace,int wind,int impact,int follow,int rest)=>phase switch{
   0=>lift,1=>lockOn,2=>brace,3=>wind,4=>impact,5=>follow,_=>rest
  };
  return key switch{
   0=>select(15,14,14,12,13,14,15),
   3=>select(16,17,17,14,13,12,15),
   11=>select(15,12,12,15,13,14,12),
   28=>select(14,16,16,12,13,17,15),
   29=>select(12,14,12,14,13,14,15),
   30=>select(15,17,17,12,13,14,16),
   32=>select(14,12,12,16,17,14,15),
   35=>select(12,17,12,14,13,17,14),
   37=>select(15,14,15,16,14,16,15),
   68=>select(15,12,15,12,13,12,14),
   89 when beat==1=>select(16,12,14,12,13,16,15),
   89 when beat>=2=>select(16,12,16,14,13,17,15),
   89=>select(16,12,16,12,13,14,15),
   _=>15
  };
 }
 public static int DawnSwordPhase(Duel d,float u,int hits,int released,out int beat){
  beat=0;
  float first=d.Contact(0,hits);
  if(u<first||released<=0)return u<first*.54f?2:3;
  while(beat+1<hits&&u>=d.Contact(beat+1,hits)){
   beat++;
   if(beat>=released)return 3;
  }
  float age=(u-d.Contact(beat,hits))*(d.Seconds+.115f*(hits-1));
  if(age<.043f)return 4;
  if(beat+1<hits&&age>=.081f){beat++;return 3;}
  return age<.118f?5:6;
 }
 void DawnSword(Duel d,Vector2 origin,Vector2 aim,float u){
  int key=d.Key,hits=main.Hits;
  int released=SteelBound?Math.Min(steelRecorded,hits):hits;
  int phase=DawnSwordPhase(d,u,hits,released,out int beat);
  if(SteelBound&&key!=32){
   var active=SteelSingle(beat);
   if(active is {painted:false})phase=4;
   else if(active==null&&phase==4)phase=5;
  }
  int frame=DawnSwordFrame(key,phase,beat);
  var foot=origin+SwordStep(d,2,u,hits,aim,out _,out float v);
  bool ranged=key is 32 or 37;
  float lift=Pulse(Math.Min(v,1));
  if(key==37)foot+=V(-9*lift,0);
  if(key==32)foot-=V(0,24*Pulse(u));
  if(key==11)foot+=V(-13*lift,7*lift);
  if(key==68)foot-=V(22*lift,0);
  if(phase==4&&!ranged){
   var mark=SteelPoint(beat,aim)+V(0,HitLevel(beat));
   frame=DawnTouchPose(mark.Y);
   foot=DawnStep(mark);
  }else if(!ranged&&phase<=3){
   foot.X=Math.Min(foot.X,aim.X-DawnTip(frame).X-21);
  }
  if(phase!=4)frame=DawnReadyPose(frame,fieldMask!=0&&foot.X<195);
  if(!clawBare&&!ranged&&phase is 3 or 4){
   var drag=key switch{
    28=>V(29,phase==3?-41:68),30=>V(105,4),35=>V(85,30),
    11=>V(26,-14),68=>V(72,0),_=>V(47,0)
   };
   DawnMantle(foot,drag,key,.84f,swordLink||key==30);

  }
  if(!clawBare&&phase<=3){
   float open=Ease(v);
   if(key is 3 or 28 or 32 or 89)DawnFan(foot+V(-25,-168),-1,open,0,4);
   if(key is 29 or 37)DawnWard(foot+V(62,-150),open,0,false);
   if(key is 30 or 35)DawnWake(foot,open,key==35);
  }
  Draw(frame,foot,310);
  DawnSteel(frame,foot);
  if(phase<=3){
   var glint=DawnTip(frame);
   if(frame!=15)DawnGlint(foot+glint,Math.Min(1,v),key==68?44:20);
  }
  if(SteelBound){
   foreach(var s in steelSamples){
    if(!s.Visible||s.beat>=released)continue;
    float age=s.painted?(float)(clock-s.at):0;
    if(age>=.19f)continue;
    var desired=s.point+V(0,HitLevel(s.beat));
    var mark=key==32?desired:DawnMark(desired,0);
    var axis=key==32?(mark-foot).Normalized():DawnTip(DawnTouchPose(desired.Y)).Normalized();
    if(!clawBare&&s.lost>0){
     if(key==32)DawnGale(mark,age/.19f);
     else DawnEdge(key,mark,s.beat,age/.19f);
    }
    FoilReceipt(mark,axis,Vector2.Right.Rotated(d.Angle),s,age);
    var end=foot+DawnTip(frame);
    if(key!=32&&frame==12&&phase==4&&s.beat==beat)end=DawnReach(end,mark,age);
    SteelPainted(s,key==32?0:end.DistanceTo(mark));
   }
   return;
  }
  for(int i=0;i<released;i++){
   float age=SteelAge(i,(u-d.Contact(i,hits))*main.Duration);
   if(age<0||age>=.19f)continue;
   float t=age/.19f;
   if(key==37){
    DawnWard(foot+V(54,-152),1,t,true);
   }else if(key==32){
    if(main.Targets.Count>0){
     foreach(var foe in main.Targets)DawnGale(foe,t);
    }else if(main.HasAim)DawnGale(aim,t);
   }else{
    var mark=SwordTarget(2,SteelPoint(i,aim),i);
    DawnEdge(key,mark,i,t);
    if(SteelPlate(i))FoilBind(mark-SwordAnchor(2),mark,i,true,age);
   }
  }
 }
 // Ivory coverts on a steel underside, fanning out from one shoulder.
 void DawnFan(Vector2 root,int side,float open,float t,int feathers){
  if(clawBare||clawBrush==null)return;
  float a=(1-Ease(t))*open;
  if(a<.018f)return;
  // Slender overlapping coverts turn up from the same shoulder. The lower
  // ends never radiate down into a low creature's health bar.
  for(int j=0;j<feathers;j++){
   float f=j/(feathers-1f);
   var d=V(side,0).Rotated(-side*(.17f+(.82f-.67f*f)*open+.12f*Ease(t)));
   var n=d.Orthogonal()*side;
   var basePt=BladeEnvelope(root+d*(7+63*t)+V(0,-7*f),15);
   var tip=BladeEnvelope(basePt+d*((111-45*f)*open)+V(0,-4*open),15);
   var half=n*((13-5*f)*a);
   if((basePt-tip).LengthSquared()<4)continue;
   ClawQuad(basePt-half,tip-half*.19f,tip+half*.09f,basePt+half,Alpha(dawnSteel,.96f*a),Alpha(dawnGold,.9f*a));
   var lip=basePt.Lerp(tip,.34f)-half*.21f;
   ClawBrush(lip,tip,5*a,Alpha(dawnPearl,.97f*a));
  }
 }
 void DawnWake(Vector2 foot,float open,bool weave){
  if(clawBare)return;
  var hem=foot+V(-41,-95);
  var end=hem-V((weave?94:62)*open,weave?-35:6);
  ClawBrush(hem,end,11*open,Alpha(dawnSteel,.73f*open));
  ClawBrush(hem,end,5*open,Alpha(dawnPearl,.87f*open));
 }
 void DawnWard(Vector2 p,float open,float t,bool settled){
  float a=open*(1-Ease(t));
  if(clawBare||a<.012f)return;
  var hinge=p+V(73+9*open,3);
  var crest=hinge+V(-29*open,-71*open);
  var heel=hinge+V(-35*open,48*open);
  ClawBrush(crest,hinge,14*a,Alpha(dawnSteel,a));
  ClawBrush(heel,hinge,8*a,Alpha(dawnGold,.76f*a));
  ClawBrush(crest,hinge,6*a,Alpha(dawnPearl,a));
  if(settled)DawnGlint(hinge,a,29);
 }
 void DawnGale(Vector2 p,float t){
  float fade=1-Ease(t);
  if(clawBare||fade<.015f)return;
  var curl=p+V(-87*fade,-38-27*fade);
  var tip=BladeEnvelope(p+V(-27*fade,27+26*t),7);
  ClawBrush(curl,p,13*fade,Alpha(dawnSteel,fade));
  ClawBrush(curl,p,7*fade,Alpha(dawnGold,fade));
  ClawBrush(tip,p,5*fade,Alpha(dawnPearl,.76f*fade));
  DawnGlint(p,fade,28);
 }
 void DawnEdge(int key,Vector2 p,int beat,float t){
  if(clawBare||t<0||t>=1)return;
  float fade=1-Ease(t);
  if(fade<.015f)return;
  switch(key){
   case 0:
    DawnStroke(p,-.09f,112,3,9,t);break;
   case 3:
    DawnStroke(p,.24f,124,28,14,t);
    if(swordLink)DawnFan(p,1,1,t,3);
    break;
   case 11:
    float gap=5+29*Ease(t);
    DawnStroke(p-V(gap,0),-1.21f,89,-11,6,t);
    DawnStroke(p+V(gap,0),-1.21f,72,14,5,t,.77f);
    break;
   case 28:
    // The heavy descending stroke compresses into a single shoulder.
    DawnStroke(p,.96f,173,38,24,t);
    DawnStroke(p+V(12,-9),.96f,124,37,5,t,.72f);break;
   case 29:
    // Leaving contact the deflection lifts away from the wrist.
    DawnStroke(p,.55f-.89f*Ease(t),117,-32,13,t);
    DawnStroke(p,-.89f,60,11,4,t,.58f);break;
   case 30:
    DawnStroke(p,.03f,174,9,10,t);
    DawnWake(BladeEnvelope(p+V(135*t,46),19),fade,false);break;
   case 35:
    DawnStroke(p,-.54f,124,-17,12,t);
    DawnStroke(p,.54f,93,21,6,t,.69f);break;
   case 68:
    DawnStroke(p,-.85f,138,35,17,t);
    if(t>.19f)DawnStroke(p-V(19,8),-.85f,109,33,5,(t-.19f)/.81f,.62f);
    break;
   case 89:
    float angle=beat switch{0=>.68f,1=>-.68f,_=>1.52f};
    DawnStroke(p,angle,beat==2?154:111,beat==0?-31:beat==1?31:0,beat==2?21:12,t);
    if(beat==2)DawnFan(p,1,1,t,3);
    break;
  }
  DawnGlint(p,fade,key==89&&beat==2?82:key==11?27:48);
 }
}
