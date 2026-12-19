namespace WhiteHawk;
public sealed partial class Motion {
 void CouncilStrike(Vector2 from,Vector2 to,float u,int id){
  if(id==1){Breach(from,to);return;}
  if(CourtProof||IsDoom)return;
  float contact=BossContact(5,id);
  Color ink=new(Clips.Bosses[2][id].Ink);
  var axis=(to-from).Normalized();
  if(axis.LengthSquared()<.5f)return;
  var n=axis.Orthogonal();
  if(id==0){
   // One narrowing eye. The cue travels along the line between caster
   // and victim, and shuts before the game's own impact can cover it.
   float t=Math.Clamp(u/contact,0,1);
   float open=Pulse(t);
   if(open<.01f)return;
   var p=from.Lerp(to,t*t)+V(0,-60*open);
   var left=p-axis*(38+26*open);
   var right=p+axis*(38+26*open);
   var upper=p-n*25*open;var lower=p+n*18*open;
   canvas.DrawColoredPolygon([left,upper,right,lower],Alpha(ironBlack,.9f*open));
   canvas.DrawPolyline([left,upper,right],Alpha(ink,open),3.3f,true);
   canvas.DrawColoredPolygon([p-axis*8,upper,p+axis*7,lower],Alpha(ink.Lerp(hotSpine,.43f),open));
   canvas.DrawLine(p-n*14*open,p+n*13*open,Alpha(Colors.Black,open),3,true);
   canvas.DrawLine(left-axis*54*open,left,Alpha(ink,.6f*open),1.8f,true);
  }else if(id==2){
   if(enemyAccepting&&enemyCount==0){
    float f=Ease((u/contact-.24f)/.76f);
    CouncilLash(LashRoot(),to-V(0,20),0,.79f*f,0,.82f*f);
   }
  }else if(u>0&&u<contact){
   RiftGate(from,119*Pulse(u/contact),.88f,u*6,false);
  }
 }
}
