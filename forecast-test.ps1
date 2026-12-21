& {
 $audio=@{}
 foreach($key in 10,83){
  $limit=if($key -eq 10){3}else{8}
  foreach($bonus in 0..$limit){
   foreach($stage in 0..2){
    $pcm=[WhiteHawk.Motion]::ForecastPcm($key,$stage,$bonus)
    Assert-HawkTest ($pcm.Length -gt 1024 -and ($pcm.Length%2) -eq 0) 'forecast sample'
    $audio[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=1
   }
   Assert-HawkTest ([WhiteHawk.Motion]::ForecastPcm($key,3,$bonus).Length -eq 0) 'forecast release'
  }
 }
 Assert-HawkTest ($audio.Count -eq 39) "forecast samples $($audio.Count)"
 foreach($card in ($x.CardPool.AllCards | Where-Object Key -in 10,58,83)){
  foreach($energy in 0..16){foreach($active in 0..3){foreach($spent in 0..12){
   $extra=[WhiteHawk.Motion]::ForecastBonus($card.Key,$active,$active,$spent)
   $real=$card.Repetitions($energy,$active,$spent)
   if($card.Key -eq 10){
    Assert-HawkTest ($real -eq $energy -and [WhiteHawk.Motion]::ShieldForecastBonus($extra) -eq 3*$active) 'separate ally block'
   }elseif($card.Key -eq 58){
    Assert-HawkTest ($real -eq $energy*2+$extra) 'paired cuts'
   }else{
    Assert-HawkTest ($extra -eq $spent -and $real -eq $energy+$spent) "exhaust bonus X=$energy exhausted=$spent"
    $marks=[WhiteHawk.Motion]::AbyssBonusMarks($extra)
    $digits=[WhiteHawk.Motion]::AbyssBonusDigits($extra)
    Assert-HawkTest (($marks+$digits) -eq $spent -and $marks -le 8 -and ($digits -eq 0 -or $marks -eq 0)) 'ring or exact number'
   }
  }}}
 }
 $start=[Godot.Vector2]::new(77,-217)
 $end=[Godot.Vector2]::new(-370,-70)
 foreach($tick in 0..100){
  $alpha=[WhiteHawk.Motion]::ForecastFade(0,$tick/1000,.155,$false)
  $p=[WhiteHawk.Motion]::ForecastSlide($start,$end,$tick/1000,$false)
  Assert-HawkTest ([WhiteHawk.Motion]::ForecastFade($alpha,0,.16,$true) -eq $alpha -and [WhiteHawk.Motion]::ForecastFade($alpha,.16,.16,$true) -eq 0) 'interrupted guard'
  Assert-HawkTest ([WhiteHawk.Motion]::ForecastSlide($p,$start,0,$true).Equals($p) -and [WhiteHawk.Motion]::ForecastSlide($p,$start,.175,$true).DistanceTo($start) -lt .001) 'return across targets'
 }
 'PASS forecast 2652 card states, 39 audio cues, 101 cancellation times'
}
