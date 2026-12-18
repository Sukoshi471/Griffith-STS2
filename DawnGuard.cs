namespace WhiteHawk;

public sealed partial class Motion {
 static readonly Color OathBronze=new("ab673b"),OathGold=new("ffc572"),OathLinen=new("fff0ca"),
  OathRim=new("532d22"),OathField=new("232536");
 public static float DawnGuardOpacity(float age)=>age<=0||age>=1.12f?0:Ease(age/.11f)*(1-Ease((age-.83f)/.29f));

 // Only the actual field slots get a responding buckler. The rider's neck and
 // the seated sprite's forward knee leave different room for the main guard.
 public static Vector2 DawnGuardAnchor(float age,int slot,bool mounted){
  bool own=slot<0;
  var center=own?(mounted?V(115,-94):V(75,-67)):FieldPosition(slot)+V(slot==1?-42:47,-58);
  float side=slot==1?-1:1;
  float latch=own?.47f:.19f+.088f*slot;
  float gather=1-Ease((age-latch+.19f)/.19f);
  return center+V(side*(own?39:24)*gather,13*gather-8*Pulse((age-latch+.15f)/.15f)+4*Pulse((age-latch)/.10f));
 }
 void DawnGuard(float age,int mask,bool mounted,bool front){
  float opacity=DawnGuardOpacity(age);
  if(opacity<=.001f)return;
  float lockWave=Pulse((age-.47f)/.36f);
  if(!front){
   float rise=Ease(age/.23f);
   var foot=V(mounted?-115:-67,-18);
   var head=foot+V(44-37*rise,-(mounted?367:262)+83*(1-rise)-8*lockWave);
   var shaft=(foot-head).Normalized();
   canvas.DrawLine(foot,head,Alpha(OathRim,opacity),6,true);
   canvas.DrawLine(foot+V(2,0),head+V(2,0),Alpha(OathGold,opacity),1.5f,true);
   canvas.DrawColoredPolygon([head+V(-4,7),head-V(3,15),head+V(0,-6),head+V(4,-10),head+V(4,7)],Alpha(OathBronze,opacity));
   // Fly the torn standard into the open sky, above the left flank.
   Vector2 Hem(float u,float v){
    float phase=age*8-6*u;
    return head+shaft*(10+v*(mounted?72:55))
     +V(-u*(39+95*rise+21*lockWave),u*(18-23*rise+15*MathF.Sin(phase+v*.45f)));
   }
   for(int i=0;i<12;i++){
    float x=i/12f,y=(i+1)/12f;
    var color=OathLinen.Lerp(OathBronze,.35f+.27f*MathF.Cos(age*8-x*6));
    canvas.DrawColoredPolygon([Hem(x,0),Hem(y,0),Hem(y,1),Hem(x,1)],Alpha(color,opacity*.91f));
    canvas.DrawLine(Hem(x,0),Hem(y,0),Alpha(OathGold,opacity),1.5f,true);
   }
   for(int i=0;i<6;i++){
    float h=i/6f;
    var p=Hem(1,h);
    canvas.DrawColoredPolygon([p,p+V(-12-i%3*10,9*MathF.Sin(age*12+i)),Hem(1,h+.16f)],Alpha(OathLinen,.84f*opacity));
   }
   for(int s=-1;s<=1;s+=2){
    for(int i=0;i<4;i++){
     float u=.48f+s*(.05f+i*.04f);
     canvas.DrawColoredPolygon([Hem(u,.66f-.05f*i),Hem(u+s*.13f,.32f-.05f*i),Hem(u+s*.045f,.69f-.09f*i)],Alpha(OathRim,opacity));
    }
   }
   canvas.DrawLine(Hem(.48f,.3f),Hem(.48f,.84f),Alpha(OathRim,opacity),3,true);
  }
  void Shield(int slot){
   bool own=slot<0;
   float latch=own?.47f:.19f+.088f*slot;
   float a=opacity*Ease((age-latch+.19f)/.12f);
   if(a<.002f)return;
   var c=DawnGuardAnchor(age,slot,mounted)+RankShift(slot);
   float w=own?(mounted?49:37):27;
   float h=own?(mounted?78:54):40;
   var top=c-V(0,h*.72f);
   var left=c-V(w,h*.47f);var right=c+V(w,-h*.47f);
   var tip=c+V(0,h*.94f);
   var ll=c+V(-w*.79f,h*.44f);var rr=c+V(w*.79f,h*.44f);
   float glint=Pulse((age-latch)/.24f);
   if(!front){
    var dir=V(.39f+.33f*(1-Ease((age-latch+.19f)/.19f)),-1).Normalized();
    var point=c+dir*(own?(mounted?217:166):154);
    var n=dir.Orthogonal();
    canvas.DrawLine(c,point,Alpha(OathRim,a),4,true);
    canvas.DrawLine(c+n,point+n,Alpha(OathGold,a),1.3f,true);
    canvas.DrawColoredPolygon([point+n*6,point+dir*25,point-n*6,point-dir*6],Alpha(OathLinen,a));
    canvas.DrawColoredPolygon([top,right,rr,tip,ll,left],Alpha(OathField,a*.92f));
    canvas.DrawColoredPolygon([top,right,rr,tip],Alpha(OathBronze,a*.48f));
    canvas.DrawPolyline([top,right,rr,tip,ll,left,top],Alpha(OathGold,a),4,true);
    canvas.DrawLine(top,tip,Alpha(OathLinen,.64f*a),2,true);
    return;
   }
   // Keep the opaque shield behind the actor. Only the lower rim catches the light.
   canvas.DrawColoredPolygon([c,rr,tip,ll],Alpha(OathGold,a*(.09f+.15f*glint)));
   canvas.DrawPolyline([ll,tip,rr],Alpha(OathGold,.86f*a),2.6f,true);
   if(glint>.01f){
    float f=Ease((age-latch)/.24f);
    DawnGlint(f<.5f?ll.Lerp(tip,f*2):tip.Lerp(rr,2*f-1),glint*a,own?37:22);
   }
  }
  for(int id=0;id<12;id++){
   int slot=FieldSlot(mask,id);
   if(slot>=0&&slot<3&&!FieldActive(id))Shield(slot);
  }
  Shield(-1);
  // With a full line this sweep crosses the first companion's eye level.
  if(front!=(mask==0)||lockWave<=.001f)return;
  float sweep=Ease((age-.47f)/.36f);
  float radius=(mounted?182:133)+sweep*39;
  var center=V(0,mounted?-144:-107);
  float start=.43f-.92f*sweep;
  canvas.DrawArc(center,radius,start-1.02f,start,21,Alpha(OathGold,.89f*lockWave),3,true);
  canvas.DrawArc(center,radius+6,start-.86f,start-.19f,18,Alpha(OathLinen,.62f*lockWave),1,true);
  for(int i=0;i<9;i++){
   var dir=Vector2.Right.Rotated(-1.36f+i*.2f);
   var spark=center+dir*(radius+13+sweep*(13+i%4*14));
   canvas.DrawLine(spark-dir*(5+i%3*5),spark,Alpha(OathGold,lockWave),2,true);
  }
 }
}
