& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 function Assert-Ancient($ok,$why){if(!$ok){throw "Ancient $why"}}
 $pool=$x.CardPool.AllCards
 $old=@($pool|Where-Object {$_ -is [WhiteHawk.FalconCard]})
 $new=@($pool|Where-Object Rarity -eq Ancient)
 Assert-Ancient ($old.Count -eq 92 -and $new.Count -eq 2 -and $pool.Count -eq 94) 'model counts'
 for($i=0;$i -lt 92;$i++){Assert-Ancient ($pool[$i] -is [WhiteHawk.FalconCard] -and $pool[$i].Key -eq $i) "legacy ID $i"}
 $teeth=@($pool |Where-Object {$_ -is [BaseLib.Abstracts.ITranscendenceCard]})
 $books=@($pool |Where-Object {$_ -is [BaseLib.Abstracts.ITomeCard]})
 Assert-Ancient ($teeth.Count -eq 1 -and $teeth[0] -is [WhiteHawk.MiuraDawn]) 'tooth must only transform MiuraDawn'
 $city=$teeth[0].GetTranscendenceTransformedCard()
 $book=$books[0]
 Assert-Ancient ($city -is [WhiteHawk.CityInHand] -and $book -is [WhiteHawk.YouAreMine] -and $books.Count -eq 1 -and $book.TomeCharacter -eq $x) 'two native rewards'
 Assert-Ancient (!([BaseLib.Abstracts.ITranscendenceCard].IsAssignableFrom([WhiteHawk.DistantKeep]))) 'not temporary castle'
 Assert-Ancient ($city.CanonicalKeywords -contains 'Exhaust' -and $city.EnergyCost.Canonical -eq 0 -and $city.DynamicVars['HawkValue'].IntValue -eq 2) 'base city'
 Assert-Ancient ($book.Type -eq 'Power' -and $book.EnergyCost.Canonical -eq 2) 'base tome'
 foreach($card in $city,$book){
  Assert-Ancient (!$card.CanBeGeneratedInCombat -and !$card.CanBeGeneratedByModifiers -and $card.Rarity -eq 'Ancient') 'generation'
  $clone=$card.ToMutable()
  $clone.GetType().GetMethod('UpgradeInternal',52).Invoke($clone,@($false))
  if($card -eq $city){Assert-Ancient ($clone.DynamicVars['HawkValue'].IntValue -eq 3) 'city+'}
  else{Assert-Ancient ($clone.EnergyCost.GetResolved() -eq 1) 'tome+'}
  Assert-Ancient (!([WhiteHawk.SnowHill]::CanRemember($clone))) 'snow'
 }
 $limit=[WhiteHawk.CityInHand].GetMethod('Limit',56)
 foreach($n in 2,3){foreach($h in 0..11){
  Assert-Ancient ($limit.Invoke($null,@($n,$h)) -eq [Math]::Min($n,[Math]::Max(0,10-$h))) "hand $h selections $n"
 }}
 $a1=$pool[3].ToMutable()
 $a2=$pool[3].ToMutable()
 $b=$pool[66].ToMutable()
 $d=[MegaCrit.Sts2.Core.Models.CardModel[]]@($a1,$b)
 $r=[MegaCrit.Sts2.Core.Models.CardModel[]]@($a2,$a1)
 $opts=@([WhiteHawk.CityInHand].GetMethod('Options',56).Invoke($null,@($d,$r)))
 Assert-Ancient ($opts.Count -eq 3 -and $opts[-1] -eq $a2) 'same-name copies versus same instance'
 $egg=$x.StartingRelics[0].ToMutable()
 $egg.ResetBattle()
 $label=$egg.GetType().GetMethod('CityAmbush',52)
 Assert-Ancient ($null -ne $label) 'City selection must distinguish an already registered Ambush'
 $fresh=$label.Invoke($egg,@($a1))
 Assert-Ancient ($fresh -and !$label.Invoke($egg,@($pool[0])) -and $egg.Pending -eq 0) 'preview is read-only'
 Assert-Ancient ($egg.Register($a1) -and !$egg.Register($a1) -and $egg.Register($b) -and $egg.Register($a2) -and !$egg.Register($pool[0]) -and $egg.Pending -eq 3) 'ambush source identity'
 $a3=$pool[3].ToMutable()
 $used=$label.Invoke($egg,@($a1))
 Assert-Ancient ($used -and $used -ne $fresh -and $label.Invoke($egg,@($a3)) -eq $fresh -and $egg.Pending -eq 3) 'queued source only, not its twin'
 $batch=$egg.GetType().GetMethod('ReserveBatch',52).Invoke($egg,$null)
 Assert-Ancient ($batch.Count -eq 3 -and $batch[0] -eq $a1 -and $batch[1] -eq $b -and $batch[2] -eq $a2) 'tray order'
 Assert-Ancient ($label.Invoke($egg,@($a1)) -eq $used) 'reserved still counted this turn'
 $egg.NewTurn()
 Assert-Ancient ($label.Invoke($egg,@($a1)) -eq $fresh) 'new turn restores City preview'
 Assert-Ancient ($egg.Pending -eq 0 -and $egg.Register($a1)) 'turn expiry'
 'PASS Ancient IDs, two rewards, 24 hand limits, same-name instances, ordered queue, source deduplication and expiry'
}
