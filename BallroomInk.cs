namespace WhiteHawk;

public sealed partial class Motion {
 static readonly Color ballMidnight=new("201730"),ballSilk=new("ffeed4"),ballBrass=new("f6bf70"),
  ballRose=new("ed766f"),ballLake=new("80dced"),ballAmethyst=new("cdb5ff"),ballSage=new("bad982");
 public static float BallroomOpacity(float age)=>age<=0||age>=.84f?0:Ease(age/.067f)*(1-Ease((age-.644f)/.196f));
 public static bool BallroomPair(int typeA,int typeB,bool paid)=>paid&&typeA>=0&&typeB>=0&&typeA!=typeB;
 public static Vector2 BallroomPin(int side,float age,bool paired){
  var center=V(0,-115);
  float turn=Mathf.Pi*Ease((age-.069f)/.416f);
  float bow=paired?Pulse(Ease((age-.431f)/.282f)):0;
  return center+side*V((31-10*bow)*MathF.Cos(turn),24*MathF.Sin(turn))+V(0,5*bow);
 }
 static Color BallroomColor(int type)=>(CardType)type switch{
  CardType.Attack=>ballRose,CardType.Skill=>ballLake,CardType.Power=>ballBrass,
  CardType.Status=>ballSage,CardType.Curse=>ballAmethyst,_=>ballSilk
 };
 // A small enamel suit set into the brow. Keep the shape distinct even if
 // both dancers have the same lacquer or the backdrop is very warm.
 void BallroomMask(int type,int side,float age,float a,bool paired){
  var p=BallroomPin(side,age,paired);
  float turn=Ease((age-.069f)/.416f);
  float bow=paired?Pulse(Ease((age-.431f)/.282f)):0;
  float tilt=side*(.26f*MathF.Cos(turn*Mathf.Pi)+.36f*Pulse(turn)-.23f*bow);
  var ink=Alpha(ballMidnight,a);
  var trim=Alpha(ballBrass,a);
  var enamel=Alpha(BallroomColor(type),a);
  var silk=Alpha(side<0?ballSilk:new Color("a83750"),a);
  Vector2 M(float x,float y)=>p+V(x,y).Rotated(tilt);
  // Gilt filigree, a tapered cheek and two almond-shaped eye openings.
  for(int s=-1;s<=1;s+=2){
   var horn=M(19*s,-8);
   var cheek=M(13*s,7);
   var bridge=M(0,-4);
   var chin=M(0,12);
   canvas.DrawColoredPolygon([bridge,M(9*s,-5),horn,cheek,M(6*s,6),chin],silk);
   canvas.DrawPolyline([bridge,horn,cheek,M(6*s,6),chin],ink,3.5f,true);
   canvas.DrawPolyline([bridge,horn,cheek,M(6*s,6),chin],trim,1.25f,true);
   canvas.DrawColoredPolygon([M(2*s,2),M(7*s,-1),M(14*s,-2),M(10*s,3),M(6*s,4)],ink);
   canvas.DrawLine(M(6*s,4),M(11*s,3),enamel,1.3f,true);
   var quill=M(s*(16+1.6f*MathF.Sin(age*18+s)),-14);
   canvas.DrawColoredPolygon([horn,quill,M(10*s,-5)],enamel);
  }
  var jewel=M(0,-10);
  canvas.DrawCircle(jewel,8,ink);
  canvas.DrawArc(jewel,8,0,Mathf.Tau,20,trim,1.3f,true);
  switch((CardType)type){
   case CardType.Attack:
    canvas.DrawLine(M(-4,-6),M(4,-14),enamel,2.6f,true);
    canvas.DrawLine(M(-5,-10),M(0,-5),enamel,2,true);
    break;
   case CardType.Skill:
    canvas.DrawColoredPolygon([M(-4,-14),M(4,-14),M(4,-9),M(0,-5),M(-4,-9)],enamel);
    break;
   case CardType.Power:
    canvas.DrawLine(M(-5,-10),M(5,-10),enamel,2,true);
    canvas.DrawLine(M(0,-16),M(0,-4),enamel,2,true);
    canvas.DrawCircle(jewel,3.4f,enamel);
    break;
   case CardType.Status:
    canvas.DrawLine(M(-4,-12),M(4,-12),enamel,2.4f,true);
    canvas.DrawLine(M(-4,-8),M(4,-8),enamel,2.4f,true);
    break;
   case CardType.Curse:
    canvas.DrawLine(M(-4,-14),M(4,-6),enamel,2.5f,true);
    canvas.DrawLine(M(4,-14),M(-4,-6),enamel,2.5f,true);
    break;
   default:
    canvas.DrawArc(jewel,4,0,Mathf.Tau,12,enamel,2,true);
    break;
  }
 }
 void BallroomInk(int typeA,int typeB,float age,bool paid){
  if(!float.IsFinite(age)||typeA<0&&typeB<0)return;
  float a=BallroomOpacity(age);
  if(a<.002f)return;
  float fadeIn=Ease((float)(clock-secondAt)/.067f);
  bool paired=BallroomPair(typeA,typeB,paid);
  // Two short ribbons trace the actual paths of the partners. Missing cards
  // leave an empty place, never a substitute suit or a second silhouette.
  for(int side=-1;side<=1;side+=2){
   int type=side<0?typeA:typeB;
   if(type<0)continue;
   var prev=BallroomPin(side,age,paired);
   for(int j=1;j<=10;j++){
    float t=age-j*.015f;
    if(t<0)break;
    var q=BallroomPin(side,t,paired);
    if(q.DistanceSquaredTo(prev)>.04f){
     float f=(1-j/11f)*(side>0?fadeIn:1);
     canvas.DrawLine(prev,q,Alpha(ballMidnight,a*f),6*f,true);
     canvas.DrawLine(prev,q,Alpha(BallroomColor(type),a*f),3*f,true);
    }
    prev=q;
   }
  }
  if(typeA>=0)BallroomMask(typeA,-1,age,a,paired);
  if(typeB>=0)BallroomMask(typeB,1,age,a*fadeIn,paired);
  if(!paired||age<=.49f)return;
  float lift=Ease((age-.49f)/.31f);
  float shine=a*Pulse((age-.49f)/.35f);
  if(shine<.005f)return;
  for(int s=-1;s<=1;s+=2){
   var q=V(s*(5+12*lift),-115-36*lift);
   var x=V(5,0)*shine;
   var y=V(0,10)*shine;
   canvas.DrawCircle(q,12*shine,Alpha(ballBrass,shine*.24f));
   canvas.DrawColoredPolygon([q-y,q+x,q+y,q-x],Alpha(ballBrass,shine));
   canvas.DrawLine(q-y*.67f,q+y*.67f,Alpha(ballSilk,shine),2,true);
  }
 }
}
