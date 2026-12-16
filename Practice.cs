using System.IO;
namespace WhiteHawk;
// Optional local single-player testing. Practice has no effect unless enabled before startup.
public static class Practice {
 public static string[] Names=>HawkText.List("Practice.Names",static()=>[HawkText.T("白鹰"),HawkText.T("冲锋"),HawkText.T("攻城"),HawkText.T("黑剑士"),HawkText.T("弃牌"),HawkText.T("控顶"),HawkText.T("反击"),HawkText.T("消耗"),HawkText.T("运转"),HawkText.T("破阵"),HawkText.T("接力"),HawkText.T("格斯装备"),HawkText.T("伏击"),HawkText.T("剑技"),HawkText.T("炎龙与魔弓"),HawkText.T("月光与夜幕")]);
 public static int Selected {get;private set;}
 public static void Load(){
  try{
   string root=Path.GetDirectoryName(System.Environment.ProcessPath)??"";
   string path=Path.Combine(root,"mods","Griffith","practice.txt");
   if(File.Exists(path)&&int.TryParse(File.ReadAllText(path).Trim(),out var id)&&id>=0&&id<Names.Length)Selected=id;
  }catch(IOException){Selected=0;}catch(UnauthorizedAccessException){Selected=0;}
 }
 public static CardModel[] Deck(int id)=>id switch {
  0=>[ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraMuster>(),ModelDb.Card<MiuraEclipse>(),ModelDb.Card<MiuraDawn>(),ModelDb.Card<MiuraReturn>()],
  1=>[ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraMuster>(),ModelDb.Card<MiuraEclipse>(),ModelDb.Card<MiuraLancer>(),ModelDb.Card<MiuraScout>(),ModelDb.Card<MiuraOrder28>(),ModelDb.Card<MiuraOrder31>(),ModelDb.Card<MiuraOrder42>(),ModelDb.Card<MiuraOrder47>(),ModelDb.Card<MiuraOrder50>()],
  2=>[ModelDb.Card<MiuraFalconCharge>(),ModelDb.Card<MiuraPennant>(),ModelDb.Card<MiuraSiege>(),ModelDb.Card<MiuraOrder35>(),ModelDb.Card<MiuraOrder36>(),ModelDb.Card<MiuraOrder45>(),ModelDb.Card<MiuraOrder51>(),ModelDb.Card<MiuraOrder73>(),ModelDb.Card<MiuraOrder77>(),ModelDb.Card<MiuraOrder86>()],
  3=>[ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraDawn>(),ModelDb.Card<MiuraWarCouncil>(),ModelDb.Card<MiuraSunBlade>(),ModelDb.Card<MiuraDream>(),ModelDb.Card<MiuraOrder39>(),ModelDb.Card<MiuraOrder40>(),ModelDb.Card<MiuraOrder52>(),ModelDb.Card<MiuraOrder76>(),ModelDb.Card<MiuraOrder85>()],
  4=>[ModelDb.Card<MiuraOrder30>(),ModelDb.Card<MiuraOrder34>(),ModelDb.Card<MiuraOrder41>(),ModelDb.Card<MiuraOrder46>(),ModelDb.Card<MiuraOrder53>(),ModelDb.Card<MiuraOrder61>(),ModelDb.Card<MiuraOrder66>(),ModelDb.Card<MiuraOrder70>(),ModelDb.Card<MiuraOrder74>(),ModelDb.Card<MiuraOrder90>()],
  5=>[ModelDb.Card<MiuraWatchHill>(),ModelDb.Card<MiuraDestiny>(),ModelDb.Card<MiuraOrder37>(),ModelDb.Card<MiuraOrder43>(),ModelDb.Card<MiuraOrder49>(),ModelDb.Card<MiuraOrder55>(),ModelDb.Card<MiuraOrder59>(),ModelDb.Card<MiuraOrder72>(),ModelDb.Card<MiuraOrder75>(),ModelDb.Card<MiuraOrder91>()],
  6=>[ModelDb.Card<MiuraReturn>(),ModelDb.Card<MiuraShieldWall>(),ModelDb.Card<MiuraOffering>(),ModelDb.Card<MiuraAmbush>(),ModelDb.Card<MiuraOrder33>(),ModelDb.Card<MiuraOrder62>(),ModelDb.Card<MiuraOrder68>(),ModelDb.Card<MiuraOrder69>(),ModelDb.Card<MiuraOrder80>(),ModelDb.Card<MiuraOrder87>()],
  7=>[ModelDb.Card<MiuraWarCouncil>(),ModelDb.Card<MiuraPennant>(),ModelDb.Card<MiuraDescent>(),ModelDb.Card<MiuraOrder38>(),ModelDb.Card<MiuraOrder56>(),ModelDb.Card<MiuraOrder60>(),ModelDb.Card<MiuraOrder63>(),ModelDb.Card<MiuraOrder78>(),ModelDb.Card<MiuraOrder82>(),ModelDb.Card<MiuraOrder83>()],
  8=>[ModelDb.Card<MiuraRift>(),ModelDb.Card<MiuraRally>(),ModelDb.Card<MiuraCamp>(),ModelDb.Card<MiuraRelay>(),ModelDb.Card<MiuraOath>(),ModelDb.Card<MiuraOrder54>(),ModelDb.Card<MiuraOrder67>(),ModelDb.Card<MiuraOrder71>(),ModelDb.Card<MiuraOrder79>(),ModelDb.Card<MiuraOrder81>()],
  9=>[ModelDb.Card<MiuraOrder29>(),ModelDb.Card<MiuraOrder32>(),ModelDb.Card<MiuraOrder44>(),ModelDb.Card<MiuraOrder48>(),ModelDb.Card<MiuraOrder57>(),ModelDb.Card<MiuraOrder58>(),ModelDb.Card<MiuraOrder65>(),ModelDb.Card<MiuraOrder84>(),ModelDb.Card<MiuraOrder88>(),ModelDb.Card<MiuraOrder89>()],
  10=>[ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraEclipse>(),ModelDb.Card<MiuraDawn>(),ModelDb.Card<MiuraFalconia>(),ModelDb.Card<MiuraOath>(),ModelDb.Card<MiuraOrder36>(),ModelDb.Card<MiuraOrder42>(),ModelDb.Card<MiuraOrder64>(),ModelDb.Card<MiuraOrder73>(),ModelDb.Card<MiuraOrder77>()],
  11=>[ModelDb.Card<MiuraOrder52>(),ModelDb.Card<MiuraOrder76>(),ModelDb.Card<MiuraOrder58>(),ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraMuster>(),ModelDb.Card<MiuraEclipse>(),ModelDb.Card<MiuraDawn>(),ModelDb.Card<MiuraOrder50>(),ModelDb.Card<MiuraFalconCharge>()],
  12=>[ModelDb.Card<MiuraMuster>(),ModelDb.Card<MiuraReturn>(),ModelDb.Card<MiuraLancer>(),ModelDb.Card<MiuraWatchHill>(),ModelDb.Card<MiuraScout>(),ModelDb.Card<MiuraOrder29>(),ModelDb.Card<MiuraOrder49>(),ModelDb.Card<MiuraOrder66>(),ModelDb.Card<MiuraOrder73>(),ModelDb.Card<MiuraOrder86>()],
  13=>[ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraGuardLine>(),ModelDb.Card<MiuraEclipse>(),ModelDb.Card<MiuraRift>(),ModelDb.Card<MiuraOrder28>(),ModelDb.Card<MiuraOrder29>(),ModelDb.Card<MiuraOrder30>(),ModelDb.Card<MiuraOrder35>(),ModelDb.Card<MiuraOrder55>(),ModelDb.Card<MiuraOrder68>()],
  14=>[ModelDb.Card<MiuraMuster>(),ModelDb.Card<MiuraReturn>(),ModelDb.Card<MiuraLancer>(),ModelDb.Card<MiuraWatchHill>(),ModelDb.Card<MiuraScout>(),ModelDb.Card<MiuraOrder29>(),ModelDb.Card<MiuraOrder49>(),ModelDb.Card<MiuraOrder66>(),ModelDb.Card<MiuraOrder73>(),ModelDb.Card<MiuraOrder86>()],
  15=>[ModelDb.Card<MiuraWingCut>(),ModelDb.Card<MiuraEclipse>(),ModelDb.Card<MiuraRift>(),ModelDb.Card<MiuraAmbush>(),ModelDb.Card<MiuraOrder30>(),ModelDb.Card<MiuraOrder34>(),ModelDb.Card<MiuraOrder35>(),ModelDb.Card<MiuraOrder41>(),ModelDb.Card<MiuraOrder55>(),ModelDb.Card<MiuraOrder70>()],
  _=>throw new ArgumentOutOfRangeException(nameof(id))
 };
}


