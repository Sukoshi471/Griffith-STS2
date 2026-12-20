using MegaCrit.Sts2.Core.Nodes.Events;
namespace WhiteHawk;
public static partial class FateInk {
 static Texture2D memoryPlate;
 internal static Texture2D ChoiceArt(){
  if(GodotObject.IsInstanceValid(memoryPlate))return memoryPlate;
  try{
   using var source=typeof(FateInk).Assembly.GetManifestResourceStream("eclipse-choice.png");
   using var bytes=new System.IO.MemoryStream();
   source.CopyTo(bytes);
   using var image=new Godot.Image();
   if(image.LoadPngFromBuffer(bytes.ToArray())==Error.Ok)
    return memoryPlate=ImageTexture.CreateFromImage(image);
  }catch(Exception ex){GD.PushWarning("[Griffith] Eclipse choice art: "+ex.Message);}
  return Art.Tex("eclipse3");
 }

 // Match the options, not their positions or localized titles. Some layouts
 // rebuild their buttons from new EventOption instances during the transition.
 public static int ChoiceSide(string key,string sacrifice,string refuse)=>
  string.IsNullOrEmpty(key)||sacrifice==refuse?0:key==sacrifice?1:key==refuse?-1:0;
 sealed partial class PageLayer {
  Control redMark,blueMark;
  static void ReleaseMark(ref Control mark){
   if(GodotObject.IsInstanceValid(mark)&&!mark.IsQueuedForDeletion()){mark.Hide();mark.QueueFree();}
   mark=null;
  }
  void BindMark(NEventOptionButton button,int side,ref NEventOptionButton linked,ref Control mark){
   if(button==linked&&GodotObject.IsInstanceValid(mark))return;
   ReleaseMark(ref mark);
   linked=button;
   var rim=new Control{Name="HawkChoiceRim",MouseFilter=Control.MouseFilterEnum.Ignore,FocusMode=Control.FocusModeEnum.None};
   mark=rim;
   rim.Draw+=()=>{
    var size=rim.Size;
    if(closed||size.X<40||size.Y<18)return;
    float p=Ramp(Math.Max(0,side*bias));
    Color ink=side>0?new Color("ff5340"):new Color("70dfff");
    Color core=side>0?new Color("ffcf8b"):new Color("f4ffff");
    float x=8,h=size.Y*.5f;
    rim.DrawLine(new(x,h*.43f),new(x,1.57f*h),new Color(ink,.68f+.32f*p),3+2*p,true);
    if(p<=.001f)return;
    var r=new Rect2(4,3,size.X-8,size.Y-6);
    rim.DrawRect(r,new Color(ink,.085f*p));
    rim.DrawRect(r,new Color(ink,.94f*p),false,2.5f,true);
    foreach(float y in new[]{3f,size.Y-3}){
     rim.DrawLine(new(5,y),new(5+(size.X-10)*p*.38f,y),new Color(core,p),2,true);
     rim.DrawLine(new(size.X-5,y),new(size.X-5-(size.X-10)*p*.38f,y),new Color(core,p),2,true);
    }
    rim.DrawColoredPolygon([new(x,h-8),new(x+5,h),new(x,h+8),new(x-5,h)],new Color(core,p));
   };
   button.AddChild(rim);
   rim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
  }
  void BindChoices(){
   if(GodotObject.IsInstanceValid(yes)&&yes.IsVisibleInTree()&&GodotObject.IsInstanceValid(no)&&no.IsVisibleInTree())return;
   foreach(var b in layout.OptionButtons){
    if(!GodotObject.IsInstanceValid(b)||b.IsQueuedForDeletion()||b.Option==null)continue;
    int side=b.Option==choices[0]?1:b.Option==choices[1]?-1:ChoiceSide(b.Option.TextKey,choices[0].TextKey,choices[1].TextKey);
    if(side>0)BindMark(b,1,ref yes,ref redMark);
    if(side<0)BindMark(b,-1,ref no,ref blueMark);
   }
  }
 }
}
