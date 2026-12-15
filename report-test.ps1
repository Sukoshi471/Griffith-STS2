foreach($kind in $types['CardType'].GetEnumValues()){
 $expected=if($kind -eq 'Attack'){'Chase'}elseif($kind -in 'Status','Curse'){'Energy'}else{'None'}
 Assert-HawkTest ([WhiteHawk.MiuraOrder38]::Result($kind,$true).ToString() -eq $expected) "report reward $kind"
 Assert-HawkTest ([WhiteHawk.MiuraOrder38]::Result($kind,$false).ToString() -eq 'None') "no false exhaust $kind"
}
Assert-HawkTest ([WhiteHawk.MiuraOrder38]::Result($null,$true).ToString() -eq 'None') 'empty hand'
foreach($form in 0,1,2){
 $leader=$x.StartingRelics[0].ToMutable()
 $leader.Fate=$form
 $leader.ResetBattle()
 Assert-HawkTest ($leader.Take(0,$false) -and $leader.Take(0,$true) -and !$leader.Take(0,$false)) 'extra vanguard action respects spent state'
}
'PASS report rewards, empty hand and vanguard action'
