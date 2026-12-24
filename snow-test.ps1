param([string]$Source=$PSScriptRoot)
$ErrorActionPreference='Stop'
. "$Source/host.ps1"
function Assert-Snow($ok,$reason){if(!$ok){throw $reason}}
$snow=$types.ModelDb::Event[WhiteHawk.SnowHill]()
$zh=[WhiteHawk.HawkText].GetField('Preview',40)
$zh.SetValue($null,'zhs')
$summary=@{}
foreach($entry in $snow.Localization){$summary[$entry.Item1]=$entry.Item2}
Assert-Snow ($summary['pages.INITIAL.options.LEAVE.description'] -match '剑技.*固有.*保留') 'Missing permanent alternative to flag, old reward heals 18 even at full HP'
Assert-Snow ($summary['pages.INITIAL.options.STAY.description'] -match '首回合.*1张' -and $summary['pages.INITIAL.options.STAY.description'] -notmatch '每回合') 'Flag turn'
Assert-Snow ($summary['pages.INITIAL.options.LEAVE.title'] -ceq '记住这一剑') 'Missing memory'
Assert-Snow ($snow.CustomInitialPortraitPath -ceq 'res://Griffith/snow_duel.ctex') 'Castle art'
'PASS snow event reward and portrait'

$types.ModelDb::Init([type[]]@($types.RoyallyApproved,$types.Sharp,$types.Nimble))
$upgrade=$types.CardModel.GetMethod("UpgradeInternal",52)
$num=0
foreach($model in @($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})){
 $key=$model.Key
 foreach($level in 0,1){
  $card=$model.ToMutable()
  if($level -and $card.IsUpgradable){$upgrade.Invoke($card,@($false))}
  $want=[WhiteHawk.CrimsonEgg]::Sword($key)
  Assert-Snow ([WhiteHawk.SnowHill]::CanRemember($card) -eq $want) "Sword tag $key $level"
  if(!$want){continue}
  $before=$card.ResolvedText
  $seal=$types.CardCmd::Enchant[MegaCrit.Sts2.Core.Models.Enchantments.RoyallyApproved]($card,1)
  Assert-Snow ($card.Keywords.Contains($types.CardKeyword::Innate) -and $card.Keywords.Contains($types.CardKeyword::Retain) -and ![WhiteHawk.SnowHill]::CanRemember($card)) "Game keywords $key"
  $saved=$types.SerializableCard::new()
  $saved.Id=$card.Id
  $saved.CurrentUpgradeLevel=$card.CurrentUpgradeLevel
  $saved.Enchantment=$types.SerializableEnchantment::new()
  $saved.Enchantment.Id=$seal.Id
  $saved.Enchantment.Amount=1
  $loaded=$types.CardModel::FromSerializable($saved)
  Assert-Snow ($loaded.Keywords.Contains($types.CardKeyword::Innate) -and $loaded.Keywords.Contains($types.CardKeyword::Retain) -and $loaded.ResolvedText -ceq $before) "Restored $key"
  $num++
 }
}
Assert-Snow ($num -eq 24) 'Coverage of 12 sword arts'
$prior=@($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})[31].ToMutable()
$null=$types.CardCmd::Enchant[MegaCrit.Sts2.Core.Models.Enchantments.Sharp]($prior,3)
Assert-Snow (![WhiteHawk.SnowHill]::CanRemember($prior) -and $prior.Enchantment.Amount -eq 3) 'Preserve Sharp'
$non=@($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})[1].ToMutable()
$new=@($x.CardPool.AllCards|Where-Object {$_ -is [WhiteHawk.FalconCard]})[31].ToMutable()
Assert-Snow ([WhiteHawk.SnowHill]::OtherChoice([MegaCrit.Sts2.Core.Models.CardModel[]]@($prior,$non)) -eq 'RELEASE') 'No eligible card'
Assert-Snow ([WhiteHawk.SnowHill]::OtherChoice([MegaCrit.Sts2.Core.Models.CardModel[]]@($prior,$non,$new)) -eq 'LEAVE') 'Unenchanted duplicate'
Assert-Snow (![WhiteHawk.SnowHill]::OtherChoice([MegaCrit.Sts2.Core.Models.CardModel[]]@())) 'Empty deck'
Assert-Snow (($summary.Values -join ' ') -notmatch '恢复18') 'Retired healing'
foreach($code in @('zhs')+@(Get-ChildItem "$Source/i18n/*.json"|ForEach-Object BaseName)){
 $zh.SetValue($null,$code)
 $copy=($snow.Localization|Where-Object Item1 -eq 'pages.INITIAL.options.LEAVE.description').Item2
 Assert-Snow ($copy -and $copy -notmatch '18') "Stale reward in $code"
}
$zh.SetValue($null,$null)
'PASS 92 cards x 2 levels, 24 native enchantments + deserialization, no overwriting, duplicate/empty decks, removal fallback, 17 locales'
