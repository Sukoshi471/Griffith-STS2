using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Events;
using MegaCrit.Sts2.Core.TestSupport;
using System.Runtime.CompilerServices;
namespace WhiteHawk;

// Only the live BlackSun event mounts this layer. The native portrait,
// focus order, choice callbacks and save state stay with the room.
public static partial class FateInk {
 static readonly ConditionalWeakTable<NEventLayout,PageLayer> pages=new();
 internal static void Show(NEventRoom room,int page,Texture2D art,EventOption[] choices){
  if(TestMode.IsOn||art==null)return;
  try{
   var layout=room.Layout;
   if(!GodotObject.IsInstanceValid(layout)||!layout.IsInsideTree())return;
   if(pages.TryGetValue(layout,out var old))old.Close();
   var current=new PageLayer(layout,page,art,choices);
   pages.Add(layout,current);
   layout.AddVfxAnchoredToPortrait(current.frame);
  }catch(Exception ex){GD.PushWarning("[Griffith] event overlay: "+ex.Message);}
 }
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
 sealed class PageLayer {
  internal readonly Control frame=new(){Name="HawkSunFrame",MouseFilter=Control.MouseFilterEnum.Ignore,ClipContents=true};
  readonly Node2D ink=new();
  readonly NEventLayout layout;
  readonly Texture2D art;
  readonly EventOption[] choices;
  readonly int page;
  TextureRect portrait;
  SceneTree tree;
  NEventOptionButton yes,no;
  bool closed;
  float age,bias,last=-1;
  public PageLayer(NEventLayout host,int index,Texture2D texture,EventOption[] options){
   layout=host;page=index;art=texture;choices=options;
   frame.AddChild(ink);
   frame.Ready+=Start;frame.TreeExiting+=Stop;ink.Draw+=Paint;
  }
  void Start(){
   if(closed){Close();return;}
   try{
    portrait=frame.GetParent() as TextureRect;
    if(portrait==null||portrait.Texture!=art){Close();return;}
    tree=frame.GetTree();tree.ProcessFrame+=Step;
    Align();Sound(frame,page);
   }catch(Exception e){Fail(e);}
  }
  void Stop(){
   if(GodotObject.IsInstanceValid(tree))tree.ProcessFrame-=Step;
   tree=null;closed=true;
   if(pages.TryGetValue(layout,out var entry)&&entry==this)pages.Remove(layout);
  }
  internal void Close(){
   Stop();
   if(!GodotObject.IsInstanceValid(frame)||frame.IsQueuedForDeletion())return;
   frame.Hide();Sound(frame,0);frame.QueueFree();
  }
  void Fail(Exception e){GD.PushWarning("[Griffith] eclipse layer: "+e.Message);Close();}
  Vector2 lastSize;
  TextureRect.StretchModeEnum lastMode;
  void Align(){
   if(lastSize==portrait.Size&&lastMode==portrait.StretchMode&&lastSize.X>0)return;
   lastSize=portrait.Size;lastMode=portrait.StretchMode;
   var rect=FitPortrait(portrait.Size,art.GetSize(),portrait.StretchMode);
   if(rect.Size.X<=0||rect.Size.Y<=0){frame.Hide();return;}
   var clip=rect.Intersection(new Rect2(Vector2.Zero,portrait.Size));
   frame.Position=clip.Position;frame.Size=clip.Size;
   ink.Position=rect.Position-clip.Position;ink.Scale=rect.Size/new Vector2(960,540);
   frame.Show();
  }
  int Focus(){
   if(choices?.Length!=2)return 0;
   if(!GodotObject.IsInstanceValid(yes)||!GodotObject.IsInstanceValid(no)){
    foreach(var button in layout.OptionButtons){
     if(button.Option==choices[0])yes=button;
     if(button.Option==choices[1])no=button;
    }
   }
   var view=frame.GetViewport();
   bool Over(NEventOptionButton b,Control c)=>GodotObject.IsInstanceValid(b)&&b.IsVisibleInTree()&&b.IsEnabled&&c!=null&&(b==c||b.IsAncestorOf(c));
   var mouse=view.GuiGetHoveredControl();
   if(Over(yes,mouse))return 1;
   if(Over(no,mouse))return -1;
   var focus=view.GuiGetFocusOwner();
   return Over(yes,focus)?1:Over(no,focus)?-1:0;
  }
  void Step(){
   if(closed)return;
   try{
    if(portrait.Texture!=art||!layout.IsInsideTree()){Close();return;}
    if(!frame.CanProcess())return;
    float dt=(float)frame.GetProcessDeltaTime();
    age+=dt;
    if(page!=3&&age>=(page>=4?2.45f:1.55f)){Close();return;}
    if(age-last<1f/60f)return;
    if(page==3)bias=Fork(bias,Focus(),last<0?dt:age-last);
    last=age;Align();ink.QueueRedraw();
   }catch(Exception e){Fail(e);}
  }
  void Paint(){
   if(closed)return;
   try{
    if(page==4)Birth(ink,age);
    else if(page==5)Dawn(ink,age);
    else Prelude(ink,page,age,bias);
   }catch(Exception e){Fail(e);}
  }
 }
}
