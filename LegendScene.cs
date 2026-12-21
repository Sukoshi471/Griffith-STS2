namespace WhiteHawk;
public sealed partial class Motion {
 // Far field, moving subject and foreground are separate registrations.
 // No source card border or labels enter the battlefield.
 static readonly RelicPiece[] LegendParts=[
  new(78,V(227,182),V(12,125),V(88,26),V(221,0),V(273,92),V(249,140),V(285,176),V(237,229),V(270,299),V(192,354),V(54,327)),
  new(78,V(227,182),V(221,0),V(444,18),V(469,200),V(381,341),V(192,354),V(270,299),V(237,229),V(285,176),V(249,140),V(273,92)),
  new(79,V(168,180),V(1,111),V(62,37),V(91,101),V(174,54),V(224,22),V(213,112),V(162,171),V(139,224),V(81,301),V(5,326)),
  new(79,V(308,179),V(296,101),V(357,2),V(411,14),V(469,56),V(467,302),V(388,332),V(401,269),V(354,225),V(382,183),V(294,209)),
 ];
 void LegendLayer(int cut,Vector2 p,float z,float turn,float a){
  if(a<.01f)return;
  var part=LegendParts[cut];
  if(!sceneTextures.TryGetValue(part.key,out var tex)){
   tex=Art.Tex("card"+part.key);
   sceneTextures[part.key]=tex;
  }
  if(tex==null)return;
  canvas.DrawSetTransform(p,turn,V(z,z));
  try{InkEdge(part,tex,a,cut<=1?23:28);}
  finally{canvas.DrawSetTransform(Vector2.Zero);}
 }
 public static float LegendOpacity(float wind,float age)=>age<0?
  Ease(wind/.6f)*(.68f+.32f*Ease((wind-.6f)/.4f)):1-Ease((age-.34f)/.24f);
 // Hold the rear while aiming. The first steel cue releases the horse once.
 public static int LegendRider(float age)=>age<.062f?156:age<.285f?157:158;
 public static Vector2 EscapeFoot(float wind,float age){
  float t=Math.Max(age,0),rush=Ease((t-.01f)/.36f);
  // Track the helmet across the change of crop, not the bounding box centre.
  var offset=LegendRider(age) switch{156=>V(0,18),157=>V(-45,0),_=>V(-48,-1)};
  return V(-51+45*(wind-1)+242*rush,-290-46*Pulse(rush))+offset;
 }
 // Frame 157, tip at (46,33) in the source cell. Mirror with the horse.
 public static Vector2 EscapePoint(Vector2 foot){
  var size=Frames.Regions[157].Size;
  return foot+V(size.X*.5f-46,33-size.Y)*MountedScale(157);
 }
 void LegendScene(int key,float wind,float age){
  float a=LegendOpacity(wind,age);
  if(a<.005f)return;
  float w=age<0?Ease(wind):1,t=Math.Max(age,0),outward=Ease(t/.48f);
  float flash=Pulse(t/.23f);
  switch(key){
   case 77:{
    // Standards rise over a continuous arch and company.
    var arch=V(32,-398-46*w);
    Relief(victory,arch,.94f,a);
    // Fixed pivots on either parapet. The free end of each swallowtail
    // trails the pole and loses its shine first.
    for(int j=0;j<3;j++){
     float q=Ease((t-.052f*j)/.217f);
     var foot=arch+(j==0?V(-115,-14):j==1?V(98,-28):V(166,-42));
     var tip=foot+V(-18+33*q,-38-61*q);
     var shade=Alpha(new Color("422737"),a);
     canvas.DrawLine(foot,tip,shade,4,true);
     canvas.DrawLine(foot-V(1,0),tip-V(1,0),Alpha(dawnGold,a),1.65f,true);
     var prev=tip;var seam=tip+V(1,26);
     for(int k=1;k<=11;k++){
      float x=k/11f;
      float r=q*x*x;
      var top=tip+V(-x*(24+47*q),x*11+r*8*MathF.Sin(7*x-t*10+j));
      var bottom=top+V(-x*6,26-4*x);
      float fold=.56f+.24f*MathF.Cos(6*x+j*1.3f-q*2);
      var pigment=new Color("17213f").Lerp(dawnSteel,fold);
      if(k==11){
       var slot=prev.Lerp(seam,.53f)+V(14,-2);
       canvas.DrawColoredPolygon([top,prev,slot],Alpha(pigment,a));
       canvas.DrawColoredPolygon([bottom,seam,slot],Alpha(pigment,a));
      }else canvas.DrawColoredPolygon([prev,top,bottom,seam],Alpha(pigment,a));
      canvas.DrawLine(prev,top,Alpha(dawnPearl,a*(.86f-.41f*x)),1.65f,true);
      canvas.DrawLine(seam,bottom,Alpha(dawnGold,a*.67f),1,true);
      prev=top;seam=bottom;
     }
    }
    break;
   }
   case 78:{
    // Close a jagged ravine on the small white figure's side of the cut.
    var p=V(34,-403-22*w);
    float rift=33-19*w-14*Ease(t/.17f);
    float flare=Pulse((t-.12f)/.25f);
    var faultLine=new Vector2[]{p+V(-6,-161),p+V(46,-90),p+V(22,-42),p+V(58,-6),p+V(10,47),p+V(43,117),p+V(-22,159)};
    canvas.DrawPolyline(faultLine,Alpha(new Color("200d18"),a),14+rift*1.2f,true);
    for(int i=0;i<6;i++){
     float coal=Pulse((t-.036f*i)/.19f);
     canvas.DrawLine(faultLine[i],faultLine[i+1],Alpha(new Color("ac3030"),a*(.41f+.46f*coal)),1.4f+coal*4,true);
    }
    for(int s=-1;s<=1;s+=2)LegendLayer(s<0?0:1,p+V(s*rift,s*rift*.36f),1,-s*rift*.003f,a);
    // The narrowing seam consumes the light. It never explodes radially.
    var fault=p+V(58,-6);
    canvas.DrawColoredPolygon([p+V(22,-42),fault+V(4+10*flare,1),p+V(10,47),fault-V(2,1)],Alpha(hotSpine,a*flare));
    break;
   }
   case 79:{
    var p=V(23,-409);
    float rush=Ease((t-.01f)/.36f);
    float gap=117-75*w+65*rush;
    for(int s=-1;s<=1;s+=2)LegendLayer(s<0?2:3,p+V(s*(68+gap),-32*w+22*rush),1,s*(.13f*w-.35f*rush),a*.86f);
    var foot=EscapeFoot(w,age);
    int frame=LegendRider(age);
    MountedPrint(frame,foot,Alpha(Colors.White,a),true);
    if(frame==157&&flash>.001f){
     var point=EscapePoint(foot);
     canvas.DrawLine(point-V(136*rush,-18),point,Alpha(dawnPearl,a*flash),4,true);
     DawnGlint(point,a*flash,52);
    }
    break;
   }
   case 80:{
    var hill=V(34,-394-46*w);
    Relief(summit,hill,.95f,a);
    for(int i=0;i<12;i++){
     float q=(i*.41f+.63f*(float)clock+t)%1;
     var p=hill+V(201-i*31-101*q,-137+239*q);
     canvas.DrawLine(p,p+V(-9-24*flash,6),Alpha(dawnPearl,a*Pulse(q)),2,true);
    }
    // Steel strikes the snow in staggered beats, then remains planted.
    for(int i=0;i<3;i++){
     float drop=Ease((t-.063f*i)/.117f);
     var h=hill+V(-61+104*i,1+i*31-92*(1-drop));
     var d=V((i-1)*.19f,1).Normalized();
     var n=d.Orthogonal();
     float light=a*(.26f+.74f*drop);
     canvas.DrawColoredPolygon([h-n*7,h+n*7,h+d*105],Alpha(dawnSteel,light));
     canvas.DrawLine(h+n*7,h+d*105,Alpha(dawnPearl,light),2,true);
     canvas.DrawLine(h-n*20,h+n*20,Alpha(dawnGold,light),5,true);
     canvas.DrawLine(h,h-d*32,Alpha(dawnSteel,light),6,true);
     DawnGlint(h+d*105,a*Pulse((t-.063f*i-.09f)/.15f),42);
    }
    break;
   }
   case 81:{
    var p=V(30,-363-65*w);
    Relief(city,p,.89f,a);
    for(int i=0;i<6;i++){
     float q=Ease((t-.021f*i)/.39f);
     var c=p+V(-124+i*42+104*q,-12-i*16-71*q);
     float wing=Mathf.Sin((float)clock*9+i+q*5)*12;
     for(int s=-1;s<=1;s+=2)
      canvas.DrawPolyline([c,c+V(s*9,wing-5),c+V(s*24,wing*1.5f)],Alpha(dawnPearl,a),2.5f,true);
    }
    DawnGlint(p+V(94,-77-37*outward),a*flash,78);
    break;
   }
   case 86:{
    var p=V(30,-374-63*w);
    Relief(keep,p,.98f,a);
    for(int j=0;j<4;j++){
     float q=Ease((t-.044f*j)/.25f);
     var origin=p+V(-110+j*87,71-j*13);
     var tip=origin+V(119+31*j,-125+13*j)*q+V(0,-67*Pulse(q));
     if(q>.01f&&q<1){
      var d=V(119+31*j,-125+13*j-210*Mathf.Cos(q*Mathf.Pi)).Normalized();
      canvas.DrawLine(tip,tip-d*55,Alpha(dawnGold,a),2,true);
      canvas.DrawColoredPolygon([tip+d*10,tip+d.Orthogonal()*4,tip-d.Orthogonal()*4],Alpha(dawnPearl,a));
     }
     DawnGlint(origin,a*(.35f+.65f*Pulse(q*2)),36);
    }
    break;
   }
  }
 }
}
