namespace WhiteHawk;

public sealed partial class Motion {
 // Match the socket in BondPaint exactly. Once seated, only the feathers or
 // cloth move; the incoming reset diamond never has to chase a bobbing target.
 public static Vector2 RenewPin(int slot,bool all,float age){
  if(slot is <0 or >2)return Vector2.Zero;
  float delay=all?.022f*slot:0;
  float drop=Ease((age-delay)/.144f);
  return BondPoint(slot,1)-V(0,14*(1-drop));
 }
 static readonly Color renewShadow=new("111528"),renewSilk=new("4178a3"),renewIvory=new("fff4db");
 void RenewPennon(int id,int slot,bool all,float age,float alpha){
  if(id is <0 or >11||slot is <0 or >2||!float.IsFinite(age)||!float.IsFinite(alpha))return;
  float a=Math.Clamp(alpha,0,1);
  if(a<.002f)return;
  age=Math.Max(0,age);
  var p=RenewPin(slot,all,age)+BondRise(slot);
  var dark=Alpha(renewShadow,.95f*a);
  var steel=Alpha(all?linkIce:renewIvory,a);
  var accent=Alpha(new Color(Clips.Allies[id].Ink),a);
  float spread=Ease((age-(all?.022f*slot:0))/.193f);
  float wave=age*4.2f+id*.68f;
  for(int side=-1;side<=1;side+=2){
   Vector2 At(float x,float y)=>p+V(x*side,y);
   if(all){
    // Paired swallowtails. A moving light fold links all of the renewed
    // seats, while each stud keeps its bearer's normal support colour.
    float width=19+14*spread;
    float flutter=spread*(2.6f*MathF.Sin(wave+side*.72f)-3);
    var root=At(14,-6);
    var basePt=At(14,7);
    var ridge=At(14+width*.44f,-8+flutter*.29f);
    var fold=At(14+width*.44f,7+flutter*.29f);
    var upper=At(14+width,-8+flutter);
    var notch=At(14+width*.68f,flutter);
    var lower=At(13+width,9+flutter);
    canvas.DrawColoredPolygon([root,ridge,upper,notch,lower,fold,basePt],dark);
    canvas.DrawColoredPolygon([ridge,upper,notch,lower,fold],Alpha(renewSilk,.8f*a));
    canvas.DrawPolyline([basePt,fold,lower,notch,upper,ridge,root],steel,1.55f,true);
    canvas.DrawLine(ridge,fold,Alpha(linkIce,.45f*a),1.2f,true);
    canvas.DrawLine(At(14,-11),At(14,12),dark,5,true);
    canvas.DrawLine(At(14,-11),At(14,12),steel,1.7f,true);
    canvas.DrawCircle(At(14,-11),2.65f,accent);
   }else{
    // The vanguard wears a single high, swept pair of wings. Each feather
    // opens about its root instead of stretching the centre mark.
    for(int k=0;k<4;k++){
     float fan=Ease((age-.024f*k)/.169f);
     var stem=At(13+4*k,8-k*3);
     var bend=At(17+4*k,11-k*4);
     var tip=At(24+4*k+fan*(4+3*k),5-k*5-fan*(3+2*k)+1.6f*spread*MathF.Sin(wave-.44f*k));
     canvas.DrawColoredPolygon([stem,tip,bend],dark);
     canvas.DrawLine(stem,tip,dark,4.8f,true);
     canvas.DrawLine(stem,tip,steel,k==3?2.5f:1.65f,true);
     canvas.DrawLine(tip,bend,Alpha(GuardBrass,.78f*a),1.2f,true);
    }
    canvas.DrawLine(At(12,1),At(23,-8),dark,5,true);
    canvas.DrawLine(At(12,1),At(23,-8),accent,2,true);
   }
  }
  var x=V(11,0);var y=V(0,17);
  // Deliberately no fill. Only an actual Rearm event can light the centre.
  canvas.DrawPolyline([p-y,p+x,p+y,p-x,p-y],dark,5,true);
  canvas.DrawPolyline([p-y,p+x,p+y,p-x,p-y],steel,1.9f,true);
  if(!all){
   var peak=p-V(0,24+4*spread);
   canvas.DrawPolyline([p-V(7,18),peak,p+V(7,-18)],dark,5,true);
   canvas.DrawPolyline([p-V(7,18),peak,p+V(7,-18)],Alpha(GuardBrass,a),2,true);
  }
 }
}
