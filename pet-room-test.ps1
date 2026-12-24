# No live nodes. Stage-space fixtures based on native spawn offsets and measured bounds.
if(!('WhiteHawk.Motion' -as [type])){. ./host.ps1}
& {
 $m=[WhiteHawk.Motion]
 function Confirm-PetLayout($ok,$why){if(!$ok){throw $why}}
 $old=$m::FitField(1,0,$false,0,480,960)
 $pet=[Godot.Vector2]::new(195,347)
 $new=if($m.GetMethod('WithPetRoom')){$m::WithPetRoom($old,1,0,$false,0,480,960,$pet)}else{$old}
 $lead=$new.Offset+$new.Zoom*$new.Lead.X
 Confirm-PetLayout ($lead -lt $pet.X -or $lead -gt $pet.Y) "Guts centre $lead inside Osty fixture [$($pet.X),$($pet.Y)]"
 Confirm-PetLayout ($new.Zoom -ge .99 -and $lead -gt 347) 'open room should preserve scale and advance the lead'
 foreach($covered in 0,1){
  $strike=if($m.GetMethod('PetDepth').GetParameters().Count -ge 3){$m::PetDepth($covered,$true,$true)}else{$m::PetDepth($covered,$true)}
  Confirm-PetLayout ($strike -eq $covered) 'preserve foreground strike over enemies, not over map'
  Confirm-PetLayout ($m::PetDepth($covered,$true) -eq 0) 'allow normal native draw order for the bird'
  Confirm-PetLayout ($m::PetDepth($covered,$false) -eq $covered) 'preserve overlay logic in other rooms'
 }

 # 1920x1080 Knights, active leader + transformed Irvine and Zodd. From lab.log at 77.075s.
 $forms=$m::RoomForms(3200,1152,2)
 $old=$m::StagedField(3200,1152,$false,2,551,774,$true)
 $wide=$m::WithPetRoom($old,3200,$forms,$false,2,551,774,([Godot.Vector2]::new(138,425)))
 $large=$m::WithPetRoom($old,3200,$forms,$false,2,551,774,([Godot.Vector2]::new(134,561)))
 Confirm-PetLayout ($wide.Wing.X -gt 0 -and $wide.Rear.X -gt -200) "support blocked by transformed Zodd, unspent right interval $wide"
 Confirm-PetLayout ($large.Rear.Y -lt -310 -or $large.Rear.X -gt -200) "rear face behind Zodd $large"
 # Native HP=20 then HP=120. Correct only the obstruction between two owned units.
 foreach($top in 497.61,379.29){
  $lift=if($m.GetMethod("ClearPetBars")){$m::ClearPetBars(662.53,805.21,656.55,603.63,966.94,$top,60)}else{0}
  Confirm-PetLayout ((656.55+$lift+59.99) -le $top) "Wuppy covers revived Osty at $top"
 }
 Confirm-PetLayout ($m::ClearPetBars(10,20,600,25,60,450,60) -eq 0) 'horizontal separation'
 Confirm-PetLayout ($m::ClearPetBars(10,20,370,12,60,450,60) -eq 0) 'already separated'
 # Redo the exact horizontal calculation after revive and death. DeathAnimationTask
 # may be non-null after StartReviveAnim, including at 120 HP.
 $source=Get-Content "$PSScriptRoot/PetRoom.cs" -Raw
 Confirm-PetLayout (!$source.Contains('IsPlayingDeathAnimation') -and $source.Contains('!pet.IsAlive')) 'stale death task must not hide revived pet'
 $open=$m::StagedField(1,0,$false,0,551,409,$false)
 $fit=$m::WithPetRoom($open,1,0,$false,0,551,409,([Godot.Vector2]::new(139,415)))
 Confirm-PetLayout ($fit.Zoom -eq 1 -and $fit.Lead.X -lt 0) 'measured Osty footprint must leave Guts at full scale'
 Confirm-PetLayout ($open.Equals($m::WithPetRoom($open,1,0,$false,0,551,409,[Godot.Vector2]::Zero))) 'restore after removal'
 $cases=0
 foreach($a in @(@(1,0,0),@(1,0,1),@(49,0,0),@(3,0,0),@(7,4,0),@(128,1,0),@(3200,2,0),@(896,2,0))){
  $mask,$look,$arm=$a
  $forms=$m::RoomForms($mask,0,$look)
  $n=[WhiteHawk.Flight]::Count($mask)
  $radii=@(foreach($id in 0..11){
   $slot=$m::FieldSlot($mask,$id);if($slot -lt 0){continue}
   $m.GetMethod('RestRadius',40).Invoke($null,@([int]$id,[int]$slot,[bool]($forms -band (1 -shl $id)),[bool]$arm))
  })
  foreach($left in 400,480,552,640){foreach($edge in 344,650,746,960){
   $old=$m::StagedField($mask,0,$arm,$look,$left,$edge,$true)
   foreach($missing in [Godot.Vector2]::Zero,([Godot.Vector2]::new([float]::NaN,300)),([Godot.Vector2]::new(1100,1280))){
    Confirm-PetLayout ($old.Equals($m::WithPetRoom($old,$mask,$forms,$arm,$look,$left,$edge,$missing))) 'removed, unmeasurable or remote pet changed existing layout'
   }
   foreach($lane in $pet,([Godot.Vector2]::new(170,380)),([Godot.Vector2]::new(100,510)),([Godot.Vector2]::new(220,410))){
    $new=$m::WithPetRoom($old,$mask,$forms,$arm,$look,$left,$edge,$lane)
    $ctx="mask=$mask $left..$edge $lane $new"
    Confirm-PetLayout ($new.Fitted -and $new.Zoom -le 1 -and [Math]::Abs($new.Offset) -lt 54.01) $ctx
    $hero=$m::LeaderRoom($look)
    $occupied=@([pscustomobject]@{l=$new.Offset-$hero.X*$new.Zoom;r=$new.Offset+$hero.Y*$new.Zoom;y=0})
    for($i=0;$i -lt $n;$i++){
     $foot=$new.Foot($i)
     $l=$new.Offset+($foot.X-$radii[$i])*$new.Zoom;$r=$new.Offset+($foot.X+$radii[$i])*$new.Zoom
     Confirm-PetLayout ($l -ge (9.95-$left) -and $r -le ($edge-33.95)) "stage $i $l..$r $ctx"
     Confirm-PetLayout ($r -le ($lane.X-11.95) -or $l -ge ($lane.Y+11.95)) "pet $i $l..$r $ctx"
     foreach($o in $occupied){
      Confirm-PetLayout ($o.r -lt $l -or $o.l -gt $r -or [math]::Abs($o.y-$foot.Y) -ge 160) "same row overlap $ctx"
     }
     $occupied+=[pscustomobject]@{l=$l;r=$r;y=$foot.Y}
    }
    $cases++
   }
  }}
 }
 "PASS $cases pet fixtures, return to native ordering, stage/target clearance, support row, both vanguards, armor, mounted and forms"
}
