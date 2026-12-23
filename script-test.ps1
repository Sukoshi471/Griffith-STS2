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
# Compare the localized event returned by the loaded DLL, including button copy and line breaks.
$eclipseCopy = [ordered]@{
 'title' = '蚀'
 'pages.INITIAL.description' = ('「团长！」' + [char]10 + '隔着铁盔，听不出是谁先喊的。' + [char]10 + '我想抬手，叫他们停下。' + [char]10 + '指尖只在水面上划了一下。')
 'pages.INITIAL.options.LISTEN.title' = '听'
 'pages.INITIAL.options.LISTEN.description' = '有人在哭。'
 'pages.DUSK.description' = ('「格里菲斯，站得起来吗？」' + [char]10 + '没等我回答，格斯已经弯下了腰。' + [char]10 + '哭声就在我们俩中间。' + [char]10 + '是我手里那颗红石头。')
 'pages.DUSK.options.LOOK.title' = '抬头'
 'pages.DUSK.options.LOOK.description' = '哭声停了。'
 'pages.ABYSS.description' = ('「去那座城堡，只有这一条路。」' + [char]10 + '一个孩子把玩具骑士举到我面前。' + [char]10 + '「团长，带我一起去吧。」' + [char]10 + '那骑士，还是少了一条腿。' + [char]10 + '这孩子早就死了。' + [char]10 + '「格里菲斯，献上鹰之团吧。」')
 'pages.ABYSS.options.TURN.title' = '回头'
 'pages.ABYSS.options.TURN.description' = '「格里菲斯！」'
 'pages.CHOICE.description' = ('成千的同伴，数以万计的敌人。' + [char]10 + '' + [char]10 + '格斯。' + [char]10 + '只有你……' + [char]10 + '只有你让我忘了自己的梦。')
 'pages.CHOICE.options.SACRIFICE.title' = '献祭'
 'pages.CHOICE.options.SACRIFICE.description' = '旧团永久离队，佐德接替格斯'
 'pages.CHOICE.options.REFUSE.title' = '拒绝'
 'pages.CHOICE.options.REFUSE.description' = '保留鹰之团，解锁同伴誓约'
 'pages.BIRTH.description' = ('格斯。' + [char]10 + '那时在水里，我想喊你别过来。' + [char]10 + '偏偏这几个字，我说得出口。' + [char]10 + '' + [char]10 + '我献祭。')
 'pages.DAWN.description' = ('格斯，等一等。' + [char]10 + '这回，带上我吧。')
 'pages.DAWN.options.REGROUP.title' = '继续'
 'pages.DAWN.options.REGROUP.description' = ''
 'pages.BREAKOUT.description' = ('还有比宾。' + [char]10 + '我没能喊出声。' + [char]10 + '捷度却像听见了似的，回过身去。')
}
foreach($key in $eclipseCopy.Keys){
 Assert-ScriptCopy ($e.ContainsKey($key) -and $e[$key] -ceq $eclipseCopy[$key]) "Unexpected Eclipse copy at $key"
}
Assert-ScriptCopy ($e.Count -eq $eclipseCopy.Count -and !($e.Keys -like 'pages.BIRTH.options.*') -and !($e.Keys -like 'pages.BREAKOUT.options.*')) 'unexpected Eclipse options'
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
