# Y6: so sánh thời gian chạy TUẦN TỰ (1 worker) vs SONG SONG (4 worker)
Set-Location (Join-Path $PSScriptRoot '..')
$proj = 'SauceDemo.Framework/SauceDemo.Framework.csproj'
New-Item -ItemType Directory -Force -Path Reports | Out-Null
dotnet build $proj -c Release --nologo -v q
if ($LASTEXITCODE -ne 0) { exit 1 }

function Run($label, $workers) {
  $sw = [Diagnostics.Stopwatch]::StartNew()
  dotnet test $proj -c Release --no-build --nologo `
    --logger "trx;LogFileName=$label.trx" --results-directory ./Reports `
    -- NUnit.NumberOfTestWorkers=$workers *> "Reports/$label.log"
  $sw.Stop()
  [math]::Round($sw.Elapsed.TotalSeconds, 1)
}
$seq = Run 'sequential' 1
$par = Run 'parallel' 4
Write-Host "Tuan tu (1 worker)  : $seq s"
Write-Host "Song song (4 worker): $par s"
Write-Host ("Nhanh hon khoang {0:N1} lan" -f ($seq / $par))
