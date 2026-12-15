& {
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Fate=[int][WhiteHawk.Road]::Defiance
 $map=[WhiteHawk.HillMap]::new()
 $save=[MegaCrit.Sts2.Core.Saves.Runs.SerializableActMap]::FromActMap($map)
 $loaded=[MegaCrit.Sts2.Core.Map.SavedActMap]::new($save)
 foreach($board in @($map,$loaded)){
  Assert-HawkTest ($board.startMapPoints.Count -eq 1 -and !$board.SecondBossMapPoint) 'one path'
  foreach($i in 0..3){
   $pt=$board.GetPoint(3,$i)
   Assert-HawkTest ($pt.PointType.ToString() -eq @('RestSite','Shop','Unknown','Boss')[$i]) "hill node $i"
   if($i -lt 3){Assert-HawkTest ($pt.Children.Count -eq 1 -and $pt.Children.Contains($board.GetPoint(3,($i+1)))) "hill edge $i"}
  }
 }
 $act=[MegaCrit.Sts2.Core.Models.ModelDb]::Act[MegaCrit.Sts2.Core.Models.Acts.Glory]().ToMutable()
 $act.SetBossEncounter([MegaCrit.Sts2.Core.Models.ModelDb]::Encounter[WhiteHawk.RoseGate]())
 $act.SetSecondBossEncounter([MegaCrit.Sts2.Core.Models.ModelDb]::Encounter[WhiteHawk.ZoddGate]())
 $act.MarkRoomVisited([MegaCrit.Sts2.Core.Rooms.RoomType]::Boss)
 function Make-Fixture([type]$type,[hashtable]$fields){
  $instance=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($type)
  foreach($key in $fields.Keys){$type.GetField($key,54).SetValue($instance,$fields[$key])}
  return $instance
 }
 $relics=[Collections.Generic.List[MegaCrit.Sts2.Core.Models.RelicModel]]::new()
 $relics.Add($egg)
 $player=Make-Fixture $types.Player @{'<Character>k__BackingField'=$x;_relics=$relics}
 $players=[Collections.Generic.List[MegaCrit.Sts2.Core.Entities.Players.Player]]::new()
 $players.Add($player)
 $coords=[Collections.Generic.List[MegaCrit.Sts2.Core.Map.MapCoord]]::new()
 $coords.Add($map.BossMapPoint.coord)
 $state=Make-Fixture $types.RunState @{_players=$players;'<Acts>k__BackingField'=[MegaCrit.Sts2.Core.Models.ActModel[]]@($act,$act,$act);_currentActIndex=2;_visitedMapCoords=$coords;'<Map>k__BackingField'=$map}
 $manager=Make-Fixture $types.RunManager @{'<State>k__BackingField'=$state}
 $enabled=[WhiteHawk.HawkOptions]::启用剑风传奇首领
 try{
  [WhiteHawk.HawkOptions]::启用剑风传奇首领=$true
  Assert-HawkTest ([WhiteHawk.HawkBossRoll]::Eligible($state)) 'solo roll'
  $char=$types.Player.GetField('<Character>k__BackingField',54)
  $char.SetValue($player,[MegaCrit.Sts2.Core.Models.ModelDb]::Character[MegaCrit.Sts2.Core.Models.Characters.Ironclad]())
  Assert-HawkTest (![WhiteHawk.HawkBossRoll]::Eligible($state)) 'no ironclad roll'
  $char.SetValue($player,$x)
  [WhiteHawk.HawkOptions]::启用剑风传奇首领=$false
  Assert-HawkTest (![WhiteHawk.HawkBossRoll]::Eligible($state)) 'disabled roll'
 }finally{[WhiteHawk.HawkOptions]::启用剑风传奇首领=$enabled}
 $god=[MegaCrit.Sts2.Core.Models.ModelDb]::Monster[WhiteHawk.GodHand]().ToMutable()
 $machine=$god.GetType().GetMethod('GenerateMoveStateMachine',52).Invoke($god,@())
 foreach($i in 0..7){
  $next=@(1,2,3,0,5,6,7,7)[$i]
  Assert-HawkTest ($machine.States["MOVE_$i"].FollowUpState -eq $machine.States["MOVE_$next"] -and $null -ne $machine.States["MOVE_$i"]) "council move $i"
 }
 Assert-HawkTest ($null -ne [MegaCrit.Sts2.Core.Models.ModelDb]::Card[WhiteHawk.MidlandRat]() -and $null -ne [MegaCrit.Sts2.Core.Models.ModelDb]::Card[WhiteHawk.DistantKeep]()) 'council tokens'
 Write-Host 'PASS council moves, tokens, disabled and non-Griffith filters'
 $reserved=$act.BossEncounter
 $abyss=[MegaCrit.Sts2.Core.Models.ModelDb]::Encounter[WhiteHawk.AbyssGate]()
 $types.ActModel.GetField('_allBossEncounters',54).SetValue($act,[MegaCrit.Sts2.Core.Models.EncounterModel[]]@($abyss,$reserved,$act.SecondBossEncounter))
 $coords.Clear()
 foreach($route in @([WhiteHawk.Road]::Hawk,[WhiteHawk.Road]::Defiance)){
  $egg.Fate=[int]$route
  $act.SetBossEncounter($abyss)
  [void]$egg.ModifyGeneratedMapLate($state,$map,2)
  Assert-HawkTest ($act.BossEncounter -eq $reserved) 'reserve final enemy before or after eclipse'
 }
 $coords.Add($map.BossMapPoint.coord)
 $egg.HillSeen=1
 Assert-HawkTest (!$egg.CanAppendHill(2,3)) 'legacy event already seen'
 $egg.HillSeen=0
 $prefix=[WhiteHawk.HillTransition].GetMethod('Prefix',56)
 foreach($road in [enum]::GetValues([WhiteHawk.Road])){
  if($road -eq [WhiteHawk.Road]::Defiance){continue}
  $egg.Fate=[int]$road
  Assert-HawkTest ($prefix.Invoke($null,@($manager,$null)) -and $state.Acts.Count -eq 3) 'other route unchanged'
 }
 $egg.Fate=[int][WhiteHawk.Road]::Defiance
 $players.Add($player)
 Assert-HawkTest ($prefix.Invoke($null,@($manager,$null)) -and $state.Acts.Count -eq 3) 'multiplayer unchanged'
 $players.RemoveAt(1)
 foreach($i in 1..2){Assert-HawkTest ($prefix.Invoke($null,@($manager,$null)) -and $state.Acts.Count -eq 4) 'append only once'}
 Assert-HawkTest ($act.HasSecondBoss -and $act.BossEncounter -is [WhiteHawk.RoseGate]) 'original double boss preserved'
 $types.RunState.GetProperty('CurrentActIndex',54).SetValue($state,3)
 $fourth=[MegaCrit.Sts2.Core.Models.ActModel]::FromSave($state.Act.ToSave())
 Assert-HawkTest (!$fourth.HasSecondBoss -and $fourth.BossEncounter -is [WhiteHawk.AbyssGate] -and $fourth.ToSave().SerializableRooms.BossEncountersVisited -eq 0) 'final boss save'
 Assert-HawkTest ($egg.ModifyGeneratedMapLate($state,$loaded,3) -is [WhiteHawk.HillMap]) 'final map hook'
 $types.RunState.GetProperty('ActFloor',54).SetValue($state,3)
 $args4=@($manager,[MegaCrit.Sts2.Core.Map.MapPointType]::Unknown,$null)
 Assert-HawkTest (![WhiteHawk.HillRoom].GetMethod('Prefix',56).Invoke($null,$args4) -and $args4[2].ToString() -eq 'Event') 'forced event'
 Assert-HawkTest ($egg.OfferHill(3,3) -and !$egg.OfferHill(2,3)) 'only before final boss'
 'PASS fourth act route, multiplayer, double boss, map edges, save round-trip, forced event'
}
