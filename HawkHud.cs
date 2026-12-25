namespace WhiteHawk;
public partial class CrimsonEgg {
 Control panel;
 Label focus,track;
 readonly TextureRect[] faces=new TextureRect[3],seals=new TextureRect[3];
 readonly Label[] marks=new Label[3];
 static StyleBoxFlat Ink(string fill,string edge,int width=1){
  var s=new StyleBoxFlat{BgColor=new Color(fill),BorderColor=new Color(edge),AntiAliasing=true};
  s.SetBorderWidthAll(width);s.SetCornerRadiusAll(3);return s;
 }
 static void Gild(Button b,int size=16){
  b.AddThemeStyleboxOverride("normal",Ink("211e1cfa","9a7646"));
  b.AddThemeStyleboxOverride("hover",Ink("463628","f1ce89"));
  b.AddThemeStyleboxOverride("pressed",Ink("581f22","d89166"));
  b.AddThemeStyleboxOverride("disabled",Ink("161619","463d32"));
  b.AddThemeColorOverride("font_color",new Color("f3d397"));
  b.AddThemeFontSizeOverride("font_size",size);
 }
 static Label Line(Control root,Vector2 pos,Vector2 size,int font){
  var l=new Label{Position=pos,Size=size,MouseFilter=Control.MouseFilterEnum.Ignore,
   VerticalAlignment=VerticalAlignment.Center,TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis,ClipText=true};
  l.AddThemeFontSizeOverride("font_size",font);root.AddChild(l);return l;
 }
 static void Fit(Label label,string text,int max){
  if(label.Text==text)return;
  label.Text=text;
  var font=label.GetThemeFont("font");
  int sz=max;
  while(sz>13&&font.GetStringSize(text,fontSize:sz).X>label.Size.X-2)sz--;
  label.AddThemeFontSizeOverride("font_size",sz);
 }
 static readonly (int x,int y,int w)[] Crops=[(117,2,53),(100,0,60),(103,0,60),(265,0,425),(32,3,57),(21,29,57),(30,6,58),(26,0,66),(28,0,65),(41,10,53),(33,7,64),(43,9,61)];
 static AtlasTexture Bust(int i){
  if(i==7&&Camp.PortraitIcon(i) is AtlasTexture face)return face;
  var (x,y,w)=Crops[i];var t=Art.Tex("ally"+i);
  return new AtlasTexture{Atlas=t,Region=new Rect2(x,y,w,w*1.25f),FilterClip=true};
 }
 public static float OrderScale(float w,float h)=>Math.Min(1f,Math.Min(w/1950,h/1130));
 static Vector2? preferredDock;
 public static Vector2 OrderDock(float w,float h,float scale,Vector2? preferred){
  var p=preferred??new Vector2(.113f,.747f);
  return new(Math.Clamp(p.X*w,0,Math.Max(0,w-432*scale)),
             Math.Clamp(p.Y*h,0,Math.Max(0,h-88*scale)));
 }
 public static float ClearRelics(float y,float bottom,float scale)=>
  bottom>0?Math.Max(y,bottom+12*scale):y;
 public static Vector2 SightDock(Vector2 bounds,Vector2 origin,float k){
  // Bottom dock shares a horizontal ledge with the orders. The health
  // bar and combatants occupy the space directly above them.
  if(origin.Y<=bounds.Y*.5f)return new(0,86);
  return new(origin.X+858*k<=bounds.X?434:-434,0);
 }
 static float RelicBottom(Control root){
  var inventory=MegaCrit.Sts2.Core.Nodes.NRun.Instance?.GlobalUi?.RelicInventory;
  if(!GodotObject.IsInstanceValid(inventory)||!inventory.IsVisibleInTree())return 0;
  var inverse=root.GetGlobalTransformWithCanvas().AffineInverse();
  float bottom=0;
  foreach(var holder in inventory.RelicNodes){
   if(!GodotObject.IsInstanceValid(holder)||!holder.IsVisibleInTree())continue;
   var rect=(inverse*holder.GetGlobalTransformWithCanvas())*new Rect2(Vector2.Zero,holder.Size);
   if(rect.End.X>0&&rect.Position.X<root.Size.X&&rect.End.Y>0)
    bottom=Math.Max(bottom,rect.End.Y);
  }
  return bottom;
 }
 void MakeHud(Control root){
  var box=new Panel{Name="HawkOrders",Size=new(424,82),MouseFilter=Control.MouseFilterEnum.Pass};
  panel=box;root.AddChild(box);
  var ink=Ink("101115f5","987548");ink.ShadowColor=new Color("000000a8");ink.ShadowSize=6;
  box.AddThemeStyleboxOverride("panel",ink);
  float reserved=0;
  bool dragging=false;
  Vector2 offset=default;
  void Place(){
   var v=root.Size;
   if(v.X<=0||v.Y<=0)return;
   float k=OrderScale(v.X,v.Y);
   var pos=OrderDock(v.X,v.Y,k,preferredDock);
   pos.Y=ClearRelics(pos.Y,reserved,k);
   if(box.GetNodeOrNull<Panel>("SoniaSight") is {} sight)sight.Position=SightDock(v,pos,k);
   box.Scale=new(k,k);box.Position=pos;
   if(GodotObject.IsInstanceValid(guide)){guide.Scale=box.Scale;guide.Position=GuideDock(v,pos,k);}
   if(row!=null&&GodotObject.IsInstanceValid(row)&&row.GetParent()==box){
    float room=v.X/k-16;
    float width=Math.Max(1,row.Size.X);
    float zoom=Math.Min(1,room/width);
    row.Scale=new(zoom,zoom);
    row.Position=new(Math.Min(0,(v.X-box.Position.X)/k-8-width*zoom),pos.Y>v.Y*.5f?-.065f*v.Y/k-8-Math.Max(64,row.Size.Y)*zoom:Light?136:88);
   }
  }
  box.GuiInput+=ev=>{
   if(ev is InputEventMouseButton mb&&mb.ButtonIndex==MouseButton.Left){
    dragging=mb.Pressed&&mb.Position.Y<42&&mb.Position.X>=190;
    if(dragging){
     if(mb.DoubleClick){preferredDock=null;dragging=false;Place();}
     offset=root.GetLocalMousePosition()-box.Position;
     box.AcceptEvent();
    }
   }else if(dragging&&ev is InputEventMouseMotion move){
    if((move.ButtonMask&MouseButtonMask.Left)==0){dragging=false;return;}
    preferredDock=(root.GetLocalMousePosition()-offset)/root.Size;
    Place();box.AcceptEvent();
   }
  };

  void CheckSlots(){
   if(!root.IsInsideTree()||box.IsQueuedForDeletion())return;
   if(renewedPortraits!=0&&Time.GetTicksMsec()>=renewedUntil){renewedPortraits=0;box.QueueRedraw();}
   if(restored!=null&&Time.GetTicksMsec()>=restoredUntil){restored=null;PaintHud();}
   float next=RelicBottom(root);
   if(Math.Abs(next-reserved)<.25f)return;
   reserved=next;Place();
  }
  var watchSlots=new Godot.Timer{WaitTime=.15,Autostart=true};
  watchSlots.Timeout+=()=>{
   if(box.IsQueuedForDeletion())return;
   watchSlots.WaitTime=TickSignals(box)?.033:.15;
   CheckSlots();
  };box.AddChild(watchSlots);
  root.Resized+=Place;box.TreeExiting+=()=>root.Resized-=Place;CheckSlots();Place();
  box.Draw+=()=>{
   box.DrawRect(new Rect2(5,5,414,72),new Color("514333"),false);
   box.DrawRect(new Rect2(6,6,4,70),new Color(Mirrors?"ff5347":"903438"));
   for(int i=0;i<3;i++){
    if(faces[i]?.Visible!=true)continue;
    var r=new Rect2(17+56*i,7,43,51);
    box.DrawRect(r,new Color("362825"));box.DrawRect(r,new Color("ac8c5a"),false);
    RenewBorder(box,i,r);DrawSignals(box,r,i);
    if(faces[i].HasMeta("ally")&&Pledge?.Ally==faces[i].GetMeta("ally").AsInt32())box.DrawRect(r.Grow(1),new Color("86ecff"),false,2);
   }
  };
  for(int i=0;i<3;i++){
   int x=18+56*i;
   faces[i]=new TextureRect{Position=new(x,8),Size=new(41,49),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Pass};
   box.AddChild(faces[i]);Noel.Portrait(faces[i]);
   marks[i]=Line(box,new(x,56),new(41,22),14);marks[i].HorizontalAlignment=HorizontalAlignment.Center;
   seals[i]=new TextureRect{Position=new(x+24,40),Size=new(19,19),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=Control.MouseFilterEnum.Pass};
   box.AddChild(seals[i]);
  }
  focus=Line(box,new(183,3),new(230,24),18);
  track=Line(box,new(183,26),new(230,21),16);track.Modulate=new Color("e3ded0");
  modeButton=new Button{Position=new(275,48),Size=new(126,28),ClipText=true,FocusMode=Control.FocusModeEnum.None};
  Gild(modeButton,15);box.AddChild(modeButton);
  modeButton.Pressed+=()=>{
   if(!Playing)return;
   ManualAmbush=Automatic?1:0;
   if(Automatic)QueueAutomatic();
   Tray();Refresh();
  };
  row=new HBoxContainer{Name="AmbushCards",Position=new(0,124),MouseFilter=Control.MouseFilterEnum.Ignore};
  box.AddChild(row);row.Resized+=Place;Place();
  MakeSonia(box);MakeGuide(root,box);Place();
 }
 void FitMode(){
  var f=modeButton.GetThemeFont("font");
  int sz=15;
  while(sz>12&&f.GetStringSize(modeButton.Text,fontSize:sz).X>modeButton.Size.X-10)sz--;
  modeButton.AddThemeFontSizeOverride("font_size",sz);
 }
 void PaintHud(){
  if(!GodotObject.IsInstanceValid(panel))return;
  int slot=0;
  for(int i=0;i<12&&slot<3;i++)if(Has(i)){
   int j=slot++;var face=faces[j];var badge=seals[j];
   if(!face.HasMeta("ally")||face.GetMeta("ally").AsInt32()!=i){
    face.SetMeta("ally",i);face.Texture=Bust(i);
    if(Sworn(i))badge.Texture=VowArt.Tile("vows",i);
   }
   bool ready=!Used(i);
   face.Visible=marks[j].Visible=true;
   face.Modulate=ready?Colors.White:new Color("807a79");
   face.TooltipText=GodotObject.IsInstanceValid(guide)&&guide.Visible?"":(Pledge?.Ally==i?YouAreMine.Caption+" · ":"")+AllyStatus(i)+"\n"+(i==4?Flight.Hint(i):AllyBase(i))+"\n"+AllyChange(i)+"\n"+HawkText.T("点击头像查看协同详情");
   Fit(marks[j],(ready?"◆":"◇")+(i>=7&&Light?(War.Changed(i)?"★":War.Counts[i-7]+"/"+Campaign.Limits[i-7]):Sworn(i)&&VowSpent(i)?" ✓":""),15);marks[j].Modulate=ready?new Color("ffda85"):new Color("aaa49a");
   badge.Visible=Sworn(i);
   if(badge.Visible){badge.TooltipText=VowArt.Help(i);badge.Modulate=VowSpent(i)?new Color("807878"):Colors.White;}
  }
  for(;slot<3;slot++)faces[slot].Visible=marks[slot].Visible=seals[slot].Visible=false;
  bool chase=Streak>0&&CanAct(0);
  string lead=Mirrors?HawkText.T("因果逆转"):chase?HawkText.T("再打攻击 → 先锋追击"):
   Buff(76)>0&&AttackSignals==2&&VanguardOnField?HawkText.T("铠甲 · 下次攻击追击"):
   Dark?HawkText.F($"扭曲 ×{WarpCharges} → ").TrimEnd(' ','→'):Defiant?HawkText.T("接力 ")+Math.Min(manual,3)+"/3":HawkText.T("鹰之团");
  string stats=Sword(Previous)?HawkText.T("剑技")+"  "+chain.Count+(Buff(55)>0&&!Danced?"/3":"")+"  ·  "+Duel.Find(Previous).Name:
    Dark?WarpStatus():Defiant&&Sworn(1)&&!VowSpent(1)?HawkText.T("指挥")+"  "+Math.Min(vowBlock,15)+"/15":HawkText.T("先锋")+"  "+(VanguardOnField?ChaseReadout(NextChase()):"—");
  if(chase&&Defiant&&!Sword(Previous))stats=HawkText.T("接力 ")+Math.Min(manual,3)+"/3";
  if(Mirrors)stats=HawkText.T("首张手打攻击反弹");
  if(Dark&&!Sword(Previous)&&!chase&&!Mirrors)stats=WarpCharges>0?"→ "+(aimedWarps.TryPeek(out var dest)&&dest.IsAlive?dest.Name:HawkText.T("攻击者")):HawkText.T("先锋")+"  "+(VanguardOnField?ChaseReadout(NextChase()):"—");
  if(Sword(Previous)&&!Mirrors&&track.GetThemeFont("font").GetStringSize(stats,fontSize:13).X>212)stats=stats[(stats.IndexOf("  ",StringComparison.Ordinal)+2)..];
  if(!Mirrors&&restored!=null&&Time.GetTicksMsec()<restoredUntil)stats=restored;
  if(!Mirrors&&renewKey!=0)stats=ResetPreview(renewKey==22);
  Fit(focus,lead,18);Fit(track,stats,16);
  focus.Modulate=Mirrors?new Color("ff8474"):new Color("f3d397");
  panel.TooltipText=GodotObject.IsInstanceValid(guide)&&guide.Visible?"":lead+"\n"+stats+"\n"+BandReadout()+(Mirrors?"\n"+HawkText.T("现在手动打出这张牌，攻击将转向自己。伏击与同伴行动不受影响。"):"");
  modeButton.Text=(Automatic?HawkText.T("伏击 · 自动"):HawkText.T("伏击 · 手动"))+"   ×"+Pending+(firedCount>0?"   ✓"+firedCount:"");
  if(modeButton.GetThemeFont("font").GetStringSize(modeButton.Text,fontSize:12).X>116)
   modeButton.Text="×"+Pending+" · "+(Automatic?HawkText.T("伏击 · 自动"):HawkText.T("伏击 · 手动"));
  RefreshSignals();FitMode();PaintGuide();panel.QueueRedraw();
 }
}
