$ErrorActionPreference="Stop"
$compiler="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
& $compiler /nologo /out:work/KeyboardPatch.exe /reference:work/Mono.Cecil.dll work/KeyboardPatch.cs
if($LASTEXITCODE){exit 1}
& ./work/KeyboardPatch.exe
if($LASTEXITCODE){exit 1}
Copy-Item work/KnighterAndroid.dll KeyboardPC/ -Force
& $compiler /nologo /optimize+ /target:winexe /win32icon:work/game.ico /out:KeyboardPC/Redungeon.exe /reference:PC/Desktop.dll /reference:mg=PC/MonoGame.Framework.dll work/KeyboardRelease.cs
if($LASTEXITCODE){exit 1}
& $compiler /nologo /optimize+ /target:winexe /win32icon:work/game.ico /out:KeyboardPC/Test.exe /reference:PC/Desktop.dll /reference:mg=PC/MonoGame.Framework.dll work/KeyboardTest.cs
if($LASTEXITCODE){exit 1}
$p=Start-Process ./KeyboardPC/Test.exe -ArgumentList test -WindowStyle Hidden -PassThru
$p.WaitForExit(10000)
Get-Content work/status.txt -First 8
