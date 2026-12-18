namespace WhiteHawk;
public sealed partial class Motion {
 // Stay above the waiting allies and left of the first oath ribbon.
 public static Vector2 OfferingCenter(int lane)=>lane switch{
  0=>V(-111,-329),1=>V(-193,-329),_=>V(-152,-411)
 };
 public static float OfferingOpacity(float age)=>Ease(age/.043f)*(1-Ease((age-.297f)/.163f));
 static readonly Color offerCoal=new("441b2a"),offerIce=new("5c9bbf"),offerIron=new("233347");
 void OfferingInk(int key,int lane,float age){
  float a=OfferingOpacity(age);
  if(a<.005f)return;
  var p=OfferingCenter(lane);
  float open=Ease(age/.147f);
  float settle=Ease((age-.112f)/.286f);
  float kick=Pulse(age/.198f);
  switch(key){
   case -1:{
    // The whole card remains readable as it lands on the discard stack.
    var tray=p+V(-5,19+3*Pulse((age-.155f)/.115f));
    var card=p+V(14,-14).Lerp(V(-5,4),Ease(age/.195f));
    TrapBack(card,.48f*(1-open)-.12f,13,a,trapBlue);
    canvas.DrawPolyline([tray-V(20,6),tray+V(-16,5),tray+V(16,5),tray+V(20,-6)],Alpha(trapNavy,a),7,true);
    canvas.DrawLine(tray+V(-16,4),tray+V(16,4),Alpha(trapBlue,a),2,true);
    break;
   }
   case -2:{
    // Exhaust eats through the card from below; only the cinders rise.
    float burn=Ease((age-.068f)/.21f);
    if(burn<.98f){
     var top=p-V(0,18);
     var edge=p+V(0,19-37*burn);
     var side=V(14,0);
     canvas.DrawColoredPolygon([top-side,top+side,edge+side,edge-side],Alpha(offerCoal,a));
     canvas.DrawPolyline([edge-side,top-side,top+side,edge+side],Alpha(trapGold,a),2,true);
     canvas.DrawLine(edge-side,edge+side,Alpha(trapRust,a),4,true);
    }
    for(int j=0;j<5;j++){
     float t=(age-.021f*j)/.31f;
     // Skip sub-pixel triangles at birth and expiry.
     if(t<.01f||t>.99f)continue;
     var ember=p+V(7*(j-2)+4*MathF.Sin(7*t+j),21-(44+j*3)*t);
     canvas.DrawColoredPolygon([ember-V(3,0),ember+V(3,0),ember+V(j-2,-13*Pulse(t))],
      Alpha(j%2==0?trapGold:trapRust,a*Pulse(t)));
    }
    break;
   }
   case 53:{
    // The ledger opens first; a single glyph denotes draw, not its quantity.
    var spine=p+V(0,8+9*settle);
    for(int s=-1;s<=1;s+=2){
     var corner=spine+V(s*(4+21*open),-19+5*open);
     var page=corner+V(0,23);
     var bottom=spine+V(0,14);
     canvas.DrawColoredPolygon([spine-V(0,9),corner,page,bottom],Alpha(s<0?trapGold:trapPaper,a));
     canvas.DrawPolyline([corner,page,bottom],Alpha(offerCoal,a),3,true);
    }
    var card=spine-V(0,7+26*settle);
    float reveal=Ease((age-.079f)/.103f);
    if(reveal>.01f)TrapBack(card,-.31f+.45f*settle,11,a*reveal,trapGold);
    break;
   }
   case 56:{
    // Two heated plates meet at the spine and cool to the block colour.
    var rim=trapGold.Lerp(trapBlue,settle);
    for(int s=-1;s<=1;s+=2){
     var seam=p+V(s*12*(1-open),4*kick);
     var top=seam-V(0,26);
     var shoulder=seam+V(s*21,-16);
     var waist=seam+V(s*17,9);
     var toe=seam+V(0,26);
     var plate=offerCoal.Lerp(s<0?offerIce:offerIron,settle);
     canvas.DrawColoredPolygon([top,shoulder,waist,toe],Alpha(plate,a));
     canvas.DrawPolyline([top,shoulder,waist,toe],Alpha(rim,a),2.5f,true);
    }
    canvas.DrawLine(p-V(0,21),p+V(0,22),Alpha(trapPaper,open*a),2,true);
    canvas.DrawCircle(p,5+3*kick,Alpha(rim,a),true);
    break;
   }
   case 78:{
    // Gold bolt for energy, blood-red ascending chevrons for strength.
    canvas.DrawCircle(p,21+5*kick,Alpha(offerCoal,a));
    var core=p+V(-4,4-13*open);
    canvas.DrawColoredPolygon([core+V(7,-14),core+V(-11,3),core+V(-1,3),
     core+V(-5,16),core+V(13,-3),core+V(4,-3)],Alpha(trapGold,a));
    for(int j=0;j<2;j++){
     var tip=p+V(0,24+8*j-15*settle);
     canvas.DrawPolyline([tip+V(-16,8),tip,tip+V(16,8)],Alpha(offerCoal,a),7,true);
     canvas.DrawPolyline([tip+V(-16,8),tip,tip+V(16,8)],Alpha(trapRust,a),4,true);
    }
    break;
   }
   case -3:{
    // Follow-up order. No blade on the target until the vanguard acts.
    var axis=Vector2.Right.Rotated(-1.63f+.96f*open);
    var normal=axis.Orthogonal();
    var guard=p-axis*13-V(6,0);
    var tip=guard+axis*39;
    canvas.DrawLine(guard-axis*13,tip,Alpha(offerCoal,a),8,true);
    canvas.DrawColoredPolygon([guard-normal*6,tip,guard+normal*6],Alpha(trapPaper,a));
    canvas.DrawLine(guard-normal*11,guard+normal*11,Alpha(trapGold,a),4,true);
    for(int j=0;j<2;j++){
     var point=p+V(9+9*j+15*settle,5);
     canvas.DrawPolyline([point-V(8,11),point,point+V(-8,11)],Alpha(j==0?trapRust:trapGold,a*open),3,true);
    }
    break;
   }
  }
 }
}
