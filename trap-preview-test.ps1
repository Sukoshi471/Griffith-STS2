& {
 $obj=[object]::new()
 $next=[object]::new()
 Assert-HawkTest ([WhiteHawk.Motion]::TrapOwns($obj,$next,1) -and ![WhiteHawk.Motion]::TrapOwns($obj,$obj,1)) 'coalesce hover and focus'
 Assert-HawkTest (![WhiteHawk.Motion]::TrapOwns($next,$obj,0) -and [WhiteHawk.Motion]::TrapOwns($next,$next,3)) 'ignore stale exit'
 $sounds=@{}
 $keys=1,3,6,13,29,36,46,66,71,73
 foreach($k in $keys){
  $focus=[WhiteHawk.Motion]::TrapFocus($k)
  $kind=[WhiteHawk.Motion]::TrapEchoKind($k)
  Assert-HawkTest ($focus -eq $(if($k -eq 46){2}elseif($k -in 3,6,29,66){1}else{0}) -and $kind -in 1..6) "trap focus $k"
  foreach($stage in 0,1,4){
   $pcm=[WhiteHawk.Motion]::TrapVoicePcm($k,$stage)
   Assert-HawkTest ($pcm.Length -gt 1000 -and $pcm.Length%2 -eq 0) 'trap mono PCM'
   $sounds[[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($pcm))]=1
  }
  foreach($ms in 0..45){
   $age=$ms/100
   $left=[WhiteHawk.Motion]::TrapSightMark($k,$true,0,$age)
   $right=[WhiteHawk.Motion]::TrapSightMark($k,$true,1,$age)
   Assert-HawkTest ($right.X-$left.X -eq 16 -and [Math]::Abs($left.X) -gt 40) 'two echo sockets'
   $a=[WhiteHawk.Motion]::TrapHintOpacity($age,$false,0)
   Assert-HawkTest ([WhiteHawk.Motion]::TrapHintOpacity(0,$true,$a) -eq $a -and [WhiteHawk.Motion]::TrapHintOpacity(.14,$true,$a) -eq 0) 'cancel continuity'
   foreach($lane in 0..2){
    $p=[WhiteHawk.Motion]::TrapEchoPoint($k,[Godot.Vector2]::Zero,$lane,$age)
    Assert-HawkTest ($p.IsFinite()) 'echo frame position'
   }
  }
 }
 Assert-HawkTest ($sounds.Count -eq 30) "trap voices $($sounds.Count)"
 Assert-HawkTest ([WhiteHawk.Motion]::TrapEchoOpacity(0) -gt 0 -and [WhiteHawk.Motion]::TrapEchoOpacity(.45) -eq 0) 'echo frame range'
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Fate=2;$egg.ResetBattle();$null=$egg.Hire(2)
 $armed=[WhiteHawk.CrimsonEgg].GetProperty('EchoArmed',52)
 Assert-HawkTest ($armed.GetValue($egg)) 'first ambush armed'
 $trap=$x.CardPool.AllCards|Where-Object Key -eq 13
 $null=$egg.Register($trap)
 $null=[WhiteHawk.CrimsonEgg].GetMethod('ReserveBatch',52).Invoke($egg,@())
 Assert-HawkTest (!$armed.GetValue($egg) -and !$egg.VowSpent(2)) 'queued batch owns preview, does not spend'
 'PASS trap preview 10 keys, 1380 echo anchors, 30 sounds, focus and queued oath'
}
