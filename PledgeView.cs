using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using MegaCrit.Sts2.Core.TestSupport;

namespace WhiteHawk;

// A grid recycles NCard views. Scope source tags to this one prompt, including cancellation.
internal sealed class CityBadges : IDisposable {
 readonly SceneTree tree;
 readonly CrimsonEgg egg;
 readonly HashSet<CardModel> options;
 readonly Dictionary<NCard,(CardModel model,Label tag)> attached=new();
 internal static CityBadges Show(Player owner,List<CardModel> choices){
  if(TestMode.IsOn||!LocalContext.IsMe(owner)||!GodotObject.IsInstanceValid(NRun.Instance))return null;
  return new CityBadges(NRun.Instance.GetTree(),choices,owner.Relics.OfType<CrimsonEgg>().FirstOrDefault());
 }
 CityBadges(SceneTree scene,List<CardModel> choices,CrimsonEgg egg){
  this.egg=egg;
  tree=scene;options=new(choices,ReferenceEqualityComparer.Instance);tree.ProcessFrame+=Sync;
 }
 ulong nextCheck;
 void Sync(){
  if(Time.GetTicksMsec()<nextCheck)return;
  nextCheck=Time.GetTicksMsec()+100;
  if(NRun.Instance?.GlobalUi?.Overlays?.Peek() is not NSimpleCardSelectScreen grid)return;
  foreach(var card in grid.FindChildren("*","",true,false).OfType<NCard>()){
   var c=card.Model;
   if(attached.TryGetValue(card,out var old)){
    if(ReferenceEquals(old.model,c))continue;
    Remove(old.tag);attached.Remove(card);
   }
   if(c==null||!options.Contains(c))continue;
   string source=HawkText.T(c.Pile?.Type==PileType.Draw?"抽牌堆":"弃牌堆");
   if(c is FalconCard fc&&egg?.CityAmbush(fc) is string effect)
    source+=" · "+effect;
   var tag=new Label{Name="CitySource",Text=source,HorizontalAlignment=HorizontalAlignment.Center,
    VerticalAlignment=VerticalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore,
    ClipText=true,Size=new(225,30)};
   tag.AddThemeStyleboxOverride("normal",new StyleBoxFlat{BgColor=new Color("111626ef")});
   tag.AddThemeColorOverride("font_color",c.Pile?.Type==PileType.Draw?new Color("bdeaff"):new Color("ffe3a9"));
   tag.AddThemeFontSizeOverride("font_size",source.Length>20?13:17);
   card.AddChild(tag);tag.Position=card.Size*.5f-new Vector2(112.5f,61);
   attached[card]=(c,tag);
  }
 }
 static void Remove(Label tag){if(GodotObject.IsInstanceValid(tag)){tag.Hide();tag.QueueFree();}}
 public void Dispose(){
  if(GodotObject.IsInstanceValid(tree))tree.ProcessFrame-=Sync;
  foreach(var pair in attached.Values)Remove(pair.tag);
  attached.Clear();
 }
}

public partial class CrimsonEgg {
 Control pledgeView;
 TaskCompletionSource<int> pendingAlly;
 void ClosePledge(int answer=-1){
  var waiter=pendingAlly;pendingAlly=null;
  if(GodotObject.IsInstanceValid(pledgeView)){pledgeView.Hide();pledgeView.QueueFree();}
  pledgeView=null;
  waiter?.TrySetResult(answer);
 }
 Task<int> PickAlly(int[] ids){
  ClosePledge();
  var root=NRun.Instance;
  if(!GodotObject.IsInstanceValid(root))return Task.FromResult(-1);
  var screen=new ColorRect{Name="PledgeChoice",Color=new Color("080a1299"),MouseFilter=Control.MouseFilterEnum.Stop,ZIndex=12};
  var waiter=new TaskCompletionSource<int>();
  pendingAlly=waiter;pledgeView=screen;
  var parent=GodotObject.IsInstanceValid(layer)?(Node)layer:root;
  parent.AddChild(screen);
  screen.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
  var box=new Panel{Name="PledgePanel",Size=new(648,238)};
  box.AddThemeStyleboxOverride("panel",Ink("10131bfe","c29b56"));
  screen.AddChild(box);
  void Center(){
   var size=screen.Size;
   box.Scale=Vector2.One*Math.Min(1.2f,Math.Min(size.X/666f,size.Y/268f));
   box.Position=(size-box.Size*box.Scale)/2;
  }
  screen.Resized+=Center;Center();
  var timer=new Timer{WaitTime=.15,Autostart=true};
  timer.Timeout+=()=>{
   if(pledgeView==screen&&(!Live||!ids.Any(Eligible)))ClosePledge();
  };
  screen.AddChild(timer);
  screen.TreeExiting+=()=>{if(pledgeView==screen){pledgeView=null;ClosePledge();}};
  void Row(string text,int y,int font,Color color){
   var line=Line(box,new(20,y),new(608,38),font);
   line.HorizontalAlignment=HorizontalAlignment.Center;
   Fit(line,text,font);line.Modulate=color;
  }
  Row(YouAreMine.Caption,15,25,new Color("f1cb88"));
  Row(HawkText.T("选择1名上阵同伴"),54,21,Colors.White);
  var allies=new HBoxContainer{Position=new(22,103),Size=new(604,64)};
  box.AddChild(allies);
  foreach(int id in ids){
   var b=new Button{Name="Ally"+id,Text=Flight.Names[id],ClipText=true,SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,
    Icon=Bust(id),ExpandIcon=true,TooltipText=AllyBase(id),FocusMode=Control.FocusModeEnum.All};
   Gild(b,20);allies.AddChild(b);
   b.Pressed+=()=>{if(pledgeView==screen&&Eligible(id))ClosePledge(id);};
  }
  Row(PledgePower.Ongoing,181,18,new Color("e5dcc9"));
  allies.GetChild<Button>(0).GrabFocus();
  return waiter.Task;
 }
}
