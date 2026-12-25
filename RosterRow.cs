using static WhiteHawk.HawkText;
namespace WhiteHawk;

public partial class CrimsonEgg {
 internal bool Away(int id)=>(banished&(1<<id))!=0;
}

// One snapshot drives the visible quote and is checked again at checkout.
public readonly record struct HireQuote(int Id,int Owned,int Team,int Gold,bool Dark) {
 public bool Hired=>(Owned&(1<<Id))!=0;
 public bool Active=>(Team&(1<<Id))!=0;
 public bool Reserve=>Flight.Count(Team)>=3;
 public bool Eligible=>Flight.CanHire(Dark,Owned,Id,Gold);
 public int Price=>Hired?0:Flight.Cost(Id);
 public int Left=>Gold-Price;
 public bool Payable(HireQuote approved,bool busy,bool hidden)=>!busy&&!hidden&&Eligible&&this==approved;
 public string Destination=>RosterRow.Word(Reserve?0:1);
 public string Summary=>Left<0?string.Format(RosterRow.Word(3),-Left):
    Destination+"    ·    "+string.Format(RosterRow.Word(2),Left);
}

internal sealed class RosterRow {
 static readonly Dictionary<string,string[]> words=new(){
  ["zhs"]=["招入后备","招募上阵","招募后剩 {0} 金","还差 {0} 金","确认招募","至少上阵 1 人","退至后备","上阵"],
  ["zht"]=["招入後備","招募上陣","招募後剩 {0} 金","還差 {0} 金","確認招募","至少上陣 1 人","退至後備","上陣"],
  ["eng"]=["To reserve","Hire & field","{0} gold left","Short {0} gold","Confirm","Keep one active","Stand down","Deploy"],
  ["deu"]=["In Reserve","Anwerben","{0} Gold übrig","{0} Gold fehlt","Bestätigen","Einer bleibt aktiv","Zur Reserve","Einsetzen"],
  ["ara"]=["للاحتياط","ضم ونشر","يتبقى {0} ذهب","ينقصك {0} ذهب","تأكيد","أبقِ رفيقًا واحدًا","سحب","نشر"],
  ["jpn"]=["控えに雇用","即時出撃","残金 {0}","あと {0} 必要","雇用決定","最低1人必要","控えへ","出撃"],
  ["kor"]=["예비 영입","영입 후 배치","잔액 {0}골드","{0}골드 부족","영입 확정","최소 1명 배치","예비로","배치"],
  ["fra"]=["En réserve","Recruter","Reste {0} or","Manque {0} or","Confirmer","Un actif requis","Retirer","Déployer"],
  ["ita"]=["In riserva","Recluta","Resta {0} oro","Manca {0} oro","Conferma","Uno in campo","Ritira","Schiera"],
  ["spa"]=["A reserva","Reclutar","Quedan {0} de oro","Faltan {0} de oro","Confirmar","Debe quedar uno","Retirar","Desplegar"],
  ["ind"]=["Cadangan","Rekrut","Sisa {0} emas","Kurang {0} emas","Konfirmasi","Sisakan satu","Tarik","Kerahkan"],
  ["pol"]=["Do rezerwy","Werbuj","Zostanie {0} złota","Brak {0} złota","Potwierdź","Zostaw jednego","Wycofaj","Wystaw"],
  ["ptb"]=["À reserva","Recrutar","Restam {0} ouro","Faltam {0} ouro","Confirmar","Mantenha um","Retirar","Escalar"],
  ["rus"]=["В резерв","Нанять","Остаток {0} зол.","Не хватает {0} зол.","Принять","Оставьте одного","Отозвать","В строй"],
  ["tha"]=["เข้าสำรอง","จ้างลงสนาม","เหลือ {0} ทอง","ขาด {0} ทอง","ยืนยัน","ต้องมีอย่างน้อย 1 คน","เข้าสำรอง","ลงสนาม"],
  ["tur"]=["Yedeğe al","İşe al","Kalan {0} altın","Eksik {0} altın","Onayla","Biri kalmalı","Geri çek","Yerleştir"]
 };
 public static string Word(int i)=>words.GetValueOrDefault(Locale=="esp"?"spa":Locale,words["eng"])[i];
 public static Texture2D Gold(){
  const string path="res://images/atlases/ui_atlas.sprites/top_bar/top_bar_gold.tres";
  try{return ResourceLoader.Exists(path)?GD.Load<Texture2D>(path):null;}
  catch(Exception){return null;}
 }
 public static StyleBoxFlat Frame(string fill,string rim,int pad=0){
  var style=new StyleBoxFlat{BgColor=new(fill),BorderColor=new(rim),ContentMarginLeft=pad,ContentMarginRight=pad,ContentMarginTop=pad,ContentMarginBottom=pad};
  style.SetBorderWidthAll(2);style.SetCornerRadiusAll(7);return style;
 }
 public static Label Line(int size,int width,string color){
  var label=new Label{ClipText=true,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,
   CustomMinimumSize=new(width,0),VerticalAlignment=VerticalAlignment.Center,MouseFilter=Control.MouseFilterEnum.Ignore};
  label.AddThemeFontSizeOverride("font_size",size);label.AddThemeColorOverride("font_color",new Color(color));return label;
 }
 public readonly Button Hit;
 readonly Label person=Line(25,165,"fff0c5"),trait=Line(21,0,"f3f0e9"),cost=Line(26,83,"ffda7d"),action=Line(20,162,"ffda7d");
 readonly TextureRect coin;
 public RosterRow(int id,Texture2D avatar,Texture2D gold){
  Hit=new Button{Name="Member"+id,CustomMinimumSize=new(1020,76),FocusMode=Control.FocusModeEnum.All};
  foreach(var key in new[]{"normal","hover","pressed","focus"}){
   Hit.AddThemeStyleboxOverride(key,Frame(key switch{"normal"=>"20212b","hover"=>"343345","pressed"=>"543334",_=>"00000000"},key switch{"normal"=>"393641","focus"=>"ffe0a5",_=>"bb8859"}));
  }
  var row=new HBoxContainer{MouseFilter=Control.MouseFilterEnum.Ignore};
  Hit.AddChild(row);row.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect,margin:9);
  row.AddThemeConstantOverride("separation",11);
  TextureRect Image(Texture2D tex,int size)=>new(){Texture=tex,CustomMinimumSize=new(size,size),
    ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Ignore};
  var portrait=Image(avatar,58);row.AddChild(portrait);Noel.Portrait(portrait,()=>id==7||avatar is AtlasTexture?271:Noel.Recruit+id);row.AddChild(person);person.Text=Flight.Names[id];
  trait.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
  trait.Text=Flight.Traits[id];row.AddChild(trait);
  cost.HorizontalAlignment=HorizontalAlignment.Right;
  action.HorizontalAlignment=HorizontalAlignment.Center;
  coin=Image(gold,32);coin.Name="Gold";cost.Name="Amount";action.Name="Action";
  row.AddChild(coin);row.AddChild(cost);row.AddChild(action);
 }
 public void Show(HireQuote q,string status,bool active,bool enabled,bool selected,string help){
  coin.Visible=!q.Hired&&coin.Texture!=null;
  cost.Text=q.Hired?"":q.Price+(coin.Visible?"":T(" 金"));
  cost.Modulate=q.Eligible?Colors.White:new Color("ff8888");
  action.Text=status;action.AddThemeColorOverride("font_color",new Color(selected?"fff7cf":active?"8edbc4":enabled?"ffce7b":"b8afae"));
  Hit.TooltipText=person.Text+(q.Hired?"":" · "+q.Price+T(" 金")+" · "+q.Summary)+"\n"+help;
  Hit.AddThemeStyleboxOverride("normal",Frame(selected?"403137":active?"1c2c32":"20212b",selected?"d9aa65":active?"436165":"393641"));
 }
}