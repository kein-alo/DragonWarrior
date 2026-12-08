#!/usr/bin/env bash
# Y3: chạy bộ test 3 lần liên tiếp, lưu log + .trx từng lần vào Reports/ (để chụp ảnh minh chứng)
set -u
cd "$(dirname "$0")/.."
mkdir -p Reports
pass=0
for i in 1 2 3; do
  echo "================ LẦN CHẠY $i/3 ================"
  dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj \
    --logger "trx;LogFileName=run$i.trx" \
    --logger "console;verbosity=normal" \
    --results-directory ./Reports 2>&1 | tee "Reports/run$i.log"
  [ "${PIPESTATUS[0]}" -eq 0 ] && pass=$((pass+1))
done
echo "KẾT QUẢ: $pass/3 lần XANH"
[ "$pass" -eq 3 ]
