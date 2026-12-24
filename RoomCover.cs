using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
namespace WhiteHawk;

// Keep all action clocks and hit tests native. Only the room's local drawing
// priority changes when a native screen covers it. Do not turn off processing.
public static class RoomCover {
 public static bool TrayAllowed(bool map,bool capstone)=>!map&&!capstone;
 public static int RoomDepth(bool map,bool capstone,bool inventory)=>
  !inventory&&TrayAllowed(map,capstone)?1:0;
 internal static int Depth(){
  var run=NRun.Instance;
  if(!GodotObject.IsInstanceValid(run))return 1;
  var ui=run.GlobalUi;
  if(!GodotObject.IsInstanceValid(ui))return 1;
  var merchant=run.MerchantRoom;
  return RoomDepth(ui.MapScreen?.IsOpen==true,ui.CapstoneContainer?.InUse==true,
   GodotObject.IsInstanceValid(merchant)&&merchant.Inventory?.IsOpen==true);
 }
 internal static bool ShowOrders(bool map,bool capstone,bool choosingCards)=>
  !choosingCards&&TrayAllowed(map,capstone);
 internal static void BindTray(CanvasLayer tray){
  var tree=tray.GetTree();
  void Sync(){
   var ui=NRun.Instance?.GlobalUi;
   var stack=ui?.Overlays;
   bool grid=GodotObject.IsInstanceValid(stack)&&stack.Peek() is NSimpleCardSelectScreen;
   bool visible=ShowOrders(ui?.MapScreen?.IsOpen==true,ui?.CapstoneContainer?.InUse==true,grid);
   if(tray.Visible!=visible)tray.Visible=visible;
  }
  tree.ProcessFrame+=Sync;
  tray.TreeExiting+=()=>tree.ProcessFrame-=Sync;
  Sync();
 }
}
public sealed partial class Motion {
 void RespectScreens(){
  int z=PetDepth(RoomCover.Depth(),NativePetsPresent(),InFrontOfEnemies);
  if(canvas.ZIndex!=z)canvas.ZIndex=z;
  if(form==5&&GodotObject.IsInstanceValid(loom)&&loom.ZIndex!=z)loom.ZIndex=z;
 }
}
