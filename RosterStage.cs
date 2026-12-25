namespace WhiteHawk;
public static partial class Camp {
 // Resolve from the final formation. A hire at capacity goes directly to
 // reserve, and a swap acknowledges the incoming member only.
 public static int RosterChange(int owned,int team,int newOwned,int newTeam){
  int added=newOwned&~owned,entered=newTeam&~team,left=team&~newTeam;
  int bits=added!=0?added:entered!=0?entered:left;
  if((bits&4095)==0)return -1;
  return (added!=0?0:entered!=0?1:2)*12+System.Numerics.BitOperations.TrailingZeroCount((uint)bits);
 }
 public static Vector2 RosterSlide(int cue,float age){
  float t=Math.Clamp(age/.32f,0,1);
  float u=(1-t)*(1-t)*(1-t);
  return new((cue==2?25:-30)*u, (cue==2?-14:16)*u-8*MathF.Sin(MathF.PI*t));
 }
 internal sealed class RosterStage {
  readonly PanelContainer box;
  readonly CrimsonEgg egg;
  readonly Node2D art=new();
  readonly int leaderId;
  readonly Texture2D[] badges=new Texture2D[12];
  readonly Label name=new(){MouseFilter=Control.MouseFilterEnum.Ignore,HorizontalAlignment=HorizontalAlignment.Center,
    Position=new(10,16),Size=new(294,44),ClipText=true};
  int focus=-1,cue=-1;
  float age=2,time;
  public RosterStage(PanelContainer panel,CrimsonEgg relic,int look){
   box=panel;egg=relic;leaderId=RestLook(egg.Defiant,look);
   var clip=new Control{MouseFilter=Control.MouseFilterEnum.Ignore,ClipContents=true,Position=new(-654,18),Size=new(640,438)};
   // Use a Node2D in between so PanelContainer never stretches the preview across the buttons.
   var origin=new Node2D{Name="HawkTent"};
   box.AddChild(origin);origin.AddChild(clip);clip.AddChild(art);
   art.Position=new(320,360);
   art.AddChild(name);
   name.AddThemeColorOverride("font_color",new Color("ffe0a5"));
   name.AddThemeFontSizeOverride("font_size",20);
   art.Draw+=Paint;
   var timer=new Godot.Timer{WaitTime=1.0/30,Autostart=true};
   ulong last=Godot.Time.GetTicksMsec();
   timer.Timeout+=()=>{
    ulong now=Godot.Time.GetTicksMsec();
    float dt=Math.Min(.1f,(now-last)*.001f);last=now;
    if(!box.IsVisibleInTree())return;
    time+=dt;age+=dt;art.QueueRedraw();
   };
   origin.AddChild(timer);
  }
  public void Inspect(int id,bool force=false){
   if(!force&&(id==focus||age<.4f&&cue>=0))return;
   focus=id;age=0;cue=-1;name.Text=Flight.Names[id];art.QueueRedraw();
  }
  public void Confirm(int owned,int team){
   int tag=RosterChange(owned,team,egg.Owned,egg.Team);
   if(tag<0)return;
   Inspect(tag%12,true);cue=tag/12;
   RosterSound(box,focus,cue);
  }
  void Paint(){
   if(focus<0||!box.IsVisibleInTree())return;
   var gold=new Color("eac07d");
   var rim=egg.Has(focus)?gold:egg.Owns(focus)?new Color("98ceef"):new Color("ac8976");
   var frame=new Rect2(-319,-359,638,436);
   art.DrawRect(frame,new Color("150f16fa"));
   if(Sheet(4) is {} sky)art.DrawTextureRect(sky,new Rect2(-320,-360,640,360),false);
   art.DrawRect(frame,rim,false,2);
   void Sit(int id,int side,float height){
    var tex=Seated(id);
    if(tex==null)return;
    float t=CampPhase(id,side+1,time);
    var foot=new Vector2(side*(id==7?146:144),-19)+(side>0?RosterSlide(cue,age)*.45f:Vector2.Zero);
    float k=height/296;
    art.DrawSetTransform(foot,0,new Vector2(k,k*.14f));
    for(int j=0;j<6;j++)art.DrawCircle(new(0,-58),158-13*j,new Color(0,0,0,.14f));
    art.DrawSetTransform(foot,0,new Vector2(-side*k,k));
    float lit=Glow(id,t);
    float width=296f*tex.GetWidth()/tex.GetHeight();
    art.DrawTextureRect(tex,new Rect2(SeatOffset(id)-width/2,-296,width,296),false,new Color(.93f+.12f*lit,.86f+.14f*lit,.85f+.09f*lit));
    Noel.Draw(art,Noel.Rest+id,new Rect2(SeatOffset(id)-width/2,-296,width,296));
    SeatAct(art,id,t);
    art.DrawSetTransform(Vector2.Zero);
   }
   Sit(leaderId,-1,218);Sit(focus,1,focus is 3 or 7 or 8?242:focus==5?177:217);
   for(int j=0;j<10;j++){
    float u=NightPhase(time*.58f+j*.23f);
    NightSpark(art,new(10*MathF.Sin(7*u+j)+u*12,-86-87*u),nightGold,NightPulse(u),4);
   }
   int lane=0;
   for(int i=0;i<12&&lane<3;i++){
    if(!egg.Has(i))continue;
    var p=new Vector2(-267+74*lane++,38);
    var icon=badges[i]??=PortraitIcon(i);
    if(icon!=null)art.DrawTextureRect(icon,new Rect2(p-new Vector2(28,28),new Vector2(56,56)),false);
    if(i==focus)art.DrawArc(p,31,0,Mathf.Tau,32,gold,2,true);
   }
   if(cue<0||age>=.78f)return;
   float k=age/.78f;
   for(int i=0;i<18;i++){
    var dir=Vector2.Right.Rotated(i*Mathf.Tau/18);
    float d=cue==2?113-49*k:69+42*k;
    var at=new Vector2(focus==7?146:144,-125)+dir*d;
    art.DrawLine(at,at+dir*(5+9*k),new Color(rim,1-k),2,true);
   }
  }
 }
}
