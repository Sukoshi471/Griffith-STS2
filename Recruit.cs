using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Entities.Gold;
namespace WhiteHawk;
[HarmonyPatch(typeof(NMerchantInventory),nameof(NMerchantInventory.Open))]
public static class Recruit {
 public static void Install()=>new Harmony("WhiteHawk.Griffith.Recruit").CreateClassProcessor(typeof(Recruit)).Patch();
 static void Postfix(NMerchantInventory __instance){
  var ui=__instance;
  var player=ui.Inventory?.Player;
  var egg=player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  if(egg==null||player.RunState.Players.Count!=1||Test()||ui.HasNode("FalconHire"))return;
  var toggle=new Button{Name="FalconHire",Text="鹰之团 · 招募",Position=new(28,138),CustomMinimumSize=new(190,54)};
  ui.AddChild(toggle);
  var box=new PanelContainer{Name="FalconRoster",Visible=false,Position=new(225,145)};
  ui.AddChild(box);
  var col=new VBoxContainer();box.AddChild(col);
  var title=new Label();col.AddChild(title);
  var buttons=new List<(int id,Button button)>();
  bool busy=false;
  bool permitted(int id)=>!busy&&Flight.CanHire(egg.Dark,egg.Team,id,player.Gold);
  void redraw(){
   title.Text=$"  {(egg.Dark?"新生鹰之团":"鹰之团")}   {egg.TeamCount}/3   金币 {player.Gold}   本局固定入队  ";
   foreach(var (i,b) in buttons){
    b.Disabled=!permitted(i);
    b.Text=Flight.Names[i]+"  ·  "+Flight.Traits[i]+"   "+(egg.Has(i)?"已加入":Flight.Cost(i)+" 金");
   }
  }
  for(int j=egg.Dark?8:1;j<(egg.Dark?12:7);j++){
   int id=j;
   var b=new Button{CustomMinimumSize=new(590,85),Icon=Art.Tex("ally"+id),ExpandIcon=true,Alignment=HorizontalAlignment.Left};
   buttons.Add((id,b));col.AddChild(b);
   b.Pressed+=async ()=>{
    if(!permitted(id))return;
    busy=true;redraw();
    try{
     await PlayerCmd.LoseGold(Flight.Cost(id),player,GoldLossType.Spent);
     if(egg.Dark)egg.Apostles|=1<<id;else egg.Recruits|=1<<id;
     egg.UpdateTeam();
    }catch(Exception ex){GD.PushError(ex.ToString());}
    finally{busy=false;if(GodotObject.IsInstanceValid(box))redraw();}
   };
  }
  var close=new Button{Text="返回商店"};col.AddChild(close);
  close.Pressed+=()=>box.Hide();
  toggle.Pressed+=()=>{redraw();box.Visible=!box.Visible;box.MoveToFront();};
 }
 static bool Test()=>MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn;
}
