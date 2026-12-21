# Read what the native card formatter and event localization actually receive.
& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 function Assert-Readout($ok,$message){if(!$ok){throw $message}}
 $loc=[WhiteHawk.HawkText].GetField('Preview',40)
 $prev=$loc.GetValue($null)
 $event=$types['ModelDb']::Event[WhiteHawk.BlackSun]()
 $keep=[WhiteHawk.SideBySide].GetProperty('Result',56)
 $lose=[WhiteHawk.BlackSun].GetProperty('SacrificeDetail',56)
 $extra=[WhiteHawk.FalconCard].GetMethod('AbyssHint',40)
 $fmt=[SmartFormat.Smart]::CreateDefaultSmartFormat($null)
 $null=$fmt.AddExtensions([SmartFormat.Core.Extensions.IFormatter[]]@([MegaCrit.Sts2.Core.Localization.Formatters.ShowIfUpgradedFormatter]::new()))
 $rift=$x.CardPool.AllCards[11]
 $plus=$rift.ToMutable()
 $plus.GetType().GetMethod('UpgradeInternal',52).Invoke($plus,@($false))
 try{
  foreach($lang in @('zhs')+@(Get-ChildItem "$PSScriptRoot/i18n/*.json"|ForEach-Object BaseName)){
   $loc.SetValue($null,$lang)
   $values=@{}
   foreach($pair in $event.Localization){$values[$pair.Item1]=$pair.Item2}
   $take=$values['pages.CHOICE.options.SACRIFICE.description']
   $leave=$values['pages.CHOICE.options.REFUSE.description']
   Assert-Readout ($take -and $leave -and $take.Length -lt 72 -and $leave.Length -lt 72) "choice $lang"
   $r=$keep.GetValue($null)
   $s=$lose.GetValue($null)
   Assert-Readout ($r.Contains('5') -and !$r.Contains('20') -and $r.Contains([WhiteHawk.HawkText]::T('每回合第3张手动打出的牌让全队额外行动一次。')) -and $x.CardPool.AllCards[27].ResolvedText -ceq $r) "refusal $lang"
   if($lang -eq 'zhs'){
    Assert-Readout ($take.Length -le 14 -and $leave.Length -le 14 -and $s.Contains('里基特') -and $s.Contains('后备') -and $s.Contains('X费除外') -and $s.Contains('全部连击')) 'decision summary lost a consequence'
   }
   $raw=($rift.Localization|Where-Object Item1 -eq 'description').Item2
   foreach($mode in [enum]::GetValues($types.UpgradeDisplay)){
    $card=if($mode.ToString() -eq 'Normal'){$rift}else{$plus}
    $vars=[Collections.Generic.Dictionary[string,object]]::new()
    $vars['IfUpgraded']=$types.IfUpgradedVar::new($mode)
    $vars['HawkBonus']=$card.Bonus
    $vars['Damage']=$card.Amount
    $rendered=$fmt.Format($raw,[object[]]@($vars))
    $plain=$rendered -creplace '\[/?(gold|green)\]',''
    Assert-Readout ($plain -ceq $card.ResolvedText -and !$plain.Contains('{')) "rift format $lang $mode"
    if($lang -eq 'zhs'){
     Assert-Readout ($plain.Contains('抽1张牌') -and ($plain.Contains('改为抽2张') -eq $card.IsUpgraded) -and !$plain.Contains('3连抽')) "rift meaning $mode"
    }
   }
   $note=$extra.Invoke($null,@(12))
   Assert-Readout ($note.Contains('12') -and !$note.Contains('{') -and !$x.CardPool.AllCards[83].ResolvedText.Contains('8')) "abyss $lang"
  }
 }finally{$loc.SetValue($null,$prev)}
 'PASS 17 locales, event summaries and details, Rift normal/upgraded/preview via native formatter, Abyss text and 12-card hint'
}
