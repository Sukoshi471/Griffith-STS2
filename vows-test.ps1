& {
 $hill=[MegaCrit.Sts2.Core.Models.ModelDb]::Event[WhiteHawk.SwordHill]()
 Assert-HawkTest ($hill.CustomInitialPortraitPath -eq 'res://Griffith/gate.ctex' -and !$hill.IsAllowed($null)) 'hill'
 foreach($name in 'gate','tomorrow','vows','slap','rider'){Assert-HawkTest (Test-Path "art/oath/$name.png") $name}
 foreach($id in 0..6){
  $egg=$x.StartingRelics[0].ToMutable()
  if($id){Assert-HawkTest ($egg.Hire($id)) "hire $id"}
  Assert-HawkTest (!$egg.Sworn($id)) 'before eclipse'
  $egg.Fate=[int][WhiteHawk.Road]::Defiance
  $egg.ResetBattle()
  Assert-HawkTest ($egg.ClaimVow($id) -and !$egg.ClaimVow($id)) "claim $id"
  $egg.GetType().GetMethod('NewTurn',52).Invoke($egg,@())
  Assert-HawkTest ($egg.ClaimVow($id)) "refresh $id"
  if(!$id){$null=$egg.Hire(1)}
  Assert-HawkTest ($egg.Change($id,-1) -and !$egg.Sworn($id) -and $egg.Change($id,-1) -and $egg.Sworn($id)) "reserve $id"
  Assert-HawkTest (!$egg.OfferHill(1,9) -and !$egg.OfferHill(2,2) -and !$egg.OfferHill(2,3) -and $egg.OfferHill(3,3)) 'schedule'
  $egg.HillSeen=1
  Assert-HawkTest (!$egg.OfferHill(3,3)) 'once'
  $egg.HillWon=1
  $up=$egg.GetUpgradeReplacement().ToMutable()
  [WhiteHawk.EggTransfer]::Prefix($egg,$up)
  Assert-HawkTest ($up.HillWon -and $up.HillSeen -and $up.Sworn($id)) 'upgrade preserves oaths and outcome'
  $egg.SacrificeBand()
  Assert-HawkTest ($egg.RickertSurvived -and !$egg.Sworn($id) -and $egg.Team -eq 128) 'survivor'
 }
 Assert-HawkTest ([WhiteHawk.CrimsonEgg]::Retained(24) -eq 15 -and [WhiteHawk.CrimsonEgg]::Retained(7) -eq 7) 'carry'
 'PASS 7 oath gates, refresh, reserves, independent survivor, hill schedule, art sources'
}
