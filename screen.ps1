param($screen)
Set-Content work/screen.txt $screen
$p=Start-Process ./OfflinePC/Test.exe -ArgumentList test -WindowStyle Hidden -PassThru
$p.WaitForExit(12000)
Get-Content work/status.txt -First 6
