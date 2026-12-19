# Pure pose and receipt invariants. Gameplay evidence is collected in the
# offline game process, never inferred from successful assembly loading.
function Test-HawkAssemblyArt {
 Assert-HawkTest ((Get-Content Actors.cs -Raw).Contains('typeof(HillResume)')) 'resume hook is registered by mod startup'
 $art=@('sword-ridge','grips','fifth-stone','sword-dawn','captain','banner-grip','iron-call','sweep','iron-sweep','low-sweep','sweep-turn','decree','three-hilts','burrow','watch','witness','skybrace','toll','air','standard','portcullis','pas','reply-a','reply-b','reply-c','reply-d','reply-e','give-way','give-way-rear')
 foreach($name in $art){
  $stream=[WhiteHawk.Motion].Assembly.GetManifestResourceStream("$name.png")
  Assert-HawkTest ($null -ne $stream) "missing $name"
  try {
   $head=[byte[]]::new(24)
   $stream.ReadExactly($head,0,24)
   Assert-HawkTest ([Convert]::ToHexString($head,0,8) -eq '89504E470D0A1A0A') "not a png $name"
   $stream.Position=0
   $inside=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($stream))
   Assert-HawkTest ($inside -eq (Get-FileHash -LiteralPath "art/oath/$name.png").Hash) "wrong drawing $name"
  } finally {$stream.Dispose()}
 }
 Write-Host "PASS $($art.Count) motion resources verified against working art"
}
function Test-HawkBodyRegistration {
 $anim=[WhiteHawk.Motion]
 foreach($iron in $false,$true){
  $grip=$anim::EdgeOnSweep($iron)
  $length=$anim::EdgeLength($iron)
  foreach($xscreen in 711,907,1086){
   foreach($yscreen in -325,-249,-186){
    $mark=[Godot.Vector2]::new($xscreen,$yscreen)
    $foot=$anim::EdgePlant($mark,$iron)
    $offset=[Godot.Vector2]::new(($length*.885),0)
    $tip=$foot+$grip+$offset.Rotated($anim::EdgePitch($yscreen,$iron))
    Assert-HawkTest ($tip.DistanceTo($mark) -lt .001) "miss $iron $xscreen $yscreen"
   }
  }
  foreach($yground in -148,-127,-85,-50,-27){
   $pose=$anim::LowStroke($yground,$iron)
   Assert-HawkTest ($pose -in 0,1) 'low stroke selection'
   $aim=[Godot.Vector2]::new(900,$yground)
   $sole=$anim::LowPlant($aim,$iron,$pose)
   $edge=$anim::LowEdge($pose,$iron,$yground)
   Assert-HawkTest ([Math]::Abs($sole.Y) -lt .01) "boot raised during low contact $iron $yground"
   Assert-HawkTest ([Math]::Abs($edge.Item1.DistanceTo($edge.Item2)-$length) -lt .001) "blade length at $iron $yground"
   $tail=$edge.Item2+[Godot.Vector2]::new(431,-52)
   $direction=$edge.Item2-$edge.Item1
   $p=$anim::ShearPoint($edge.Item2,$tail,$direction,0)
   $q=$anim::ShearPoint($edge.Item2,$tail,$direction,.0005)
   $r=$anim::ShearPoint($edge.Item2,$tail,$direction,1)
   Assert-HawkTest ($p.DistanceTo($edge.Item2) -lt .001 -and $r.DistanceTo($tail) -lt .001 -and ($q-$p).Normalized().Dot($direction.Normalized()) -gt .9999) "pressure joins blade $iron $yground"
   $ray=$edge.Item2-$edge.Item1
   $station=$aim-$sole-$edge.Item1
   $projection=$station.Dot($ray)/$ray.LengthSquared()
   Assert-HawkTest ($projection -ge .389 -and $projection -le .961 -and [Math]::Abs($station.Cross($ray)) -lt .09) "low edge $iron $yground"
  }
  foreach($range in 880,960,1110){
   $last=$anim::FoldPlant($range,$iron)+$grip.X+$length
   Assert-HawkTest ($last -le ($range-306)) 'steel on wrong side of rift'
  }
 }
 $steps=@($anim::SweepCel(.03,-.2),$anim::SweepCel(.71,-.14),$anim::SweepCel(.91,-.01),$anim::SweepCel(1,0),$anim::SweepCel(1,.11),$anim::SweepCel(1,.28))
 Assert-HawkTest (($steps -join '-') -eq '0-1-2-3-4-5') 'one wind-up and one strike'
 $inbetweens=@(-.05,.05,.22,.5,.68,.9,1) | ForEach-Object {$anim::SweepStride($_,-.01,$true)}
 Assert-HawkTest (($inbetweens -join ',') -eq '0,0,6,1,2,7,7') 'sprint, hip, foreshortening before any hit'
 foreach($a in $false,$true){
   foreach($s in -1,0,1){
     $sole=$anim::StrokeSoles(3,$s,$a).Y
     foreach($f in 1,2,7,3,4,5){
       $toe=$anim::StrokeSoles($f,$s,$a).Y+$anim::FootLock($f,$s,$a)
       Assert-HawkTest ([Math]::Abs($sole-$toe) -lt .15) "front boot drift $f $s $a"
     }
   }
 }
 Assert-HawkTest ($anim::SweepStride(1,0,$false) -eq 3 -and $anim::SweepStride(1,.024,$false) -eq 3 -and $anim::SweepStride(1,.226,$true) -eq 8) 'one real contact, then the braking step'
 Assert-HawkTest ($anim::LaneRest(-224,$false) -eq 184 -and $anim::LaneRest(216,$false) -ge (216-72+90) -and $anim::LaneRest(216,$false) -le 245 -and $anim::LaneRest(-287,$true) -ge 287) 'let the inner wing and the saddle keep their ground'
 Assert-HawkTest ($anim::RatCel(-.1) -eq -1 -and $anim::RatCel(.07) -eq 0 -and $anim::RatCel(.22) -eq 1 -and $anim::RatCel(.51) -eq 2 -and $anim::RatCel(.92) -eq 5 -and $anim::RatCel(1) -eq -1) 'a rat must return to the ground'
 Assert-HawkTest ($anim::BreachStride(0,0,.131) -gt 0 -and $anim::BreachStride(0,3,.131) -lt 0 -and $anim::BreachStride(1,0,.05) -gt 0) 'each rat enters from its own open crack'
 Assert-HawkTest ($anim::KnotAge(0,$true,0,99,.56,.56) -eq 0 -and $anim::KnotAge(0,$true,1,.03,.56,.56) -lt .032 -and $anim::KnotAge(0,$false,0,99,99,.4) -gt .39) 'last thread must stay taut to Doom but release on victory'
 Assert-HawkTest ($anim::HaftLoad(1,.28,3,-1,.28,-1) -eq 0 -and $anim::HaftLoad(0,2,1,2,.8,-1) -eq 1 -and $anim::HaftLoad(0,3,0,1,.4,0) -eq 1 -and $anim::HaftLoad(0,7,0,1,.8,.8) -eq 0) 'grounded hilt tied to its actual thread'
 Assert-HawkTest ($anim::SwordApproach($true,1,.06) -eq 0 -and $anim::SwordApproach($false,.9,-1) -eq 1 -and $anim::SwordApproach($false,1,.43) -eq 0) 'the four only clear the road for actual advancing steel'
 $rootRay=[Godot.Vector2]::Zero
 foreach($len in 24,26,37,45,55,64,70,85,103,128,160,225,304,485,640,970,1240) {
  foreach($dy in -.11,-.042,0,.042){
   $endRay=[Godot.Vector2]::new($len,$dy*$len)
   $a=$anim::CastOnRoad($rootRay,$endRay,0,-240)
   $b=$anim::CastOnRoad($rootRay,$endRay,0,240)
   for($i=1;$i -le 25;$i++){
    $qa=$anim::CastOnRoad($rootRay,$endRay,$i/25,-240)
    $qb=$anim::CastOnRoad($rootRay,$endRay,$i/25,240)
    $turns=(($b-$a).Cross($qb-$b) -gt 0 -and ($qb-$b).Cross($qa-$qb) -gt 0 -and ($qa-$qb).Cross($a-$qa) -gt 0 -and ($a-$qa).Cross($b-$a) -gt 0)
    Assert-HawkTest $turns "folded shadow quad length=$len dy=$dy row=$i"
    $a=$qa
    $b=$qb
   }
  }
 }
 Assert-HawkTest ($anim::FoldedRoad(.5,940) -gt 60 -and $anim::FoldedRoad(1,900) -gt 95 -and [Math]::Abs($anim::FoldedRoad(0,900)) -lt .001 -and $anim::FoldedRoad(.5,35) -eq 0) 'a cast shadow joins both feet and slope and does not jump before projection'
 Assert-HawkTest ($anim::GiveTheHand(3,2,.4,24) -eq 1 -and $anim::GiveTheHand(0,3,.45,24) -eq 0 -and $anim::GiveTheHand(-1,2,3,.52) -eq 1) 'clear index finger and keep support on the floor'
 Assert-HawkTest ($anim::BuckleRow(.07,.1) -gt $anim::BuckleRow(.07,.9) -and $anim::BuckleRow(.58,.14) -eq 0 -and $anim::BuckleRow(-1,.8) -eq 0) 'hilts cannot reverse before a redirected command'
 Assert-HawkTest ($anim::Listener(0,3,.01,-1,0) -eq 2 -and $anim::Listener(0,3,.4,-1,0) -eq 1) 'first a glance, then look down at the mark'
 Assert-HawkTest ($anim::Arbiter($true,.4,25,22,-1,$false) -eq 4 -and $anim::Arbiter($false,.4,25,22,-1,$false) -eq -1) 'raised hand tracks the actual first manual attack charge'
 Assert-HawkTest ($anim::Arbiter($false,.1,.11,22,-1,$false) -eq 5 -and $anim::Arbiter($false,12,22,.44,-1,$false) -eq 4 -and $anim::Arbiter($false,12,22,24,.6,$true) -eq 5) 'different bend, reversal and Doom phases'
 $dip=@($anim::YieldPose(0,-1),$anim::YieldPose(.3,-1),$anim::YieldPose(.8,-1),$anim::YieldPose(1,0),$anim::YieldPose(1,.2),$anim::YieldPose(1,.4))
 Assert-HawkTest (($dip -join ',') -eq '-1,0,1,1,2,-1') 'third slot clears the lane before the single contact and then gets up'
 Write-Host 'PASS normal, armoured, rear, low and returned blade geometry'
}
function Test-HawkOrderPhases {
 $anim=[WhiteHawk.Motion]
 $rows=@(foreach($i in 1..11){$anim::ReplyRow($i,$false)};foreach($i in 7..10){$anim::ReplyRow($i,$true)})
 Assert-HawkTest (($rows -join ',') -eq (0..14 -join ',')) 'reply atlas rows or beast order'
 Assert-HawkTest ($anim::ReplyRow(0,$false) -eq -1 -and $anim::ReplyRow(11,$true) -eq -1) 'captain and shroud use dedicated drawings'
 foreach($i in 1..6){
  Assert-HawkTest ($anim::AidFrame($i,$false,.35) -eq 0) "ineligible aid $i"
  foreach($sample in .01,.215,.47,.81){Assert-HawkTest ($anim::AidFrame($i,$true,$sample) -in 0,1,2) "aid row $i"}
 }
 Assert-HawkTest ($anim::AidFrame(-1,$true,.3) -eq -1) 'empty aid'
 Assert-HawkTest ($anim::DancePoint(1,$false) -ne $anim::DancePoint(2,$false)) 'different next guards'
 Assert-HawkTest ($anim::DanceLanding(.17,$true) -eq 4 -and $anim::DanceLanding(.34,$true) -eq 5 -and $anim::DanceLanding(.7,$true) -eq 0) 'third confirmed blade recovery'
 Assert-HawkTest ($anim::SalutePose(.1,$false) -eq 0 -and $anim::SalutePose(.5,$false) -eq 1 -and $anim::SalutePose(.9,$false) -eq 0) '81 salute never orders an advance'
 Assert-HawkTest ($anim::SalutePose(.3,$true) -eq 1 -and $anim::SalutePose(.5,$true) -eq 2 -and $anim::SalutePose(1,$true) -eq -1) '50 step only after a real charge'
 Assert-HawkTest ($anim::MantlePose(1,$true,$false,.11,9,99,9) -eq 0 -and $anim::MantlePose(1,$true,$false,.22,9,99,9) -eq 1 -and $anim::MantlePose(1,$true,$false,.26,9,99,.03) -eq 2) 'Conrad opens his hands and braces a hit'
 Assert-HawkTest ($anim::MantlePose(2,$false,$false,9,1.6,99,9) -eq 4 -and $anim::MantlePose(2,$true,$false,9,9,99,.06) -eq 5 -and $anim::MantlePose(2,$false,$true,.35,9,99,4) -eq 3) 'Slan covers one side and yields the floor'
 Assert-HawkTest ($anim::BraceStep(.45,0,$true,$false,0,$false) -eq 1 -and $anim::BraceStep(.69,0,$false,$false,0,$false) -eq 0 -and $anim::BraceStep(.81,0,$false,$false,0,$false) -eq -1) 'cancelled judgement cannot crush anyone'
 Assert-HawkTest ($anim::BraceStep(.66,1,$false,$true,.07,$false) -eq 2 -and $anim::BraceStep(.98,1,$false,$true,.45,$false) -eq 0 -and $anim::BraceStep(.98,1,$false,$true,.45,$true) -eq 2) 'a living recipient gets up, a dead one cannot'
 foreach($id in 0..2){
  Assert-HawkTest ($anim::SpeakerWeight($id,$id,-1,.51) -eq 1 -and $anim::SpeakerWeight($id,-1,$id,.26) -eq 0) "real hand-off for owner $id"
  $seat=$anim::SpeakerSeat($id,[Godot.Vector2]::Zero,1,0)
  Assert-HawkTest ([Math]::Abs($seat.X) -lt 58 -and $seat.Y -le 0) "shared enemy seat $id"
 }
 Assert-HawkTest ($anim::SpeakerWeight(3,3,2,.3) -eq 0) 'Void stays planted when he has the turn'
 $zero=[Godot.Vector2]::Zero
 Assert-HawkTest ($anim::CourtContact(1,$zero).Y -gt -120 -and $anim::CourtContact(2,$zero).Y -lt -160) 'Conrad meets steel below the open wing'
 Assert-HawkTest ($anim::SpeakerSeat(0,[Godot.Vector2]::Zero,1,0).X -lt -30) 'Ubik clears Void sleeve'
 Assert-HawkTest ($anim::ShoulderRoom(1,2,1,.47).X -lt -45 -and $anim::ShoulderRoom(3,2,1,.47).X -gt 35) 'space to open both wings'
 foreach($id in 0..3){
  Assert-HawkTest ($anim::ShoulderRoom($id,-1,2,.29).LengthSquared() -eq 0) "return to ridge on revival $id"
 }
 Assert-HawkTest ($anim::GateRise(.43) -eq 0 -and $anim::GateRise(.97) -eq 1) 'banner precedes gate'
 Assert-HawkTest ($anim::CountGesture(3,-1,.55,.55) -eq -1 -and $anim::CountGesture(3,-1,.81,.81) -eq 0) 'palm turns before it counts'
 Assert-HawkTest ($anim::CountGesture(2,3,10,.01) -eq 0 -and $anim::CountGesture(2,3,10,.129) -eq 1) 'the severed line lets go first'
 Assert-HawkTest ($anim::CountGesture(1,2,20,.43) -eq 2 -and $anim::CountGesture(0,1,20,.01) -eq -1) 'one finger remains until judgement'
 $knots=@(foreach($turn in 0,1,2,3,4,0){$anim::Stitches($turn)})
 Assert-HawkTest (($knots -join ',') -eq '3,3,2,1,0,3') 'stitches initialise advance and reset'
 $duration=$anim.GetMethod('UntilPlant',[Reflection.BindingFlags]'NonPublic,Static')
 $beat=$anim.GetNestedType('OrderBeat',[Reflection.BindingFlags]'NonPublic')
 $reaction=$duration.Invoke($null,@([Enum]::Parse($beat,'Answer')))
 $opening=$duration.Invoke($null,@([Enum]::Parse($beat,'Call')))
 Assert-HawkTest ($reaction -ge .12 -and $reaction -lt .205 -and $opening -ge .5) 'allow an answered rank to join the next charge without cutting the glance'
 $open=$anim.GetMethod('VacantLane',[Reflection.BindingFlags]'NonPublic,Static')
 $lane=$open.Invoke($null,@([float]2.18,[float]80))
 $free=$open.Invoke($null,@([float]8,[float]80))
 $rise=$open.Invoke($null,@([float]8,[float]0.27))
 Assert-HawkTest ($lane -eq 1 -and $free -eq 0 -and $rise -eq 1) 'vacancy full, disabled, rising'
 Write-Host 'PASS 15 reply rows, aid readiness, dance, gate and vacancy timings'
}
Test-HawkAssemblyArt
Test-HawkBodyRegistration
Test-HawkOrderPhases
