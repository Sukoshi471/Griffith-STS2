using MegaCrit.Sts2.Core.Models.Powers;
namespace WhiteHawk;
public partial class CrimsonEgg {
 (int Layers,int Value)[] active;
 int spent,acted,manual;
 bool firstBurn,firstShuffle,chargeUsed;
 public int Sorties {get;private set;}
 public int Drops {get;private set;}
 // Capture rewards when the first discard happens, before a draw can recurse via Irvine.
 HashSet<CardModel> nativeSly=new(ReferenceEqualityComparer.Instance);
 bool milledThisTurn, pendingCorkus;
 int pendingLibrary;
 public bool SupplyReady=>SupplySource>=0;
 bool PendingDiscard=>pendingCorkus||pendingLibrary>0;
 internal void RecordSupplyMove(PileType from,PileType to){
  if(from!=PileType.Draw||to!=PileType.Discard)return;
  if(!SupplyReady)pendingLibrary=Buff(53);
  milledThisTurn=true;
  pendingCorkus|=CanAct(4);
 }
 async Task ResolveDiscard(PlayerChoiceContext ctx){
  int draw=pendingLibrary;
  bool act=pendingCorkus;
  pendingLibrary=0;pendingCorkus=false;
  if(draw>0&&Live){
   var drawn=await CardPileCmd.Draw(ctx,draw,Owner,false);
   if(drawn?.Count() is >0 and var received){Motion.Offering(Owner.Creature,53);Motion.LedgerEvent(Owner.Creature,received);}
  }
  if(act&&Live)await TryAct(ctx,null,4);
 }
 public int Burned {get;private set;}
 public int Skills {get;private set;}
 public int Attacks {get;private set;}
 public int AttackSignals {get;private set;}
 public bool Dark=>Route==Road.Femto;
 HashSet<string> names=new();
 public int TeamCount=>Flight.Count(Team);
 public int Active=>Flight.Count(acted);
 public bool Has(int id)=>(Team&(1<<id))!=0;
 int Lead(int i)=>i==0&&Dark?7:i;
 // Extra actions count for card conditions even when the normal action is still available.
 public bool VanguardActed=>(acted&(1<<Lead(0)))!=0;
 public bool Used(int id)=>(spent&(1<<Lead(id)))!=0;
 public void Rearm(bool all=false){
  int mask=ResetTargets(all);
  ShowRestored(mask);spent=all?0:spent&~(1<<Lead(0));
  if(started&&mask!=0)Motion.BondReset(Owner.Creature,mask,all);
  Refresh();
 }
 public void NewTurn(){
  lockedSword=null;
  if(IsMutable)Pledge?.ResetTurn();
  nativeSly.Clear();
  ResetSignals();renewedPortraits=renewKey=0;restored=null;milledThisTurn=pendingCorkus=false;pendingLibrary=0;
  spent=acted=manual=Sorties=Drops=Attacks=AttackSignals=Skills=0;
  GuardRelic?.UpdateProgress();
  chargeUsed=false;StartVows();firstBurn=firstShuffle=true;names.Clear();TurnStrategy();
  if(active!=null)for(int i=0;i<active.Length;i++)if(active[i].Layers>0)SyncAbility(i);
 }
 void NewBattle(){ClosePledge();ClearAbilityCounters();ResetVows();active=new (int,int)[92];Burned=0;BeginStrategy();NewTurn();}
 internal ChasePlan NextChase(){
  int leader=Lead(0);
  int strength=Owner?.Creature?.Powers.OfType<StrengthPower>().FirstOrDefault()?.Amount??0;
  return ChasePlan.Next(leader,Vanguard,Buff(52),Buff(76),this is AwakenedEgg,strength,War.Changed(leader));
 }
 int Buff(int id)=>active?[id].Value??0;
 public void Learn(int id,int n){
  active[id].Value+=n;
  active[id].Layers++;
  SyncAbility(id);
  Refresh();
 }
 async Task Armor(int n,CardPlay play=null,int crest=0){
  if(n<=0||!Owner.Creature.IsAlive)return;
  using var brace=crest==54?new Motion.BlockReceipt(Owner.Creature):null;
  var gain=await CreatureCmd.GainBlock(Owner.Creature,n,ValueProp.Move,play,false);
  if(gain<=0)return;
  if(brace!=null)brace.Confirm();
  else if(crest>0)Motion.CrestProc(Owner.Creature,crest);
 }
 async Task Power(PlayerChoiceContext ctx,int n){
  if(n>0)await PowerCmd.Apply<StrengthPower>(ctx,Owner.Creature,n,Owner.Creature,null);
 }
 async Task OnOrders(PlayerChoiceContext ctx){
  await Power(ctx,Buff(81));
  if(Buff(81)>0){await PowerCmd.Apply<DexterityPower>(ctx,Owner.Creature,Buff(81),Owner.Creature,null);Motion.NewWatch(Owner.Creature);}

 }
 public override async Task AfterCardDiscarded(PlayerChoiceContext ctx,CardModel card){
  if(card.Owner!=Owner||active==null)return;
  if(!SupplyReady)pendingLibrary=Buff(53);
  bool nativePlay=nativeSly.Remove(card);
  bool lightSupply=!SupplyReady;
  Drops++;
  Motion.Offering(Owner.Creature,-1);
  Motion.SupplyMove(Owner.Creature,1,lightSupply);
  pendingCorkus|=CanAct(4);
  bool reward=ClaimVow(4);
  if(reward&&card.Type==CardType.Attack&&!card.EnergyCost.CostsX)bargain=card;
  if(reward)await CardPileCmd.Draw(ctx,1,Owner,false);
  await ResolveDiscard(ctx);
  Grow(11);
  await TryAct(ctx,null,11);
  if(firstDrop&&War.Changed(11)&&card.Type==CardType.Attack&&Live&&Owner.PlayerCombatState.DiscardPile.Cards.Contains(card)){
   firstDrop=false;
   if(!nativePlay){
    var foe=Owner.Creature.CombatState.HittableEnemies.First();
    await Motion.ApostleEcho(Owner.Creature,11,card.TargetType==TargetType.AllEnemies
     ?Owner.Creature.CombatState.HittableEnemies.ToArray():[foe]);
    await CardCmd.AutoPlay(ctx,card,foe);
   }
  }
 }
 public override async Task AfterCardDrawn(PlayerChoiceContext ctx,CardModel card,bool fromHandDraw){
  if(card.Owner!=Owner||fromHandDraw||active==null||!started)return;
  int before=Pending;
  await TryAct(ctx,null,10);
  if(Pending>before)QueueAutomatic();
 }
 public override async Task AfterCardExhausted(PlayerChoiceContext ctx,CardModel card,bool causedByEthereal){
  if(card.Owner!=Owner||active==null)return;
  Burned++;
  Motion.Offering(Owner.Creature,-2);
  Motion.SupplyMove(Owner.Creature,2,false);
  bool gain=firstBurn;firstBurn=false;
  int forged=Buff(56);
  if(forged>0&&Owner.Creature.IsAlive&&await CreatureCmd.GainBlock(Owner.Creature,forged,ValueProp.Move,null,false)>0)
   Motion.Offering(Owner.Creature,56);
  await Forge(card);
  if(gain&&Buff(78)>0){await PlayerCmd.GainEnergy(Buff(78),Owner);await Power(ctx,1);Motion.Offering(Owner.Creature,78);}
 }
 public override void ModifyShuffleOrder(Player player,List<CardModel> cards,bool isInitialShuffle){
  // This notification precedes the pile tweens. Leave the list and RNG untouched.
  if(!isInitialShuffle&&player==Owner&&cards.Count>0&&Buff(54)>0)Motion.Regroup(Owner.Creature,false);
 }
 public override async Task AfterShuffle(PlayerChoiceContext ctx,Player player){
  if(player!=Owner)return;
  bool gain=firstShuffle;firstShuffle=false;
  await Armor(Buff(54),crest:54);
  if(Buff(79)>0){
   if(!gain)return;await PlayerCmd.GainEnergy(Buff(79),Owner);Motion.CrestProc(Owner.Creature,79);
   await Power(ctx,1);
  }
 }
 bool Live=>Owner.Creature.IsAlive&&Owner.Creature.CombatState?.HittableEnemies.Any()==true;
 public bool Take(int id,bool extra)=>CommitAlly(id,extra,out _);
 // Decide before a nested vow can start another action.
 internal bool CommitAlly(int id,bool extra,out int guard){
  guard=0;
  id=Lead(id);
  if(!Has(id)||(!extra&&Used(id)))return false;
  int before=GuardProgress;
  if(!extra)spent|=1<<id;
  acted|=1<<id;Sorties++;
  if(GuardProgress!=before){
   if(GuardProgress==2)guard=SideBySide.Guard;
   GuardRelic?.UpdateProgress();
  }
  return true;
 }
 public static int SupportDamage(int id,int actions)=>id switch{1=>3,2=>5+Flight.Rank(actions),_=>0};
 public bool CanAct(int id)=>Has(Lead(id))&&!Used(id);
 async Task TryAct(PlayerChoiceContext ctx,CardPlay play,int id){
  if(CanAct(id))await Rally(ctx,play,id,false);
 }
 public Task All(PlayerChoiceContext ctx,CardPlay play)=>AllCore(ctx,play,false);
 async Task AllCore(PlayerChoiceContext ctx,CardPlay play,bool relay){
  for(int i=Dark?7:0;i<(Dark?12:7);i++)if(Has(i))await RallyCore(ctx,play,i,true,false,relay);
  if(Live&&Defiant&&Buff(50)>0&&!chargeUsed){
   chargeUsed=true;
   int before=Owner.Creature.GetPowerAmount<StrengthPower>();
   await Power(ctx,2);
   if(Owner.Creature.GetPowerAmount<StrengthPower>()>before)Motion.FirmLine(Owner.Creature);
  }
 }
 public Task Rally(PlayerChoiceContext ctx,CardPlay play,int id,bool extra=true)=>RallyCore(ctx,play,id,extra,false);
 internal Task BannerRally(PlayerChoiceContext ctx,CardPlay play)=>RallyCore(ctx,play,0,true,true);
 internal Task TombRally(PlayerChoiceContext ctx,CardPlay play)=>RallyCore(ctx,play,0,true,false,tomb:true);
 async Task RallyCore(PlayerChoiceContext ctx,CardPlay play,int id,bool extra,bool signal,bool relay=false,bool tomb=false){
  id=Lead(id);
  if(id is 0 or 1 or 2 or 7&&LostTarget(play))return;
  bool fresh=(acted&(1<<id))==0;
  if(!Live||!CommitAlly(id,extra,out int guard))return;
  int index=Sorties;
  await Motion.FinishActor(Owner.Creature,id);
  SignalAction(id,extra);
  if(id==4)Motion.LedgerEvent(Owner.Creature,0);
  if(relay)Motion.RelayMember(Owner.Creature,id);
  if(signal)Motion.BondRally(Owner.Creature,id);
  if(guard>0){
   await GrantPairGuard(guard);
   if(!Live)return;
  }
  Creature strike=null;
  if(id!=0&&id!=7){
   var target=play?.Target;
   if(target==null||!Owner.Creature.CombatState.HittableEnemies.Contains(target))target=null;
   if(id is 1 or 2){
    target??=Owner.Creature.CombatState.HittableEnemies.First();
    strike=target;
   }
   Motion.Ally(Owner.Creature,id,target,beast:War.Changed(id),sworn:Sworn(id),
    noUpgrade:id==5&&!Owner.PlayerCombatState.Hand.Cards.Any(c=>c.IsUpgradable)||id==6&&!Space);
  }
  switch(id){
   case 0:case 7:{
    var chase=NextChase();
    if(chase.LeaderId==0)Vanguard=chase.OrdersAfter;
    var enemies=Owner.Creature.CombatState.HittableEnemies;
    var dest=play?.Target!=null&&enemies.Contains(play.Target)?play.Target:enemies.First();
    int amount=chase.DamagePerHit;
    int hits=chase.Hits;
    bool dragon=play?.Card is FalconCard {Key:52};
    if(dragon)NotifyBand(HawkText.T("基础 ")+ChaseReadout(chase),3200);
    int appearance=chase.Armored?12:chase.LeaderId;
    Motion.Ally(Owner.Creature,appearance,dest,hits,chase.Transformed,sworn:Sworn(id));
    using var beats=Motion.VanguardBeats(Owner.Creature,appearance,dest);
    if(tomb){
     if(beats!=null)beats.tombStrike=true;
     else Motion.TombReceipt(Owner.Creature,Motion.TombBranch(true,false,true));
    }
    if(chase.SwordBonus>0){
     if(beats!=null)beats.dragonSword=true;
     else Motion.CrestProc(Owner.Creature,52);
    }
    bool area=chase.AllEnemies;
    var targets=area?enemies.ToArray():new[]{dest};
    if(play!=null){
     var cmd=DamageCmd.Attack(amount).FromCard(play.Card,play);
     if(area)cmd.TargetingAllOpponents(Owner.Creature.CombatState);else cmd.Targeting(dest);
     if(beats!=null)cmd.BeforeDamage(beats.Hit);
     allyAttack=true;
     try{await cmd.WithHitCount(hits).WithNoAttackerAnim().Execute(ctx);}finally{allyAttack=false;}
     if(dragon&&!MegaCrit.Sts2.Core.TestSupport.TestMode.IsOn){
      // Results reflect live strength, enemy mitigation and other mod hooks.
      var dealt=string.Join(" / ",cmd.Results.Select(hit=>string.Join(",",hit.Select(r=>$"{r.UnblockedDamage}hp+{r.BlockedDamage}block"))));
      GD.Print($"[Griffith] DragonSlayer lead={chase.LeaderId} rank={chase.Rank} bonus={chase.SwordBonus} base={amount} hits={hits} actual={dealt}");
     }
    }else for(int h=0;h<hits&&Live;h++){
     if(beats!=null)await beats.Hit();
     await CreatureCmd.Damage(ctx,targets.Where(t=>t.IsAlive).ToArray(),amount,ValueProp.Move,Owner.Creature);
    }
    if((area||Sworn(0))&&targets.Any(t=>!t.IsAlive))Rearm();
    if(Live)await Armor(Buff(80),play,80);
    break;
   }
   case 1:case 2:{
    int damage=SupportDamage(id,id==1?++Captain:++Scout);
    using var captain=Motion.CaptainBeats(Owner.Creature,id,strike);
    var contact=Motion.SupportContact(Owner.Creature,id);
    if(id==1)await Armor(5+Flight.Rank(Captain),play);
    await contact;
    // A locked strike cannot jump to another enemy if a block trigger kills its target.
    if(Live&&Owner.Creature.CombatState.HittableEnemies.Contains(strike)){
     captain?.Arm();
     await CreatureCmd.Damage(ctx,strike,damage,ValueProp.Move,Owner.Creature);
    }
    break;
   }
   case 3: await Armor(4,play);break;
   case 4: await PlayerCmd.GainEnergy(1,Owner);break;
   case 5: var smith=Owner.PlayerCombatState.Hand.Cards.FirstOrDefault(x=>x.IsUpgradable);if(smith!=null)CardCmd.Upgrade(smith);break;
   case 6: await CardPileCmd.Draw(ctx,1,Owner,false);break;
   case 8: await Armor(8,play);break;
   case 9: await Power(ctx,1);break;
   case 10:await Mill(2,ctx,scout:true);break;
   case 11:await PlayerCmd.GainEnergy(1,Owner);break;
  }
  if(!Live)return;
  if(id!=0&&!LostTarget(play)&&ClaimVow(0))await Rally(ctx,play,0);
  if(!Live)return;
  if(id!=3)await TryAct(ctx,play,3);
  if(fresh&&Buff(50)>0&&(await CardPileCmd.Draw(ctx,Buff(50),Owner,false))?.Any()==true)Motion.BackGlance(Owner.Creature,id);
  if(index<=2)await Armor(Buff(51),play,51);
  if(index==1){
   int energy=Buff(77)+(Owner.Relics.Any(x=>x is MoonSeal)?1:0);
   if(energy>0)await PlayerCmd.GainEnergy(energy,Owner);
   if(Buff(77)>0)Motion.CrestProc(Owner.Creature,77);

  }
  Refresh();
 }
 [Flags] public enum Signal { None=0, Chase=1, Armor=2, Guard=4, Lance=8, Banner=16, Scout=32 }
 // Only the companion counters see ambushes. They do not consume hand combos or manual card plays.
 public Signal Signals(CardModel card,bool ambush,bool commit)=>ReadSignals(card,ambush,commit,false);
 Signal ReadSignals(CardModel card,bool ambush,bool commit,bool beforeAdvance){
  int key=card is FalconCard fc?fc.Key:-1;
  bool attack=card.Type==CardType.Attack;
  string name=card.Id.ToString();
  int distinct=names.Count+(names.Contains(name)?0:1);
  int streak=Streak+((ambush||beforeAdvance)&&attack?1:0);
  int total=AttackSignals+(attack?1:0);
  if(commit){names.Add(name);Streak=streak;AttackSignals=total;}
  Signal result=ambush?Signal.Scout:Signal.None;
  if(distinct>=3)result|=Signal.Banner;
  if(Sword(key))result|=Signal.Lance;
  if(attack&&streak>=2)result|=Signal.Chase;
  if(attack&&total==3&&Buff(76)>0)result|=Signal.Armor;
  if(ambush?key is 1 or 36 or 73:card.GainsBlock)result|=Signal.Guard;
  return result;
 }
 async Task Respond(PlayerChoiceContext ctx,CardPlay play,CardModel card){
  var flags=Signals(card,play==null,true);
  if(flags.HasFlag(Signal.Banner)){await TryAct(ctx,play,6);if(Live)await GastonVow(ctx);}
  if(flags.HasFlag(Signal.Lance))await TryAct(ctx,play,9);
  if(flags.HasFlag(Signal.Chase))await TryAct(ctx,play,0);
  if(flags.HasFlag(Signal.Armor))await Rally(ctx,play,0);
  if(flags.HasFlag(Signal.Guard)){await TryAct(ctx,play,1);await TryAct(ctx,play,8);}
  if(flags.HasFlag(Signal.Scout))await TryAct(ctx,null,2);
 }
 public override async Task AfterCardPlayed(PlayerChoiceContext ctx,CardPlay play){
  if(reflected==play)reflected=null;
  if(play.Player!=Owner||!play.IsLastInSeries||!Live)return;
  int key=play.Card is FalconCard fc?fc.Key:-1;
  if(PendingDiscard)await ResolveDiscard(ctx);
  if(!Live)return;
  await BladeTurn(ctx,play,key,play.Card.Type==CardType.Attack);
  if(!Live)return;
  if(play.Card.Type==CardType.Skill)Skills++;
  if(play.Card.Type==CardType.Power)await TryAct(ctx,play,5);
  if(play.Card.Type==CardType.Attack)Attacks++;
  await Respond(ctx,play,play.Card);
  if(Route==Road.Defiance&&!play.IsAutoPlay){
   ++manual;
   if(manual<=3&&Live)Motion.RelayCount(Owner.Creature,manual);
   if(manual==3)await AllCore(ctx,play,true);
  }
  if(ReferenceEquals(lockedSword,play.Card))lockedSword=null;
  if(Live)await DrainTraps(ctx);
  if(Live)await CaptainVow(ctx);
  Refresh();
 }
}
