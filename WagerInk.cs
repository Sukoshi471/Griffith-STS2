namespace WhiteHawk;

public sealed partial class Motion {
 static readonly Vector2 wagerCenter=new(-95,-452);
 static readonly Color wagerDusk=new("451c32"),wagerRed=new("ee5241"),wagerCloud=new("ffa192"),
  wagerMist=new("d6eefa"),wagerLight=new("ffcf62");
 public static float WagerOpacity(float age)=>age<=0||age>=.92f?0:Ease(age/.052f)*(1-Ease((age-.738f)/.182f));
 public static float WagerGlow(int discarded,bool paid,float age)=>
  paid&&discarded>=3?Ease((age-.383f)/.117f)*(1-Ease((age-.69f)/.21f)):0;
 static float WagerSpread(int count,int index)=>(index-(count-1)*.5f)*Math.Min(28f,148f/Math.Max(1,count-1));
 static float WagerTravel(int count,int index,bool returning,float age){
  // The outgoing hand folds from left to right. The new hand opens in pairs
  // from the centre. Keep the full returned count readable before fade-out.
  float delay=returning?.404f+.012f*Math.Abs(2*index-count+1):.069f+.009f*index;
  return Ease((age-delay)/(returning?.19f:.225f));
 }
 public static Vector2 WagerPin(int count,int index,bool returning,float age){
  count=Math.Clamp(count,0,10);
  if(index<0||index>=count)return wagerCenter;
  float x=WagerSpread(count,index);
  float open=WagerTravel(count,index,returning,age);
  float f=returning?open:1-open;
  float y=-23+13*(x/74)*(x/74);
  return wagerCenter+V(x*(returning?f:.26f+.74f*f),
   Mathf.Lerp(returning?9:20,y,f)-(returning?4:1)*Pulse(f));
 }
 void WagerInk(int discarded,int drawn,bool paid,float age){
  if(!float.IsFinite(age))return;
  float a=WagerOpacity(age);
  if(a<.002f)return;
  discarded=Math.Clamp(discarded,0,10);
  drawn=Math.Clamp(drawn,0,10);
  float gold=WagerGlow(discarded,paid,age);
  var dusk=wagerRed.Lerp(wagerLight,gold);
  var light=wagerMist.Lerp(wagerLight,gold);
  var horizon=wagerCenter+V(0,10);
  var sun=wagerCenter+V(0,-8+11*Ease(age/.405f)-6*gold);
  // Disc behind the hand. The horizontal level cuts the lower arc of the
  // sunset; use a broken reflection below it rather than a second disc.
  canvas.DrawCircle(sun,26,Alpha(wagerRed,.14f*a));
  canvas.DrawCircle(sun,19,Alpha(wagerDusk,a));
  canvas.DrawCircle(sun,17,Alpha(dusk,a));
  for(int i=0;i<3;i++){
   var p=sun+V(9*MathF.Sin(age*6+i*2),-6+5*i);
   canvas.DrawLine(p-V(25-i*4,0),p+V(16+i*4,0),Alpha(wagerDusk,.69f*a),1.7f,true);
  }
  for(int i=0;i<discarded;i++){
   float sink=WagerTravel(discarded,i,false,age);
   float visible=a*(1-Ease((sink-.62f)/.36f));
   if(visible<.005f)continue;
   var p=WagerPin(discarded,i,false,age);
   float size=4.55f*(1-.72f*sink);
   TrapBack(p,WagerSpread(discarded,i)*.0042f+.9f*sink,size,visible,wagerCloud);
  }
  canvas.DrawColoredPolygon([horizon-V(83,0),horizon+V(83,0),horizon+V(37,14),horizon+V(-37,14)],Alpha(wagerDusk,.86f*a));
  canvas.DrawLine(horizon-V(88,0),horizon+V(88,0),Alpha(dusk,a),2.3f,true);
  for(int i=0;i<5;i++){
   var p=horizon+V(4*MathF.Sin(age*14+i*1.95f),4+i*4);
   var span=V(20-3*i+gold*6,0);
   canvas.DrawLine(p-span,p+span,Alpha(dusk,a*(.94f-.14f*i)),2,true);
  }
  for(int i=0;i<drawn;i++){
   float rise=WagerTravel(drawn,i,true,age);
   if(rise<.012f)continue;
   var p=WagerPin(drawn,i,true,age);
   float gleam=a*Ease(rise/.29f);
   var normal=(p-horizon).Normalized().Orthogonal();
   canvas.DrawColoredPolygon([horizon,p+normal*3,p-normal*3],Alpha(light,.42f*gleam));
   canvas.DrawLine(horizon,p,Alpha(light,gleam*.85f),1.3f,true);
  }
  for(int i=0;i<drawn;i++){
   float rise=WagerTravel(drawn,i,true,age);
   if(rise<.012f)continue;
   var p=WagerPin(drawn,i,true,age);
   TrapBack(p,WagerSpread(drawn,i)*.0042f-.53f*(1-rise),2+2.55f*rise,a*Ease(rise/.38f),light);
  }
  if(gold>.005f){
   var p=horizon+V(0,7);
   var x=V(6*gold,0);var y=V(0,11*gold);
   canvas.DrawColoredPolygon([p-y,p+x,p+y,p-x],Alpha(wagerLight,a*gold));
   canvas.DrawLine(p-y*.74f,p+y*.74f,Alpha(Colors.White,a*gold),2,true);
  }
 }
}
