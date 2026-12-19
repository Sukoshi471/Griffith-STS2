namespace WhiteHawk;
public sealed partial class Motion {
 public static bool IsCrest(int key)=>key is >=50 and <=56 or >=77 and <=81 or 86;
 public static int CrestPose(int key,float wind,float age){
  if(age>=.44f)return 12;
  if(key==52&&age>=0)return age<.1f?13:age<.16f?14:age<.21f?15:age<.295f?16:17;
  if(age>=.24f)return key is 50 or 51 or 54 or 80 or 86?17:11;
  if(age>=0)return key switch{
   50=>3,51=>16,53=>10,54=>17,55=>2,56=>15,77=>13,78=>9,79=>3,80=>14,81=>11,_=>16
  };
  if(wind<.14f)return 9;
  if(wind<.42f)return key is 52 or 55 or 80?1:10;
  return key switch{50 or 79=>1,51 or 54 or 86=>15,52 or 77 or 80=>13,55=>3,56 or 78=>14,_=>11};
 }
 void CrestBody(int key,Vector2 origin,float wind,float age){
  float shift=key switch{50 or 79 or 86=>38,52=>42,55=>23,53 or 78=>-15,_=>8};
  float drive=key==52?Ease((age-.1f)/.11f):Ease(age/.18f);
  float travel=Mathf.Lerp((key==52?-35:-10)*wind,shift,drive)*(1-Ease((age-.285f)/.235f));
  var foot=origin+V(travel,key is 50 or 55 or 79?-13*Pulse(age/.29f):0);
  if(Silver&&TalonLoaded)TalonFigure(CrestPose(key,wind,age),foot);
  else Draw(Clips.Heroes[form*3+(key is 51 or 54 or 56 or 80?1:2)].At(age<0?.46f*wind:.46f+.54f*Ease(age/.42f)),foot,310);
 }
 // Compact emblems for triggered powers. Discard and exhaust already have OfferingInk.
 readonly int[] crestKeys=new int[4];
 readonly double[] crestTimes=[-80,-80,-80,-80];
 double crestLast=-80;
 bool CrestMoving=>clock-crestLast<.62;
 public static int CrestLane(int key,int[] keys,double[] times,double now){
  int oldest=0;
  for(int i=0;i<4;i++){
   if(keys[i]==key&&now-times[i]<.62)return now-times[i]<.075?-1:i;
   if(times[i]<times[oldest])oldest=i;
  }
  return oldest;
 }
 internal static void CrestProc(Creature owner,int key)=>Try(owner,m=>m.StampCrest(key));
 void StampCrest(int key){
  if(form>=3||dead>=0||!IsCrest(key)||key is 53 or 56 or 78)return;
  int slot=CrestLane(key,crestKeys,crestTimes,clock);
  if(slot<0)return;
  crestTimes[slot]=crestLast=clock;crestKeys[slot]=key;next=0;
  CrestSound(key,0);
 }
 public static Vector2 CrestPoint(int lane,float t){
  float x=lane*59-88.5f;
  return V(x*(.64f+.36f*Ease(t/.24f)),-285-46*Ease(t/.32f)-21*Pulse(t)-28*Ease((t-.65f)/.35f)+Math.Abs(x)*.13f);
 }
 static readonly Vector2[] crestUV=[V(.5f,.04f),V(.86f,.5f),V(.5f,.96f),V(.14f,.5f)];
 void CrestPaint(){
  if(form>=3||dead>=0||!CrestMoving)return;
  for(int i=0;i<4;i++){
   float t=(float)(clock-crestTimes[i])*BandTempo/.62f;
   if(t<.002f||t>=1)continue;
   int key=crestKeys[i];
   float a=Ease(t/.1f)*(1-Ease((t-.64f)/.36f));
   var p=CrestPoint(i,t);
   var gold=Alpha(key>=77?marchHoney:marchAzure,a);
   float s=.55f+.45f*Ease(t/.19f)+.12f*Pulse(t/.26f);
   var dx=V(26*s,0);var dy=V(0,33*s);
   if(!sceneTextures.TryGetValue(key,out var tex))sceneTextures[key]=tex=Art.Tex("card"+key);
   canvas.DrawColoredPolygon([p-dy,p+dx,p+dy,p-dx],Alpha(linkBlue,a));
   if(tex!=null)canvas.DrawPolygon(new Vector2[]{p-dy,p+dx,p+dy,p-dx},new Color[]{Alpha(Colors.White,a)},crestUV,tex);
   canvas.DrawPolyline([p-dy,p+dx,p+dy,p-dx,p-dy],gold,2,true);
   float flash=Pulse(t/.42f);
   if(flash>.01f){
    // Specular moves on the bevel instead of a free cross in the portrait.
    float run=Ease(t/.42f);
    var tip=p+(-dy).Lerp(dx,run);
    var tail=p+(-dy).Lerp(dx,Math.Max(0,run-.51f));
    canvas.DrawColoredPolygon([tail,tip,new Vector2(-3,3)*flash+tip.Lerp(tail,.37f)],Alpha(hotSpine,a*flash));
   }
  }
 }
}
