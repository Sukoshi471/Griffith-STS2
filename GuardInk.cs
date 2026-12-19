namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color GuardSlate=new("172034"),GuardRim=new("d1e8fb"),GuardBrass=new("ffc974"),GuardWine=new("942f32");
 // X shields occupy disjoint places on the arc, with a separate capstone
 // for the one combined companion payment. Never duplicate the full wall.
 public static int GuardSlot(int beat,bool ally)=>beat<0?-1:ally?3:beat%3;
 public static Vector2 GuardPin(int key,int beat,float wind,float age,bool ally){
  float ready=beat<0?Ease(wind):1;
  float push=beat<0?0:Pulse(age/.184f);
  float turn=beat<0?0:Ease(age/.24f);
  return key switch{
   1=>V(255-52*ready+9*push,-137+31*(1-ready)),
   2=>V(116+115*ready+23*push,-127-24*ready),
   7=>V(116,-303-41*ready-7*push),
   10=>(GuardSlot(beat,ally) switch{
    -1=>V(124,-265-50*ready),0=>V(155,-319),1=>V(242,-286),2=>V(330,-253),_=>V(55,-364)
   })+V(0,-15*push),
   13=>V(176+29*ready+11*push,-277-21*ready),
   20=>V(248+114*ready-109*turn,-158+15*push),
   34=>V(254-126*ready+169*turn,-169-22*push),
   49=>V(97+86*ready+33*turn,-135-11*push),
   _=>Vector2.Zero
  };
 }
 void GuardInk(int key,int beat,float wind,float age,bool ally){
  bool paid=beat>=0;
  if(paid&&(age<0||age>=.46f))return;
  float t=paid?age/.46f:0;
  float arm=paid?1:Ease(wind);
  float a=paid?1-Ease((t-.61f)/.39f):.75f*arm;
  if(a<.008f)return;
  float pulse=paid?Pulse(t/.4f):0;
  var pin=GuardPin(key,beat,wind,age,ally);
  switch(key){
   case 1:
    // Shoulder to shoulder, back rank first. Offset from the native
    // block face instead of overpainting the player or another number.
    for(int i=0;i<3;i++){
     float linked=paid?1:Ease((arm-i*.16f)/.68f);
     float seating=paid?Pulse((t-i*.071f)/.31f):0;
     var peg=pin+V(-81+56*i+(1-linked)*(i*23-30),-42+28*i+47*(1-linked)-6*seating);
     var angle=.10f+(i-1)*.074f+(1-linked)*.12f;
     float opacity=a*linked*(i==1?.95f:.78f);
     if(opacity<.015f)continue;
     GuardPike(peg+V(-18,40),.18f+(i*.14f)*(1-linked),156-9*i,GuardRim,opacity);
     KitePlate(peg,.66f+.035f*seating,GuardRim,opacity,angle,paid,seating);
    }
    break;
   case 2:
    // Three lances couch in succession. Their banners stream away from the point.
    for(int j=2;j>=0;j--){
     float seat=Ease((arm-j*.13f)/.74f);
     var saddle=pin+V(-67-51*j,69-27*j-12*Pulse(t*1.8f+j*.12f));
     float angle=.19f+.79f*seat;
     var tip=GuardPike(saddle,angle,226-j*12,GuardBrass,a);
     GuardRibbon(tip-V(35,-22),-1,.6f,GuardWine,a,t+arm+.21f*j);
     if(paid)DawnGlint(tip,1-Ease(t/.38f),27-j*4);
    }
    break;
   case 7:WatchBeacon(pin,arm,t,a,paid);break;
   case 10:
    if(!paid){
     canvas.DrawArc(pin+V(-93,123),152,-1.48f,-1.48f+.97f*arm,19,Alpha(GuardRim,a),2,true);
     break;
    }
    var metal=ally?GuardBrass:GuardRim;
    KitePlate(pin,(ally?.8f:.59f)+.085f*pulse,metal,a,ally?-.1f:.13f*(beat%3),true,pulse);
 
    if(ally)for(int s=-1;s<=1;s+=2){
     var root=pin+V(s*27,1);
     for(int k=0;k<3;k++){
      var end=root+V(s*(43-7*k),-34+13*k);
      canvas.DrawColoredPolygon([root+V(0,8*k),end,root+V(0,8*k+7)],Alpha(GuardBrass,a));
     }
    }
    break;
   case 13:
    // The red mantle unfurls behind the fighter, then seals the open side.
    for(int i=0;i<4;i++)GuardRibbon(pin+V(14*i,i*26),-1,1.53f-i*.13f,GuardWine,a,t+arm+.062f*i);
    var hand=pin+V(33,55);
    float arc=arm*1.29f;
    canvas.DrawArc(hand-V(74,-95),135,-arc,arc,35,Alpha(GuardBrass,a),3+3*pulse,true);
    KitePlate(hand+V(10,93),.81f+.14f*pulse,GuardBrass,a,.18f,paid);
    break;
   case 20:
    // The purple standards leave a gap, then close over the pursuer.
    for(int side=-1;side<=1;side+=2){
     float gap=72-64*Ease(t/.46f);
     var post=pin+V(side*(gap+38),102);
     var pennon=GuardPike(post,-side*(.23f+.51f*Ease(t/.47f)),219,new Color("dbb8f8"),a);
     GuardRibbon(pennon+V(0,24),side,.75f,new Color("75428f"),a,t+arm);
    }
    if(paid&&t>.23f)SignatureArc(pin,.07f,106,6,22,(t-.23f)/.72f,new Color("d8a9ff"),a);
    break;
   case 34:
    // A falling red decoy and a counterguard travelling in opposite directions.
    var falseGuard=pin-V(252*Ease(t/.61f),0)+V(0,76*Ease(t/.68f));
    KitePlate(falseGuard,.68f,GuardWine,a*(1-Ease(t/.54f)),-.16f-1.07f*t,false);
    if(paid){
     float turn=Ease(t/.45f);
     var pivot=pin-V(54,0);
     for(int j=0;j<3;j++)canvas.DrawArc(pivot,83+15*j,-1.22f,1.31f*turn+.04f,30,Alpha(j==0?GuardBrass:GuardWine,a),5-j,true);
     KitePlate(pin+V(44,0),.74f,GuardRim,a*turn,.19f,true);
    }
    break;
   case 49:WinterScreen(pin,arm,t,a,paid);break;
  }
 }
 // Folded kite shields. The top edge carries the pass of light. The
 // relieved hawk and the central rib stay dark enough to read over block FX.
 void KitePlate(Vector2 p,float scale,Color metal,float a,float angle,bool bright,float glint=0){
  if(a<.01f)return;
  var x=Vector2.Right.Rotated(angle)*scale;
  var y=Vector2.Down.Rotated(angle)*scale;
  Vector2 P(float u,float v)=>p+x*u+y*v;
  var shade=new Color("101321");
  var lip=metal.Lerp(Colors.White,.34f);
  var top=P(0,-59);var toe=P(0,68);
  foreach(int s in new[]{-1,1}){
   var edge=P(51*s,-43);var cheek=P(47*s,-4);
   var turn=P(37*s,25);var heel=P(24*s,44);
   var face=GuardSlate.Lerp(metal,(bright?.08f:.03f)+(s<0?.07f:0));
   canvas.DrawColoredPolygon([top,edge,cheek,turn,heel,toe],Alpha(face,a*.97f));
   canvas.DrawPolyline([top,edge,cheek,turn,heel,toe],Alpha(shade,a),6*scale,true);
   canvas.DrawPolyline([top,edge,cheek,turn,heel,toe],Alpha(metal,a*(s<0?.87f:.64f)),2.5f*scale,true);
   canvas.DrawPolyline([P(0,-50),P(s*43,-37),P(s*39,-5),P(s*31,22),P(s*21,37),P(0,58)],Alpha(metal,a*.52f),1.5f*scale,true);
   canvas.DrawColoredPolygon([top,edge,P(s*43,-37),P(0,-50)],Alpha(lip,a*(s<0?.38f:.17f)));
   if(scale<.5f){
    canvas.DrawColoredPolygon([P(0,9),P(s*35,-28),P(s*15,8),P(0,24)],Alpha(lip,a));continue;
   }
   var pin=P(s*43,-39);
   canvas.DrawCircle(pin,3.8f*scale,Alpha(shade,a));
   canvas.DrawCircle(pin-y,2.2f*scale,Alpha(lip,a));
   for(int i=0;i<3;i++){
    var quill=P(s*(3+i*1.4f),-11+i*10);
    var end=P(s*(39-i*4),-31+i*14);
    canvas.DrawColoredPolygon([quill,end,end-x*(s*6)+y*9,quill+x*(s*4)+y*7],Alpha(i==0?lip:metal,a*(1-i*.11f)));
   }
   if(glint>.001f){
    canvas.DrawColoredPolygon([top,edge,P(0,-45)],Alpha(Colors.White,glint*a*.9f));
    canvas.DrawColoredPolygon([edge,turn,P(s*41,-13)],Alpha(lip,glint*a*(s<0?.94f:.48f)));
   }
  }
  canvas.DrawLine(top,toe,Alpha(metal,.47f*a),1.7f*scale,true);
  if(scale<.5f)return;
  canvas.DrawColoredPolygon([P(-7,-9),P(-4,-21),P(4,-23),P(12,-18),P(6,-17),P(8,5),P(0,29),P(-8,5)],Alpha(lip,a));
  canvas.DrawColoredPolygon([P(0,29),P(8,5),P(0,11)],Alpha(GuardSlate,a*.59f));
 }
 Vector2 GuardPike(Vector2 foot,float angle,float length,Color hue,float a){
  var axis=Vector2.Up.Rotated(angle);
  var side=axis.Orthogonal();
  var end=foot+axis*length;
  canvas.DrawLine(foot,end,Alpha(GuardSlate,a),8,true);
  canvas.DrawLine(foot+side,end+side,Alpha(hue,a),2,true);
  var socket=end-axis*29;
  canvas.DrawColoredPolygon([end,socket+side*7,socket-axis*5,socket-side*7],Alpha(hue,a));
  canvas.DrawLine(socket,end,Alpha(Colors.White,a),1.6f,true);
  return end;
 }
 void GuardRibbon(Vector2 root,int side,float scale,Color hue,float a,float phase){
  var prev=root;
  float width=26*scale;
  for(int i=1;i<=9;i++){
   float f=i/9f;
   var next=root+V(side*177*f,(18*MathF.Sin(f*6-phase*8)+27)*f)*scale;
   float w=scale*(26-21*f*f);
   canvas.DrawColoredPolygon([prev,next,next+V(0,w),prev+V(0,width)],Alpha(hue,.88f*a));
   canvas.DrawLine(prev,next,Alpha(GuardBrass,.74f*a),1.4f,true);
   prev=next;width=w;
  }
 }
 void WatchBeacon(Vector2 pin,float arm,float t,float a,bool paid){
  var moon=pin+V(0,-9);
  canvas.DrawCircle(moon,32,Alpha(new Color("8bb8f0"),a*.21f));
  canvas.DrawCircle(moon,20,Alpha(GuardRim,a));
  canvas.DrawCircle(moon+V(-7,-4),18,Alpha(GuardSlate,a));
  var pivot=pin+V(0,178);
  float reach=.81f*arm;
  canvas.DrawArc(pivot,157,-Mathf.Pi*.5f-reach,-Mathf.Pi*.5f+reach,36,Alpha(GuardRim,.75f*a),2,true);
  for(int j=-4;j<=4;j++){
   float light=paid?Ease((t-.055f*Math.Abs(j))/.2f):0;
   var post=pivot+Vector2.Up.Rotated(j*.189f)*(136-j%2*7);
   canvas.DrawCircle(post,3+7*light,Alpha(GuardBrass,.19f*a));
   canvas.DrawCircle(post,1.5f+2*light,Alpha(GuardBrass,a));
   if(light>0)canvas.DrawLine(moon,post,Alpha(GuardRim,.28f*a*light),1.2f,true);
  }
 }
 void WinterScreen(Vector2 pin,float arm,float t,float a,bool paid){
  for(int i=0;i<21;i++){
   var flake=pin+V(110-i*16-52*t,-163+(i*77)%146+t*69);
   canvas.DrawLine(flake,flake+V(-8,8),Alpha(GuardRim,a),1+i%2,true);
  }
  for(int i=0;i<5;i++){
   float f=paid?Ease((t-i*.041f)/.24f):0;
   var root=pin+V(i*34,94-13*i);
   var stem=V(-.19f+.075f*i,-1);
   float h=(81+i*19)*(.52f*arm+.48f*f);
   var tip=root+stem*h;
   canvas.DrawLine(root,tip,Alpha(GuardRim,a),2,true);
   for(int j=1;j<=3;j++){
    var knot=root.Lerp(tip,j*.21f);
    for(int s=-1;s<=1;s+=2){
     var end=knot+V(s*h*.17f,-h*.15f);
     canvas.DrawLine(knot,end,Alpha(GuardRim,a*(.36f+.64f*f)),2,true);
    }
   }
   if(f>.01f)DawnGlint(tip,a*Pulse(f),24);
  }
 }
}
