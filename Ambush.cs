using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public partial class CrimsonEgg {
 public static int TrapBase(int key)=>key switch{1 or 46=>4,3 or 36=>6,66=>9,73=>8,_=>0};
 public static string Trap(int key,int amount=0){
  if(amount==0)amount=Math.Max(1,TrapBase(key));
  return key switch{
   1 or 36 or 73=>HawkText.F($"格挡 {amount}"),3 or 66=>HawkText.F($"伤害 {amount}"),6=>HawkText.F($"易伤 {amount}"),
   13=>HawkText.F($"同伴 ×{amount}"),29=>HawkText.F($"虚弱 {amount}"),46=>HawkText.F($"全体伤害 {amount}"),71=>HawkText.F($"抽 {amount}"),_=>null};
 }
 public IEnumerable<int> RallyTargets(int limit){
  for(int i=0;i<12&&limit>0;i++){
   if(!Has(i)||!CanAct(i))continue;
   limit--;yield return i;
  }
 }
 List<FalconCard> waiting=new();
 HashSet<FalconCard> registered=new(ReferenceEqualityComparer.Instance);
 HashSet<FalconCard> queued=new(ReferenceEqualityComparer.Instance);
 int turnId,page;
 string lastMill;
 bool milling,draining,autoQueued;
 [MegaCrit.Sts2.Core.Saves.Runs.SavedProperty] public int ManualAmbush{get;set;}
 bool Automatic=>ManualAmbush==0;
 bool LocalSolo=>Owner.RunState.Players.Count==1&&RunManager.Instance.NetService.Type==MegaCrit.Sts2.Core.Multiplayer.Game.NetGameType.Singleplayer;
 Button modeButton;

 Queue<string> recentTraps=new();
 int firedCount;
 void RecordTrap(FalconCard card){
  firedCount++;
  if(recentTraps.Count>=5)recentTraps.Dequeue();
  recentTraps.Enqueue(card.Label+(card.IsUpgraded?"+":"")+" · "+Trap(card.Key,card.TrapAmount));
 }
 void ClearButtons(){
  if(!GodotObject.IsInstanceValid(row))return;
  foreach(var child in row.GetChildren()){row.RemoveChild(child);child.QueueFree();}
  row.Hide();
 }
 // Resolve inside the current command after hand/companion effects. Draws can register
 // more traps, so consume the live list without recursively entering the dispatcher.
 async Task DrainTraps(PlayerChoiceContext ctx){
  if(draining||!CanDrain(turnId)||!LocalSolo)return;
  int serial=turnId;
  draining=true;
  try{
   while(CanDrain(serial)&&Live){
    var card=waiting[0];waiting.RemoveAt(0);lastMill=null;
    await Fire(ctx,card);
    if(PendingDiscard)await ResolveDiscard(ctx);
   }
  }finally{
   draining=false;
   if(serial==turnId&&Live){Tray();Refresh();}
  }
 }
 CanvasLayer layer;
 HBoxContainer row;
 public int Pending=>waiting.Count;
 internal string CityAmbush(FalconCard card){
  if(Trap(card.Key,card.TrapAmount) is not string effect)return null;
  return registered.Contains(card)?HawkText.T("伏击已登记"):HawkText.T("伏击")+" "+effect;
 }
 public bool Register(FalconCard card){
  if(Trap(card.Key)==null||!registered.Add(card))return false;
  waiting.Add(card);return true;
 }
 internal void RegisterCity(IEnumerable<FalconCard> arrivals){
  bool added=false;
  foreach(var card in arrivals)added|=Register(card);
  // The normal automatic drain happens after the skill resets the attack streak.
  if(added&&!Automatic){Tray();Refresh();}
 }
 public bool ObserveMove(CardModel card,PileType from,PileType to){
  RecordSupplyMove(from,to);
  return from==PileType.Draw&&to==PileType.Discard&&card is FalconCard fc&&Register(fc);
 }
 public override Task AfterCardChangedPiles(CardModel card,PileType oldPileType,AbstractModel clonedBy){
  if(started&&card.Owner==Owner){
   if(card is DistantKeep)RefreshKeepView(oldPileType,card.Pile?.Type);
   nativeSly.Remove(card);
   if(oldPileType==PileType.Hand&&card.Pile?.Type==PileType.Discard&&card.IsSlyThisTurn)nativeSly.Add(card);
  }
  if(started&&bargain!=null&&ReferenceEquals(card,bargain)&&card.Pile?.Type==PileType.Hand){
   bargain=null;card.EnergyCost.SetThisTurnOrUntilPlayed(0);
  }
  if(started&&card.Owner==Owner&&card.Pile!=null&&
     oldPileType==PileType.Draw&&card.Pile.Type==PileType.Discard){
   ReportMill(card,oldPileType,card.Pile.Type);
   if(!milling){QueueAutomatic();Tray();Refresh();}
  }
  return Task.CompletedTask;
 }
 public async Task Mill(int count,PlayerChoiceContext ctx,bool scout=false){
  var state=Owner.PlayerCombatState;
  int before=registered.Count,moved=0,discarded=0;
  var outer=milling;
  milling=true;
  try{
   foreach(var card in state.DrawPile.Cards.Take(count).ToArray()){
    if(!state.DrawPile.Cards.Contains(card))continue;
    if(card is MidlandRat){await CardCmd.Exhaust(ctx,card);moved++;continue;}
    int receipt=supplySerial;
    await CardPileCmd.Add(card,PileType.Discard);
    if(!state.DiscardPile.Cards.Contains(card))continue;
    moved++;
    discarded++;
    if(scout)Motion.ScoutMoved(Owner.Creature,discarded);
    // Usually AfterCardChangedPiles already reported this movement. Preserve
    // registration on the fallback path without issuing another visual.
    if(receipt==supplySerial)ReportMill(card,PileType.Draw,PileType.Discard);
    else ObserveMove(card,PileType.Draw,PileType.Discard);
   }
  }finally{milling=outer;}
  if(outer)return;
  if(discarded>0)Motion.MusterResult(Owner.Creature,discarded,registered.Count-before);
  if(PendingDiscard)await ResolveDiscard(ctx);
  lastMill=moved==0?HawkText.T("调兵 · 抽牌堆已空"):HawkText.F($"调兵 {moved} 张 · ")+(registered.Count==before?HawkText.T("无新增伏击"):HawkText.F($"新增伏击 {registered.Count-before}"));
  Tray();Refresh();
 }
 void ClearTraps(){
  turnId++;autoQueued=false;page=0;firedCount=0;lastMill=null;registered.Clear();queued.Clear();waiting.Clear();
  recentTraps.Clear();ClearButtons();
  if(GodotObject.IsInstanceValid(modeButton))modeButton.Hide();
 }
 void CloseTray(){
  ResetSignals();renewKey=0;
  if(layer!=null&&GodotObject.IsInstanceValid(layer))layer.QueueFree();
  layer=null;row=null;modeButton=null;panel=null;
 }
 bool Playing=>started&&Owner.PlayerCombatState?.Phase==PlayerTurnPhase.Play&&Live&&
  RunManager.Instance.ActionQueueSynchronizer.CombatState==ActionSynchronizerCombatState.PlayPhase;
 void Tray(){
  if(draining||MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn||!LocalSolo)return;
  if(!GodotObject.IsInstanceValid(layer)||!GodotObject.IsInstanceValid(row))CloseTray();

  if(layer==null){
   var node=Owner.Creature.GetCreatureNode();if(node==null)return;
   layer=new CanvasLayer{Name="AmbushTray",Layer=2};node.AddChild(layer);
   RoomCover.BindTray(layer);
   var root=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};layer.AddChild(root);
   root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
   MakeHud(root);
  }
  modeButton.Show();PaintHud();
  modeButton.TooltipText=(Automatic?HawkText.T("点击切换手动，可逐张或全部发动。"):HawkText.T("点击切换自动，按调兵顺序免费发动。"))+
   (firedCount==0?"":HawkText.T("\n本回合最近发动的伏击（卡面效果）\n")+string.Join("\n",recentTraps));
  ClearButtons();
  if(waiting.Count==0||Automatic)return;
  row.Show();page=Math.Min(page,(waiting.Count-1)/3);
  var head=new Button{Text=HawkText.T("伏击 ×")+waiting.Count+(waiting.Count>3?"  ›":"")+HawkText.T("\n点击右侧发动"),TooltipText=HawkText.T("本回合免费发动。超过三张时点击这里翻页。")};
  head.Pressed+=()=>{if(waiting.Count==0)return;page=(page+1)%((waiting.Count+2)/3);Tray();};Gild(head);row.AddChild(head);
  if(waiting.Count>1){
   var all=new Button{Disabled=queued.Count>=Pending,Text=HawkText.T("全部发动"),TooltipText=HawkText.T("按调兵顺序发动当前伏击，保持手动模式。")};
   all.Pressed+=()=>{if(Playing){QueueAll();Tray();}};
   Gild(all);row.AddChild(all);
  }
  foreach(var card in waiting.Skip(page*3).Take(3)){
   var b=new Button{Disabled=queued.Contains(card),CustomMinimumSize=new(164,62),ClipText=true};
   void UpdateTrap(){
    b.Text=card.Label+(card.IsUpgraded?"+":"")+"\n"+Trap(card.Key,card.TrapAmount);
    b.TooltipText=HawkText.T("点击免费发动。单体效果指向首个可攻击敌人。回合结束失效。\n")+card.ResolvedText;
   }
   Gild(b);row.AddChild(b);UpdateTrap();
   card.Upgraded+=UpdateTrap;
   card.EnchantmentChanged+=UpdateTrap;
   b.TreeExiting+=()=>{card.Upgraded-=UpdateTrap;card.EnchantmentChanged-=UpdateTrap;PreviewTrap(card,0);};
   b.MouseExited+=()=>PreviewTrap(card,0);
   b.FocusExited+=()=>{if(!b.IsHovered())PreviewTrap(card,0);};
   b.FocusEntered+=Preview;
   b.MouseEntered+=Preview;
   void Preview(){
    UpdateTrap();
    if(b.Disabled)return;
    PreviewTrap(card,1);
    var cues=Signals(card,true,false);
    var plan=SortiePlan(card,true);
    string text=HawkText.T("伏击")+(EchoArmed?" ×2":"")+" · "+Trap(card.Key,card.TrapAmount);
    int allies=plan.regular|plan.extra;
    if(allies!=0)text+="\n"+HawkText.T("协同")+" → "+NamesFor(allies);
    b.TooltipText=text+"\n"+b.TooltipText;
    if(cues.HasFlag(Signal.Chase)&&CanAct(0))b.TooltipText+="\n"+Flight.Names[Lead(0)]+HawkText.T("追击");
    if(cues.HasFlag(Signal.Armor)&&Has(Lead(0)))b.TooltipText+=HawkText.T("\n铠甲额外追击");
    if(cues.HasFlag(Signal.Guard)&&(CanAct(1)||CanAct(8)))b.TooltipText+="\n"+Flight.Names[Dark?8:1]+HawkText.T("提供格挡");
    if(cues.HasFlag(Signal.Lance)&&CanAct(9))b.TooltipText+=HawkText.T("\n洛克斯提供力量");
   }
   b.Pressed+=()=>{
    if(!Playing){head.Text=HawkText.T("伏击 ×")+waiting.Count+HawkText.T("\n请在出牌阶段点击");return;}
    if(!waiting.Contains(card)||!queued.Add(card))return;
    PreviewTrap(card,3);
    b.Disabled=true;
    try{RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(new Trigger(this,[card],turnId));}
    catch(Exception ex){queued.Remove(card);b.Disabled=false;if(b.IsHovered()||b.HasFocus())PreviewTrap(card,1);GD.PushError(ex.ToString());}
   };
  }
 }
 // A draw from a potion or relic can trigger Irvine with no AfterCardPlayed.
 // Queue a single fallback, leaving the actual cards available to the current
 // action's drain. Switching to manual cancels this fallback without losing cards.
 bool CanDrain(int serial)=>serial==turnId&&Automatic&&Pending>0&&queued.Count==0;
 void QueueAutomatic(){
  if(draining||autoQueued||(!PendingDiscard&&!CanDrain(turnId))||!LocalSolo||!Playing)return;
  autoQueued=true;
  try{RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(new Trigger(this,null,turnId));}
  catch(Exception ex){autoQueued=false;ManualAmbush=1;GD.PushError(ex.ToString());}
 }
 // Reserve only the visible turn's current set. Traps gained during resolution
 // remain a player choice, and a prior individual click keeps its queue position.
 FalconCard[] ReserveBatch()=>waiting.Where(queued.Add).ToArray();
 void QueueAll(){
  var batch=ReserveBatch();
  if(batch.Length==0)return;
  if(trapSignal!=null)PreviewTrap(trapSignal,3);
  try{RunManager.Instance.ActionQueueSynchronizer.RequestEnqueue(new Trigger(this,batch,turnId));}
  catch(Exception ex){queued.ExceptWith(batch);GD.PushError(ex.ToString());}
 }
 async Task ResolveBatch(PlayerChoiceContext ctx,FalconCard[] batch,int serial){
  bool outer=draining;
  draining=true;
  try{
   foreach(var card in batch){
    if(serial!=turnId||!Playing)break;
    if(!queued.Remove(card)||!waiting.Remove(card))continue;
    lastMill=null;
    await Fire(ctx,card);
   }
  }finally{
   draining=outer;
   if(serial==turnId){
    queued.ExceptWith(batch);
    if(Live){Tray();Refresh();}
   }
  }
  if(serial==turnId&&Playing&&CanDrain(serial))await DrainTraps(ctx);
 }
 internal sealed class Trigger(CrimsonEgg egg,FalconCard[] batch,int serial):GameAction {
  public override ulong OwnerId=>egg.Owner.NetId;
  public override GameActionType ActionType=>GameActionType.CombatPlayPhaseOnly;
  public override bool RecordableToReplay=>false;
  public override INetAction ToNetAction()=>throw new NotSupportedException("Solo only");
  protected override async Task ExecuteAction(){
   if(serial!=egg.turnId)return;
   if(batch==null){
    egg.autoQueued=false;
    if(egg.PendingDiscard&&egg.Playing)await egg.ResolveDiscard(new GameActionPlayerChoiceContext(this));
    if(egg.CanDrain(serial)&&egg.Playing)await egg.DrainTraps(new GameActionPlayerChoiceContext(this));
    return;
   }
   await egg.ResolveBatch(new GameActionPlayerChoiceContext(this),batch,serial);
  }
 }
 async Task Fire(PlayerChoiceContext ctx,FalconCard card){
  var me=Owner.Creature;
  var enemy=me.CombatState.HittableEnemies.FirstOrDefault();if(enemy==null)return;
  RecordTrap(card);bool first=firstTrap;firstTrap=false;Grow(10);
  // Each real pass gets its own local effect without replacing the card still resolving.
  int copies=first&&ClaimVow(2)?2:1;
  for(int pass=0;pass<copies&&Live;pass++){
   if(pass!=0)enemy=me.CombatState.HittableEnemies.First();
   Motion.FireTrap(me,enemy,card.Key,pass!=0);
   switch(card.Key){
   // Armor has no CardPlay here, so pass the enchanted block amount.
   case 1:case 36:case 73:await Armor(card.TrapAmount);break;
   case 3:case 66:case 46:await card.DealAmbushDamage(ctx,enemy);break;
   case 6:await PowerCmd.Apply<VulnerablePower>(ctx,enemy,card.TrapAmount,me,card);break;
   case 29:await PowerCmd.Apply<WeakPower>(ctx,enemy,card.TrapAmount,me,card);break;
   case 71:await CardPileCmd.Draw(ctx,card.TrapAmount,Owner,false);break;
   case 13:
    foreach(int i in RallyTargets(card.TrapAmount)){if(!Live)break;await Rally(ctx,null,i,false);}
    break;
  }
  }
  if(!Live)return;
  await Respond(ctx,null,card);
  if(Live)await CaptainVow(ctx);
  if(!Live)return;
  if(first&&Buff(86)>0){await PlayerCmd.GainEnergy(1,Owner);await CardPileCmd.Draw(ctx,Buff(86),Owner,false);Motion.CrestProc(Owner.Creature,86);}
  if(first&&War.Changed(10)&&Space&&Owner.PlayerCombatState.DiscardPile.Cards.Contains(card)){
   await CardPileCmd.Add(card,PileType.Hand);card.EnergyCost.SetThisTurnOrUntilPlayed(0);
   if(Owner.PlayerCombatState.Hand.Cards.Contains(card))await Motion.ApostleEcho(Owner.Creature,10);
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

