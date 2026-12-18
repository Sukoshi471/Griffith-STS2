namespace WhiteHawk;

public static partial class Camp {
 // The 296px story cutouts share a baseline, but camp12 is only 287px
 // wide. All prop anchors below are on the unflipped local canvas.
 static readonly Color nightGold=new("ffc16a"),nightWhite=new("fff6dc"),
  nightEmber=new("ff602e"),nightBlue=new("addfff"),nightLilac=new("c3a2eb"),
  nightInk=new("140e21"),nightFern=new("d3fa8e");
 static float NightPhase(float t)=>t-MathF.Floor(t);
 static float NightPulse(float q){
  if(q<=0||q>=1)return 0;
  float s=MathF.Sin(q*Mathf.Pi);
  return s*s;
 }
 static Color NightTone(Color c,float a)=>new(c,Math.Clamp(a,0,1));
 public static float NightHeat(int id,float t){
  if(id<7||id>14)return 0;
  float q=NightPhase(t*.125f+id*.117f);
  float p=q*Mathf.Tau;
  return .33f+.12f*MathF.Sin(3*p)+.07f*MathF.Sin(11*p)+.04f*MathF.Sin(19*p)+
   .4f*NightPulse(NightPhase(q*(id==8?3:2))/.55f);
 }
 static void NightSpark(Node2D c,Vector2 p,Color tint,float a,float size){
  if(a<=.005f)return;
  c.DrawCircle(p,size*.97f,NightTone(tint,a*.13f));
  c.DrawCircle(p,size*.39f,NightTone(tint,a*.31f));
  c.DrawCircle(p,Math.Max(.8f,size*.128f),NightTone(nightWhite,a));
 }
 static void NightGlide(Node2D c,Vector2 from,Vector2 to,Color tint,float q,float a){
  if(q<=0||q>=1)return;
  float x=NightPulse(q)*a;
  var p=from.Lerp(to,q);
  c.DrawLine(from.Lerp(to,Math.Max(0,q-.24f)),p,NightTone(tint,x*.65f),1.6f,true);
  NightSpark(c,p,tint,x,10);
 }
 static void NightAct(Node2D c,int id,float t){
  if(id<7||id>14)return;
  float u=NightPhase(t*.125f),phase=u*Mathf.Tau;
  float heat=NightHeat(id,t);
  // Local coordinates hereafter are relative to the top left of the art.
  Vector2 P(float x,float y)=>new(x-(id==12?143.5f:148),y-296);
  switch(id){
   case 7:{
    // Two heavy breaths curl away from Zodd's jaw. The second is shorter.
    for(int j=0;j<2;j++){
     float q=NightPhase(u-.075f-.46f*j)/(j==0?.296f:.211f);
     if(q>=1)continue;
     for(int i=0;i<5;i++){
      float r=q-i*.056f;
      if(r<=0)continue;
      var p=P(191+(j==0?76:51)*r,50-26*r*r+4*Mathf.Sin(6*r));
      c.DrawCircle(p,3+12*r,NightTone(nightWhite,.068f*NightPulse(r)));
      c.DrawArc(p,4+10*r,-1.7f,.31f,9,NightTone(nightWhite,.17f*NightPulse(r)),1,true);
     }
    }
    NightSpark(c,P(154,92),nightGold,heat*.94f,9);
    for(int i=0;i<3;i++){
     float q=NightPhase(3*u+i*.29f);
     var p=P(244+i*8-17*q+5*Mathf.Sin(q*5),153-82*q);
     c.DrawLine(p,p+new Vector2(2,6),NightTone(nightGold,heat*NightPulse(q)),1.5f,true);
    }
    break;
   }
   case 8:{
    // The ember moves from the knuckle plates up the overlapping carapace.
    for(int j=0;j<4;j++){
     float q=NightPhase(2*u-.082f*j);
     var a=P(208+8*j,149-15*j);
     var b=P(230+7*j,166-15*j);
     c.DrawArc(a+new Vector2(0,21),21,-1.66f,-.14f,9,NightTone(nightEmber,.14f+.47f*NightPulse(q)),2,true);
     NightGlide(c,a,b,nightGold,q*2,heat);
    }
    for(int j=0;j<3;j++){
     float q=NightPhase(2*u-.08f*j-.32f);
     var crest=P(99-14*j,38+16*j);
     c.DrawPolyline([crest+new Vector2(-20,2),crest,crest+new Vector2(21,4),crest+new Vector2(44,21)],NightTone(nightEmber,.12f+.69f*NightPulse(q*1.7f)),2,true);
     NightGlide(c,crest,crest+new Vector2(-17,-18),nightEmber,q*2,.84f);
    }
    break;
   }
   case 9:{
    // Reflected flame runs down the polished arm, followed by the greave.
    float q=NightPhase(2*u+.23f);
    NightGlide(c,P(137,70),P(182,82),nightBlue,q*4,.97f);
    NightGlide(c,P(207,88),P(250,108),nightWhite,(q-.19f)*4,.96f);
    NightGlide(c,P(263,118),P(241,211),nightGold,(q-.33f)*2.9f,.92f);
    NightGlide(c,P(241,220),P(277,258),nightWhite,(q-.62f)*3.5f,.87f);
    var clasp=P(133,73);
    c.DrawArc(clasp,7,phase*3,phase*3+1.9f,10,NightTone(nightGold,.32f+heat*.68f),1.6f,true);
    for(int j=0;j<3;j++){
     var p=P(89-16*j,112+35*j);
     var v=new Vector2(-26-4*Mathf.Sin(phase*2+j),71);
     c.DrawLine(p,p+v,NightTone(nightBlue,.09f*heat),2,true);
    }
    break;
   }
   case 10:{
    // A small woodland light rests on the bow, then circles its fletching.
    float land=NightPulse(NightPhase(u+.09f)*1.7f);
    var top=P(55,11);
    var bowString=P(66-5*land,56);
    c.DrawPolyline([top,bowString,P(76,98)],NightTone(nightWhite,.29f+.32f*land),1,true);
    var insect=P(41+24*Mathf.Cos(phase),64+39*Mathf.Sin(phase)+6*Mathf.Sin(phase*5)).Lerp(bowString,land);
    float angle=1.26f*Mathf.Sin(phase*22);
    var wing=new Vector2(4,-3).Rotated(angle);
    c.DrawLine(insect-wing,insect+wing,NightTone(nightFern,.65f),1,true);
    NightSpark(c,insect,nightFern,.62f+.27f*Mathf.Cos(phase*6),10);
    for(int i=0;i<3;i++){
     var p=P(49+9*i,64-5*i);
     NightGlide(c,p,p+new Vector2(10,20),nightFern,NightPhase(2*u-i*.12f)*2,.75f);
    }
    NightSpark(c,P(155,93),nightGold,heat,7);
    break;
   }
   case 11:{
    // The mask remains untouched. Thin black strands fray from the cloak.
    for(int j=0;j<5;j++){
     var root=P(127-19*j,41+38*j);
     var prev=root;
     for(int i=1;i<=8;i++){
      float q=i/8f;
      float wave=phase*(j%2+2)+j*.71f-q*6;
      var p=root+new Vector2(-q*(80-9*j),q*(28+17*Mathf.Sin(wave))+10*q*q*Mathf.Sin(wave*2));
      c.DrawLine(prev,p,NightTone(nightInk,.94f-.32f*q),7-6*q,true);
      c.DrawLine(prev-new Vector2(0,2),p-new Vector2(0,2),NightTone(nightLilac,.14f+.1f*Mathf.Sin(wave)),1,true);
      prev=p;
     }
     float drift=NightPhase(u*2+j*.27f);
     c.DrawCircle(prev-new Vector2(18*drift,36*drift),2.5f*(1-drift)+.1f,NightTone(nightInk,NightPulse(drift)));
    }
    break;
   }
   case 12:{
    // One ivory feather loosens from the mantle and tumbles down the hem.
    var clasp=P(170,108);
    NightSpark(c,clasp,nightGold,heat,13);
    float q=NightPhase(u+.33f);
    var mid=P(116-85*q+19*Mathf.Sin(q*12),94+184*q);
    var stem=new Vector2(0,17).Rotated(.77f+2.23f*Mathf.Sin(q*8));
    var n=stem.Orthogonal()*(.14f+.16f*Mathf.Abs(Mathf.Cos(q*14)));
    float a=NightPulse(q);
    c.DrawColoredPolygon([mid-stem,mid+n,mid+stem*.73f,mid-n],NightTone(nightWhite,.88f*a));
    c.DrawLine(mid-stem,mid+stem,NightTone(nightGold,a),1.3f,true);
    for(int i=-2;i<3;i++){
     var p=mid+stem*(i*.21f);
     c.DrawLine(p,p+n*.76f-stem*.19f,NightTone(nightGold,.6f*a),1,true);
    }
    NightGlide(c,P(207,165),P(242,150),nightGold,NightPhase(2*u)*2,heat);
    break;
   }
   case 13:{
    // Sparks reverse direction around a point below the hanging fingertips.
    var core=P(215,173+4*Mathf.Sin(phase*2));
    float weight=NightPulse(NightPhase(2*u)/.8f);
    for(int j=0;j<5;j++){
     float q=NightPhase(u*3+.2f*j);
     var p=core+new Vector2(29-26*q,0).Rotated(1.14f-5.3f*q);
     c.DrawLine(p,p+(core-p).Orthogonal()*.19f,NightTone(nightEmber,NightPulse(q)*(.25f+.75f*weight)),1.6f,true);
    }
    if(weight>.01f){
     c.DrawCircle(core,8*weight,NightTone(nightInk,weight));
     c.DrawArc(core,8*weight,phase*3,phase*3+4.64f,15,NightTone(nightLilac,weight),1.6f,true);
    }
    NightGlide(c,P(104,46),P(37,149),nightLilac,NightPhase(u*2+.21f)*1.9f,.71f);
    break;
   }
   case 14:{
    // A bead at the beak gathers, drops onto the sleeve and breaks.
    float q=NightPhase(u+.12f);
    float fall=Math.Clamp((q-.55f)/.059f,0,1);
    if(q<.609f){
     var bead=P(204,91+29*fall*fall);
     float alpha=Math.Clamp(q*4,0,1);
     c.DrawCircle(bead,1+1.5f*alpha,NightTone(nightBlue,.78f*alpha));
     c.DrawLine(bead,bead-new Vector2(0,2+4*fall),NightTone(nightWhite,alpha),1.1f,true);
    }else{
     float splash=(q-.609f)/.067f;
     if(splash<1){
      for(int s=-1;s<=1;s+=2){
       var drop=P(205+s*11*splash,120-6*Mathf.Sin(Mathf.Pi*splash));
       c.DrawCircle(drop,1.4f,NightTone(nightBlue,1-splash));
      }
     }
    }
    NightGlide(c,P(154,18),P(209,28),nightGold,NightPhase(2*u)*2,heat*.67f);
    NightGlide(c,P(249,169),P(265,230),nightEmber,NightPhase(u*3)*1.45f,heat);
    break;
   }
  }
 }
}
