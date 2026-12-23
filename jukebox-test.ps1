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
 $other=[string[]]@('Music/Maria.mp3','Music/Aria (Karaoke).wav','Music/Aria.zip','Music/Aria live.ogg')
 Assert-HawkMusic ($p::AriaTrack([string[]]@()) -eq -1) 'empty user library'
 Assert-HawkMusic ($p::AriaTrack($other) -eq -1) 'avoid false Aria matches'
 Assert-HawkMusic ($p::Match([string[]]@('Music/Maria.mp3'),'Hawk') -eq -1) 'scene title boundary'
 $songs=$other+'Music/平沢進 - Ash Crow - 03 Aria.OGG'
 Assert-HawkMusic ($p::AriaTrack($songs) -eq 4) 'numbered Aria'
 Assert-HawkMusic ($p::AriaTrack(($songs+'Music/Hawk/ARIA.wav')) -eq 5) 'prefer exact local title'
 Assert-HawkMusic ($p::Match([string[]]@('Music/03 Aria.mp3','Music/Forces.mp3'),'Hawk') -eq 1) 'keep scene priority'
 Assert-HawkMusic ($p::Match([string[]]@('Music/03 Aria.mp3','Music/Forces.mp3'),'Falcon') -eq 0) 'Falcon theme'
 $builtIn=$p::Included([IO.File]::ReadAllText((Resolve-Path 'music/playlist.txt')))
 Assert-HawkMusic ($builtIn.Length -eq 10 -and @($builtIn|Where-Object Source -eq 'berserk').Count -eq 7) 'seven OST and three originals'
 foreach($entry in $builtIn){
  Assert-HawkMusic (!$p::Supported($entry.Path)) 'bundle not account path'
  Assert-HawkMusic (Test-Path -LiteralPath ('music/'+$entry.Path.Substring($p::Root.Length))) $entry.Title
 }
 $fallback=[WhiteHawk.HawkPlaylist+Track[]]@($builtIn|Where-Object Source -ne 'berserk')
 foreach($entry in $fallback){
  foreach($tag in $entry.Scenes){
   Assert-HawkMusic ($fallback[$p::Resolve($fallback,$tag)].Path -eq $entry.Path) "fallback $tag"
  }
 }
 Assert-HawkMusic (($builtIn|Where-Object Title -eq 'Waiting So Long').Scenes.Count -eq 0) 'manual selection'
 Assert-HawkMusic ($p::Included('../private.mp3|Private|Me|ffffff|Camp|').Length -eq 0) 'manifest rejects traversal'
 $mine=[WhiteHawk.HawkPlaylist+Track]::new('Music/Hawk/Aria.mp3','Aria','User','ff0000',@(),'')
 Assert-HawkMusic ($p::Resolve((@($mine)+$builtIn),'Hawk') -eq 0) 'prefer user choice'
 $combined=[WhiteHawk.HawkPlaylist+Track[]](@($mine)+$builtIn)
 Assert-HawkMusic ($combined[$p::Resolve($combined,'Camp')].Title -eq 'Gatsu') 'use packaged camp track'
 $lyrics=$p::Lyrics("[ar:example]`n[01:02.005][00:04.5]A`n[00:08.12]B`n[00:99.8]ignored")
 Assert-HawkMusic ($lyrics.Length -eq 3 -and $lyrics[0].Item1 -eq 4.5 -and $lyrics[1].Item2 -eq 'B' -and $lyrics[2].Item1 -eq 62.005) 'LRC, repeats and order'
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
