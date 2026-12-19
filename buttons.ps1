Add-Type -Path work/Mono.Cecil.dll
$m=[Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path 'KeyboardPC/KnighterAndroid.dll').Path)
foreach($t in $m.GetTypes()){
 if($t.IsEnum -and $t.Name -match 'Button|GameOverAction|Popup|Dialog|ShopItem'){
 "$($t.FullName) "+(($t.Fields | Where-Object HasConstant | ForEach-Object {"$($_.Constant)=$($_.Name)"}) -join ' ')
 }
}
