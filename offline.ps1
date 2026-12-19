$ErrorActionPreference="Stop"
$compiler="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
& $compiler /nologo /optimize+ /target:library /out:work/LocalMenus.dll work/LocalMenus.cs
if($LASTEXITCODE){exit 1}
Copy-Item work/LocalMenus.dll OfflinePC/ -Force
& $compiler /nologo /out:work/OfflinePatch.exe /reference:work/Mono.Cecil.dll /reference:work/LocalMenus.dll work/OfflinePatch.cs
if($LASTEXITCODE){exit 1}
& ./work/OfflinePatch.exe
if($LASTEXITCODE){exit 1}
& $compiler /nologo /optimize+ /target:winexe /win32icon:work/game.ico /out:OfflinePC/Test.exe /reference:PC/Desktop.dll /reference:mg=PC/MonoGame.Framework.dll work/OfflineTest.cs
if($LASTEXITCODE){exit 1}
$p=Start-Process ./OfflinePC/Test.exe -ArgumentList test -WindowStyle Hidden -PassThru
$p.WaitForExit(12000)
Get-Content work/status.txt -First 8
