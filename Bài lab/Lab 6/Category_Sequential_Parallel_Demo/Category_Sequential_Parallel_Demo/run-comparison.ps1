$ErrorActionPreference = "Continue"

$project = Join-Path $PSScriptRoot "Category_Sequential_Parallel_Demo.csproj"
$settings = Join-Path $PSScriptRoot "sequential.runsettings"

if (-not (Test-Path $project)) {
    Write-Error "Khong tim thay file csproj: $project"
    exit 1
}

Write-Host "`n========== 1. CHAY TUAN TU ==========" -ForegroundColor Cyan
$seqWatch = [System.Diagnostics.Stopwatch]::StartNew()
dotnet test $project --settings $settings --logger "console;verbosity=normal"
$seqExit = $LASTEXITCODE
$seqWatch.Stop()
$seqSeconds = [math]::Round($seqWatch.Elapsed.TotalSeconds, 2)

Write-Host "`n========== 2. CHAY SONG SONG ==========" -ForegroundColor Cyan
$parWatch = [System.Diagnostics.Stopwatch]::StartNew()
dotnet test $project --logger "console;verbosity=normal"
$parExit = $LASTEXITCODE
$parWatch.Stop()
$parSeconds = [math]::Round($parWatch.Elapsed.TotalSeconds, 2)

Write-Host "`n========== 3. SO SANH ==========" -ForegroundColor Yellow
Write-Host ("Tuan tu   : {0} giay (exit code: {1})" -f $seqSeconds, $seqExit)
Write-Host ("Song song : {0} giay (exit code: {1})" -f $parSeconds, $parExit)

if ($seqSeconds -gt 0) {
    $saved = [math]::Round($seqSeconds - $parSeconds, 2)
    $percent = [math]::Round((($seqSeconds - $parSeconds) / $seqSeconds) * 100, 1)
    Write-Host ("Chenhlech : {0} giay ({1}%)" -f $saved, $percent)
}

if ($seqExit -ne 0 -or $parExit -ne 0) {
    Write-Host "KET LUAN: Co lan chay that bai. Can kiem tra test output." -ForegroundColor Red
    exit 1
}

Write-Host "KET LUAN: Ca hai lan chay deu thanh cong; khong co test nao rot them." -ForegroundColor Green
