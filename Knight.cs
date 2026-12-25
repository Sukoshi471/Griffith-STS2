namespace WhiteHawk;
public sealed partial class Motion {
 // Atlas-local measurements relative to the bottom center of each trimmed cell.
 public static float KnightScale(int id)=>id switch{
  156=>1.06f,157 or 158=>1.32f,154=>1.08f,159=>.94f,_=>.986f
 };
 public static Vector2 KnightTip(int move)=>move switch{
  0=>V(-189,-190)*KnightScale(148),
  1=>V(-283.5f,-179)*KnightScale(151),
  2=>V(-195.5f,-132)*KnightScale(157),
  _=>V(-175,-315)*KnightScale(160)
 };
 public static Vector2 KnightStep(int move,float u,Vector2 aim){
  float hit=BossContact(4,move);
  // Hold the point of contact for at least one slow frame. Windup and recovery have distinct timings.
  float start=move switch{0=>.20f,1=>.31f,2=>.09f,_=>.34f};
  float leave=move switch{0=>.61f,1=>.67f,2=>.64f,_=>.78f};
  float step=Ease((u-start)/(hit-start))*(1-Ease((u-leave)/(1-leave)));
  var end=move==3?V(-56,0):aim-KnightTip(move);
  float lean=move switch{0=>23,1=>38,2=>-34,_=>-14};
  float rise=move switch{0=>3,1=>11,2=>75,_=>0};
  var arc=V(lean*Pulse(u/start),-rise*Pulse((u-start)/(hit-start)));
  return end*step+arc;
 }
 void DrawKnight(int id,Vector2 foot,float alpha,bool shade){
  var rect=Frames.Regions[id];
  float scale=KnightScale(id);
  var pos=foot-V(rect.Size.X*.5f,rect.Size.Y)*scale;
  if(shade){
   canvas.DrawSetTransform(foot,0,V(1,.13f));
   canvas.DrawCircle(Vector2.Zero,id is >=156 and <=158?154:102,Alpha(Colors.Black,.37f*alpha));
   canvas.DrawSetTransform(Vector2.Zero);
  }
  var tex=Sheet(id/9);
  void Part(Rect2 src)=>canvas.DrawTextureRectRegion(tex,new Rect2(pos+(src.Position-rect.Position)*scale,src.Size*scale),src,Alpha(Colors.White,alpha));
  // The tip in frame 151 reaches into the gap between two folds of frame 150.
  if(id==150){
   Part(new Rect2(39,818,342,196));
   Part(new Rect2(39,1014,263,26));
   Part(new Rect2(39,1040,342,177));
  }else{
   Part(rect);
   if(id==151)Part(new Rect2(302,1014,79,26));
   Noel.Draw(canvas,id,new Rect2(pos,rect.Size*scale),alpha);
  }
 }
 void KnightAction(Vector2 origin){
  var clip=main.Clip;
  int move=main.Id;
  float u=U(main),t=(u-BossContact(4,move))*main.Duration;
  var aim=main.HasAim?main.Aim:V(-380,-155);
  var foot=origin+KnightStep(move,u,aim);
  int frame=clip.At(u);
  var tint=new Color(clip.Ink);
  if(move==2&&frame==157)Draw(frame,foot+V(67,14),380,.19f,false);
  Draw(frame,foot,380);
  if(move==3&&t>=-.19f&&t<0){
   float u0=Ease((t+.19f)/.19f);
   var hand=foot+KnightTip(move);
   var end=hand.Lerp(aim+V(62,-91),u0);
   if(end.DistanceSquaredTo(hand)>1){
    var tail=hand.Lerp(end,u0*.69f);
    canvas.DrawLine(tail,end,Alpha(new Color("180e26"),.81f),9,true);
    canvas.DrawLine(tail,end,Alpha(tint,.83f),3,true);
   }
  }
 }
}
