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
  if(egg==null||player.RunState.Players.Count!=1||MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn||ui.HasNode("FalconHire"))return;
  var toggle=new Button{Name="FalconHire",Text=HawkText.T("鹰之团 · 编队"),Position=new(28,138),CustomMinimumSize=new(190,54)};
  ui.AddChild(toggle);
  var box=new PanelContainer{Name="FalconRoster",Visible=false,Position=new(225,145)};
  ui.AddChild(box);
  var col=new VBoxContainer();box.AddChild(col);
  var title=new Label();col.AddChild(title);
  var buttons=new List<(int id,Button button)>();
  bool busy=false;int pending=-1;
  void redraw(){
   title.Text=HawkText.F($"  {(egg.Dark?HawkText.T("新生鹰之团"):HawkText.T("鹰之团"))}   上阵 {egg.TeamCount}/3   金币 {player.Gold}   ")+
    (pending>=0?HawkText.T("选择由 ")+Flight.Names[pending]+HawkText.T(" 替换谁"):egg.ReserveNotice??HawkText.T("点击上阵或退至后备 · 满员时新兵进入后备"));
   foreach(var (i,b) in buttons){
    bool active=egg.Has(i),owned=egg.Owns(i);
    b.Disabled=busy||(pending>=0?!active&&i!=pending:owned?active&&egg.TeamCount==1:!Flight.CanHire(egg.Dark,egg.Owned,i,player.Gold));
    string state=i==pending?HawkText.T("取消"):pending>=0&&active?HawkText.T("替换"):active?HawkText.T("上阵中"):owned?HawkText.T("后备"):Flight.Cost(i)+HawkText.T(" 金");
    b.Text=$"【{state}】 {Flight.Names[i]}   {Flight.Traits[i]}";
    if(i>=7)b.Text+="\n    "+(owned&&!active?HawkText.T("后备不累计"):HawkText.T("第三幕 · 每战"))+"　"+Flight.Requirement(i)+" → "+Flight.Forms[i-7];
    if(egg.Defiant)b.Text+=HawkText.T("\n誓约 · ")+CrimsonEgg.VowNames[i];
    b.Modulate=active?new Color("ffdf9f"):Colors.White;
   }
  }
  for(int j=egg.Dark?7:0;j<(egg.Dark?12:7);j++){
   int id=j;
   var b=new Button{CustomMinimumSize=new(840,70),ClipText=true,Icon=egg.Defiant?VowArt.Tile("vows",id):Art.Tex("ally"+id),ExpandIcon=true,Alignment=HorizontalAlignment.Left};
   b.AddThemeConstantOverride("icon_max_width",60);b.AddThemeFontSizeOverride("font_size",17);
   b.TooltipText=Flight.Hint(id)+(egg.Defiant?"\n"+VowArt.Help(id):"")+(id is 0 or 7?HawkText.T("\n退至后备后，常规追击和额外追击均不会发动。"):"");
   buttons.Add((id,b));col.AddChild(b);
   b.Pressed+=async ()=>{
    if(busy)return;
    if(pending>=0){if(id!=pending)egg.Change(pending,id);pending=-1;}
    else if(egg.Owns(id)){
     if(!egg.Has(id)&&egg.TeamCount==3)pending=id;else egg.Change(id);
    }else{
     if(!Flight.CanHire(egg.Dark,egg.Owned,id,player.Gold))return;
     busy=true;redraw();
     try{await PlayerCmd.LoseGold(Flight.Cost(id),player,GoldLossType.Spent);egg.Hire(id);}
     catch(Exception ex){GD.PushError(ex.ToString());}
     finally{busy=false;}
    }
    egg.UpdateTeam();if(GodotObject.IsInstanceValid(box))redraw();
   };
  }
  var close=new Button{Text=HawkText.T("返回商店")};col.AddChild(close);
  close.Pressed+=()=>box.Hide();
  toggle.Pressed+=()=>{pending=-1;redraw();box.Visible=!box.Visible;box.MoveToFront();};
 }
}
