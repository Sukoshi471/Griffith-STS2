& {
 $ErrorActionPreference='Stop'
 if(!$x){. "$PSScriptRoot/host.ps1"}
 $broken=[Collections.Generic.List[string]]::new()
 $ui=Get-Content "$PSScriptRoot/PledgeView.cs" -Raw
 if($ui.Contains('GetDescriptionForPile') -or !$ui.Contains('CitySource') -or !$ui.Contains('tree.ProcessFrame-=Sync')){$broken.Add('Grid tags leaking or obsolete plain-text card view')}
 $view=[WhiteHawk.RoomCover]
 $gate=$view.GetMethod('ShowOrders',56)
 $cases=0
 foreach($map in $false,$true){foreach($capstone in $false,$true){foreach($grid in $false,$true){
  $show=if($gate){$gate.Invoke($null,@($map,$capstone,$grid))}else{$view::TrayAllowed($map,$capstone)}
  if($show -ne (!$map -and !$capstone -and !$grid)){$broken.Add("Tray visibility map=$map deck=$capstone grid=$grid")}
  $cases++
 }}}
 $impl=Get-Content "$PSScriptRoot/RoomCover.cs" -Raw
 if(!$impl.Contains('Peek() is NSimpleCardSelectScreen') -or !$impl.Contains('bool visible=ShowOrders(')){$broken.Add('Grid visibility not wired')}
 if($broken.Count){throw ($broken -join ' / ')}
 'PASS Ancient grid tag lifecycle and 8 tray visibility cases including native selection'
}
