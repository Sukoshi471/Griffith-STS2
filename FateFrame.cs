using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Events;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.TestSupport;
using System.Runtime.CompilerServices;
namespace WhiteHawk;

// EventArt uses the native portrait for the cropped, dark background. Only
// its FullPlate child has the complete composition. Keep the light in its UVs.
public static partial class FateInk {
 sealed class PlateState {
  internal TextureRect Plate;
  internal Texture2D Last;
  internal PageLayer Active;
 }
 static readonly ConditionalWeakTable<NEventLayout,PlateState> pages=new();
 static readonly string pass=System.Environment.GetEnvironmentVariable("WHITEHAWK_VFX_PASS")??"final";
 static readonly bool trace=System.Environment.GetEnvironmentVariable("WHITEHAWK_VFX_TRACE")=="1";
 static Shader film;
 static void Log(int page,string note){
  if(trace)GD.Print($"[Griffith] eclipse page={page} pass={pass} {note}");
 }

 // This path also runs for INITIAL, which does not call BlackSun.Portrait.
 internal static void OnPortrait(NEventLayout layout,TextureRect panel,Texture2D art){
  if(TestMode.IsOn||art==null||panel==null)return;
  try{
   var state=pages.GetValue(layout,_=>new PlateState());
   if(state.Plate==panel&&state.Last==art)return;
   state.Active?.Close();
   bool first=state.Plate==null;
   state.Plate=panel;state.Last=art;
   if(art.ResourcePath==WhiteHawk.Art.Path("eclipse0")||(first&&string.IsNullOrEmpty(art.ResourcePath)))
    Mount(state,layout,0,art,null);
  }catch(Exception ex){GD.PushWarning("[Griffith] eclipse portrait: "+ex.Message);}
 }

 // Gameplay supplies the two actual EventOptions here, after the portrait
 // and options have changed. This layer never creates or invokes an option.
 internal static void Show(NEventRoom room,int page,Texture2D art,EventOption[] choices){
  if(TestMode.IsOn||art==null||page is <1 or >5)return;
  try{
   var layout=room.Layout;
   if(!GodotObject.IsInstanceValid(layout)||!pages.TryGetValue(layout,out var state))return;
   Mount(state,layout,page,art,choices);
  }catch(Exception ex){GD.PushWarning("[Griffith] eclipse overlay: "+ex.Message);}
 }

 static void Mount(PlateState state,NEventLayout layout,int page,Texture2D art,EventOption[] choices){
  if(!GodotObject.IsInstanceValid(state.Plate)||state.Plate.Texture!=art)return;
  state.Active?.Close();
  var layer=new PageLayer(state,layout,page,art,choices);
  state.Active=layer;
  try{state.Plate.AddChild(layer.Frame);}
  catch{layer.Close();throw;}
 }

 // Kept for tools which map a screenshot back to source coordinates.
 public static Rect2 FitPortrait(Vector2 size,Vector2 art,TextureRect.StretchModeEnum mode){
  if(art.X<=0||art.Y<=0||size.X<=0||size.Y<=0)return default;
  var k=size/art;
  var fit=art*Math.Min(k.X,k.Y);
  var cover=art*Math.Max(k.X,k.Y);
  return mode switch{
   TextureRect.StretchModeEnum.Keep=>new(Vector2.Zero,art),
   TextureRect.StretchModeEnum.KeepCentered=>new((size-art)/2,art),
   TextureRect.StretchModeEnum.KeepAspect=>new(Vector2.Zero,fit),
   TextureRect.StretchModeEnum.KeepAspectCentered=>new((size-fit)/2,fit),
   TextureRect.StretchModeEnum.KeepAspectCovered=>new((size-cover)/2,cover),
   _=>new(Vector2.Zero,size)
  };
 }
 public static float Fork(float value,int choice,float dt)=>Mathf.MoveToward(value,Math.Clamp(choice,-1,1),Math.Max(0,dt)*6);
 public static float Ramp(float x){x=Math.Clamp(x,0,1);return x*x*(3-2*x);}
 public static float Duration(int page)=>page switch{0=>1.64f,1 or 2=>1.5f,3=>.94f,4 or 5=>2.4f,_=>0};
 public static float Exposure(int page,float sec)=>page switch{
  0 or 1 or 2=>Ramp(sec/.14f)*(1-Ramp((sec-(Duration(page)-.45f))/.45f)),
  3=>Ramp(sec/.22f),
  4=>BirthOpacity(sec),
  5=>DawnOpacity(sec),
  _=>0
 };

 sealed partial class PageLayer {
  internal readonly Node Frame=new(){Name="HawkSunFrame"};
  readonly Texture2D Art;
  readonly NEventLayout layout;
  readonly TextureRect plate;
  readonly PlateState state;
  readonly EventOption[] choices;
  readonly int page;
  SceneTree tree;
  ShaderMaterial material;
  NEventOptionButton yes,no;
  bool closed,waitingForRoom;
  float age,bias;
  int goal;
  public PageLayer(PlateState owner,NEventLayout host,int index,Texture2D texture,EventOption[] options){
   state=owner;plate=owner.Plate;layout=host;page=index;Art=texture;choices=options;
   Frame.Ready+=Start;Frame.TreeExiting+=Stop;
  }
  void Start(){
   try{
    if(closed||plate.Texture!=Art){Close();return;}
    if(pass!="bare"&&plate.Material==null){
     film??=new Shader{Code=FilmSource};
     material=new ShaderMaterial{Shader=film};
     material.SetShaderParameter("panel_id",page);
     var sun=SunCenter(page);
     material.SetShaderParameter("sun_cue",new Vector3(sun.X/960,sun.Y/540,PreludeBeat(page)));
     UpdateLight();
     plate.Material=material;
    }
    tree=Frame.GetTree();tree.ProcessFrame+=Step;
    Sound(Frame,page);
    if(trace)Log(page,$"mounted {plate.Name} texture={Art.GetSize()} light={material!=null}");
   }catch(Exception e){Fail(e);}
  }
  void Stop(){
   if(closed)return;
   closed=true;
   ReleaseMark(ref redMark);ReleaseMark(ref blueMark);
   if(GodotObject.IsInstanceValid(tree))tree.ProcessFrame-=Step;
   tree=null;
   if(state.Active==this)state.Active=null;
   if(GodotObject.IsInstanceValid(material)){
    if(GodotObject.IsInstanceValid(plate)&&plate.Material==material)plate.Material=null;
    material.Dispose();material=null;
   }
   if(trace)Log(page,$"released at {age:F3}");
  }
  internal void Close(){
   Stop();
   if(!GodotObject.IsInstanceValid(Frame)||Frame.IsQueuedForDeletion())return;
   if(page!=0)Sound(Frame,0);
   Frame.QueueFree();
  }
  void Fail(Exception e){GD.PushWarning("[Griffith] eclipse layer: "+e.Message);Close();}
  int Focus(){
   if(choices?.Length!=2)return 0;
   BindChoices();
   var view=Frame.GetViewport();
   var nav=NControllerManager.Instance;
   // The focus owner often remains the last hovered button after a mouse exit.
   var control=GodotObject.IsInstanceValid(nav)&&nav.IsUsingDirectionalNavigation?
     view.GuiGetFocusOwner():view.GuiGetHoveredControl();
   bool Over(NEventOptionButton b)=>GodotObject.IsInstanceValid(b)&&b.IsVisibleInTree()&&b.IsEnabled&&control!=null&&(b==control||b.IsAncestorOf(control));
   return Over(yes)?1:Over(no)?-1:0;
  }
  void UpdateLight(){
   if(material==null)return;
   var t=page==3?age:Math.Min(age,Duration(page));
   material.SetShaderParameter("exposure_data",new Vector4(t,Exposure(page,t),bias,pass=="shade"?0:1));
  }
  void Step(){
   if(closed)return;
   try{
    if(plate.Texture!=Art||!layout.IsInsideTree()){Close();return;}
    if(!Frame.CanProcess()||!plate.IsVisibleInTree())return;
    // SetPortrait also runs while the native transition is still black.
    // Start the tear highlight when the player can actually see the stone.
    if(page==0){
     // EnterRoomDebug can start a fade-in without the preceding fade-out
     // that sets InTransition. The run manager also tracks the room handoff.
     if(RunManager.Instance?.IsChangingRooms==true||NGame.Instance?.Transition?.InTransition==true){
      if(!waitingForRoom)Log(page,"waiting for room fade");
      waitingForRoom=true;
      if(age>0){age=0;UpdateLight();}
      return;
     }
     if(waitingForRoom){waitingForRoom=false;Log(page,"room revealed");}
    }
    float dt=(float)Frame.GetProcessDeltaTime();
    float before=age;age+=dt;
    if(page==3){
     int now=Focus();
     if(now!=goal&&trace)Log(page,$"focus={now} at {age:F3}");
     goal=now;
     if(before>=Duration(page)&&bias==goal&&(goal==0||(int)(before*30)==(int)(age*30)))return;
     float prior=bias;
     bias=Fork(bias,goal,dt);
     if(prior!=bias){
      if(GodotObject.IsInstanceValid(redMark))redMark.QueueRedraw();
      if(GodotObject.IsInstanceValid(blueMark))blueMark.QueueRedraw();
     }
    }else if(age>=Duration(page)+.05f){Close();return;}
    UpdateLight();
   }catch(Exception e){Fail(e);}
  }
 }
}
