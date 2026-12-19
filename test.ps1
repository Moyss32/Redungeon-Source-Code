& ./work/build.ps1
if($LASTEXITCODE){exit 1}
Set-Content work/status.txt 'pending'
$proc=Start-Process ./PC/Redungeon.exe -ArgumentList test -WindowStyle Hidden -PassThru
if($proc.WaitForExit(6500) -or (Get-Content work/status.txt -First 1) -ne "pending"){Get-Content work/status.txt -TotalCount 12}else{Write-Output "timeout $($proc.Id)"}



