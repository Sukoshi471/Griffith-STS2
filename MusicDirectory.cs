using MegaCrit.Sts2.Core.Modding;
using static WhiteHawk.HawkText;
namespace WhiteHawk;
public partial class CrimsonEgg {
 internal sealed partial class HawkPlayer {
  static readonly Dictionary<string,string[]> words=new(){
   ["zhs"]=["曲目目录","随包","本机","搜索曲名或文件夹","全部","播放所选","指定","清除","危机曲","低血量","跟随","未找到指定曲目","商店","火堆","精英","首领","日蚀","神之手","由其他模组处理","收藏","收藏循环","取消收藏","选中曲目后，点「收藏」加入歌单。","未找到匹配的曲目","未能保存收藏"],
   ["zht"]=["曲目目錄","隨附","本機","搜尋曲名或資料夾","全部","播放所選","指定","清除","危機曲","低生命","跟隨","找不到曲目","商店","營火","精英","頭目","日蝕","神之手","其他模組處理","收藏","收藏循環","取消收藏","選取曲目後，按「收藏」加入歌單。","沒有符合的曲目","無法儲存收藏"],
   ["eng"]=["Tracks","Bundled","Local","Search title or folder","All","Play selected","Assign","Clear","Crisis","Low HP","Follow","Track missing","Shop","Rest","Elite","Boss","Eclipse","God Hand","Other mod","Favorites","Loop favorites","Remove star","Select a track and add it to Favorites.","No matches","Could not save favorites"],
   ["deu"]=["Titelliste","Paket","Lokal","Titel oder Ordner suchen","Alle","Abspielen","Zuweisen","Löschen","Krise","Wenig LP","Folgen","Titel fehlt","Laden","Rast","Elite","Boss","Finsternis","Gotteshand","Andere Mod","Favoriten","Favoriten-Loop","Entfernen","Titel wählen und als Favorit markieren.","Keine Treffer","Speichern fehlgeschlagen"],
   ["ara"]=["الأغاني","مدمجة","محلية","ابحث بالعنوان أو المجلد","الكل","شغّل المحدد","تعيين","مسح","الخطر","صحة قليلة","متابعة","الأغنية مفقودة","متجر","راحة","نخبة","زعيم","الكسوف","يد الإله","تعديل آخر","المفضلة","تكرار المفضلة","إزالة","اختر أغنية وأضفها إلى المفضلة.","لا نتائج","تعذّر الحفظ"],
   ["jpn"]=["曲目一覧","同梱","ローカル","曲名・フォルダを検索","全曲","選択曲を再生","指定","解除","危機","HP低下","追従","曲なし","商店","休憩","強敵","ボス","蝕","ゴッドハンド","他のMod","お気に入り","お気に入り順","解除","曲を選んでお気に入りに追加してください。","該当する曲なし","お気に入りの保存に失敗"],
   ["kor"]=["곡 목록","기본","로컬","제목 또는 폴더 검색","전체","선택 재생","지정","해제","위기","낮은 HP","따라가기","곡 없음","상점","휴식","정예","보스","일식","갓 핸드","다른 모드","즐겨찾기","즐겨찾기 반복","즐겨찾기 해제","곡을 선택해 즐겨찾기에 추가하세요.","검색 결과 없음","즐겨찾기 저장 실패"],
   ["fra"]=["Titres","Inclus","Local","Chercher titre ou dossier","Tous","Écouter","Associer","Effacer","Danger","PV bas","Suivre","Titre absent","Boutique","Repos","Élite","Boss","Éclipse","Main de Dieu","Autre mod","Favoris","Boucle favoris","Retirer","Choisissez un titre à ajouter aux favoris.","Aucun résultat","Échec de sauvegarde"],
   ["ita"]=["Brani","Inclusi","Locali","Cerca titolo o cartella","Tutti","Riproduci","Assegna","Rimuovi","Crisi","Pochi PS","Segui","Brano assente","Negozio","Riposo","Élite","Boss","Eclissi","Mano di Dio","Altra mod","Preferiti","Ripeti preferiti","Rimuovi","Scegli un brano e aggiungilo ai preferiti.","Nessun risultato","Salvataggio non riuscito"],
   ["spa"]=["Canciones","Incluidas","Locales","Buscar título o carpeta","Todo","Reproducir","Asignar","Borrar","Crisis","Poca vida","Seguir","Sin pista","Tienda","Descanso","Élite","Jefe","Eclipse","Mano de Dios","Otro mod","Favoritos","Repetir favoritos","Quitar","Elige un tema y añádelo a favoritos.","Sin resultados","Error al guardar"],
   ["ind"]=["Daftar lagu","Bawaan","Lokal","Cari judul atau folder","Semua","Putar","Pilih","Hapus","Krisis","HP rendah","Ikuti","Lagu hilang","Toko","Istirahat","Elite","Bos","Gerhana","Tangan Tuhan","Mod lain","Favorit","Ulang favorit","Hapus","Pilih lagu lalu tambahkan ke favorit.","Tidak ada hasil","Gagal menyimpan"],
   ["pol"]=["Utwory","W pakiecie","Lokalne","Szukaj tytułu lub folderu","Wszystkie","Odtwórz","Przypisz","Usuń","Kryzys","Niskie PŻ","Śledź","Brak utworu","Sklep","Odpoczynek","Elita","Boss","Zaćmienie","Ręka Boga","Inny mod","Ulubione","Pętla ulubionych","Usuń","Wybierz utwór i dodaj do ulubionych.","Brak wyników","Błąd zapisu"],
   ["ptb"]=["Faixas","Inclusas","Locais","Buscar título ou pasta","Todas","Tocar","Atribuir","Limpar","Crise","Vida baixa","Seguir","Sem faixa","Loja","Descanso","Elite","Chefe","Eclipse","Mão de Deus","Outro mod","Favoritos","Repetir favoritos","Remover","Escolha uma faixa e adicione aos favoritos.","Sem resultados","Erro ao salvar"],
   ["rus"]=["Музыка","Встроено","Локально","Поиск по названию или папке","Все","Слушать","Назначить","Сброс","Кризис","Мало ОЗ","Следовать","Нет трека","Магазин","Отдых","Элита","Босс","Затмение","Длань Бога","Другой мод","Избранное","По избранному","Убрать","Добавьте композицию в избранное.","Ничего не найдено","Ошибка сохранения"],
   ["tha"]=["รายการเพลง","ในชุด","ในเครื่อง","ค้นหาชื่อหรือโฟลเดอร์","ทั้งหมด","เล่นเพลง","กำหนด","ล้าง","วิกฤต","HP ต่ำ","ติดตาม","ไม่พบเพลง","ร้านค้า","พัก","ชั้นยอด","บอส","คราส","หัตถ์พระเจ้า","ม็อดอื่น","รายการโปรด","วนเพลงโปรด","เอาออก","เลือกเพลงและเพิ่มลงในรายการโปรด","ไม่พบเพลง","บันทึกไม่ได้"],
   ["tur"]=["Parçalar","Pakette","Yerel","Başlık veya klasör ara","Tümü","Çal","Ata","Sil","Kriz","Düşük can","Takip","Parça yok","Dükkan","Dinlen","Seçkin","Baş düşman","Tutulma","Tanrı Eli","Diğer mod","Favoriler","Favorileri çal","Kaldır","Parçayı seçip favorilere ekleyin.","Sonuç yok","Kayıt başarısız"],
  };
  static string M(int n)=>words.GetValueOrDefault(Locale=="esp"?"spa":Locale,words["eng"])[n];
  static string Reason(string key)=>key switch{
   "Shop"=>M(12),"Rest"=>M(13),"Elite"=>M(14),"Boss"=>M(15),"Eclipse"=>M(16),"GodHand"=>M(17),
   "Hawk"=>T("鹰之团"),"Zodd"=>Flight.Names[7],"Crisis"=>M(8),"Camp"=>M(12)+" / "+M(13),
   "Falcon"=>T("新生鹰之团"),"Femto"=>T("费蒙特"),_=>key
  };
  const int FavoritesMode=4;
  const string FavoritesFile="music-favorites-v1.txt";
  readonly MusicFavorites favorites=new();
  readonly Button star=new(){Name="Favorite"};
  readonly MusicRoute router=new();
  int FavoriteStep(int at=-1,int direction=1)=>favorites.Step(library,at,direction,router.Broken);
  void StarLabel(){
   bool on=favorites.Has(selected);
   star.Text=(on?"★  ":"☆  ")+(on?M(21):M(19));
   star.Modulate=on?new Color("ffdb91"):Colors.White;
  }
  void ToggleFavorite(){
   if(star.Disabled||closed||!loaded||!favorites.Toggle(selected))return;
   try{
    if(data?.WriteText(FavoritesFile,favorites.Pack())!=true)throw new InvalidOperationException("Write failed");
    if(issue==M(24))issue="";
   }
   catch(Exception ex){
    favorites.Toggle(selected);issue=M(24);ShowReason();GD.PushWarning("[Griffith] favorites "+ex.Message);return;
   }
   RefreshList();
  }
  void CheckFavorites(){
   bool empty=FavoriteStep()<0;
   if(empty&&mode.Selected==FavoritesMode){
    mode.Select(0);SaveOptions();
    if(enabled||loading||voice.Stream!=null)Stop();
   }
   mode.SetItemDisabled(FavoritesMode,empty);
  }
  readonly PanelContainer drawer=new(){Name="MusicDirectory",Visible=false,CustomMinimumSize=new(514,522)};
  readonly OptionButton source=new(){Name="Source"},slot=new(){Name="Scene"};
  readonly ItemList list=new(){Name="Catalogue",AllowReselect=true,MaxColumns=1,AutoHeight=false,FixedColumnWidth=450,ClipContents=true};
  readonly LineEdit find=new(){Name="Query",ClearButtonEnabled=true};
  readonly Label state=new(){Name="NowPlaying",ClipText=true},binding=new(){Name="Assignment",ClipText=true};
  readonly Button browse=new(){Name="Browse",ClipText=true},choose=new(){Name="Pick"},assign=new(){Name="Assign"};
  readonly CheckButton crisis=new(){Name="LowHP"};
  int[] visible=[];
  bool external;
  string selected="",issue="";
  string Slot=>MusicRoute.Slots[Math.Max(0,slot.Selected)];
  int Selection()=>Array.FindIndex(library,t=>t.Path==selected);
  void ShowReason(){
   if(!GodotObject.IsInstanceValid(browse)||!browse.IsInsideTree())return;
   string now=mode.Selected==3&&enabled?M(10)+" · "+Reason(scene):voice.StreamPaused?T("暂停"):enabled?T("播放"):T("停止");
   browse.Text=M(0)+"   ›    "+(issue!=""?issue:now);
   state.Text=now+"     "+(issue!=""?issue:info.Text);
   state.TooltipText=state.Text;
   string path=router.Bound.GetValueOrDefault(Slot);
   int idx=router.Choose(library,Slot,out bool missing);
   binding.Text=Reason(Slot)+"   →   "+(missing?M(11)+"  ·  ":"")+(idx>=0?library[idx].Title:"—");
   binding.TooltipText=path??binding.Text;
  }
  void RefreshList(bool keep=true){
   if(!GodotObject.IsInstanceValid(browse)||!browse.IsInsideTree())return;
   if(!keep)selected=current;
   CheckFavorites();
   visible=source.Selected==3?favorites.Filter(library,find.Text):MusicRoute.Filter(library,find.Text,source.Selected);
   list.Clear();int pick=-1;
   for(int j=0;j<visible.Length;j++){
    var t=library[visible[j]];
    string label=HawkPlaylist.Supported(t.Path)?M(2)+" · "+t.Path[6..]:M(1)+" · "+t.Title;
    list.AddItem((t.Path==current?"▶  " :"    ")+(favorites.Has(t.Path)?"★  ":"")+label);list.SetItemTooltip(j,label);
    if(t.Path==selected)pick=j;
   }
   if(pick<0&&visible.Length>0)pick=0;
   star.Disabled=choose.Disabled=assign.Disabled=pick<0;
   if(pick<0){
    selected="";
    list.AddItem(source.Selected==3&&string.IsNullOrWhiteSpace(find.Text)?M(22):M(23));
    list.SetItemSelectable(0,false);
   }
   if(pick>=0){list.Select(pick);list.EnsureCurrentIsVisible();selected=library[visible[pick]].Path;}
   StarLabel();ShowReason();
  }
  void SaveRoute(){
   try{if(loaded&&!closed)data?.WriteText("music-route-v1.txt",router.Pack());}
   catch(Exception ex){GD.PushWarning("[Griffith] music route "+ex.Message);}
   if(enabled&&mode.Selected==3)Follow();ShowReason();
  }
  void PlaceDrawer(){
   var v=Area()/dock.Scale;var home=dock.Position/dock.Scale;
   var edge=home+box.Position;
   float x=edge.X>=drawer.Size.X+8?edge.X-drawer.Size.X-8:edge.X+box.Size.X+8;
   drawer.Position=new Vector2(x,edge.Y).Clamp(Vector2.One*4,(v-drawer.Size-Vector2.One*4).Max(Vector2.One*4))-home;
  }
  void Directory(){
   try{router.Restore(data?.ReadText("music-route-v1.txt"));}catch(Exception){router.Restore(null);}
   try{favorites.Restore(data?.ReadText(FavoritesFile));}catch(Exception){favorites.Restore(null);}
   external=ModManager.Mods?.Any(m=>m.state==ModLoadState.Loaded&&m.manifest?.id=="RainieLove")==true;
   tracks.Hide();browse.Position=tracks.Position;browse.Size=tracks.Size;box.AddChild(browse);
   browse.AddThemeFontSizeOverride("font_size",18);browse.TooltipText=M(0);
   foreach(var child in box.GetChildren().OfType<BaseButton>())child.FocusMode=Control.FocusModeEnum.All;
   dock.AddChild(drawer);
   var panel=new StyleBoxFlat{BgColor=new("15141dfd"),BorderColor=new("ac8b59"),ContentMarginBottom=16,ContentMarginTop=14,ContentMarginLeft=16,ContentMarginRight=16};
   panel.SetBorderWidthAll(2);panel.SetCornerRadiusAll(9);drawer.AddThemeStyleboxOverride("panel",panel);
   var content=new VBoxContainer();content.AddThemeConstantOverride("separation",9);drawer.AddChild(content);
   void CloseDirectory(){drawer.Hide();if(box.Visible)browse.GrabFocus();}
   void Configure(Control c){
    c.AddThemeFontSizeOverride("font_size",18);
    c.GuiInput+=e=>{if(e.IsActionPressed("ui_cancel")||e is InputEventKey{Keycode:Key.Escape,Pressed:true}){
     c.AcceptEvent();CloseDirectory();
    }};
   }
   HBoxContainer Row(params Control[] cells){
    var row=new HBoxContainer();row.AddThemeConstantOverride("separation",9);content.AddChild(row);
    foreach(var cell in cells){row.AddChild(cell);Configure(cell);cell.CustomMinimumSize=new(cell.CustomMinimumSize.X,38);}
    cells[0].SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;return row;
   }
   Button Cmd(string key,string text,Action action){
    var b=new Button{Name=key,Text=text,CustomMinimumSize=new(84,38)};
    b.Pressed+=action;return b;
   }
   var head=new Label{Text=M(0),Modulate=new Color("ffdb99")};
   star.Pressed+=ToggleFavorite;star.CustomMinimumSize=new(125,38);
   Row(head,star,Cmd("CloseList","×",CloseDirectory));head.AddThemeFontSizeOverride("font_size",24);
   find.PlaceholderText=M(3);find.ExpandToTextLength=false;
   source.AddItem(M(4));source.AddItem(M(1));source.AddItem(M(2));source.AddItem(M(19));Row(find,source);
   Configure(list);list.CustomMinimumSize=new(0,192);list.SizeFlagsVertical=Control.SizeFlags.ExpandFill;
   list.AddThemeConstantOverride("v_separation",10);content.AddChild(list);
   choose.Text=M(5);choose.CustomMinimumSize=new(135,38);
   state.Modulate=new Color("efd299");Row(state,choose);
   foreach(string s in MusicRoute.Slots)slot.AddItem(Reason(s));
   slot.FitToLongestItem=false;slot.ClipText=true;
   assign.Text=M(6);assign.CustomMinimumSize=new(92,38);
   Row(slot,assign,Cmd("Forget",M(7),()=>{router.Bound.Remove(Slot);SaveRoute();}));
   Configure(binding);content.AddChild(binding);
   crisis.Text=external?M(18):M(8)+"   ≤25%  /  ≥40%";
   crisis.Disabled=external;crisis.ButtonPressed=!external&&router.OptIn;
   crisis.TooltipText=M(9)+" · "+T("跟随场景");
   Row(crisis,Cmd("Follow",T("跟随场景"),()=>{mode.Select(3);SaveOptions();Follow();}));
   crisis.Toggled+=on=>{router.OptIn=on;SaveRoute();};
   slot.ItemSelected+=_=>ShowReason();
   find.TextChanged+=_=>RefreshList();source.ItemSelected+=_=>RefreshList();
   list.ItemSelected+=j=>{if(j>=0&&j<visible.Length){selected=library[visible[j]].Path;StarLabel();}};
   void PickRow(){int i=Selection();if(i>=0&&!choose.Disabled)Pick(i);}
   list.ItemActivated+=j=>{if(j>=0&&j<visible.Length)Pick(visible[j]);};
   choose.Pressed+=PickRow;
   assign.Pressed+=()=>{if(Selection()>=0&&!assign.Disabled){router.Bound[Slot]=selected;SaveRoute();}};
   browse.Pressed+=()=>{
    if(drawer.Visible){CloseDirectory();return;}
    drawer.Show();RefreshList(false);PlaceDrawer();list.GrabFocus();
   };
   drawer.Resized+=PlaceDrawer;
   box.VisibilityChanged+=()=>{if(!box.Visible)drawer.Hide();};
   handle.FocusMode=Control.FocusModeEnum.All;
   handle.GuiInput+=e=>{if(e.IsActionPressed("ui_accept")){
    handle.AcceptEvent();if(library.Length==0)Scan();box.Visible=!box.Visible;Place();if(box.Visible)browse.GrabFocus();
   }};
  }
 }
}