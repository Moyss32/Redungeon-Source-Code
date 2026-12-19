using namespace System.Reflection.Metadata
using namespace System.Reflection.PortableExecutable
param($dll='KnighterAndroid')
$stream=[IO.File]::OpenRead((Resolve-Path "redungeon-4-65-extraido/assemblies/$dll.dll"))
$pe=[PEReader]::new($stream)
$md=[PEReaderExtensions]::GetMetadataReader($pe)
foreach($a in $md.AssemblyReferences){$md.GetString($md.GetAssemblyReference($a).Name)}
foreach($h in $md.TypeDefinitions){
$t=$md.GetTypeDefinition($h)
$n=$md.GetString($t.Name)
if($n -match 'Game$|Activity$|Game1|GameApp|^App$|^Main$|GameHost|GamePlatform|^Program$|^Renderer$|^InputManager$|^MainGame$|^AndroidGame|^GameCore$'){
"$n >> "+(($t.GetMethods() | ForEach-Object {$md.GetString($md.GetMethodDefinition($_).Name)}) -join ' ')}}
foreach($h in $md.TypeReferences){$t=$md.GetTypeReference($h);$ns=$md.GetString($t.Namespace);if($ns -like 'Microsoft.Xna*'){$md.GetString($t.Name)}}
$pe.Dispose()
$stream.Dispose()
