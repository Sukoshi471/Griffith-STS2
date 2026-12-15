namespace WhiteHawk;
public sealed partial class Motion {
 static readonly Texture2D[] plates=new Texture2D[4];
 double arrival=-20;
 int visitor=-1;
 public static void Descend(Creature actor,int id)=>Try(actor,m=>{
  if(m.form!=5)return;
  m.dead=-1;m.visitor=id;m.arrival=m.clock;
  if(id>=0&&HawkOptions.播放神之手降临特写)plates[id]??=Art.Tex("herald"+id);
  m.next=0;m.canvas.QueueRedraw();
 });
 void Arrival(Vector2 p){
  float t=(float)(clock-arrival);
  if(t<0||t>1.24f)return;
  float a=Math.Min(1,Math.Min(t*7,(1.24f-t)*3));
  if(visitor<0){
   for(int j=0;j<4;j++)Burst(p+V(0,-175),new Color("ffdbab"),Math.Clamp(t-j*.12f,0,1),Clips.Void);
   return;
  }
  var tex=plates[visitor];
  if(tex==null||!HawkOptions.播放神之手降临特写)return;
  var center=canvas.GetGlobalTransformWithCanvas().AffineInverse()*(canvas.GetViewportRect().Size*.5f);
  var viewport=canvas.GetGlobalTransformWithCanvas().AffineInverse();
  var size=(viewport*canvas.GetViewportRect().Size-viewport*Vector2.Zero).Abs();
  float w=Math.Min(size.X*.52f,size.Y*.94f),h=w*tex.GetHeight()/tex.GetWidth();
  var pos=center+V(-w*.5f,-size.Y*.37f);
  float reveal=1-MathF.Pow(1-Math.Clamp(t*3.6f,0,1),3);
  var dst=new Rect2(pos+V(w*(1-reveal),0),V(w*reveal,h));
  canvas.DrawTextureRectRegion(tex,dst,new Rect2(tex.GetWidth()*(1-reveal),0,tex.GetWidth()*reveal,tex.GetHeight()),Alpha(Colors.White,a));
  canvas.DrawRect(dst,Alpha(new Color(Clips.Bosses[2][visitor].Ink),a),false,2);
 }
 void CouncilStrike(Vector2 from,Vector2 to,float u,int id){
  float contact=BossContact(5,id);
  Color ink=new(Clips.Bosses[2][id].Ink);
  if(id==0){
   for(int j=0;j<3;j++){
    float t=Math.Clamp((u-j*.065f)/contact,0,1);
    var pos=from.Lerp(to,t)+V(0,(j-1)*105*Pulse(t));
    canvas.DrawArc(pos,15+32*Pulse(t),0,Mathf.Tau,36,Alpha(ink,Pulse(t)),4,true);
   }
  }else if(id==1){
   for(int j=0;j<28;j++){
    float t=Math.Clamp((u-(j%2)*.23f-(j%7)*.022f)/contact,0,1);
    var pos=from.Lerp(to,t)+V(0,115*Pulse(t)+17*MathF.Sin(t*17+j));
    canvas.DrawLine(pos+V(32,-7),pos,Alpha(ink,Pulse(t)),4,true);
    canvas.DrawCircle(pos,7,Alpha(Colors.Black,Pulse(t)));
    canvas.DrawCircle(pos+V(-4,-2),2,Alpha(ink,Pulse(t)));
   }
  }else if(id==2){
   for(int j=0;j<6;j++){
    float t=Math.Clamp((u-contact+.12f-j*.068f)/.22f,0,1);
    var dir=V(1,j%2==0?-.7f:.7f);
    var mid=to+V(0,(j-2)*19);
    canvas.DrawLine(mid+dir*(200-400*t),mid+dir*(320-400*t),Alpha(ink,Pulse(t)),8,true);
   }
  }else{
   for(int j=0;j<2;j++){
    var pos=j==0?from:to;
    float t=Math.Clamp((u-.17f*j)*1.2f,0,1);
    canvas.DrawCircle(pos,92*Pulse(t),Alpha(Colors.Black,Pulse(t)));
    canvas.DrawArc(pos,94*Pulse(t),0,Mathf.Tau,64,Alpha(ink,Pulse(t)),4,true);
   }
  }
 }
}
