$marchIds=16,18,21,36,39,65,72,85,88
$marchFrames=0
foreach($ms in 0..140){
 $peak=[WhiteHawk.Motion]::SceneHeat(1,$ms/1000,0)
 $first=[WhiteHawk.Motion]::SceneHeat(0,0,$peak)
 $mid=[WhiteHawk.Motion]::SceneHeat(0,.08,$peak)
 $endHeat=[WhiteHawk.Motion]::SceneHeat(0,.16,$peak)
 Assert-HawkTest ($first -eq $peak -and $mid -le $first -and $endHeat -eq 0) "cancel from current pose"
}
$marchAudio=[Collections.Generic.HashSet[string]]::new()
foreach($marchId in 0..91){
 Assert-HawkTest ([WhiteHawk.Motion]::IsMarch($marchId) -eq ($marchId -in $marchIds)) "march dispatch $marchId"
 if($marchId -notin $marchIds){continue}
 Assert-HawkTest ([WhiteHawk.Motion]::IsScene($marchId) -and ![WhiteHawk.Motion]::IsChoice($marchId) -and ![WhiteHawk.Motion]::IsEmber($marchId) -and ![WhiteHawk.Motion]::IsBond($marchId) -and ![WhiteHawk.Motion]::IsGuard($marchId)) 'one preparation clock'
 foreach($cue in -2,-1){
  $sound=[WhiteHawk.Motion]::MarchPcm($marchId,$cue)
  Assert-HawkTest ($sound.Length -gt 800) "march voice $marchId/$cue"
  if($cue -eq -1){Assert-HawkTest ($sound.Length -eq [WhiteHawk.Motion]::MarchLeadMs($marchId)*64) 'march lead'}
  $null=$marchAudio.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($sound)))
 }
 foreach($tick in -50..58){
  $wind=if($tick -lt 0){1+$tick/50}else{1}
  $t=$tick/100
  $frame=[WhiteHawk.Motion]::MarchPose($marchId,$wind,$t)
  Assert-HawkTest ($frame -in 0..17) 'valid march pose'
  $foot=[WhiteHawk.Motion]::MarchStep($marchId,$wind,$t)
  Assert-HawkTest ($foot.IsFinite() -and $foot.Length() -lt 70 -and ($tick -notin -50,58 -or $foot.Length() -lt .001)) 'march return'
  if($marchId -in 21,36,39,72){
   $a=[WhiteHawk.Motion]::MarchOpacity($wind,$t)
   $pin=[WhiteHawk.Motion]::MarchFocus($marchId,$wind,$t)
   Assert-HawkTest ($pin.IsFinite() -and $a -ge 0 -and $a -le 1 -and ($tick -ne 58 -or $a -lt .001)) 'march fade'
  }
  if($marchId -notin 21,36,39,72){
   $a=[WhiteHawk.Motion]::KingdomOpacity($wind,$t)
   Assert-HawkTest ($a -ge 0 -and $a -le 1 -and ($tick -ne 58 -or $a -lt .001)) "kingdom fade"
   Assert-HawkTest ([WhiteHawk.Motion]::KingdomVeil($marchId,$true,$t) -eq ($marchId -eq 88 -and $tick -ge 0 -and $tick -lt 58)) "eclipse veil"
   Assert-HawkTest ($tick -lt 9 -or [WhiteHawk.Motion]::KingdomGateGap($wind,$t) -eq 0) "gate lock"
  }
  $marchFrames++
 }
}
foreach($cue in 0..3){
 $sound=[WhiteHawk.Motion]::MarchPcm(-1,$cue)
 Assert-HawkTest ($sound.Length -gt 800) 'power receipt'
 $null=$marchAudio.Add([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($sound)))
}
Assert-HawkTest ($marchAudio.Count -eq 22) 'distinct march sounds'
foreach($route in 0,1,2){
 $marchEgg=$x.StartingRelics[0].ToMutable()
 $marchEgg.Fate=$route
 $marchEgg.ResetBattle()
 Assert-HawkTest ([WhiteHawk.Motion]::MarchReady(88,$marchEgg) -eq ($route -ne 0)) 'after eclipse'
 Assert-HawkTest ([WhiteHawk.Motion]::MarchReady(39,$marchEgg) -and ![WhiteHawk.Motion]::MarchReady(36,$marchEgg)) 'first turn'
 $null=$marchEgg.Take(0,$true)
 Assert-HawkTest (![WhiteHawk.Motion]::MarchReady(39,$marchEgg)) 'extra action removes thorns option'
}
"PASS march $marchFrames steps, 3 routes and $($marchAudio.Count) sounds"
