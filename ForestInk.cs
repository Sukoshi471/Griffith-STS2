namespace WhiteHawk;
public sealed partial class Motion {
 // Draw from the exact portrait crops. The steel must start in the brass
 // grips and the torch light on a painted torch, even for close enemies.
 static readonly RelicPiece moonRaider=new(66,V(232,58),
  V(123,56),V(151,22),V(197,32),V(244,25),V(286,30),V(322,16),V(352,74),V(368,123),
  V(385,151),V(317,178),V(272,210),V(214,226),V(177,190),V(114,158),V(95,123),V(119,108));
 static readonly RelicPiece woodland=new(12,V(248,167),
  V(8,194),V(70,74),V(116,119),V(176,50),V(182,75),V(276,11),V(338,51),
  V(461,22),V(442,224),V(366,275),V(329,261),V(313,310),V(247,278),V(109,304),V(13,252));
 static readonly RelicPiece rearPort=new(33,V(238,170),
  V(5,118),V(87,48),V(103,69),V(162,27),V(238,78),V(301,24),V(397,59),V(445,33),
  V(462,235),V(422,258),V(340,216),V(297,293),V(203,265),V(137,224),V(34,250));
 static readonly RelicPiece vigil=new(71,V(229,180),
  V(18,131),V(166,38),V(166,61),V(303,26),V(422,100),V(397,157),V(463,188),V(326,245),
  V(294,327),V(156,331),V(134,270),V(7,241));
 static Vector2 Canopy(Vector2 aim,float y)=>V(aim.X,Math.Max(-488,aim.Y-y));
 readonly Vector2[] moonTrace=new Vector2[30];
 // Both bundles stay on their own side until a real contact. The higher
 // wrist leads. Only the inner blade reaches the wound on the first frame.
 public static Vector2 WireEnd(Vector2 aim,int side,int lane,float wind,float age,bool hit,bool guard){
  float reach=Ease((wind-.11f-.045f*lane-(side>0?.09f:0))/.86f);
  float lift=Math.Min(1f,Math.Max(.34f,(aim.Y-Canopy(aim,279).Y)/279));
  if(!hit)return aim+V(side*(175-94*reach+24*lane),(-216+138*reach-13*lane-(side>0?22:0))*lift);
  if(guard){
   float rebound=Ease(age/.117f);
   return aim+V(-46+side*(13+106*rebound+lane*10),-10-96*rebound-16*lane);
  }
  float swing=Ease(age/.17f);
  return aim+V(side*(lane*11-(123-lane*13)*swing),-6*lane+(side<0?36:12)*swing);
 }
 public static Vector2 Filament(Vector2 grip,Vector2 end,int side,int index,float u,float w,float spring){
  float pull=Ease(w);
  // Uncoil in the marked direction of each wrist, above the shoulders.
  // A short lead and a long whipping tip give different silhouettes.
  float draw=133+19*index+40*pull-43*spring;
  var lead=grip+V(side*draw,side<0?-63+9*index:-34-9*index);
  var turn=end+V(side*(79+32*index+56*pull+29*spring),side<0?-11+11*index:28+9*index);
  return grip.BezierInterpolate(lead,turn,end,u);
 }
 void SteelWires(Vector2 aim,float w,float age,float a,bool hit,bool guard){
  var center=Canopy(aim,279);
  float body=Ease(w/.34f)*(1-Ease(age/.162f));
  float spring=Ease(age/.185f);
  for(int side=-1;side<=1;side+=2){
   var grip=center+V(side<0?-73:69,-3)*.69f;
   for(int j=2;j>=0;j--){
    var end=WireEnd(aim,side,j,w,age,hit,guard);
    float advance=Ease((w-.135f-.058f*j-(side<0?0:.072f))/.58f);
    float opacity=a*advance*(1-Ease(age/(guard?.114f:.181f)))*(j==0?.92f:j==1?.70f:.51f);
    if(opacity<.012f)continue;
    float head=1-Ease(age/(guard?.115f:.17f));
    float start=hit?1-head:0;
    for(int k=0;k<moonTrace.Length;k++){
     float u=start+(advance-start)*(k/29f);
     moonTrace[k]=Filament(grip,end,side,j,u,w,spring);
    }
    canvas.DrawPolyline(moonTrace,Alpha(raidNight,.64f*opacity),j==0?4:2.3f,true);
    canvas.DrawPolyline(moonTrace,Alpha(j==0?raidSilver:raidMoon,opacity),j==0?1.6f:1.02f,true);
    // Moving, tapered reflection on the steel, never a spark at the target.
    float glint=Ease((w-.165f-j*.049f-(side<0?0:.057f))/.815f);
    int shine=4+(int)(glint*21);
    var h=moonTrace[shine];
    var across=(moonTrace[shine+3]-moonTrace[shine-3]).Normalized().Orthogonal()*(j==0?2.32f:1.47f);
    if(across.LengthSquared()>.05f&&h.DistanceSquaredTo(moonTrace[shine-3])>1){
     var silver=Alpha(Colors.White,opacity*(1-spring));
     canvas.DrawColoredPolygon([moonTrace[shine-3],h+across,h-across],silver);
     canvas.DrawColoredPolygon([moonTrace[shine+3],h-across,h+across],silver);
    }
   }
  }
  Relief(moonRaider,center,.69f,a*body);
 }
 void PineColumn(Vector2 aim,float pass,float age,float a){
  if(!sceneTextures.TryGetValue(12,out var tex))sceneTextures[12]=tex=Art.Tex("card12");
  if(tex==null)return;
  var opacity=a*(1-Ease(age/.174f));
  if(opacity<.01f)return;
  var pin=Canopy(aim,264)+V(-143+99*pass,0);
  const float z=.81f;
  canvas.DrawSetTransform(pin,0,V(-z,z));
  try{InkEdge(woodland,tex,opacity,45);}finally{canvas.DrawSetTransform(Vector2.Zero);}
  ReadOnlySpan<Vector2> lamps=[new(427,79),new(240,126),new(179,124),new(99,169)];
  int i=0;
  foreach(var lamp in lamps){
   var p=pin+(lamp-V(248,167))*V(-z,z);
   float heat=Pulse((pass-i++*.075f)/.66f);
   if(heat<=.01f)continue;
   canvas.DrawColoredPolygon([p+V(-5,0),p-V(33,13+9*heat),p+V(1,-6),p+V(3,1)],Alpha(raidFire,opacity*heat));
   canvas.DrawLine(p,p-V(12,6*heat),Alpha(Colors.White,opacity*heat),2.8f,true);
  }
 }
}
