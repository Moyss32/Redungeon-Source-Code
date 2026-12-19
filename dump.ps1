Add-Type -Path "$PSScriptRoot/Mono.Cecil.dll"
$m=[Mono.Cecil.ModuleDefinition]::ReadModule((Resolve-Path 'redungeon-4-65-extraido/assemblies/KnighterAndroid.dll').Path)
foreach($t in $m.GetTypes()){
 foreach($method in $t.Methods){
 if($method.HasBody){
 "## $($t.FullName)::$($method.Name) $($method.FullName)"
 foreach($i in $method.Body.Instructions){$i.ToString()}
 }
 }
}
