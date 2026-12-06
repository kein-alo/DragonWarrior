#!/usr/bin/env bash
# Y3: chứng minh toàn dự án KHÔNG còn lệnh dừng cứng (chụp ảnh kết quả "0 match")
cd "$(dirname "$0")/.."
if grep -rn --include=*.cs -E 'Thread\.Sleep|Task\.Delay|ImplicitWait' --exclude-dir=bin --exclude-dir=obj .; then
  echo "CON lenh dung cung / ImplicitWait!"; exit 1
else
  echo "0 ket qua Thread.Sleep / ImplicitWait - dat yeu cau"
fi
