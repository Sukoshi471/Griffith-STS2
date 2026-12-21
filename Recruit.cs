using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Entities.Gold;
namespace WhiteHawk;
[HarmonyPatch(typeof(NMerchantInventory),nameof(NMerchantInventory.Open))]
public static class Recruit {
 public static void Install(){
  var h=new Harmony("WhiteHawk.Griffith.Recruit");
  h.CreateClassProcessor(typeof(Recruit)).Patch();
  h.CreateClassProcessor(typeof(ShopRecruit)).Patch();
 }
 static void Postfix(NMerchantInventory __instance){
  try{Open(__instance);}catch(Exception ex){GD.PushWarning("[Griffith] recruitment: "+ex.Message);}
 }
 static void Open(NMerchantInventory __instance){
  var ui=__instance;
  var player=ui.Inventory?.Player;
  var egg=player?.Relics.OfType<CrimsonEgg>().FirstOrDefault();
  if(egg==null||player.RunState.Players.Count!=1||MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn)return;
  var room=NMerchantRoom.Instance;
  if(room?.Inventory==ui){
   room.GetNodeOrNull<Button>("FalconRecruit")?.Hide();
   ShopRecruit.RefreshPortrait(room,player,egg);
  }
  if(ui.GetNodeOrNull<Button>("FalconHire") is {} old){
   old.Text=ShopRecruit.Caption(egg);old.Show();return;
  }
  var toggle=ShopRecruit.Entry("FalconHire",egg);
  ui.AddChild(toggle);
  var shade=new ColorRect{Name="RosterShade",Color=new Color("080913bd"),Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};
  ui.AddChild(shade);
  var box=new PanelContainer{Name="FalconRoster",Visible=false};
  box.AddThemeStyleboxOverride("panel",RosterRow.Frame("12131c","b3905a",16));ui.AddChild(box);
  var blocker=ui.GetNodeOrNull<Control>("%InputBlocker");
  bool Covered(){
   var global=MegaCrit.Sts2.Core.Nodes.NRun.Instance?.GlobalUi;
   return !RoomCover.TrayAllowed(global?.MapScreen?.IsOpen==true,global?.CapstoneContainer?.InUse==true);
  }
  bool Blocked()=>!box.IsVisibleInTree()||!ui.IsOpen||Covered()||blocker?.MouseFilter==Control.MouseFilterEnum.Stop;
  var col=new VBoxContainer();col.AddThemeConstantOverride("separation",6);box.AddChild(col);
  var title=RosterRow.Line(26,0,"f5d695");col.AddChild(title);
  var stage=new Camp.RosterStage(box,egg,Identity.Form(player));
  void Layout(){
   var v=ui.Size;if(v.X<=0||v.Y<=0)return;
   shade.Position=new(0,82);shade.Size=new(v.X,Math.Max(0,v.Y-82));
   float k=Math.Clamp(Math.Min((v.X-40)/(box.Size.X+440),(v.Y-120)/Math.Max(460,box.Size.Y)),.1f,1f);
   float seat=Math.Clamp((v.X-40)/k-box.Size.X,440,660);
   var tent=box.GetNode<Node2D>("HawkTent");tent.Scale=Vector2.One*(seat/660);
   tent.Position=new(0,Math.Max(0,(box.Size.Y-470*tent.Scale.Y)/2));
   box.Scale=Vector2.One*k;
   box.Position=new((v.X+(seat-box.Size.X)*k)/2,Math.Max(92,(v.Y-box.Size.Y*k)/2));
  }
  box.Resized+=Layout;ui.Resized+=Layout;box.TreeExiting+=()=>ui.Resized-=Layout;
  var gold=RosterRow.Gold();
  var rows=new Dictionary<int,RosterRow>();
  for(int id=egg.Dark?7:0;id<(egg.Dark?12:7);id++){
   var row=new RosterRow(id,egg.Defiant?VowArt.Tile("vows",id):Camp.PortraitIcon(id),gold);
   rows[id]=row;col.AddChild(row.Hit);
  }
  var detail=RosterRow.Line(19,990,"c3d5ed");
  detail.CustomMinimumSize=new(990,62);detail.AutowrapMode=TextServer.AutowrapMode.WordSmart;detail.MaxLinesVisible=2;
  col.AddChild(detail);
  var bar=new HBoxContainer();bar.AddThemeConstantOverride("separation",12);col.AddChild(bar);
  var hint=RosterRow.Line(22,0,"ffdf98");hint.Name="HireBalance";hint.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;bar.AddChild(hint);
  Button Command(string name,string text){
   var b=new Button{Name=name,Text=text,CustomMinimumSize=new(162,52)};
   b.AddThemeFontSizeOverride("font_size",21);bar.AddChild(b);return b;
  }
  var pay=Command("ConfirmHire",RosterRow.Word(4));pay.Hide();
  var close=Command("ReturnToShop","");
  bool busy=false;
  int pending=-1,focus=rows.Keys.First();
  ulong until=0;
  HireQuote? offer=null;
  HireQuote Quote(int id)=>new(id,egg.Owned,egg.Team,player.Gold,egg.Dark);
  HireQuote shown=default;
  string Help(int i)=>Flight.Hint(i)+(egg.Defiant?"\n"+VowArt.Help(i):"")+
    (i is 0 or 7?HawkText.T("\n退至后备后，常规追击和额外追击均不会发动。"):"");
  void Inspect(int i){
   if(offer.HasValue)i=offer.Value.Id;
   focus=i;stage.Inspect(i);var q=Quote(i);
   detail.Text=Flight.Names[i]+"    "+Flight.Traits[i]+(i>=7?"\n"+(q.Hired&&!q.Active?HawkText.T("后备不累计"):HawkText.T("第三幕 · 每战"))+"  "+Flight.Requirement(i)+" → "+Flight.Forms[i-7]+" · "+Flight.Brief[i-7]:
     egg.Defiant?"\n"+HawkText.T("誓约 · ")+CrimsonEgg.VowNames[i]:"");
   hint.Text=pending>=0?HawkText.T("选择由 ")+Flight.Names[pending]+HawkText.T(" 替换谁"):
    !q.Hired?Flight.Names[i]+"   "+q.Price+HawkText.T(" 金")+"   ·   "+q.Summary:
    egg.Away(i)?HawkText.T("本战离队"):q.Active&&egg.TeamCount==1?RosterRow.Word(5):
    q.Active&&i is 0 or 7?HawkText.T("\n退至后备后，常规追击和额外追击均不会发动。").Trim():
    egg.ReserveNotice??HawkText.T("点击上阵或退至后备 · 满员时新兵进入后备");
   if(pending>=0&&q.Active&&i is 0 or 7)detail.Text+="\n"+HawkText.T("\n退至后备后，常规追击和额外追击均不会发动。").Trim();
   hint.TooltipText=hint.Text;detail.TooltipText=Help(i);
  }
  void Redraw(){
   shown=Quote(focus);toggle.Text=ShopRecruit.Caption(egg);
   title.Text=HawkText.F($"  {(egg.Dark?HawkText.T("新生鹰之团"):HawkText.T("鹰之团"))}   上阵 {egg.TeamCount}/3   金币 {player.Gold}   ");
   pay.Visible=offer.HasValue;pay.Disabled=busy;
   close.Text=HawkText.T(offer.HasValue||pending>=0?"取消":"返回商店");
   foreach(var (i,line) in rows){
    var q=Quote(i);
    string state=i==pending?HawkText.T("取消"):pending>=0&&q.Active?HawkText.T("替换"):egg.Away(i)?HawkText.T("本战离队"):
     q.Active?HawkText.T("上阵中"):q.Hired?HawkText.T("后备"):q.Eligible?q.Destination:string.Format(RosterRow.Word(3),-q.Left);
    bool usable=!busy&&!egg.Away(i)&&(pending>=0?q.Active||i==pending:q.Hired?!q.Active||egg.TeamCount>1:q.Eligible);
    line.Show(q,state,q.Active,usable,i==pending||i==offer?.Id,Help(i));
   }
   Inspect(focus);
  }
  void ResetChoice(){offer=null;pending=-1;}
  void Update(int oldOwned,int oldTeam,int id){
   egg.UpdateTeam();
   if(!GodotObject.IsInstanceValid(box)||!box.IsVisibleInTree())return;
   focus=id;Redraw();stage.Confirm(oldOwned,oldTeam);
   if(!Covered())rows[id].Hit.GrabFocus();
  }
  async Task Buy(HireQuote ticket){
   var q=Quote(ticket.Id);
   if(!q.Payable(ticket,busy,Blocked())){ResetChoice();Redraw();return;}
   busy=true;ResetChoice();Redraw();
   try{
    await PlayerCmd.LoseGold(q.Price,player,GoldLossType.Spent);
    if(!egg.Hire(q.Id))GD.PushError("[Griffith] unexpected concurrent hire");
   }catch(Exception ex){GD.PushError(ex.ToString());}
   finally{busy=false;until=Time.GetTicksMsec()+360;Update(q.Owned,q.Team,q.Id);}
  }
  bool Ready()=>!busy&&Time.GetTicksMsec()>=until&&!Blocked();
  pay.Pressed+=async ()=>{if(Ready()&&offer is {} chosen)await Buy(chosen);};
  void Back(){
   if(busy||Covered())return;
   if(offer.HasValue||pending>=0){ResetChoice();Redraw();rows[focus].Hit.GrabFocus();}
   else{box.Hide();shade.Hide();toggle.GrabFocus();}
  }
  void Key(Control control){
   control.GuiInput+=input=>{
    if(input.IsActionPressed("ui_cancel")||input is InputEventKey {Keycode:Godot.Key.Escape,Pressed:true}){
     control.AcceptEvent();Back();
    }
   };
  }
  close.Pressed+=Back;Key(close);Key(pay);
  foreach(var (id,row) in rows){
   var b=row.Hit;Key(b);
   b.MouseEntered+=()=>Inspect(id);b.FocusEntered+=()=>Inspect(id);
   b.Pressed+=async ()=>{
    if(!Ready())return;
    var q=Quote(id);
    if(shown!=Quote(shown.Id)){ResetChoice();Redraw();return;}
    if(egg.Away(id))return;
    if(offer.HasValue){ResetChoice();Inspect(id);Redraw();return;}
    if(pending>=0){
     if(id!=pending&&!q.Active)return;
     if(id!=pending)egg.Change(pending,id);
     int incoming=pending;ResetChoice();until=Time.GetTicksMsec()+250;
     Update(q.Owned,q.Team,incoming);
    }else if(q.Hired){
     if(!q.Active&&q.Reserve){pending=id;Redraw();return;}
     if(egg.Change(id)){until=Time.GetTicksMsec()+250;Update(q.Owned,q.Team,id);}
    }else if(q.Eligible){
     if(!q.Reserve){await Buy(q);return;}
     offer=q;Redraw();pay.GrabFocus();
    }
   };
  }
  bool obscured=false;
  var refresh=new Godot.Timer{WaitTime=.12,Autostart=true};box.AddChild(refresh);
  refresh.Timeout+=()=>{
   if(!box.Visible)return;
   bool covered=Covered();
   if(obscured&&!covered&&ui.IsOpen)rows[focus].Hit.GrabFocus();
   obscured=covered;
   if(!busy&&(shown!=Quote(shown.Id)||covered&&(offer.HasValue||pending>=0))){
    ResetChoice();Redraw();
   }
  };
  toggle.Pressed+=()=>{
   if(!ui.IsOpen||busy||Covered())return;
   if(box.Visible){Back();return;}
   ResetChoice();focus=rows.Keys.FirstOrDefault(i=>!egg.Owns(i),rows.Keys.First());
   Redraw();shade.Show();shade.MoveToFront();box.Show();box.MoveToFront();Layout();
   rows[focus].Hit.GrabFocus();stage.Inspect(focus,true);
  };
  ui.InventoryClosed+=()=>{ResetChoice();box.Hide();shade.Hide();toggle.Hide();};
 }
}
