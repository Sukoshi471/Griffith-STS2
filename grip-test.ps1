& {
 $samples=@{}
 $aim=[Godot.Vector2]::new(661,-141)
 foreach($k in 14,58,76){
  foreach($stage in 0..2){
   $pcm=[WhiteHawk.Motion]::GripPcm($k,$stage)
   Assert-HawkTest ($pcm.Length -gt 1024 -and $pcm.Length%2 -eq 0) 'grip audio length'
   $samples[[Convert]::ToBase64String($pcm)]=1
  }
  Assert-HawkTest ([WhiteHawk.Motion]::GripPcm($k,3).Length -eq 0) 'stop on release'
  foreach($tick in 0..60){
   $amount=[WhiteHawk.Motion]::GripBlend($k,1,0,$tick/240)
   foreach($st in 0,2,3){
    Assert-HawkTest ([WhiteHawk.Motion]::GripBlend($k,$st,$amount,0) -eq $amount) 'interrupted grip'
   }
   Assert-HawkTest ([WhiteHawk.Motion]::GripBlend($k,0,$amount,.16) -eq 0) 'grip cancel'
   if($k -eq 76){continue}
   foreach($slot in 0..2){
    $seat=[WhiteHawk.Motion]::FieldPosition($slot)
    if($k -eq 14){
     $start=[WhiteHawk.Motion]::BorrowFoot(7,$seat,$aim,$amount,0,-.22)
     $end=[WhiteHawk.Motion]::BorrowFoot(7,$seat,$aim,$amount,1,.30)
     $dx=39*$amount
    }else{
     $start=[WhiteHawk.Motion]::HundredFoot($seat,$aim,$amount,0,-.29)
     $end=[WhiteHawk.Motion]::HundredFoot($seat,$aim,$amount,1,.30)
     $dx=36*$amount
    }
    Assert-HawkTest ([Math]::Abs($start.X-$seat.X-$dx) -lt .01 -and $end.DistanceTo($seat) -lt .01) 'heavy anchors'
   }
  }
 }
 Assert-HawkTest ($samples.Count -eq 9) 'grip audio unique'
 foreach($n in 0..33){
  $marks=[WhiteHawk.Motion]::GripMarks($n)
  Assert-HawkTest ($marks -eq $(if($n -le 12){$n}else{0})) 'switch to digits'
  $seen=@{}
  for($i=0;$i -lt $marks;$i++){
   $pt=[WhiteHawk.Motion]::GripMark($n,$i,.2)
   $seen[$pt.ToString()]=1
  }
  Assert-HawkTest ($seen.Count -eq $marks) 'unique cut marks'
 }
 'PASS grip 183 interrupted gestures, 366 handoffs, 9 samples, 34 X displays'
}
