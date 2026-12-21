param([switch]$NoMotionWrite)
foreach($road in 0,1,2){
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.Fate=$road;$egg.Vanguard=9;$egg.Scout=4;$egg.Captain=5;$egg.Recruits=6;$egg.Apostles=768;$egg.DawnShield=20
 $up=$egg.GetUpgradeReplacement().ToMutable()
 [WhiteHawk.EggTransfer]::Prefix($egg,$up)
 foreach($k in 'Fate','Vanguard','Scout','Captain','Recruits','Apostles','DawnShield'){Assert-HawkTest ($egg.$k -eq $up.$k) $k}
 foreach($obj in $egg,$up){
  $obj.ResetBattle()
  Assert-HawkTest ($obj.CanAct(0) -and ($obj.Has(7) -eq ($road -eq 1)) -and $obj.Take(0,$false) -and !$obj.CanAct(0)) 'first chase'
  $obj.Rearm($false)
  Assert-HawkTest ($obj.CanAct(0) -and $obj.Take(0,$false)) 'rearm'
  $obj.NewTurn()
  Assert-HawkTest ($obj.CanAct(0)) 'next turn'
  foreach($armor in 0,1){
   if($armor){$obj.Learn(76,3)}
   foreach($rank in 0..2){
    $expected=$(if($road -eq 1 -or $rank -eq 2){2}else{1})+$armor+[int]($obj -is [WhiteHawk.AwakenedEgg])
    Assert-HawkTest ($obj.ChaseHits($rank) -eq $expected) 'hit count'
   }
  }
 }
}
foreach($w in 1280,1920,2560,3658){
 $v=[Godot.Vector2]::new($w,(@{1280=960;1920=1080;2560=1080;3658=1978}[$w]))
 foreach($a in 0.75,1.5,2.0){
  $p=[WhiteHawk.EventArt]::Plate($v,[Godot.Vector2]::new(1000*$a,1000))
  Assert-HawkTest ($p.Position.X -gt 0 -and $p.End.X -lt $w*.46 -and $p.Position.Y -gt $v.Y*.17 -and $p.End.Y -lt $v.Y*.8 -and [Math]::Abs($p.Size.X/$p.Size.Y-$a) -lt .001) 'plate'
 }
}
$clips=@([WhiteHawk.Clips]::Heroes)+@([WhiteHawk.Clips]::Allies)
foreach($row in [WhiteHawk.Clips]::Bosses){$clips+=$row}
Assert-HawkTest ($clips.Count -eq 33) 'clips'
$chase=@{}
foreach($i in 0,7,12){foreach($h in 1..5){$chase["$i-$h"]=@(0..100|ForEach-Object {[WhiteHawk.Clips]::Chase($i,$h,$_ / 100.0)})}}
$data=@{ascended=[WhiteHawk.Clips]::Ascended;clips=$clips;chase=$chase;sheets=[WhiteHawk.Frames]::Sheets;idle=[WhiteHawk.Clips]::Idle;areas=@([WhiteHawk.Frames]::Regions|ForEach-Object {,@($_.Position.X,$_.Position.Y,$_.Size.X,$_.Size.Y)})}
. ./knight-test.ps1
. ./mounted-knight-test.ps1
$data['knight']=$knight
if(!$NoMotionWrite){$data|ConvertTo-Json -Depth 6 -Compress|Set-Content motion.json}
'PASS 3 routes, 36 hit counts, rearm, transfer, 12 layouts, 33 clips'
