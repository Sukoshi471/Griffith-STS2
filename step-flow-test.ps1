& {
 $one=[object]::new();$two=[object]::new()
 foreach($auto in $false,$true){foreach($first in $false,$true){foreach($hold in $false,$true){
  Assert-HawkTest (![WhiteHawk.Motion]::OwnsPreview($one,$two,$auto,$first,$hold)) 'another copy in flight'
  Assert-HawkTest ([WhiteHawk.Motion]::OwnsPreview($one,$one,$auto,$first,$hold) -eq (!$auto -and $first -and !$hold)) 'manual preview owner'
 }}}
 $plant=[Godot.Vector2]::new(514,8)
 $aim=[Godot.Vector2]::new(705,-127)
 foreach($slot in 0..2){
  $seat=[WhiteHawk.Motion]::FieldPosition($slot)
  foreach($id in 1,2,3,4,5,6,8,9,10,11){
   $prev=$seat
   foreach($tick in 0..100){
    $u=$tick/100
    $point=[WhiteHawk.Motion]::SupportStride($id,$seat,$plant,$u)
    Assert-HawkTest ($point.IsFinite() -and $point.DistanceTo($prev) -lt 55) "support jump $id $tick"
    $prev=$point
    if($tick -in 0,100){
     Assert-HawkTest ($point.Equals($seat) -and [WhiteHawk.Motion]::SupportBodyHeight($id,300,$u) -eq [WhiteHawk.Motion]::FieldHeight($id)) 'return to waiting'
    }
    if($tick -in 26,50,72){Assert-HawkTest ($point.Equals($plant)) 'plant at station'}
   }
  }
  foreach($id in 0,7){foreach($beast in $false,$true){
   if(!$id -and $beast){continue}
   foreach($phase in 0,1,2){
    $entry=[Math]::Min(1,$phase);$back=[Math]::Max(0,$phase-1)
    $frame=[WhiteHawk.Motion]::VanguardFoot($id,$beast,$seat,$seat,$plant,$entry,$back)
    $expected=if($phase -eq 1){$plant}else{$seat}
    Assert-HawkTest ($frame.DistanceTo($expected) -lt .01) 'vanguard continuity'
   }
  }}
  foreach($sec in 0,.129,.159,.23,.344,([WhiteHawk.Motion]::BandWindup(12))){
   $root=[WhiteHawk.Motion]::ArmorStride($seat,$aim,$sec,0,$false,0)
   Assert-HawkTest ($root.IsFinite() -and ($sec -ne .23 -or $root.Y -lt -100)) 'armor leap'
  }
  Assert-HawkTest ([WhiteHawk.Motion]::ArmorStride($seat,$aim,([WhiteHawk.Motion]::BandWindup(12)),.3,$true,1).DistanceTo($seat) -lt .01) 'armor return'
 }
 'PASS step ownership, 3030 support frames, vanguard and armor anchors'
}
& {
 foreach($xAim in 410,810,1370){
  foreach($yAim in -151,-210,-325){
   $goal=[Godot.Vector2]::new($xAim,$yAim)
   $foot=[WhiteHawk.Motion]::ThrustFoot($goal,278)
   $tip=[WhiteHawk.Motion]::BladeTip(278).Rotated([WhiteHawk.Motion]::ThrustAngle(278,$yAim))
   foreach($slot in 0,1,2){
    $base=[WhiteHawk.Motion]::FieldPosition($slot)
    $station=$foot-[Godot.Vector2]::new(78,0)
    $at=[WhiteHawk.Motion]::SupportStride(1,$base,$station,[WhiteHawk.Motion]::SupportImpact(1))
    Assert-HawkTest (($at+[Godot.Vector2]::new(78,0)+$tip).DistanceTo($goal) -lt .01) 'extended blade hits'
    Assert-HawkTest ([WhiteHawk.Motion]::KnifePoint($base,$goal,1).DistanceTo($goal) -lt .01) 'knife hits'
   }
  }
 }
 foreach($n in 1,3,7){
  Assert-HawkTest ([WhiteHawk.CrimsonEgg]::SupportDamage(1,$n) -eq 3) 'thrust damage'
  Assert-HawkTest ([WhiteHawk.CrimsonEgg]::SupportDamage(2,$n) -eq (5+[WhiteHawk.Flight]::Rank($n))) 'knife rank'
 }
 $h=[WhiteHawk.Motion]::ParkHeight(0,113,0)
 Assert-HawkTest ($h*252 -gt [WhiteHawk.Motion]::FieldHeight(0)*384 -and $h -eq [WhiteHawk.Motion]::ArmorScale(([WhiteHawk.Motion]::BandWindup(12)),0)) 'armor height'
 'PASS 27 thrust and knife targets, support damage and armor scale'
}
