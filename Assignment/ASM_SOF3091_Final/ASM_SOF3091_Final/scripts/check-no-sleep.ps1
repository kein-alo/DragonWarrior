# Y3: chứng minh toàn dự án KHÔNG còn lệnh dừng cứng (chụp ảnh kết quả "0 match")
Set-Location (Join-Path $PSScriptRoot '..')
$hits = Get-ChildItem -Recurse -Include *.cs |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
        Select-String -Pattern 'Thread\.Sleep|Task\.Delay|ImplicitWait'
if ($hits) { $hits; Write-Host "CON lenh dung cung / ImplicitWait!" -ForegroundColor Red; exit 1 }
else { Write-Host "0 ket qua Thread.Sleep / ImplicitWait - dat yeu cau" -ForegroundColor Green }
