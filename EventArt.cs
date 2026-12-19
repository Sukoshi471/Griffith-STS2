using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Events;
namespace WhiteHawk;

// Keep the vanilla event controls and focus order. The original picture becomes a dim backdrop.
[HarmonyPatch(typeof(NEventLayout),nameof(NEventLayout.SetPortrait))]
public static class EventArt {
 static void Postfix(NEventLayout __instance,EventModel ____event,TextureRect ____portrait,VBoxContainer ____optionsContainer,Texture2D portrait){
  if(____event is not (BlackSun or SnowHill or SwordHill or HillDawn)||____portrait==null||portrait==null)return;
  try{
   var bg=____portrait;
   bg.ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize;
   bg.ClipContents=false;
   bg.StretchMode=TextureRect.StretchModeEnum.KeepAspectCovered;
   bg.SelfModulate=new Color(.24f,.21f,.23f);
   var panel=bg.GetNodeOrNull<TextureRect>("FullPlate");
   if(panel==null){
    panel=new TextureRect{Name="FullPlate",MouseFilter=Control.MouseFilterEnum.Ignore,
     ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered};
    bg.AddChild(panel);
    var plate=panel;
    void Fit(){
     if(!GodotObject.IsInstanceValid(plate)||!plate.IsInsideTree()||plate.Texture==null)return;
     var inv=bg.GetGlobalTransformWithCanvas();
     if(Math.Abs(inv.Determinant())<.00001f)return;
     var size=bg.GetViewportRect().Size;
     if(size.X<=0||size.Y<=0)return;
     var boundary=size.X*.46f;
     foreach(var control in new Control[]{____optionsContainer,__instance.GetNodeOrNull<Control>("%EventDescription")}){
      if(control==null||!control.IsVisibleInTree()||control.Size.X<1)continue;
      var edge=control.GetGlobalTransformWithCanvas().Origin.X;
      if(edge>size.X*.28f)boundary=Math.Min(boundary,edge-18);
     }
     var rect=FitLeft(size,plate.Texture.GetSize(),boundary);
     var local=inv.AffineInverse();
     plate.Position=local*rect.Position;
     plate.Size=(local*rect.End-plate.Position).Abs();
     plate.QueueRedraw();
    }
    plate.Draw+=()=>{
     var s=plate.Size;
     plate.DrawRect(new Rect2(-5,-5,s.X+10,s.Y+10),new Color("170f10"),false,8);
     plate.DrawRect(new Rect2(-4,-4,s.X+8,s.Y+8),new Color("ac8450"),false,2);
    };
    bg.Resized+=Fit;
    __instance.Resized+=Fit;
    if(____optionsContainer!=null)____optionsContainer.ItemRectChanged+=Fit;
    var vp=bg.GetViewport();
    if(vp!=null){
     vp.SizeChanged+=Fit;
     plate.TreeExiting+=()=>{if(GodotObject.IsInstanceValid(vp))vp.SizeChanged-=Fit;};
    }
    plate.SetMeta("FitPlate",Callable.From(Fit));
    plate.Texture=portrait;
    Callable.From(Fit).CallDeferred();
   }else {panel.Texture=portrait;panel.GetMeta("FitPlate").AsCallable().CallDeferred();}
   if(____event is BlackSun)FateInk.OnPortrait(__instance,panel,portrait);
  }catch(Exception ex){____portrait.SelfModulate=Colors.White;GD.PushWarning(ex.ToString());}
 }
 public static Rect2 FitLeft(Vector2 viewport,Vector2 picture,float boundary){
  var r=Plate(viewport,picture);
  float room=Math.Max(1,boundary-r.Position.X-8);
  if(r.Size.X<=room)return r;
  var size=r.Size*(room/r.Size.X);
  return new Rect2(r.Position+new Vector2(0,(r.Size.Y-size.Y)/2),size);
 }
 public static Rect2 Plate(Vector2 viewport,Vector2 picture){
  var size=picture*Math.Min(.425f*viewport.X/picture.X,.61f*viewport.Y/picture.Y);
  return new Rect2(viewport*new Vector2(.241f,.483f)-size*.5f,size);
 }
}

