#!/usr/bin/env bash
# Y6: so sánh thời gian chạy TUẦN TỰ (1 worker) vs SONG SONG (4 worker)
cd "$(dirname "$0")/.."
PROJ=SauceDemo.Framework/SauceDemo.Framework.csproj
dotnet build $PROJ -c Release --nologo -v q || exit 1

run() {  # $1 = nhãn, $2 = số worker
  local s=$(date +%s)
  dotnet test $PROJ -c Release --no-build --nologo \
    --logger "trx;LogFileName=$1.trx" --results-directory ./Reports \
    -- NUnit.NumberOfTestWorkers=$2 > "Reports/$1.log" 2>&1
  echo $(( $(date +%s) - s ))
}
mkdir -p Reports
seq=$(run sequential 1)
par=$(run parallel 4)
echo "Tuần tự (1 worker) : ${seq}s"
echo "Song song (4 worker): ${par}s"
