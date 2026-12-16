& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 function Assert-Sonia($condition,$message){if(!$condition){throw "Sonia: $message"}}
 $lang=[WhiteHawk.HawkText].GetField('Preview',40)
 $saved=$lang.GetValue($null)
 try{
  $lang.SetValue($null,'zhs')
  $s=[WhiteHawk.SoniaSight]::new()
  $p=[MegaCrit.Sts2.Core.Entities.Cards.CardPile]::new([MegaCrit.Sts2.Core.Entities.Cards.PileType]::Draw)
  $cards=@(0,3,7,8|ForEach-Object {$x.StartingDeck[$_].ToMutable()})
  Assert-Sonia ($s.Read($p.Cards) -and $s.TitleAt(0) -eq '—' -and !$s.AmbushAt(2)) 'empty pile'
  foreach($c in $cards){
   $p.AddInternal($c,$p.Cards.Count,$false)
   $changed=$s.Read($p.Cards)
   Assert-Sonia ($changed -eq ($p.Cards.Count -le 3)) 'only track top three'
   for($j=0;$j -lt 3;$j++){
    if($j -lt $p.Cards.Count){
     Assert-Sonia ([object]::ReferenceEquals($p.Cards[$j],$cards[$j]) -and $s.TitleAt($j) -eq $cards[$j].Label) 'read-only order'
    }else{Assert-Sonia ($s.TitleAt($j) -eq '—') 'no phantom cards'}
   }
  }
  Assert-Sonia (!$s.Read($p.Cards) -and !$s.AmbushAt(0) -and $s.AmbushAt(1) -and $s.AmbushAt(2)) 'stable snapshot and ambush flags'
  $p.MoveToTopInternal($cards[3])
  Assert-Sonia ($s.Read($p.Cards) -and $s.TitleAt(0) -eq $cards[3].Label -and !$s.AmbushAt(1)) 'reordered same count'
  $p.RemoveInternal($cards[3],$false)
  Assert-Sonia ($s.Read($p.Cards) -and $s.TitleAt(0) -eq $cards[0].Label) 'after draw'
  $cards[1].GetType().GetMethod('UpgradeInternal',52).Invoke($cards[1],@($false))
  Assert-Sonia ($s.Read($p.Cards) -and $s.TitleAt(1) -eq ($cards[1].Label+'+')) 'upgrade in place'
  $langs=@('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)
  foreach($code in $langs){
   $lang.SetValue($null,$code);[void]$s.Read($p.Cards)
   Assert-Sonia ($s.Heading -and $s.TitleAt(1) -eq ($cards[1].Label+'+')) "locale $code"
   if($code -notin 'zhs','jpn','zht','kor'){Assert-Sonia ($s.Heading -notmatch '[一-龥]') "untranslated $code"}
  }
  foreach($c in @($p.Cards)){$p.RemoveInternal($c,$false)}
  Assert-Sonia ($s.Read($p.Cards) -and $s.TitleAt(1) -eq '—' -and !$s.AmbushAt(1)) 'empty after mill'
  Write-Host "PASS Sonia: native draw pile order, top insertion, removal, upgrade, no reshuffle, ambush markers, $($langs.Count) locales"
 }finally{$lang.SetValue($null,$saved)}
}
