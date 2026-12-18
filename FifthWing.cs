namespace WhiteHawk;

public sealed partial class Motion {
 // The two cutouts stop before the original forearms. The battle actor
 // and Rickert remain separate and in front of both hinges.
 sealed class FifthPinion {
  public readonly Vector2[] vertices,uv;
  public FifthPinion(Vector2 anchor,params Vector2[] outline){
   vertices=Array.ConvertAll(outline,p=>p-anchor);
   uv=Array.ConvertAll(outline,p=>p/V(960,540));
  }
 }
 static readonly FifthPinion[] fifthPinions=[
  new(V(340,204),V(339,204),V(308,189),V(281,160),V(266,131),V(260,91),V(263,55),V(277,21),V(294,4),V(247,4),V(192,17),V(103,54),V(1,111),V(1,225),V(13,241),V(2,322),V(24,340),V(27,408),V(45,369),V(72,344),V(111,333),V(140,338),V(164,353),V(177,387),V(182,448),V(194,408),V(204,316),V(218,274),V(272,261),V(293,242)),
  new(V(590,222),V(590,222),V(626,211),V(654,186),V(672,155),V(688,110),V(692,73),V(680,31),V(659,4),V(710,4),V(798,24),V(884,62),V(959,106),V(959,190),V(935,205),V(920,238),V(918,288),V(950,344),V(925,335),V(905,348),V(894,409),V(874,359),V(844,344),V(811,339),V(782,349),V(763,373),V(748,416),V(741,449),V(733,321),V(707,290),V(657,287),V(624,252))
 ];
 Texture2D fifthPortrait;
 public static float FifthOpacity(float age,bool first){
  if(age<=0||age>=(first?1.05f:.45f))return 0;
  return first?Ease(age/.13f)*(1-Ease((age-.88f)/.17f)):Ease(age/.056f)*(1-Ease((age-.305f)/.145f));
 }
 public static float FifthArrival(bool first,int index)=>first?.79f+.08f*index:.235f+.055f*index;
 void FifthWing(float age,int gained,bool first,bool front){
  float a=FifthOpacity(age,first);
  if(gained<=0||a<.003f)return;
  if(!front){
   if(!first)return;
   fifthPortrait??=Art.Tex("eclipse4");
   float spread=Ease((age-.055f)/.215f);
   float drift=Ease((age-.27f)/.57f);
   float recoil=Pulse((age-.26f)/.16f);
   float hush=clock-slapStart<1.17?1-.78f*Pulse((age-.27f)/.42f):1;
   float tint=a*hush*(1-Ease((age-.59f)/.38f));
   BlackSun(V(-13,-314),27+51*spread-28*drift,tint*.75f,age*4,riftBlood);
   if(fifthPortrait==null||tint<.01f)return;
   for(int i=0;i<2;i++){
    int s=i*2-1;
    var wing=fifthPinions[i];
    float z=.48f+.34f*spread-.19f*drift;
    float turn=s*(.55f*(1-spread)-.09f*recoil+.16f*drift);
    var joint=V(s*(49+21*spread),-197-34*spread+26*drift);
    float ink=tint*(i==1&&clock-slapStart<1.17?.46f:.89f);
    canvas.DrawSetTransform(joint,turn,V(z,z));
    try{
     canvas.DrawPolygon(wing.vertices,new Color[]{Alpha(Colors.White,ink)},wing.uv,fifthPortrait);
     canvas.DrawLine(wing.vertices[7],wing.vertices[8],Alpha(riftBlood,ink),3,true);
     if(spread>.001f&&drift<1){
      for(int j=8;j<11;j++){
       float q=Ease((age-.09f-.06f*(j-8))/.12f);
       if(q>.002f)canvas.DrawLine(wing.vertices[j],wing.vertices[j].Lerp(wing.vertices[j+1],q),Alpha(dawnPearl,ink*(1-drift)),1.7f,true);
      }
     }
    }finally{canvas.DrawSetTransform(Vector2.Zero);}
   }
   return;
  }
  // Keep the actual grants on the left flank, outside the cheek hit.
  for(int i=0;i<Math.Min(gained,2);i++){
   float arrival=FifthArrival(first,i);
   float q=(age-arrival)/(first?.25f:.185f)+1;
   if(q<=0)continue;
   var end=V(-154-36*i,-169-26*i);
   var from=first?V(-263+35*i,-310-45*i):end-V(69,108);
   float impact=Pulse((age-arrival)/.154f);
   Color line=i==0?riftBlood:riftRim;
   Vector2 Path(float u){
    u=Math.Clamp(u,0,1);
    return from.Lerp(end,u)+V(-52-23*i,16-43*i)*(4*u*(1-u));
   }
   var head=Path(q);
   for(int j=1;j<=7;j++){
    float tail=q-.063f*j;
    if(tail>=1||tail<=-.063f)continue;
    var p=Path(tail);
    var r=Path(tail+.063f);
    canvas.DrawLine(p,r,Alpha(line,a*(1-j*.12f)),9-j,true);
    canvas.DrawLine(p,r,Alpha(dawnPearl,a*(1-j*.13f)),1.8f,true);
   }
   float shine=a*Ease(q*5)*(1-Ease((age-arrival)/.147f));
   BlackSun(head,6+7*impact,shine,q*4,line);
   if(impact>.001f){
    var d=V(4,-14-18*impact);
    canvas.DrawColoredPolygon([end+d,end+V(5,1),end-d,end-V(5,1)],Alpha(dawnPearl,a*impact));
    canvas.DrawArc(end,16+21*impact,-2.3f,.66f,16,Alpha(line,a*impact),2,true);
   }
  }
 }
}
