namespace WhiteHawk;

// A read-only window onto the live pile, in the same order as Mill and ScoutTop.
// No card moves, RNG calls, queued actions or saved combat state.
public sealed class SoniaSight {
 public const int Depth=3;
 readonly CardModel[] seen=new CardModel[Depth];
 readonly int[] levels=new int[Depth];
 readonly string[] titles=new string[Depth];
 readonly bool[] traps=new bool[Depth];
 string locale;
 public string TitleAt(int i)=>titles[i];
 public bool AmbushAt(int i)=>traps[i];
 public string Heading=>locale switch{
  "zhs"=>"索妮娅 · 抽牌堆顶","zht"=>"索妮婭 · 抽牌堆頂","jpn"=>"ソーニャ · 山札の上",
  "kor"=>"소냐 · 뽑을 카드 더미 맨 위","fra"=>"Sonia · Haut de la pioche",
  "deu"=>"Sonia · Oben auf dem Ziehstapel","esp" or "spa"=>"Sonia · Parte superior del mazo de robo",
  "ptb"=>"Sonia · Topo da pilha de compra","ita"=>"Sonia · Cima del mazzo di pesca",
  "pol"=>"Sonia · Wierzch stosu dobierania","rus"=>"Соня · Верх стопки добора",
  "tur"=>"Sonia · Çekme destesinin üstü","ara"=>"سونيا · أعلى كومة السحب",
  "tha"=>"โซเนีย · บนสุดของกองจั่ว","ind"=>"Sonia · Bagian atas tumpukan tarik",
  _=>"Sonia · Top of the draw pile"
 };
 public bool Read(IReadOnlyList<CardModel> cards){
  string language=HawkText.Locale;
  bool changed=language!=locale;
  for(int i=0;i<Depth;i++){
   var card=i<(cards?.Count??0)?cards[i]:null;
   int level=card?.CurrentUpgradeLevel??0;
   if(language==locale&&ReferenceEquals(card,seen[i])&&level==levels[i])continue;
   seen[i]=card;levels[i]=level;
   traps[i]=card is FalconCard fc&&CrimsonEgg.Trap(fc.Key)!=null;
   titles[i]=card switch{
    null=>"—",
    FalconCard hawk=>hawk.Label+(hawk.IsUpgraded?"+":""),
    _=>card.Title
   };
   changed=true;
  }
  locale=language;
  return changed;
 }
}

public partial class CrimsonEgg {
 void MakeSonia(Control box){
  if(!Light)return;
  var strip=new Panel{Name="SoniaSight",Position=new(0,120),Size=new(424,44),MouseFilter=Control.MouseFilterEnum.Pass};
  strip.AddThemeStyleboxOverride("panel",Ink("111723fa","807456"));
  box.AddChild(strip);
  // Ignore the source's intrinsic minimum before assigning the portrait.
  // Otherwise Godot retains a 256 px child inside the 44 px forecast.
  strip.ClipContents=true;
  strip.AddChild(new TextureRect{Name="Sonia",ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
   StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,Texture=Art.Tex("sonia"),Position=new(7,6),Size=new(32,32),
   MouseFilter=Control.MouseFilterEnum.Ignore});
  var names=new Label[SoniaSight.Depth];
  for(int i=0;i<names.Length;i++){
   int x=45+i*125;
   var number=Line(strip,new(x,5),new(15,34),15);
   number.Text=(i+1).ToString();number.Modulate=new Color("bcad8a");
   names[i]=Line(strip,new(x+15,5),new(106,34),16);
  }
  var sight=new SoniaSight();
  void UpdateSight(){
   if(!strip.IsInsideTree()||strip.IsQueuedForDeletion())return;
   var pile=Owner.PlayerCombatState?.DrawPile;
   strip.Visible=Light&&pile!=null;
   if(!strip.Visible||!sight.Read(pile.Cards))return;
   string hint=sight.Heading;
   for(int i=0;i<names.Length;i++){
    bool trap=sight.AmbushAt(i);
    string title=sight.TitleAt(i);
    names[i].Modulate=new Color(trap?"ffda85":"e3ebfa");
    Fit(names[i],(trap?"◆ ":"")+title,16);
    hint+="\n"+(i+1)+"  "+title+(trap?"  ◆ "+HawkText.T("伏击"):"");
   }
   strip.TooltipText=hint;
  }
  // Reordering and upgrades can change a forecast without changing pile membership.
  // A HUD-owned timer also catches these changes and dies with the tray.
  var watch=new Godot.Timer{Name="SoniaWatch",WaitTime=.06,Autostart=true};
  watch.Timeout+=UpdateSight;strip.AddChild(watch);UpdateSight();
 }
}
