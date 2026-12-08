# Y3: chạy bộ test 3 lần liên tiếp, lưu log + .trx từng lần vào Reports/ (để chụp ảnh minh chứng)
Set-Location (Join-Path $PSScriptRoot '..')
New-Item -ItemType Directory -Force -Path Reports | Out-Null
$pass = 0
1..3 | ForEach-Object {
  Write-Host "================ LAN CHAY $_/3 ================"
  dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj `
    --logger "trx;LogFileName=run$_.trx" `
    --logger "console;verbosity=normal" `
    --results-directory ./Reports | Tee-Object -FilePath "Reports/run$_.log"
  if ($LASTEXITCODE -eq 0) { $pass++ }
}
Write-Host "KET QUA: $pass/3 lan XANH"
