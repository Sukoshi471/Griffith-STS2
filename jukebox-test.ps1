& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 function Assert-HawkMusic($ok,$message){if(!$ok){throw "HawkMusic $message"}}
 $p=[WhiteHawk.HawkPlaylist]
 $files=[string[]]@('Music/09 - Sign.mp3','Music/02 ZODDO II.ogg','Music/Ash Crow.wav','Music/Aria.MP3')
 foreach($f in $files){Assert-HawkMusic ($p::Supported($f)) $f}
 foreach($f in @('Music/../bad.mp3','Music//test.wav','outside.ogg','Music/track.exe','Music/C:/a.wav')){Assert-HawkMusic (!$p::Supported($f)) $f}
 foreach($case in @{Zodd=1;GodHand=2;Falcon=3;Femto=0;Camp=-1}.GetEnumerator()){
  Assert-HawkMusic ($p::Match($files,$case.Key) -eq $case.Value) $case.Key
 }
 Assert-HawkMusic ($p::Match(($files+'Music/Zodd/test.wav'),'Zodd') -eq 4) 'folder priority'
 Assert-HawkMusic ($p::Scene($false,$true,$false,$true,$false,$true,$true) -eq 'GodHand') 'boss priority'
 Assert-HawkMusic ($p::Step(0,4,-1) -eq 3 -and $p::Step(3,4,1) -eq 0 -and $p::Step(-1,0,1) -eq -1) 'wrap'
 Assert-HawkMusic ([WhiteHawk.HawkBuild]::Version -eq (Get-Content Griffith/Griffith.json -Raw|ConvertFrom-Json).version) 'version'
 $a=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
 $b=[Runtime.CompilerServices.RuntimeHelpers]::GetUninitializedObject($types['Creature'])
 $hp=$types['Creature'].GetField('_currentHp',52)
 $hp.SetValue($a,50);$hp.SetValue($b,50)
 $foes=[MegaCrit.Sts2.Core.Entities.Creatures.Creature[]]@($a,$b)
 Assert-HawkMusic ([WhiteHawk.CrimsonEgg]::EchoTargets('AllEnemies',$null,$foes).Length -eq 2) 'Locus AoE'
 $hp.SetValue($b,0)
 Assert-HawkMusic ([WhiteHawk.CrimsonEgg]::EchoTargets('AllEnemies',$null,$foes).Length -eq 1) 'dead target'
 Write-Host 'PASS playlist, scenes, version and Locus echo'
}
