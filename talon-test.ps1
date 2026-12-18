$talonAsm=[WhiteHawk.Motion].Assembly
foreach($asset in @{'talon.png'='art/motion/talon.png';'talon-guard.png'='Studio/guard.png';'talon-eye.png'='Studio/cinema.png'}.GetEnumerator()){
 $rs=$talonAsm.GetManifestResourceStream($asset.Key)
 try{
  Assert-HawkTest ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($rs)) -eq (Get-FileHash $asset.Value).Hash) "Talon $($asset.Key)"
 }finally{$rs.Dispose()}
}
$stages=foreach($state in 0..3){[WhiteHawk.Motion]::TalonWindup($state,.3,$false)}
Assert-HawkTest ($stages[0] -gt $stages[1] -and $stages[1] -gt $stages[2] -and $stages[2] -gt [WhiteHawk.Motion]::TalonWindup(2,.3,$true)) 'skip redundant windup'
$talonEgg=$x.StartingRelics[0].ToMutable()
foreach($road in 0..2){
 $talonEgg.Fate=$road
 $talonEgg.ResetBattle()
 foreach($n in 2,3){
  if($n -eq 3){$null=$talonEgg.Take(0,$true)}
  Assert-HawkTest ([WhiteHawk.FalconCard]::AttackBeats(31,$talonEgg.VanguardActed,0,1,$false) -eq $n) "Talon $road / $n hits"
  $time=0
  foreach($k in 0..($n-1)){
   $contact=[WhiteHawk.Motion]::TalonContact($k,$stages[2])
   Assert-HawkTest ($contact -gt $time -and $contact -lt .55) 'Talon beat order'
   $time=$contact
  }
 }
 $null=$talonEgg.Advance(31,$true)
 Assert-HawkTest ($talonEgg.Link(3) -and !$talonEgg.Link(31)) 'different sword continues'
}
$methods=$talonAsm.GetType('WhiteHawk.TalonInput').GetMethods(56)
$count=0
foreach($method in $methods){
 foreach($attr in $method.GetCustomAttributesData()|Where-Object {$_.AttributeType.Name -eq 'HarmonyPatch'}){
  $type=$attr.ConstructorArguments[0].Value
  $name=$attr.ConstructorArguments[1].Value
  $matched=@($type.GetMethods(54)|Where-Object Name -eq $name)
  Assert-HawkTest ($matched.Count -eq 1) "Talon signature $name"
  $count++
 }
}
Assert-HawkTest ($count -eq 7) 'Talon inputs'
'PASS Talon 7 input hooks, 3 atlases, 3 routes, 2/3 hits and sword chain'
