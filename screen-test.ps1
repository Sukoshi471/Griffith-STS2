& {
 $view=[WhiteHawk.Motion].Assembly.GetType('WhiteHawk.RoomCover')
 if(!$view){
  $src=Get-Content -Raw -LiteralPath "$PWD/Motion.cs"
  if($src -match 'HawkMotion",ZIndex=1' -and !$src.Contains('CapstoneContainer')){
   throw 'Repro: persistent HawkMotion draws at +1 while native map and deck are at room depth. No capstone owner check.'
  }
  throw 'Missing overlay gate'
 }
 $tests=0
 foreach($map in $false,$true){foreach($top in $false,$true){foreach($shop in $false,$true){
  $on=$map -or $top -or $shop
  $z=$view::RoomDepth($map,$top,$shop)
  $show=$view::TrayAllowed($map,$top)
  if(($z -eq 0) -ne $on -or ($z -eq 1) -eq $on){throw "bad z $map $top $shop"}
  if($show -ne (!$map -and !$top)){throw "bad hud $map $top"}
  $tests++
 }}}
 $story=foreach($s in 0,1,3,2,0,4,6,4,0){$view::RoomDepth(($s -band 1) -ne 0,($s -band 2) -ne 0,($s -band 4) -ne 0)}
 if(($story -join '') -ne '100010001'){throw "return order $story"}
 "PASS screen ownership $tests map/deck/inventory states, stacked dismissal and restoration"
}
