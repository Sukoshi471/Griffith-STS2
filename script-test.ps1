param([string]$Source=$PSScriptRoot)
$ErrorActionPreference='Stop'
. "$Source/host.ps1"
function Assert-ScriptCopy($test,$note){if(!$test){throw $note}}
$zh=[WhiteHawk.HawkText].GetField('Preview',40)
$zh.SetValue($null,'zhs')
function Read-ScriptEvent($m){
 $a=@{}
 foreach($p in $m.Localization){$a[$p.Item1]=$p.Item2}
 return $a
}
$e=Read-ScriptEvent ($types.ModelDb::Event[WhiteHawk.BlackSun]())
$s=Read-ScriptEvent ($types.ModelDb::Event[WhiteHawk.SnowHill]())
$h=Read-ScriptEvent ($types.ModelDb::Event[WhiteHawk.SwordHill]())
$d=Read-ScriptEvent ($types.ModelDb::Event[WhiteHawk.HillDawn]())
foreach($pair in @($s,$e,$h,$d)){
 foreach($key in $pair.Keys|Sort-Object){
  $entry=$pair[$key]
  if($key -match 'options.+description'){
   Write-Output "$key [$($entry.Length)] $entry"
   Assert-ScriptCopy ($entry.Length -le 14 -and $entry -notmatch '\n|\[|\{') "Long option $key"
  }
 }
}
$all=$e.Values -join ' '
Assert-ScriptCopy ($all.Contains('玩具骑士') -and $all.Contains('扶着格斯') -and !$all.Contains('把手给我') -and $all.Contains('这回，带上我吧。') -and $all.Contains('还有比宾。') -and $e['pages.DAWN.options.REGROUP.title'] -eq '继续' -and !($e.Keys -like 'pages.BIRTH.options.*') -and $all.Contains('烙印')) 'Eclipse screenplay or branches'
Assert-ScriptCopy (($s.Values -join ' ').Contains('梦见') -and ($s.Values -join ' ').Contains('他没回头') -and $s['pages.INITIAL.options.LEAVE.description'].Contains('固有和保留') -and $s['pages.INITIAL.options.STAY.description'].Contains('每战首回合') -and !(($s.Values -join ' ').Contains('18点生命'))) 'Snow memory'
Assert-ScriptCopy (($d.Values -join ' ').Contains('确实咸了') -and ($h.Values -join ' ').Contains('留了一碗汤')) 'Dawn/legacy'
Assert-ScriptCopy ($e['pages.CHOICE.options.SACRIFICE.description'].Contains('永久离队') -and $e['pages.CHOICE.options.REFUSE.description'].Contains('同伴誓约')) 'cost missing'
$cards=$x.CardPool.AllCards
Assert-ScriptCopy ($cards[5].ResolvedText.Contains('常规协同') -and $cards[31].ResolvedText.Contains('攻击3次') -and $cards[52].ResolvedText.Contains('每段追击') -and $cards[40].ResolvedText.Contains('抽牌堆') -and $cards[53].ResolvedText.Contains('抽牌堆')) 'card wording'
Assert-ScriptCopy ($cards[31].Label -ceq '鹰爪') 'title polluted'
$zh.SetValue($null,'eng')
Assert-ScriptCopy ((Read-ScriptEvent ($types.ModelDb::Event[WhiteHawk.BlackSun]())).Values -join ' ' -notmatch '格斯|献祭') 'English drift'
$zh.SetValue($null,$null)
'PASS Snow, Eclipse, SwordHill, HillDawn, short options, card clarity and English fallback'
