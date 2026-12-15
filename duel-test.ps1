if(!("WhiteHawk.Duel" -as [type])){. ./host.ps1}
function Assert-Duel($ok,$msg){if(!$ok){throw $msg}}
$cards=Get-Content deck.json -Raw|ConvertFrom-Json
$seen=@{}
foreach($card in $cards){
 $style=[WhiteHawk.Duel]::Find($card.id)
 Assert-Duel (($null -ne $style) -eq [WhiteHawk.CrimsonEgg]::Sword($card.id)) "mapping $($card.name)"
 if(!$style){continue}
 Assert-Duel ($card.name -eq $style.Name -and !$seen.ContainsKey(($style.Poses -join ','))) 'name or poses'
 $seen[($style.Poses -join ',')]=$true
 foreach($n in 1,2,3){
  $prev=0
  for($i=0;$i -lt $n;$i++){
   $at=$style.Contact($i,$n)
   Assert-Duel ($at -gt $prev -and $at -lt 1) 'contact'
   $prev=$at
  }
 }
}
Assert-Duel ($seen.Count -eq 12) 'twelve skills'
foreach($n in 1..5){foreach($i in 0..($n-1)){
 $seconds=[WhiteHawk.Duel]::Lion($i,$n)*(.56+.115*($n-1))
 Assert-Duel ([math]::Abs($seconds-(.35+.115*$i)) -lt .0001) 'lion contact'
}}
"PASS 12 sword timelines and 15 lion contacts"
$loss=0;$total=0
foreach($extra in 0..2){foreach($sword in 0,2,3){foreach($strength in 0..5){
 $a=([WhiteHawk.Flight]::Strike(1,$false,$sword)+$strength)*(1+$extra)
 $b=([WhiteHawk.Flight]::ChaseDamage(2,$false,$sword,(2+$extra),$strength)+$strength)*(2+$extra)
 $total++
 if($b -lt $a){$loss++;"drop $extra extra, sword $sword, str $strength, $a -> $b"}
}}}
"rank regressions $loss / $total"
Assert-Duel ($loss -eq 0) "rank regression"
foreach($extra in 0..2){foreach($sword in 0,2,3){foreach($strength in 0..20){
 $hits=2+$extra
 $base=[WhiteHawk.Flight]::Strike(2,$false,$sword)
 $now=[WhiteHawk.Flight]::ChaseDamage(2,$false,$sword,$hits,$strength)
 if(($base+$strength)*$hits -ge (5+$sword+$strength)*($hits-1)){Assert-Duel ($now -eq $base) 'unneeded boost'}
 Assert-Duel ([WhiteHawk.Flight]::ChaseDamage(2,$true,$sword,$hits,$strength) -eq (4+$sword)) 'Zodd'
}}}
'PASS 189 bonus and Zodd comparisons'
