namespace WhiteHawk;

public sealed partial class Motion {
 // Drawn only over the actual repeated ambush. The paired, gold-edged
 // fletchings are present on the first frame even with coincident triggers.
 public static float TrapEchoOpacity(float age){
  if(!(age>=0&&age<.45f))return 0;
  return (.8f+.2f*Ease(age/.044f))*(1-Ease((age-.262f)/.188f));
 }
 public static int TrapEchoKind(int key)=>key switch{
  1 or 36 or 73=>1,3 or 66=>2,46=>3,6 or 29=>4,71=>5,13=>6,_=>0
 };
 public static Vector2 TrapEchoPoint(int key,Vector2 point,int lane,float age){
  float t=Math.Clamp(age/.45f,0,1);
  float open=Ease(age/.105f),slide=Ease(t);
  var p=TrapCenter(key,point,lane);
  return p+(key switch{
   1 or 36 or 73=>V(38+14*open,-30-8*slide),
   3=>V(16+66*open,-54-8*slide),
   66=>V(52+14*slide,-52-19*open),
   46=>V(0,-52-28*open),
   6=>V(61,-34-22*slide),
   29=>V(61,2+44*slide),
   // Follow the real card back rather than spawning a phantom second draw.
   71=>V(35-23*Pulse(t),63-128*Ease(age/.32f)),
   13=>V(18*open,-3-46*open),
   _=>Vector2.Zero
  });
 }
 void TrapEchoInk(int key,Vector2 point,int lane,float age){
  float a=TrapEchoOpacity(age);
  int kind=TrapEchoKind(key);
  if(a<.004f||kind==0||!point.IsFinite())return;
  var echo=TrapEchoPoint(key,point,lane,age);
  float kick=Pulse(age/.188f);
  float spread=Ease(age/.22f);
  var border=Alpha(trapNavy,a);
  var gold=Alpha(trapGold,a);
  var paper=Alpha(trapPaper,a);
  var blue=Alpha(trapBlue,a);
  for(int j=0;j<2;j++){
   var top=echo+V(j*9-1,-7-2*kick);
   var bottom=top+V(-7,14+4*kick);
   canvas.DrawLine(bottom,top,border,7,true);
   canvas.DrawLine(bottom,top,j==0?gold:paper,3.3f,true);
  }
  // Keep the extra stroke local. In particular the stone volley can run
  // once per living target and needs neither a second burst nor a ring.
  switch(kind){
   case 1:{
    var knee=echo+V(5+4*kick,25);
    var toe=echo+V(-29,68+8*spread);
    canvas.DrawLine(echo+V(7,13),knee,border,5,true);
    canvas.DrawLine(knee,toe,border,5,true);
    canvas.DrawLine(echo+V(7,13),knee,blue,2,true);
    canvas.DrawLine(knee,toe,key==36?gold:blue,2,true);
    break;
   }
   case 2:{
    if(key==3){
     var tip=echo+V(18+10*kick,10);
     var tail=echo+V(-42-32*spread,23);
     canvas.DrawLine(tail,tip,border,4.5f,true);
     canvas.DrawLine(tail,tip,gold,2,true);
     canvas.DrawLine(tip-V(14,4),tip,paper,2,true);
    }else{
     var hub=echo+V(-35,46);
     canvas.DrawArc(hub,49,-.81f,.07f+.9f*spread,16,border,5,true);
     canvas.DrawArc(hub,49,-.81f,.07f+.9f*spread,16,blue,2,true);
    }
    break;
   }
   case 3:{
    for(int s=-1;s<=1;s+=2){
     var p=echo+V(s*13,4);
     var q=p+V(s*(16+22*spread),9+15*spread);
     canvas.DrawLine(p,q,border,5,true);
     canvas.DrawLine(p,q,Alpha(trapRust,a),2.5f,true);
    }
    break;
   }
   case 4:{
    if(key==6){
     var seam=echo+V(-5,21);
     canvas.DrawLine(seam-V(2,9),seam+V(8,2),Alpha(trapRust,a),3,true);
     canvas.DrawLine(seam+V(8,2),seam+V(-3,21+7*spread),Alpha(trapRust,a),3,true);
    }else{
     var tip=echo+V(0,23+8*spread);
     for(int s=-1;s<=1;s+=2)
      canvas.DrawLine(tip+V(s*11,-11),tip,Alpha(trapViolet,a),3,true);
    }
    break;
   }
   case 5:{
    var corner=echo+V(-3,29+6*spread);
    canvas.DrawLine(echo+V(-4,13),corner,blue,2,true);
    canvas.DrawLine(corner,corner-V(15,2),blue,2,true);
    break;
   }
   case 6:{
    var hook=echo+V(-16,0);
    var tail=hook+V(-21-26*spread,-9*kick);
    canvas.DrawLine(hook,tail,gold,2.4f,true);
    canvas.DrawLine(hook+V(0,6),tail+V(10,7),Alpha(trapRust,a),3,true);
    break;
   }
  }
 }
}
