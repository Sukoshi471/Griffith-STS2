global using System;
global using System.Linq;
global using System.Collections.Generic;
global using System.Threading.Tasks;
global using Godot;
global using BaseLib.Abstracts;
global using BaseLib.Utils;
global using MegaCrit.Sts2.Core.Models;
global using MegaCrit.Sts2.Core.Models.Acts;
global using MegaCrit.Sts2.Core.Models.Characters;
global using MegaCrit.Sts2.Core.Entities.Cards;
global using MegaCrit.Sts2.Core.Entities.Creatures;
global using MegaCrit.Sts2.Core.Entities.Players;
global using MegaCrit.Sts2.Core.Entities.Characters;
global using MegaCrit.Sts2.Core.Entities.Relics;
global using MegaCrit.Sts2.Core.Commands;
global using MegaCrit.Sts2.Core.ValueProps;
global using MegaCrit.Sts2.Core.GameActions.Multiplayer;
global using MegaCrit.Sts2.Core.Nodes.Combat;
global using MegaCrit.Sts2.Core.Events;
global using MegaCrit.Sts2.Core.Rooms;
global using MegaCrit.Sts2.Core.Runs;
global using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
global using MegaCrit.Sts2.Core.MonsterMoves.Intents;
global using L=System.Collections.Generic.List<(string,string)>;
using MegaCrit.Sts2.Core.Modding;
using HarmonyLib;
using BaseLib.Patches.UI;
namespace WhiteHawk;
[ModInitializer(nameof(Init))]
public static class Start {
 public static void Init(){Practice.Load();HawkOptions.Install();foreach(var t in new[]{typeof(Stall),typeof(StallInteraction),typeof(PortraitRefresh),typeof(Curtain),typeof(EggTransfer),typeof(AmbushReplay),typeof(DreamBackdrop),typeof(EventArt),typeof(EventReading),typeof(EventOptionReading),typeof(Camp),typeof(CampReply),typeof(EclipseRoomPatch),typeof(HillTransition),typeof(HillResume),typeof(HillRoom),typeof(HillTitle),typeof(HawkBossRoll),typeof(TalonInput),typeof(WindStage),typeof(PursuitTrail),typeof(HawkMusicMount)})try{new Harmony("WhiteHawk.Griffith."+t.Name).CreateClassProcessor(t).Patch();}catch(Exception ex){GD.PushError(ex.ToString());}Register<AwakenedEgg>("awakened");Register<FifthHand>("hand");Register<SideBySide>("side_by_side");try{Recruit.Install();}catch(Exception ex){GD.PushError("[Griffith] Recruit "+ex);}Register<CrimsonEgg>("egg");Register<HawkFlag>("flag");Register<MoonSeal>("moon");GD.Print("[Griffith] "+HawkBuild.Version+" loaded "+Practice.Names[Practice.Selected]);}
 static void Register<T>(string name) where T:RelicModel{
  var p=Art.Path(name);RelicImageOverridePatch.AddOverride<T>(new RelicIconData(p,p,p));}
}
public static class Art {
 public static string Path(string s)=>"res://Griffith/"+s+".ctex";
 public static Texture2D Tex(string s)=>GD.Load<Texture2D>(Path(s));
 public static NCreatureVisuals Actor(int i){
  var v=new NCreatureVisuals{Name="GriffithActor"};
  void Add(Node c,string name){c.Name=name;v.AddChild(c);c.Owner=v;c.UniqueNameInOwner=true;}
  float height=i<3?310:380;
  var body=new Sprite2D();Add(body,"Visuals");Set(body,i,height);Motion.Mount(body,i);
  Add(new Control{Position=new(-height*.39f,-height),Size=new(height*.78f,height),MouseFilter=Control.MouseFilterEnum.Ignore},"Bounds");
  Add(new Marker2D{Position=new(0,-height-34)},"IntentPos");
  Add(new Marker2D{Position=new(0,-height*.55f)},"CenterPos");
  Add(new Marker2D{Position=new(60,-height*.9f)},"TalkPos");
  return v;
 }
 public static void Set(Sprite2D body,int i,float h=310){
  var t=i==0?Motion.HawkPortrait():(i is 1 or 2?Motion.RebirthIdle(i-1):null)??Tex("body"+i);if(t==null)return;
  body.Texture=t;body.Scale=Vector2.One*h/t.GetHeight();body.Position=new(0,-h*.5f);Motion.Form(body,i);
 }
}
public class Griffith : CustomCharacterModel, ISceneConversions {
 public override L Localization=>new CharacterLoc(HawkText.T("格里菲斯"),HawkText.T("格里菲斯"),HawkText.T("「唯有你一人，令我忘记了梦想。」"),HawkText.T("他"),HawkText.T("他"),HawkText.T("他的"),HawkText.T("他的"),HawkText.T("白鹰"),HawkText.T("该前进了。"),HawkText.T("还有谁记得那座城？"),HawkText.T("命运尚未写定。"),HawkText.T("离城堡又近了一步。"),HawkText.T("鹰之团"),HawkText.T("格里菲斯的卡牌"));
 public override Color NameColor=>new("b3d9ff");
 public override CharacterGender Gender=>CharacterGender.Masculine;
 public override int StartingHp=>74;
 public override CardPoolModel CardPool=>ModelDb.CardPool<FalconCards>();
 public override RelicPoolModel RelicPool=>ModelDb.RelicPool<FalconRelics>();
 static CharacterModel Host=>ModelDb.Character<Ironclad>();
 static string F(string key)=>(string)AccessTools.Property(typeof(CharacterModel),key).GetValue(Host);
 public override PotionPoolModel PotionPool=>Host.PotionPool;
 public override List<string> GetArchitectAttackVfx()=>Host.GetArchitectAttackVfx();
 public override IEnumerable<CardModel> StartingDeck=>Practice.Deck(Practice.Selected);
 public override IReadOnlyList<RelicModel> StartingRelics=>[ModelDb.Relic<CrimsonEgg>()];
 void ISceneConversions.RegisterSceneConversions(){}
 public override NCreatureVisuals CreateCustomVisuals()=>Art.Actor(0);
 public override string CustomCharacterSelectIconPath=>Art.Path("select_face");
 public override string CustomCharacterSelectLockedIconPath=>Art.Path("select_face");
 public override string CustomIconTexturePath=>Art.Path("icon");
 public override string CustomIconOutlineTexturePath=>Art.Path("icon");
 public override string CustomMapMarkerPath=>Art.Path("icon");
 public override string CustomCharacterSelectBg=>"res://Griffith/selection.tscn";
 public override string CustomVisualPath=>F("VisualsPath");
 public override string CustomIconPath=>"res://Griffith/head.tscn";
 public override Control CustomIcon=>Identity.Portrait();
 public override string CustomCharacterSelectTransitionPath=>Host.CharacterSelectTransitionPath;
 public override string CustomMerchantAnimPath=>"res://Griffith/merchant.tscn";
 public override string CustomRestSiteAnimPath=>Host.RestSiteAnimPath;
 public override string CustomEnergyCounterPath=>Host.EnergyCounterPath;
 public override string CustomTrailPath=>Host.TrailPath;
 public override string CustomArmPointingTexturePath=>F("ArmPointingTexturePath");
 public override string CustomArmRockTexturePath=>F("ArmRockTexturePath");
 public override string CustomArmPaperTexturePath=>F("ArmPaperTexturePath");
 public override string CustomArmScissorsTexturePath=>F("ArmScissorsTexturePath");
}
public class FalconCards : CustomCardPoolModel {
 public override string Title=>HawkText.T("鹰之团");
 public override Color DeckEntryCardColor=>new("86afdc");
 public override bool IsColorless=>false;
 public override string EnergyColorName=>"ironclad";
}
public class FalconRelics : CustomRelicPoolModel { public override string EnergyColorName=>"ironclad"; }
