$compiler="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
& $compiler /nologo /optimize+ /target:library /out:PC/Desktop.dll /reference:mg=PC/MonoGame.Framework.dll work/Desktop.cs work/Render.cs work/Input.cs
if($LASTEXITCODE){exit 1}
& $compiler /nologo /out:work/Patch.exe /reference:PC/Desktop.dll /reference:work/Mono.Cecil.dll work/Patch.cs
if($LASTEXITCODE){exit 1}
Copy-Item PC/Desktop.dll work/ -Force
& ./work/Patch.exe
if($LASTEXITCODE){exit 1}
& $compiler /nologo /optimize+ /target:winexe /win32icon:work/game.ico /out:PC/Redungeon.exe /reference:PC/Desktop.dll /reference:mg=PC/MonoGame.Framework.dll work/Host.cs

