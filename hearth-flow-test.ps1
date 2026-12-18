$hearthAudio=[Collections.Generic.HashSet[string]]::new()
$hearthFrames=0
foreach($seatId in 0..14){
 $loHeat=1;$hiHeat=0
 foreach($tickId in 0..240){
  $seconds=$tickId/30
  $lum=[WhiteHawk.Camp]::BandHeat($seatId,$seconds)+[WhiteHawk.Camp]::NightHeat($seatId,$seconds)
  Assert-HawkTest ($lum -ge 0 -and $lum -le 1.001) "camp glow $seatId"
  if($tickId -eq 0){$beginLum=$lum}
  $loHeat=[Math]::Min([double]$loHeat,[double]$lum)
  $hiHeat=[Math]::Max([double]$hiHeat,[double]$lum)
  $hearthFrames++
 }
 Assert-HawkTest ([Math]::Abs($lum-$beginLum) -lt .001 -and $hiHeat-$loHeat -gt .03) "8s loop $seatId"
 if($seatId -gt 11){continue}
 foreach($actionId in 0..2){
  $clip=[WhiteHawk.Camp]::RosterPcm($seatId,$actionId)
  Assert-HawkTest ($clip.Length -eq (296,193,167)[$actionId]*64) 'shop stinger length'
  $null=$hearthAudio.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($clip)))
  Assert-HawkTest ([WhiteHawk.Camp]::RosterSlide($actionId,.32).Length() -lt .001) 'tent rest'
 }
}
Assert-HawkTest ($hearthAudio.Count -eq 36) '36 distinct recruitment sounds'
foreach($roadId in 0,1,2){
 $hearthEgg=$x.StartingRelics[0].ToMutable()
 $hearthEgg.Fate=$roadId
 $leadId=if($roadId -eq 1){7}else{0}
 foreach($jId in 1..3){
  $memberId=$leadId+$jId
  $priorMask=$hearthEgg.Team;$priorOwned=$hearthEgg.Owned
  Assert-HawkTest ($hearthEgg.Hire($memberId)) 'hire'
  Assert-HawkTest ([WhiteHawk.Camp]::RosterChange($priorOwned,$priorMask,$hearthEgg.Owned,$hearthEgg.Team) -eq $memberId) 'hire even to reserve'
 }
 $priorMask=$hearthEgg.Team
 Assert-HawkTest (!$hearthEgg.Change($memberId) -and [WhiteHawk.Camp]::RosterChange($hearthEgg.Owned,$priorMask,$hearthEgg.Owned,$hearthEgg.Team) -eq -1) 'pending replacement silent'
 Assert-HawkTest ($hearthEgg.Change($memberId,$leadId)) 'replace'
 Assert-HawkTest ([WhiteHawk.Camp]::RosterChange($hearthEgg.Owned,$priorMask,$hearthEgg.Owned,$hearthEgg.Team) -eq 12+$memberId) 'incoming only'
 $seats=[WhiteHawk.Camp]::Roster($hearthEgg.Route,$hearthEgg.Team)
 Assert-HawkTest ($seats.Count -eq 4 -and $seats[0] -eq 12+$roadId -and $leadId -notin $seats -and $memberId -in $seats) 'camp branch and roster'
 $priorMask=$hearthEgg.Team
 Assert-HawkTest ($hearthEgg.Change($memberId) -and [WhiteHawk.Camp]::RosterChange($hearthEgg.Owned,$priorMask,$hearthEgg.Owned,$hearthEgg.Team) -eq 24+$memberId) 'reserve'
}
foreach($seatNo in 0..3){
 Assert-HawkTest ([WhiteHawk.Camp]::CampResponse($seatNo,.41+$seatNo*.095) -gt .99 -and [WhiteHawk.Camp]::CampResponse($seatNo,1.2) -eq 0) 'rest response'
 foreach($widthId in 1280,1920,2560,3840){
  $foot=[WhiteHawk.Camp]::CampFoot([Godot.Vector2]::new($widthId,$widthId*9/16),$seatNo)
  Assert-HawkTest ($foot.IsFinite() -and $foot.X -gt 0 -and $foot.X -lt $widthId -and $foot.Y -lt $widthId*9/16) 'camp layout'
 }
}
$campCallback=[MegaCrit.Sts2.Core.Nodes.Rooms.NRestSiteRoom].GetMethod('OnAfterPlayerSelectedRestSiteOption',54)
Assert-HawkTest ($campCallback.GetParameters()[1].ParameterType -eq [bool]) 'success hook'
"PASS hearth $hearthFrames samples, 36 sounds, 16 seat positions, 3 route and reserve transitions"
