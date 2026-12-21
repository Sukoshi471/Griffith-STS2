namespace WhiteHawk;
public partial class CrimsonEgg {
 internal static string ResetRule=>HawkText.T("恢复已用掉的常规协同次数。仍需满足触发条件，不会立刻行动，也不会重置誓约或清除行动记录。");
 public int ResetTargets(bool all)=>Team&spent&(all?-1:1<<Lead(0));
 public string ResetPreview(bool all){
  int mask=ResetTargets(all);
  if(!all&&!VanguardOnField)return ReserveNotice;
  return mask==0?HawkText.T("当前没有需要恢复的同伴。"):HawkText.T("恢复协同")+" → "+NamesFor(mask);
 }
 static string NamesFor(int mask)=>string.Join(" · ",Enumerable.Range(0,12).Where(i=>(mask&(1<<i))!=0).Select(i=>Flight.Names[i]));
 public string AllyStatus(int id){
  bool used=Used(id);
  string text=Flight.Names[id]+"   "+(used?"◇ ":"◆ ")+HawkText.T(used?"常规已用":"常规可用");
  if(!used&&(acted&(1<<id))!=0)text+="  ·  "+HawkText.T("本回合已行动");
  return text;
 }
 static string ChaseReadout(ChasePlan chase){
  string amount=chase.SwordBonus>0?$"({chase.BaseDamage}+{chase.SwordBonus})":chase.DamagePerHit.ToString();
  return amount+" × "+chase.Hits;
 }
 public string AllyBase(int id){
  string text=Flight.Traits[id];
  if(id is 0 or 7){
   var chase=NextChase();
   text+="   "+HawkText.T("基础 ")+ChaseReadout(chase);
   if(this is AwakenedEgg)text+="\n"+HawkText.T("觉醒的霸王之卵")+"  ·  ×"+(chase.Hits-1)+" → ×"+chase.Hits;
  }
  if(id==1)text+="  →  "+(5+Flight.Rank(Captain+1));
  if(id==2)text+="  →  "+SupportDamage(id,Scout+1);
  return text;
 }
 public string AllyChange(int id){
  if(id>=7){
   int k=id-7;
   string progress=War.Changed(id)?"◆ "+HawkText.T("已解放"):Light?Flight.Tasks[k]+" "+War.Counts[k]+"/"+Campaign.Limits[k]:HawkText.T("第三幕 · 每战")+" · "+Flight.Requirement(id);
   return progress+"  →  "+Flight.Forms[k]+"\n＋ "+Flight.Gifts[k]+(id==11?HawkText.T("。调兵不算弃牌。"):"");
  }
  if(!Sworn(id))return "";
  string state=VowSpent(id)?"  ✓ "+HawkText.T("本回合已触发"):id==1?"  "+Math.Min(15,vowBlock)+"/15":"";
  return HawkText.T("\n誓约 · ").TrimStart()+VowNames[id]+state+"\n＋ "+Vows[id];
 }
 Panel guide;
 Button guideButton;
 Label guideHead,guideFoot;
 Label[] guideLabels;
 string restored;
 ulong restoredUntil;
 void ShowRestored(int mask){
  if(mask==0||!GodotObject.IsInstanceValid(panel))return;
  renewedPortraits=mask;renewedUntil=Time.GetTicksMsec()+1100;
  NotifyBand(HawkText.T("恢复协同")+" · "+NamesFor(mask),2300);
 }
 void NotifyBand(string message,ulong duration){
  if(!GodotObject.IsInstanceValid(panel))return;
  restored=message;
  restoredUntil=Time.GetTicksMsec()+duration;
 }
 void MakeGuide(Control root,Control box){
  guideButton=new Button{Name="Synergy",Text=HawkText.T("协同")+"  ▸",Position=new(183,48),Size=new(86,28),ClipText=true,FocusMode=Control.FocusModeEnum.None};
  guideButton.TooltipText=HawkText.T("点击头像查看协同详情");
  Gild(guideButton,14);box.AddChild(guideButton);
  guide=new Panel{Name="CompanionGuide",Visible=false,Size=new(510,470),MouseFilter=Control.MouseFilterEnum.Stop};
  guide.AddThemeStyleboxOverride("panel",Ink("10131afa","ba955d"));root.AddChild(guide);
  guideHead=Line(guide,new(17,7),new(436,35),19);guideHead.Modulate=new Color("ffda85");
  var close=new Button{Text="×",Position=new(460,6),Size=new(38,34),FocusMode=Control.FocusModeEnum.None};
  Gild(close,20);guide.AddChild(close);
  var scroll=new ScrollContainer{Position=new(16,48),Size=new(483,407),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
  guide.AddChild(scroll);
  var list=new VBoxContainer{CustomMinimumSize=new(456,0),SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
  list.AddThemeConstantOverride("separation",6);scroll.AddChild(list);
  Label Add(int font,string tint){
   var label=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=Control.MouseFilterEnum.Ignore,Modulate=new Color(tint)};
   label.AddThemeFontSizeOverride("font_size",font);list.AddChild(label);return label;
  }
  guideLabels=new Label[9];
  for(int j=0;j<3;j++){
   guideLabels[3*j]=Add(19,"ffda85");guideLabels[3*j+1]=Add(17,"fff6e2");guideLabels[3*j+2]=Add(16,"9bdddf");
  }
  list.AddChild(new HSeparator());guideFoot=Add(15,"cdc6b8");
  void Toggle(){
   guide.Visible=!guide.Visible;
   guideButton.Text=HawkText.T("协同")+(guide.Visible?"  ◂":"  ▸");
   guideButton.TooltipText=guide.Visible?"":HawkText.T("点击头像查看协同详情");
   if(box.GetNodeOrNull<Panel>("SoniaSight") is {} sight)sight.Visible=!guide.Visible;
   if(guide.Visible){scroll.ScrollVertical=0;guide.MoveToFront();}
   PaintHud();
  }
  close.Pressed+=Toggle;guideButton.Pressed+=Toggle;
  foreach(var face in faces)face.GuiInput+=ev=>{
   if(ev is InputEventMouseButton m&&m.Pressed&&m.ButtonIndex==MouseButton.Left){Toggle();face.AcceptEvent();}
  };
 }
 public static Vector2 GuideDock(Vector2 bounds,Vector2 origin,float k){
  float x=origin.X+434*k;
  if(x+510*k>bounds.X)x=origin.X-520*k;
  return new(Math.Clamp(x,0,Math.Max(0,bounds.X-510*k)),Math.Clamp(origin.Y>bounds.Y*.5f?origin.Y-475*k:origin.Y,0,Math.Max(0,bounds.Y-475*k)));
 }
 void PaintGuide(){
  if(!GodotObject.IsInstanceValid(guide)||!guide.Visible)return;
  string title=HawkText.T(Dark?"新生鹰之团":"鹰之团")+"   ·   "+HawkText.T("协同")+"   "+TeamCount+"/3";
  if(Defiant)title+="   ·   "+HawkText.T("接力 ")+Math.Min(3,manual)+"/3";
  Fit(guideHead,title,19);
  int n=0;
  for(int id=0;id<12&&n<9;id++)if(Has(id)){
   var h=guideLabels[n++];
   h.Visible=true;h.Text=AllyStatus(id);h.Modulate=new Color(Used(id)?"b5ac9c":"ffda85");
   var body=guideLabels[n++];body.Visible=true;body.Text=AllyBase(id);
   var change=guideLabels[n++];change.Text=AllyChange(id);change.Visible=change.Text.Length>0;
   change.Modulate=new Color(War.Changed(id)?"ffb369":"9bdddf");
  }
  while(n<9)guideLabels[n++].Hide();
  string route=Defiant?GuardReadout+"\n"+SideBySide.Compact:Dark?HawkText.T("每回合额外获得1能量并调兵1。每战开局获得1次扭曲，第三幕可解放使徒真身。"):"";
  guideFoot.Text=(route.Length>0?route+"\n":"")+(VanguardOnField?"":ReserveNotice+"\n")+HawkText.T("上阵同伴满足各自条件时协同，每回合各一次。全队指所有上阵同伴。额外行动不消耗常规次数。")+"\n"+ResetRule;
 }
}
