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
  int released=steelSync?Math.Min(steelNext,hits):hits;
  int phase=DawnSwordPhase(d,u,hits,released,out int beat);
  int frame=DawnSwordFrame(key,phase,beat);
  var foot=origin+SwordStep(d,2,u,hits,aim,out _,out float v);
  bool ranged=key is 32 or 37;
  float lift=Pulse(Math.Min(v,1));
  if(key==37)foot+=V(-9*lift,0);
  if(key==32)foot-=V(0,24*Pulse(u));
  if(key==11)foot+=V(-13*lift,7*lift);
  if(key==68)foot-=V(22*lift,0);
  if(phase==4&&!ranged){
   // The moving player's hurt recoil should not displace the rapier point.
   float age=(u-d.Contact(beat,hits))*main.Duration;
   var hit=SwordTarget(2,aim,beat)-SwordAnchor(2);
   foot=hit.Lerp(foot,Ease((age-.017f)/.026f));
  }
  if(!ranged&&phase is 3 or 4){
   var drag=key switch{
    28=>V(29,phase==3?-41:68),30=>V(105,4),35=>V(85,30),
    11=>V(26,-14),68=>V(72,0),_=>V(47,0)
   };
   DawnMantle(foot,drag,key,.84f,swordLink||key==30);

  }
  if(phase<=3){
   float open=Ease(v);
   if(key is 3 or 28 or 32 or 89)DawnFan(foot+V(-25,-168),-1,open,0,4);
   if(key is 29 or 37)DawnWard(foot+V(62,-150),open,0,false);
   if(key is 30 or 35)DawnWake(foot,open,key==35);
  }
  Draw(frame,foot,310);
  if(phase<=3){
   var glint=frame switch{12=>V(97,-98),14=>V(95,-312),16=>V(75,-318),17=>V(95,-312),_=>V(0,-238)};
   if(frame!=15)DawnGlint(foot+glint,Math.Min(1,v),key==68?44:20);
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
  float a=(1-Ease(t))*open;
  if(a<.018f)return;
  for(int j=0;j<feathers;j++){
   float f=j/(feathers-1f);
   var d=V(side,0).Rotated(side*(-.24f-(1-f)*open*1.07f+.52f*t));
   var n=d.Orthogonal()*side;
   var basePt=root+d*(11+87*t);
   var shoulder=basePt+d*((36+41*f)*open);
   var tip=basePt+d*((148-57*f)*open);
   var w=n*(9*open);
   canvas.DrawColoredPolygon([basePt,shoulder-w,tip,shoulder+w],Alpha(dawnSteel,.93f*a));
   canvas.DrawColoredPolygon([basePt,shoulder-w,tip],Alpha(dawnPearl,a));
   canvas.DrawLine(shoulder,tip,Alpha(dawnGold,a),1.65f,true);
  }
 }
 void DawnWake(Vector2 foot,float open,bool weave){
  for(int i=0;i<5;i++){
   var tip=foot+V(-21,-49-28*i);
   var tail=tip-V((82+i*32)*open,weave?(i-2)*19:3);
   canvas.DrawLine(tail,tip,Alpha(i%2==0?dawnGold:dawnPearl,.64f*open),1+i%2,true);
  }
 }
 void DawnWard(Vector2 p,float open,float t,bool settled){
  float a=open*(1-Ease(t));
  if(a<.012f)return;
  float r=95+42*t;
  for(int i=0;i<3;i++){
   float arc=(1.29f-i*.19f)*open;
   canvas.DrawArc(p,r+12*i,-arc,arc,28,Alpha(i==1?dawnPearl:dawnGold,a),i==1?4:2,true);
  }
  if(settled){
   DawnGlint(p+V(r+12,0),a,52);
   var card=p+V(89-142*Ease(t),-71-87*Pulse(t));
   BandCard(card,-.29f+.31f*Ease(t),dawnGold,a,false);
  }
 }
 void DawnGale(Vector2 p,float t){
  float fade=1-Ease(t);
  if(fade<.015f)return;
  var pivot=p-V(97-64*t,0);
  for(int j=0;j<3;j++){
   float arc=1.36f-j*.14f;
   float r=85+j*24+36*t;
   canvas.DrawArc(pivot,r,-arc-t,arc-t,31,Alpha(dawnSteel,fade),9*fade,true);
   canvas.DrawArc(pivot,r,-arc-t,arc-t,31,Alpha(j==1?dawnPearl:dawnGold,fade),4*fade,true);
  }
  DawnGlint(p,fade,37);
 }
 void DawnEdge(int key,Vector2 p,int beat,float t){
  float fade=1-Ease(t);
  if(fade<.015f)return;
  switch(key){
   case 0:
    SignatureArc(p,-.09f,137,10,3,t,dawnGold,1);
    DawnFan(p,1,1,t,3);break;
   case 3:
    SignatureArc(p,.24f,158,14,18,t,dawnGold,1);
    DawnFan(p,1,1,t,5);
    if(swordLink)DawnFan(p,-1,1,t,4);
    break;
   case 11:
    for(int side=-1;side<=1;side+=2)
     SignatureArc(p+V(side*(8+59*t),0),-1.21f,107,4,9*side,t,dawnPearl,1);
    break;
   case 28:
    SignatureArc(p,.96f,219,23,52,t,dawnGold,1);
    SignatureArc(p+V(23,0),.96f,186,4,51,t,dawnPearl,1);
    IronSparks(p,t,dawnGold,1,9);break;
   case 29:
    SignatureArc(p,.55f,127,13,-38,t,dawnGold,1);
    for(int side=-1;side<=1;side+=2){
     var axis=V(.55f,-.84f).Rotated(side*t)*side;
     var start=p+axis*(12+71*t);
     canvas.DrawLine(start,start+axis*59,Alpha(dawnSteel,fade),8,true);
     canvas.DrawLine(start,start+axis*59,Alpha(dawnPearl,fade),2,true);
    }
    break;
   case 30:
    SignatureArc(p,.03f,263,12,6,t,dawnPearl,1);
    DawnWake(p+V(181*t,95),fade,false);break;
   case 35:
    SignatureArc(p,-.54f,192,13,-20,t,dawnGold,1);
    SignatureArc(p,.54f,120,5,21,t,dawnPearl,.76f);
    DawnWake(p+V(145*t,95),fade,true);break;
   case 68:
    SignatureArc(p,-.85f,191,16,48,t,dawnGold,1);
    if(t>.19f)SignatureArc(p-V(18,9),-.85f,167,6,41,(t-.19f)/.81f,dawnPearl,1);
    break;
   case 89:
    float angle=beat switch{0=>.68f,1=>-.68f,_=>1.52f};
    SignatureArc(p,angle,beat==2?227:166,beat==2?23:12,beat==0?-51:beat==1?51:0,t,dawnGold,1);
    if(beat!=1)DawnFan(p,1,1,t,5);
    if(beat!=0)DawnFan(p,-1,1,t,5);
    break;
  }
  DawnGlint(p,fade,key==89&&beat==2?94:key==11?27:54);
 }
}
