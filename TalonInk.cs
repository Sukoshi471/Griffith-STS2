namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Color ice=new("83e4ff"),gilt=new("ffe192"),midnight=new("101736");
 // At low frame rates one image can arrive later than the nominal hold.
 // Show the head of that one current blow once. Never revive an expired hit.
 public static float ClawInkAge(float age,bool first)=>first&&age>=0&&age<.21f?0:age;
 bool FirstClawImage(int beat)=>beat>0&&beat==talonBeat&&!clawDrawn[beat-1];
 int SightHits(int key)=>previewEgg!=null&&(!pendingHands.TryGetValue(key,out var held)||!held.IsClone)
  ?previewEgg.PreviewHits(key):FalconCard.AttackBeats(key,previewEgg?.VanguardActed==true,previewEgg?.Sorties??0,1,false);
 void TalonInk(){
  if(dead>=0||!TalonLoaded||form>=3)return;
  SightInk();
  if(selectedBlade!=31&&intent==2&&!talonPlaying&&Point(lockTarget,out var point)){
   int preview=SightHits(selectedBlade);
   float age=(float)(clock-intentAt);
   ClawSight(point,preview,ClawLook,age,ClawFade(age,0),false,false);
  }
  if(wounded!=null&&talonPlaying&&talonBeat<talonCount){
   int k=talonBeat;
   float span=k==0?windup:TalonContact(k,0)-TalonContact(k-1,0);
   float dt=(float)(clock-(k==0?talonAt:lastBeat));
   // Hold the incoming shaft short until a real applied result arrives.
   float u=Math.Clamp((dt-span*.15f)/Math.Max(.01f,span*.85f),0,.94f);
   if(u>0)WoundClawInk(talonPoint+V(0,HitLevel(k)),k,u,-1,false);
  }
  if(!talonPlaying&&clock-lastBeat>.23)return;
  for(int i=0;i<talonBeat;i++){
   float age=ClawInkAge((float)(clock-impacts[i]),FirstClawImage(i+1));
   if(age<0||age>.22f||clawSurface[i]==ClawSurface.Miss||clawForms[i]!=ClawLook)continue;
   var hit=ClawMark(i);
   bool metal=clawSurface[i] is ClawSurface.Guard or ClawSurface.Break;
   if(wounded!=null)WoundClawInk(hit,i,1,age,metal);
   else if(form==1&&!clawBare)FoldRelay(clawOrigins[i],hit,i,age,metal);
   else if(form==2&&i>0&&!clawBare)DawnRelay(clawOrigins[i],hit,i,age,metal);
   ClawFinish(i,hit,age);
   if(!clawDrawn[i]){
    TraceClaw("painted",i);
    clawDrawn[i]=true;
   }
  }
 }
 void EyeSlash(float age){
  float open=Math.Min(Ease(age/.036f),1-Ease((age-.118f)/.097f));
  if(open<.035f)return;
  var a=V(-110,-332);var d=V(446,-47);var height=V(0,51*open);
  var tilt=V(37*open,0);
  Vector2[] corners=[a-height+tilt,a+d-height+tilt,a+d+height-tilt,a+height-tilt];
  float x=.58f+age*.12f;
  Vector2[] uv=[V(x+.019f,.043f),V(x+.35f,.043f),V(x+.331f,.284f),V(x,.284f)];
  canvas.DrawPolygon(corners,new Color[]{Colors.White},uv,talonEye);
  canvas.DrawLine(corners[0],corners[1],gilt,3,true);
  canvas.DrawLine(corners[3],corners[2],ice,2,true);
 }
}
