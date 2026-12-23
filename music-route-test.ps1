$ErrorActionPreference='Stop'
. "$PSScriptRoot/host.ps1"
function Assert-MusicRoute($ok,$message){if(!$ok){throw $message}}
$r=[WhiteHawk.MusicRoute]::new()
$p=[WhiteHawk.HawkPlaylist]
$b=$p::Included([IO.File]::ReadAllText((Resolve-Path 'music/playlist.txt')))
Assert-MusicRoute ($r.ResolveScene("Hawk",$true,1,100) -eq 'Hawk') 'off by default'
$r.OptIn=$true
$s=foreach($h in 68,25,28,24,39,40){$r.ResolveScene("Hawk",$true,$h,100)}
Assert-MusicRoute (($s -join '/') -ceq 'Hawk/Crisis/Crisis/Crisis/Crisis/Hawk') 'hysteresis'
foreach($scene in 'Boss','Elite','Hawk','Femto','Falcon'){
 $r.Clear()
 foreach($h in 20,20,0,20){
  $k=$r.ResolveScene($scene,$true,$h,100)
  Assert-MusicRoute (($k -eq 'Crisis') -eq ($h -gt 0)) "death or revive $scene"
 }
 Assert-MusicRoute ($r.ResolveScene($scene,$false,2,100) -eq $scene) 'leave'
 Assert-MusicRoute ($r.ResolveScene($scene,$true,2,100,$true) -eq $scene) 'external'
}
foreach($scene in 'Eclipse','GodHand','Zodd'){Assert-MusicRoute ($r.ResolveScene($scene,$true,10,100) -eq $scene) $scene}
Assert-MusicRoute ($r.ResolveScene("Boss",$true,21,84) -eq 'Crisis' -and $r.ResolveScene("Boss",$true,21,52) -eq 'Boss' -and $r.ResolveScene("Boss",$true,1,0) -eq 'Boss') 'max hp'
$lib=[WhiteHawk.HawkPlaylist+Track[]]@((1..100|ForEach-Object {[WhiteHawk.HawkPlaylist+Track]::new("Music/专辑$_/同名.ogg","同名","user","aabbcc",@(),"")})+$b)
$missing=$false
Assert-MusicRoute ($r::Filter($lib,'',2).Length -eq 100 -and $r::Filter($lib,'专辑15/',0)[0] -eq 14 -and $r::Filter($lib,'',1).Length -eq 10) 'filter 110'
Assert-MusicRoute ($r::Filter($b,'',2).Length -eq 0 -and $r::Filter(@($lib[1]),'同名',2)[0] -eq 0) 'zero and single'
$expected=@{Hawk='Forces';Camp='Gatsu';Shop='Gatsu';Rest='Gatsu';Elite='Sign';Boss='Sign';Eclipse='Fear';Zodd='Sign';GodHand='Behelit';Femto='Sign';Falcon='Tell Me Why';Crisis='Eyes In The Void'}
foreach($scene in $r::Slots){
 $idx=$r.Choose($b,$scene,[ref]$missing)
 Assert-MusicRoute ($idx -ge 0 -and !$missing -and $b[$idx].Title -ceq $expected[$scene]) "empty library $scene"
}
$oldPath='res://Griffith/music/AKindOfHope.mp3'
$r.Bound['Camp']=$oldPath
Assert-MusicRoute ($b[$r.Choose($b,'Shop',[ref]$missing)].Path -eq $oldPath -and !$missing) 'existing user binding'
$r.Bound.Clear()
$local=[WhiteHawk.HawkPlaylist+Track]::new('Music/Camp/Gatsu.wav','Gatsu','Local','abcdef',@(),'')
$both=[WhiteHawk.HawkPlaylist+Track[]](@($local)+$b)
Assert-MusicRoute ($r.Choose($both,'Rest',[ref]$missing) -eq 0 -and $r::Filter($both,'Gatsu',1).Length -eq 1 -and $r::Filter($both,'Gatsu',2).Length -eq 1) 'preserve local copy'
[void]$r.Broken.Add($local.Path)
Assert-MusicRoute ($both[$r.Choose($both,'Rest',[ref]$missing)].Source -eq 'berserk') 'local to OST'
$r.Broken.Clear()
$r.Bound['Shop']=$lib[60].Path
$r.Bound['Crisis']=$lib[60].Path
$copy=[WhiteHawk.MusicRoute]::new();$copy.Restore($r.Pack())
Assert-MusicRoute ($copy.OptIn -and $copy.Choose($lib,'Crisis',[ref]$missing) -eq 60) 'bound'
Assert-MusicRoute ($b[$copy.Choose($b,'Shop',[ref]$missing)].Title -eq 'Gatsu' -and $missing) 'missing'
[void]$r.Broken.Add($lib[60].Path)
Assert-MusicRoute ($lib[$r.Choose($lib,'Shop',[ref]$missing)].Title -eq 'Gatsu' -and $missing) 'bad local'
[void]$r.Broken.Add(($b|Where-Object Title -eq 'Gatsu').Path)
Assert-MusicRoute ($lib[$r.Choose($lib,'Shop',[ref]$missing)].Path -eq $oldPath) 'original recording fallback'
[void]$r.Broken.Add($oldPath)
Assert-MusicRoute ($r.Choose($lib,'Shop',[ref]$missing) -eq -1) 'no playable, original'
$r.Restore("v1:0"+[char]10+"Hawk|Music/../x.ogg")
Assert-MusicRoute ($r.Bound.Count -eq 0 -and !$r.OptIn) 'bad path'
"PASS 0/1/100 local, source, duplicate name, stable binding, bad audio fallback, $s, exclusive, disabled, external, revive, max HP and end"
