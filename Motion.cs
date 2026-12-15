using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.TestSupport;
namespace WhiteHawk;

// All animation clocks run on Godot's process signal, independently of the command queue.
public sealed partial class Motion {
 static readonly ConditionalWeakTable<Sprite2D,Motion> actors=new();
 static readonly Texture2D[] cache=new Texture2D[Frames.Sheets.Length];
 static bool logged;
 static void Warn(Exception ex){if(!logged){logged=true;GD.PushWarning("[Griffith] animation fallback "+ex);}}
 static Texture2D Sheet(int index)=>cache[index]??=Art.Tex("anim_"+Frames.Sheets[index]);
 readonly Sprite2D body;
 readonly Node2D canvas;
 SceneTree tree;
 int form;
 bool broken;
 double clock;
 double warpStart=-10;
 Vector2 warpEnd;
 public static void Warp(Creature actor,Creature to)=>Try(actor,m=>{
  if(m.form>=3)return;
  m.Play(m.main,Clips.Heroes[3*m.form+1],1,to);
  m.warpStart=m.clock;
  m.warpEnd=m.main.HasAim?m.main.Aim:V(290,-152);
  m.PlayWave("Rift_Plate_3",0,-9);
 });
 void DrawWarp(){
  float u=(float)((clock-warpStart)/.68);
  if(u<0||u>=1)return;
  var from=V(0,-152);
  var ink=new Color("c88aff");
  float a=1-Ease((u-.45f)/.55f);
  for(int j=0;j<2;j++){
   var pos=j==0?from:warpEnd;
   float open=Ease((u-j*.17f)/.25f);
   if(open<=0)continue;
   canvas.DrawSetTransform(pos,-.22f,V(.42f,1));
   canvas.DrawCircle(Vector2.Zero,86*open,Alpha(new Color("190c29"),a*.78f));
   canvas.DrawArc(Vector2.Zero,88*open,u*7,u*7+Mathf.Tau,48,Alpha(ink,a),6,true);
   canvas.DrawArc(Vector2.Zero,81*open,-u*9,-u*9+4,36,Alpha(Colors.White,a),3,true);
   canvas.DrawSetTransform(Vector2.Zero);
  }
  for(int j=0;j<8;j++){
   float t=(u-.12f-j*.016f)/.33f;
   if(t<0||t>1)continue;
   canvas.DrawCircle(from.Lerp(warpEnd,t)-V(0,52*Pulse(t)),9-j,Alpha(j==0?Colors.White:ink,a));
  }
 }
 double hurt=-10,dead=-10;
 bool blocked;
 sealed class Track {
  public Clip Clip;public Duel Style;public readonly List<Vector2> Targets=new();
  public int Id,Hits,Next;public string Tag;public bool Metal;
  public double Start;
  public float Duration;
  public Vector2 Aim;
  public bool HasAim;
 }
 readonly Track main=new(),chase=new(),left=new(),right=new();
 Motion(Sprite2D b,int id){
  body=b;form=id;
  canvas=new Node2D{Name="HawkMotion",ZIndex=1};
  canvas.TreeEntered+=Start;
  canvas.TreeExiting+=Stop;
  canvas.Draw+=Paint;
  b.AddChild(canvas);
 }
 public static void Mount(Sprite2D b,int id){
  if(TestMode.IsOn)return;
  try{actors.Add(b,new Motion(b,id));}catch(Exception ex){Warn(ex);}
 }
 public static void Form(Sprite2D b,int id){
  if(actors.TryGetValue(b,out var m)){m.form=id;m.wounded=null;m.ending=false;m.canvas.Position=new(0,b.Texture.GetHeight()*.5f);m.canvas.Scale=Vector2.One/b.Scale.X;m.main.Clip=null;m.dead=-10;}
 }
 void Start(){
  try{
   tree=canvas.GetTree();
   tree.ProcessFrame+=Step;
   // The parent retains the original bounds, hit testing and the game's transforms.
   canvas.Position=new(0,body.Texture.GetHeight()*.5f);
   canvas.Scale=Vector2.One/body.Scale.X;
   if(form<3){Prepare("Rapier");Prepare("Falcon");Prepare("Rift");Warm(0,1,10,11);}
   else if(form==3)Warm(7);
   else if(form==4)Warm(16,17);
   else Warm(8,9);
   if(form>=3)PrepareBoss(form);
   body.SelfModulate=Colors.Transparent;
   canvas.QueueRedraw();
  }catch(Exception ex){Fail(ex);}
 }
 static void Warm(params int[] ids){foreach(int i in ids)if(Sheet(i)==null)throw new Exception(Frames.Sheets[i]);}
 public static void Team(Creature owner,int mask){
  Try(owner,m=>{
   if((mask&1)!=0){Warm(2,12);_ = LionRig.Meshes.Length;Prepare("Greatsword");Prepare("Berserker");}
   if((mask&128)!=0)Warm(7);
   for(int i=7;i<=11;i++)if((mask&(1<<i))!=0)PrepareAlly(i);
   if((mask&1792)!=0)Warm(14);if((mask&2048)!=0)Warm(15);
   if((mask&14)!=0)Warm(3);
   if((mask&112)!=0)Warm(4);
   if((mask&896)!=0)Warm(5);
   if((mask&3200)!=0)Warm(6);
  });
 }
 void Stop(){if(GodotObject.IsInstanceValid(tree))tree.ProcessFrame-=Step;tree=null;}
 void Fail(Exception ex){broken=true;Stop();body.SelfModulate=Colors.White;canvas.Visible=false;Warn(ex);}
 static void Try(Creature actor,Action<Motion> action){
  if(TestMode.IsOn||actor==null)return;
  try{
   if(actor.GetCreatureNode()?.Visuals?.Body is Sprite2D b&&actors.TryGetValue(b,out var m)&&!m.broken&&m.tree!=null){
    try{action(m);}catch(Exception ex){m.Fail(ex);}
   }
  }catch(Exception ex){Warn(ex);}
 }
 public static void Hero(Creature actor,int kind,Creature to,int key=-1,int hits=1)=>Try(actor,m=>{
  if(m.form<3)m.Play(m.main,Clips.Heroes[3*m.form+kind],kind,to,hits,Duel.Find(key));
  if(key==32&&m.form<3&&actor.CombatState!=null){
   foreach(var enemy in actor.CombatState.HittableEnemies){
    if(enemy.GetCreatureNode() is NCreature target&&target.IsInsideTree()){
     var at=m.canvas.ToLocal(target.VfxSpawnPosition);
     if(at.IsFinite()&&at.Length()<2600)m.main.Targets.Add(at);
    }
   }
  }
 });
 public static void Enemy(Creature actor,int id,Creature to,int expected)=>Try(actor,m=>{
  if(m.form<3)return;
  m.Play(m.main,Clips.Bosses[m.form-3][id],id,to);
  m.main.Metal=expected>0&&to!=null&&to.Block>=expected;
 });
 readonly double[] quietUntil=new double[12];
 // Each simultaneous transformation owns its own clock, including teams without Zodd.
 readonly Track[] reveals=[new(),new(),new(),new(),new()];
 bool revealing;
 void Reveal(int id){
  var t=reveals[id-7];
  Play(t,Clips.Ascended[id-7],id,null);
  t.Duration=.86f;t.Tag=null;
  revealing=true;
  PlayWave(ApostleTag(id,true,true),0,-12);
  quietUntil[id]=clock+.20;
  foreach(var other in new[]{left,right,chase})if(other.Id==id)other.Clip=null;
 }
 void DrawReveals(){
  if(!revealing)return;
  int count=0;
  foreach(var t in reveals)if(t.Clip!=null)count++;
  int index=0;
  foreach(var t in reveals)if(t.Clip!=null){
   float u=U(t),a= Math.Min(1,Pulse(u)*3.2f);
   var p=V((index++-(count-1)*.5f)*202+44,-44-44*Pulse(u));
   float h=t.Clip.Height*(count>1?.80f:1.06f);
   var pos=p-V(0,h*.5f);
   var color=new Color(t.Clip.Ink);
   canvas.DrawCircle(pos,111,Alpha(new Color("120c1f"),.62f*a));
   canvas.DrawArc(pos,114,-Mathf.Pi*.5f,Mathf.Tau*Math.Min(1,u*3)-Mathf.Pi*.5f,48,Alpha(color,a),3,true);
   Draw(t.Clip.At(u),p,h,a,false);
  }
 }
 public static void Ally(Creature owner,int id,Creature to=null,int hits=1,bool beast=false,bool changing=false)=>Try(owner,m=>{
  if(id is >=7 and <=11)PrepareAlly(id);
  if(changing&&id is >=7 and <=11){m.Reveal(id);return;}
  if(id is >=8 and <=11&&m.reveals[id-7].Clip!=null)return;
  var channel=id is 0 or 7 or 12?m.chase:m.left.Clip==null||m.left.Id==id?m.left:m.right.Clip==null||m.right.Id==id?m.right:m.left.Start<m.right.Start?m.left:m.right;
  m.Play(channel,beast?Clips.Ascended[id-7]:Clips.Allies[id],id,to,hits);
  if(id is >=7 and <=11)channel.Tag=changing||m.clock<m.quietUntil[id]?null:ApostleTag(id,beast,false);
 });
 public static void Hurt(Creature actor,DamageResult r)=>Try(actor,m=>{
  m.blocked=r.WasFullyBlocked;m.hurt=m.clock;
  if(r.WasTargetKilled&&actor.IsDead)m.dead=m.clock;
 });
 void Play(Track tr,Clip clip,int id,Creature to,int hits=1,Duel style=null){
  if(dead>=0)return;
  bool repeat=tr.Clip!=null&&tr.Id==id&&style==null&&id!=12;tr.Style=style;
  tr.Clip=clip;tr.Id=id;tr.Hits=Math.Clamp(hits,1,5);
  tr.Duration=(style?.Seconds??(tr==chase&&id==12?LionRig.Duration:clip.Seconds))+(tr.Hits-1)*.115f;
  tr.Start=clock-(repeat?.14:0)*tr.Duration;
  tr.Targets.Clear();tr.HasAim=false;tr.Metal=to!=null&&to.Block>0;tr.Next=0;
  tr.Tag=tr==chase?id==7?"Zodd":id==12?"Berserker":"Greatsword":
   tr==main&&form<3&&id==0?form==0?"Rapier":form==1?"Rift":"Falcon":null;
  if(to!=null&&to.GetCreatureNode() is NCreature node&&node.IsInsideTree()){
   tr.Aim=canvas.ToLocal(node.VfxSpawnPosition);
   tr.HasAim=tr.Aim.IsFinite()&&tr.Aim.Length()<2600;
  }
  canvas.QueueRedraw();
 }
 float U(Track t)=>(float)((clock-t.Start)/t.Duration);
 void Expire(Track t){if(t.Clip!=null&&U(t)>=1)t.Clip=null;}
 double next;
 void Step(){
  try{
   if(!canvas.CanProcess())return;
   clock+=canvas.GetProcessDeltaTime();
   if(clock<next)return;
   Sound(main);Sound(chase);Sound(left);Sound(right);Expire(main);Expire(chase);Expire(left);Expire(right);
   if(revealing){revealing=false;foreach(var t in reveals){Expire(t);revealing|=t.Clip!=null;}}
   bool moving=clock-arrival<1.3||clock-slapStart<.85||clock-warpStart<.72||revealing||main.Clip!=null||chase.Clip!=null||left.Clip!=null||right.Clip!=null||clock-hurt<.4||dead>=0;
   next=clock+(moving?0:.09);
   canvas.QueueRedraw();
  }catch(Exception ex){Fail(ex);}
 }
 static float Pulse(float x)=>MathF.Sin(MathF.PI*Math.Clamp(x,0,1));
 static Vector2 V(float x,float y)=>new(x,y);
 static Color Alpha(Color c,float a)=>new(c,Math.Clamp(a,0,1));
 void Draw(int idx,Vector2 foot,float height,float alpha=1,bool shade=true){
  if(idx>=144){DrawKnight(idx,foot,alpha,shade);return;}
  var rect=Frames.Regions[idx];
  float ratio=height/rect.Size.Y;
  if(idx is >=18 and <=26 or >=108 and <=116)ratio=height/370;
  else if(idx is >=99 and <=107)ratio=height/385;
  else if(idx is 1 or 13)ratio=height/355;
  else if(idx is >=63 and <=68)ratio=height/365;
  else if(idx is >=117 and <=119)ratio=height/310;
  else if(idx is >=123 and <=125)ratio=height/380;
  else if(idx is >=45 and <=50)ratio=height/352;
  var size=rect.Size*ratio;
  if(shade){
   canvas.DrawSetTransform(foot,0,V(1,.15f));
   canvas.DrawCircle(Vector2.Zero,Math.Min(105,size.X*.4f),Alpha(Colors.Black,.39f*alpha));
   canvas.DrawSetTransform(Vector2.Zero);
  }
  canvas.DrawTextureRectRegion(Sheet(idx/9),new Rect2(foot-V(size.X*.5f,size.Y),size),rect,Alpha(Colors.White,alpha));
 }
 void Paint(){
  try{
   if(broken)return;
   float time=(float)clock;
   float recoil=Pulse((float)(clock-hurt)/.21f);
   float fall=dead<0?0:Math.Clamp((float)(clock-dead)/.43f,0,1);
   var origin=V((form<3?-1:1)*recoil*(blocked?5:20),0);
   int idle=Clips.Idle[form][(int)(time*2.5f)%4];
   if(left.Clip!=null)Support(left,-122,-18);
   if(right.Clip!=null)Support(right,116,-32);
   if(wounded!=null)DrawWounded(origin,fall);
   else if(form==5)Council(origin,1-fall);
   else if(ending)LastPose(origin,(float)(clock-dead));else if(dead>=0&&form<3)Draw(99+form*3+Math.Min(2,(int)(fall*3)),origin,310);
   else if(main.Clip!=null&&dead<0)ActionPose(origin);
   else if(recoil>.24f&&form==4)Draw(blocked?154:155,origin,380);
   else if(recoil>.24f&&form<3)Draw(blocked?Clips.Heroes[form*3+1].Keys[1]:99+form*3,origin,310);
   else Draw(idle,origin,form<3?310:380,1-fall);
   if(dead<0){DrawReveals();DrawWarp();}
   if(chase.Clip!=null)Follow();
   DrawSlap();
   if(recoil>0)Burst(origin+V(0,-145),blocked?new Color("82dcff"):new Color("ffb994"),(float)(clock-hurt)/.21f,blocked?Clips.Ward:Clips.Strike);
  }catch(Exception ex){Fail(ex);}
 }
 void ActionPose(Vector2 p){
  if(form==4){KnightAction(p);return;}
  if(main.Style!=null){SwordPose(p,main.Style);return;}var c=main.Clip;float u=U(main);float k=Pulse(u);
  float dir=form<3?1:-1;
  float distance=main.HasAim?Math.Clamp(Math.Abs(main.Aim.X)-137,0,1900):100;
  bool dash=form<3?main.Id==0&&form!=1:c.Fx is Clips.Cut or Clips.Thrust;
  float shift=dash?distance*(1-MathF.Pow(1-Math.Clamp((u-.13f)/.33f,0,1),3))*Math.Clamp((1-u)/.25f,0,1):k*16;
  var foot=p+V(dir*shift,0);
  int idx=c.At(u);
  if(dash&&u>.24f&&u<.74f)Draw(idx,foot-V(dir*46,0),c.Height,.16f,false);
  Draw(idx,foot,c.Height);
  if(form>=3){
   float t=(u-BossContact(form,main.Id))/(1-BossContact(form,main.Id));
   var point=main.HasAim?main.Aim:foot+V(-90,-140);
   if(t>=0){
    Burst(point,new Color(c.Ink),t,c.Fx);
    if(t<.55f)Burst(point,main.Metal?new Color("99ddff"):new Color("ffd49b"),t/.55f,Clips.Strike);
   }
   return;
  }
  if(u<.25f)return;
  var center=foot+V(dir*65,-140);
  if(main.HasAim&&c.Fx is Clips.Cut or Clips.Thrust or Clips.Void)center=main.Aim;
  if(main.Id==0&&main.Hits>1){
   for(int i=0;i<main.Hits;i++){
    float age=(u-Contact(main,i,false))*main.Duration;
    if(age>=0&&age<.14f)Burst(center+V(0,i%2==0?-9:9),new Color(c.Ink),age/.14f,c.Fx);
   }
  }else Burst(center,new Color(c.Ink),(u-.25f)/.75f,c.Fx);
 }
 void Council(Vector2 p,float alpha){
  for(int i=3;i>=0;i--){
   bool acts=main.Clip!=null&&main.Id==i;
   float u=acts?U(main):0;
   int frame=acts?main.Clip.At(u):Clips.Idle[5][i];
   var foot=p+(i switch{0=>V(-115,-213+10*MathF.Sin((float)clock*3)),1=>V(-100,0),2=>V(102,0),_=>V(10,-16)});
   Draw(frame,foot-V(acts?62*Pulse(u):0,0),Clips.Bosses[2][i].Height,alpha*(main.Clip!=null&&!acts?.67f:1),i!=0);
  }
  Arrival(p);
  if(main.Clip!=null){
   CouncilStrike(p+V(-70,-190),main.HasAim?main.Aim:p+V(-180,-175),U(main),main.Id);
   float impact=BossContact(form,main.Id);
   float t=(U(main)-impact)/(1-impact);
   if(t>=0){
    var point=main.HasAim?main.Aim:p+V(-180,-175);
    Burst(point,new Color(main.Clip.Ink),t,main.Clip.Fx);
    if(t<.55f)Burst(point,main.Metal?new Color("99ddff"):new Color("ffd49b"),t/.55f,Clips.Strike);
   }
  }
 }
 void Support(Track tr,float x,float y){
  var c=tr.Clip;float u=U(tr);
  if(c==Clips.Allies[3]){
   // Plant before contact and hold the same foot line through recovery.
   float step=Math.Min(1,u*3);
   var guard=V(x+8-38*(1-step)*(1-step),y);
   float opacity=Math.Clamp(Math.Min(u*9,(1-u)*6),0,1);
   Draw(c.At(u),guard,c.Height,opacity);
   if(u>1f/3)Burst(guard+V(80,-c.Height*.66f),new Color(c.Ink),(3*u-1)*.5f,c.Fx);
   return;
  }
  var p=V(x-38*(1-Pulse(u)),y);
  float a=Math.Min(1,Pulse(u)*2.4f);
  Draw(c.At(u),p,c.Height,a);
  if(u>.32f)Burst(p+V(78,-c.Height*.52f),new Color(c.Ink),(u-.32f)/.68f,c.Fx);
 }
 void Follow(){if(chase.Id==12){Lion();return;}
  var c=chase.Clip;float u=U(chase);
  float reach=chase.HasAim?Math.Clamp(chase.Aim.X-120,50,1900):220;
  float x=Mathf.Lerp(55,reach,1-MathF.Pow(1-Math.Min(1,u/.34f),3));
  var foot=V(x,12);
  float a=Math.Min(1,Math.Min(u*14,(1-u)*9));
  bool transformed=c==Clips.Ascended[0];
  int frame=transformed?c.At(u):Clips.Chase(chase.Id,chase.Hits,u);
  if(transformed){canvas.DrawSetTransform(V(2*x,0),0,V(-1,1));}
  Draw(frame,foot-V(32,0),c.Height,a*.19f,false);
  Draw(frame,foot,c.Height,a);if(transformed)canvas.DrawSetTransform(Vector2.Zero);
  for(int i=0;i<chase.Hits;i++){
   float t=(u-.17f)*chase.Hits/.72f-i;
   if(t>=.24f&&t<=1.34f)Burst(chase.HasAim?chase.Aim:foot+V(130,-132),new Color(c.Ink),(t-.24f)/1.1f,Clips.Cut,i%2==0?1:-1);
  }
 }
 void Burst(Vector2 p,Color ink,float t,int kind,int sign=1){
  float a=Pulse(t);if(a<=0)return;
  var lit=Alpha(ink,.85f*a);
  if(kind is Clips.Void or Clips.Roar or Clips.Ward){
   float radius=kind==Clips.Void?110*(1-t)+15:55+t*95;
   if(kind==Clips.Void)canvas.DrawCircle(p,radius,Alpha(new Color("170d27"),.76f*a));
   for(int k=0;k<3;k++){
    float start=t*4+k*Mathf.Tau/3;
    canvas.DrawArc(p,radius,start,start+1.82f,20,lit,4,true);
    canvas.DrawArc(p,radius+8,start,start+1.55f,18,lit,1,true);
   }
  }else if(kind is Clips.Cut or Clips.Thrust){
   var d=kind==Clips.Cut?V(.8f,.6f*sign):V(1,-.13f);
   var f=p+d*(-160+320*t);
   canvas.DrawLine(f-d*190,f,lit,8*a,true);
   canvas.DrawLine(f-d*165,f,Alpha(Colors.White,a),3*a,true);
  }
  for(int j=0;j<11;j++){
   var d=Vector2.Right.Rotated(j*2.4f);
   float r=(48+j*7)*t;
   canvas.DrawLine(p+d*r,p+d*(r+21*a),lit,2,true);
  }
 }
}




