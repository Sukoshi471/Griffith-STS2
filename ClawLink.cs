namespace WhiteHawk;

public sealed partial class Motion {
 // Contact three already owns the foreground slash, impact and eye strip.
 // Recall the vanguard inside a narrow band, never a second full actor.
 public static float ClawLinkOpacity(float age){
  if(age<=0||age>=.34f)return 0;
  return Ease(age/.046f)*(1-Ease((age-.184f)/.156f));
 }
 public static int ClawLinkFrame(int sourceId,float age){
  if(age<0||age>=.34f)return -1;
  return sourceId switch{
   0=>age<.058f?21:age<.145f?22:23,
   7=>age<.066f?45:age<.167f?46:47,
   12=>age<.043f?111:age<.126f?112:113,
   _=>-1
  };
 }
 void ClawLink(Vector2 hit,int look,float age,int sourceId,bool metal){
  int idx=ClawLinkFrame(sourceId,age);
  float fade=ClawLinkOpacity(age);
  if(idx<0||fade<.01f||!hit.IsFinite())return;
  var atlas=Sheet(idx/9);
  if(atlas==null)return;
  float direction=hit.X<0?-1:1;
  float reach=Math.Abs(hit.X);
  float push=Ease(age/.134f);
  float close=Ease((age-.196f)/.144f);
  float open=Ease(age/.056f)*(1-close);
  // Keep the light leader's long lunge and the silver eye cut above this.
  // The stationary forms leave more room down-range.
  float span=Math.Clamp(reach*.41f,165,310);
  float center=Math.Max(span*.41f,reach*(look is 1 or 3?.54f:.34f));
  var anchor=V(direction*(center-55+67*push+44*close),
   Math.Clamp(hit.Y-46,-198,-122)+(look==4?16:0));
  var accent=look switch{1=>riftRim,2=>dawnGold,3=>new Color("c8b4a2"),4=>dawnPearl,_=>ice};
  var blade=metal?ice:sourceId switch{7=>new Color("ff9151"),12=>riftBlood,_=>gilt};
  var night=look==1?riftNight:midnight;
  float slope=sourceId switch{7=>-.025f,12=>-.163f,_=>-.091f};
  var across=V(direction,slope);
  float h=open*(sourceId==7?56:48);
  var skew=V(direction*22,-h);
  var left=anchor-across*(span*.5f);
  var right=anchor+across*(span*.5f);
  // Only the upper body and sword arm are exposed. The aperture closes
  // across the pixels instead of squeezing the original atlas frame.
  var rect=Frames.Regions[idx];
  float row=idx switch{
   21=>.32f,22=>.28f,23=>.39f,
   45=>.3f,46=>.27f,47=>.38f,
   111=>.39f,112=>.31f,_=>.45f
  };
  float pan=.52f-.055f*push;
  float scale=Math.Max((span*.5f+22)/(.455f*rect.Size.X),
   ((sourceId==7?56:48)+span*.5f*Math.Abs(slope))/((row-.008f)*rect.Size.Y));
  var atlasSize=atlas.GetSize();
  Vector2 UV(Vector2 p){
   var normalized=V(pan+direction*(p.X-anchor.X)/(scale*rect.Size.X),row+(p.Y-anchor.Y)/(scale*rect.Size.Y));
   return (rect.Position+normalized*rect.Size)/atlasSize;
  }
  // Shrink the shear with the aperture, keeping both diagonals ordered.
  skew.X*=open;
  Vector2[] corners=[left+skew,right+skew,right-skew,left-skew];
  canvas.DrawColoredPolygon(corners,Alpha(night,fade*.58f));
  canvas.DrawPolygon(corners,new Color[]{Alpha(Colors.White,fade*.9f)},
   new Vector2[]{UV(corners[0]),UV(corners[1]),UV(corners[2]),UV(corners[3])},atlas);
  canvas.DrawLine(left+skew,right+skew,Alpha(accent,fade*.88f),1.4f,true);
  canvas.DrawLine(right-skew,left-skew,Alpha(blade,fade*.73f),2.1f,true);
  // The exit trails stop outside the existing contact sparks. No burst
  // or target flash here: this is the memory of the earlier action.
  var point=right+skew;
  var delta=hit-point;
  float length=delta.Length();
  if(length<172||age<.047f)return;
  var axis=delta/length;
  var edge=axis.Orthogonal();
  float flight=Ease((age-.047f)/.163f);
  float travel=length-137;
  float shine=fade*Pulse(flight);
  if(shine<.008f)return;
  var head=point+axis*(travel*flight);
  var tail=point+axis*(travel*flight*.44f);
  if(sourceId==7){
   // A hooked sabre.
   canvas.DrawPolyline([tail,tail.Lerp(head,.67f)+edge*(14*shine),head],Alpha(blade,shine),3,true);
  }else if(sourceId==12){
   // Serrated armour.
   for(int k=-1;k<=1;k++){
    var from=tail+edge*(k*11);
    canvas.DrawLine(from,head+edge*(k*3),Alpha(k==0?blade:accent,shine*.89f),k==0?3:1.3f,true);
   }
  }else{
   // A blunt, heavy sword back.
   canvas.DrawColoredPolygon([tail-edge*5,tail+edge*5,head+edge*3,head-edge],Alpha(blade,shine*.79f));
  }
 }
}
