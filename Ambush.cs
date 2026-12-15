using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public partial class CrimsonEgg {
 public static string Trap(int key,int amount=1)=>key switch{
  1=>"格挡 4",3=>"伤害 6",6=>$"易伤 {amount}",13=>"同伴行动",29=>$"虚弱 {amount}",36=>"格挡 6",
  46=>"全体伤害 4",66=>"伤害 9",71=>$"抽 {amount}",73=>"格挡 8",_=>null};
 List<FalconCard> waiting=new();
 HashSet<FalconCard> registered=new(ReferenceEqualityComparer.Instance);
 HashSet<FalconCard> queued=new(ReferenceEqualityComparer.Instance);
 int turnId,page;
 string lastMill;
 bool milling;
 CanvasLayer layer;
 HBoxContainer row;
 public int Pending=>waiting.Count;
 public bool Register(FalconCard card){
  if(Trap(card.Key)==null||!registered.Add(card))return false;
  waiting.Add(card);return true;
 }
 public bool ObserveMove(FalconCard card,PileType from,PileType to)=>
  from==PileType.Draw&&to==PileType.Discard&&Register(card);
 public override Task AfterCardChangedPiles(CardModel card,PileType oldPileType,AbstractModel clonedBy){
  if(started&&card is FalconCard fc&&card.Owner==Owner&&card.Pile!=null&&
     ObserveMove(fc,oldPileType,card.Pile.Type)){
   if(!milling){Tray();Refresh();}
  }
  return Task.CompletedTask;
 }
 public async Task Mill(int count){
  var state=Owner.PlayerCombatState;
  int before=registered.Count,moved=0;
  var outer=milling;
  milling=true;
  try{
   foreach(var card in state.DrawPile.Cards.Take(count).ToArray()){
    if(!state.DrawPile.Cards.Contains(card))continue;
    await CardPileCmd.Add(card,PileType.Discard);
    if(!state.DiscardPile.Cards.Contains(card))continue;
    moved++;
    if(card is FalconCard fc)Register(fc);
   }
  }finally{milling=outer;}
  if(outer)return;
  lastMill=moved==0?"调兵 · 抽牌堆已空":$"调兵 {moved} 张 · "+(registered.Count==before?"无新增伏击":$"新增伏击 {registered.Count-before}");
  Tray();Refresh();
 }
 void ClearTraps(){
  turnId++;page=0;lastMill=null;registered.Clear();queued.Clear();waiting.Clear();
  if(row!=null&&GodotObject.IsInstanceValid(row))row.Hide();
 }
 void CloseTray(){
  if(layer!=null&&GodotObject.IsInstanceValid(layer))layer.QueueFree();
  layer=null;row=null;
 }
 bool Playing=>started&&Owner.PlayerCombatState?.Phase==PlayerTurnPhase.Play&&Live&&
  RunManager.Instance.ActionQueueSynchronizer.CombatState==ActionSynchronizerCombatState.PlayPhase;
 void Tray(){
  if(Owner.RunState.Players.Count!=1||RunManager.Instance.NetService.Type!=MegaCrit.Sts2.Core.Multiplayer.Game.NetGameType.Singleplayer)return;
  if(!GodotObject.IsInstanceValid(layer)||!GodotObject.IsInstanceValid(row))CloseTray();
  if(waiting.Count==0){row?.Hide();return;}
  if(layer==null){
   var node=Owner.Creature.GetCreatureNode();if(node==null)return;
   layer=new CanvasLayer{Name="AmbushTray",Layer=2};node.AddChild(layer);
   var root=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};layer.AddChild(root);
   root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
   row=new HBoxContainer{Name="AmbushCards"};root.AddChild(row);
   row.AnchorLeft=row.AnchorRight=.025f;row.AnchorTop=row.AnchorBottom=.60f;
  }
  foreach(var child in row.GetChildren()){row.RemoveChild(child);child.QueueFree();}
  row.Show();page=Math.Min(page,(waiting.Count-1)/3);
  var head=new Button{Text="伏击 ×"+waiting.Count+(waiting.Count>3?"  ›":"")+"\n点击右侧发动",TooltipText="本回合免费发动。超过三张时点击这里翻页。"};
  head.Pressed+=()=>{page=(page+1)%((waiting.Count+2)/3);Tray();};row.AddChild(head);
  foreach(var card in waiting.Skip(page*3).Take(3)){
   var b=new Button{Text=card.Label+"\n"+Trap(card.Key,card.Bonus),Disabled=queued.Contains(card),CustomMinimumSize=new(118,62),
    TooltipText="点击免费发动。单体效果指向首个可攻击敌人。回合结束失效。\n"+card.ResolvedText};
   row.AddChild(b);
   b.Pressed+=()=>{
    if(!Playing){head.Text="伏击 ×"+waiting.Count+"\n请在出牌阶段点击";return;}
    if(!waiting.Contains(card)||!queued.Add(card))return;
    b.Disabled=true;
    try{RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(new Trigger(this,card,turnId));}
    catch(Exception ex){queued.Remove(card);b.Disabled=false;GD.PushError(ex.ToString());}
   };
  }
 }
 internal sealed class Trigger(CrimsonEgg egg,FalconCard card,int serial):GameAction {
  public override ulong OwnerId=>egg.Owner.NetId;
  public override GameActionType ActionType=>GameActionType.CombatPlayPhaseOnly;
  public override bool RecordableToReplay=>false;
  public override INetAction ToNetAction()=>throw new NotSupportedException("Solo only");
  protected override async Task ExecuteAction(){
   if(serial!=egg.turnId)return;
   egg.queued.Remove(card);
   if(!egg.Playing||!egg.waiting.Remove(card)){egg.Tray();return;}
   egg.lastMill=null;egg.Tray();egg.Refresh();await egg.Fire(new GameActionPlayerChoiceContext(this),card);
  }
 }
 async Task Fire(PlayerChoiceContext ctx,FalconCard card){
  bool first=firstTrap;firstTrap=false;Grow(10);
  var me=Owner.Creature;
  var enemy=me.CombatState.HittableEnemies.FirstOrDefault();if(enemy==null)return;
  Motion.Hero(me,card.Type==CardType.Attack?0:1,enemy,card.Key);
  switch(card.Key){
   case 1:case 36:case 73:await Armor(card.Key==1?4:card.Key==36?6:8);break;
   case 3:case 66:await CreatureCmd.Damage(ctx,enemy,card.Key==3?6:9,ValueProp.Move,me);break;
   case 46:await CreatureCmd.Damage(ctx,me.CombatState.HittableEnemies.ToArray(),4,ValueProp.Move,me);break;
   case 6:await PowerCmd.Apply<VulnerablePower>(ctx,enemy,card.Bonus,me,card);break;
   case 29:await PowerCmd.Apply<WeakPower>(ctx,enemy,card.Bonus,me,card);break;
   case 71:await CardPileCmd.Draw(ctx,card.Bonus,Owner,false);break;
   case 13:
    for(int i=0;i<12;i++)if(Has(i)&&CanAct(i)){await Rally(ctx,null,i,false);break;}
    break;
  }
  if(!Live)return;
  await TryAct(ctx,null,2);
  if(first&&Buff(86)>0){await PlayerCmd.GainEnergy(1,Owner);await CardPileCmd.Draw(ctx,Buff(86),Owner,false);}
  if(first&&War.Changed(10)&&Space&&Owner.PlayerCombatState.DiscardPile.Cards.Contains(card)){
   await CardPileCmd.Add(card,PileType.Hand);card.EnergyCost.SetThisTurnOrUntilPlayed(0);
  }
  Refresh();
 }
}


// Only our single-player optional action lacks a replay representation.
// Leave all other actions and queue observers intact.
[HarmonyLib.HarmonyPatch(typeof(MegaCrit.Sts2.Core.Multiplayer.Replay.CombatReplayWriter),"RecordGameAction")]
public static class AmbushReplay {
 public static bool Prefix(GameAction __0)=>__0 is not CrimsonEgg.Trigger;
}
