param([System.Reflection.Assembly]$Assembly)
$ErrorActionPreference='Stop'
if(!$Assembly){. ./host.ps1;$Assembly=$m}
function Assert-BattleCheck($ok,[string]$msg){if(!$ok){throw $msg}}
$a=$Assembly.GetType('WhiteHawk.FieldAudio',$true)
$get=$a.GetMethod('Get',40)
$asmstream=$Assembly.GetManifestResourceStream("CombatFoley.bin")
$stored=(Get-FileHash -LiteralPath 'art/sound/CombatFoley.bin').Hash
try{Assert-BattleCheck ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($asmstream)) -eq $stored) 'embedded mismatch'}finally{$asmstream.Dispose()}
$outf=[IO.MemoryStream]::new()
$writer=[IO.BinaryWriter]::new($outf)
try{
 foreach($i in 0..63){
  $data=$get.Invoke($null,@($i))
  Assert-BattleCheck ($data.Length -ge 3000 -and $data.Length%2 -eq 0) "empty audio $i"
  $writer.Write([int]$data.Length)
  $writer.Write([byte[]]$data)
 }
}finally{$writer.Dispose()}
Assert-BattleCheck ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($outf.ToArray())) -eq $stored) 'reconstructed bank'
$sw=$a.GetMethod('Steel',40)
foreach($i in 0..89){
 foreach($metal in $true,$false){
  $data=$sw.Invoke($null,@($i,$metal)); $sample=if($metal){(25,26,29)[$i%3]}else{42+$i%3}
  $expected=$get.Invoke($null,@($sample))
  Assert-BattleCheck ($data.Length -eq ($expected.Length+7680)) 'length'
  Assert-BattleCheck ([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([byte[]]$data[7680..($data.Length-1)])) -eq [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([byte[]]$expected))) 'attack sampler lookup'
 }
}
$fx=$Assembly.GetType('WhiteHawk.Motion',$true)
$hits=$fx.GetMethod('CourtHitSample',40)
$surface=$fx.GetNestedType('ClawSurface')
$cues=foreach($i in 0..5){
 $which=('Guard','Guard','Break','Wound','Wound','Wound')[$i]
 $hits.Invoke($null,@(2,$i,[Enum]::Parse($surface,$which)))
}
Assert-BattleCheck (($cues -join ',') -eq '53,54,55,57,56,58') 'Slan sequence'
Assert-BattleCheck ($hits.Invoke($null,@(2,0,[Enum]::Parse($surface,'Miss'))) -eq -1) 'miss'
Assert-BattleCheck ($hits.Invoke($null,@(1,1,[Enum]::Parse($surface,'Guard'))) -eq 60) 'Conrad block'
Assert-BattleCheck ($hits.Invoke($null,@(1,1,[Enum]::Parse($surface,'Wound'))) -eq 59) 'Conrad hit'
$gain=$fx.GetMethod('CombatDb',40)
Assert-BattleCheck ([Math]::Abs($gain.Invoke($null,@([single]0.5))+6.0206) -lt 0.001) 'single gain'
Assert-BattleCheck ($gain.Invoke($null,@([single]1)) -eq 0) 'unity gain'
Assert-BattleCheck (!(Select-String -LiteralPath 'FieldAudio.cs' -Pattern 'Environment.ProcessPath|File.OpenRead' -Quiet)) 'external bank would change audio between installs'
'PASS 64 loaded recordings, embedded SHA-256 identical, 180 blade mappings, actual guard/break/wound sequence, miss silent'
