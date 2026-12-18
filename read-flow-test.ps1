& {
 $sounds=@{}
 foreach($k in 10,58,83,37){
  $card=$x.CardPool.AllCards|Where-Object Key -eq $k
  foreach($look in 0..4){
   $pcm=[WhiteHawk.Motion]::ReadBladePcm($k,$look)
   Assert-HawkTest ($pcm.Length -gt 1000 -and $pcm.Length%2 -eq 0) 'read PCM'
   $sounds[[Convert]::ToBase64String($pcm)]=1
   $contact=[WhiteHawk.Motion]::ReadBladeContact($look)
   Assert-HawkTest ($contact.IsFinite() -and $contact.Y -lt 0) 'parry position'
  }
  foreach($st in 0..3){
   Assert-HawkTest (([WhiteHawk.Motion]::Committed($k,$k,$st) -eq ($st -eq 3)) -and ![WhiteHawk.Motion]::Committed($k,31,$st)) 'do not clear competing input'
  }
  foreach($energy in 0..3){foreach($ally in 0..3){foreach($sortie in 0,1){foreach($burn in 0,1,12){
   $n=$card.Repetitions($energy,$sortie,$burn)
   $expected=$energy -eq 0 -and (($k -eq 10 -and !$ally) -or ($k -eq 58 -and !$sortie) -or ($k -eq 83 -and !$burn))
   Assert-HawkTest ([WhiteHawk.Motion]::EmptyOrder($k,$n,$ally) -eq $expected) "empty $k $energy $ally $sortie $burn"
  }}}}
 }
 Assert-HawkTest ($sounds.Count -eq 20) '20 unique read cues'
 foreach($ms in 0..480){
  $a=[WhiteHawk.Motion]::ReadBladeOpacity($ms/1000)
  $b=[WhiteHawk.Motion]::EmptyXOpacity($ms/1000)
  Assert-HawkTest ($a -ge 0 -and $a -le 1 -and $b -ge 0 -and $b -le 1 -and ($ms -lt 380 -or !$b) -and ($ms -lt 460 -or !$a)) 'read fade'
 }
 'PASS read 384 X cases incl non-X control, 20 sounds, parry contacts and input ownership'
}
