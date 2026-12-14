# Phần D — Đo thời gian chạy tuần tự và song song (NUnit)

## 1. Cấu hình

- `sequential.runsettings`: đặt `MaxCpuCount=1` và `NumberOfTestWorkers=1` để chạy tuần tự.
- `AssemblyInfo.cs`: `[assembly: Parallelizable(ParallelScope.Fixtures)]` cho phép các TestFixture chạy song song.
- `[assembly: LevelOfParallelism(4)]`: NUnit dùng tối đa 4 worker.
- Mỗi test có `Thread.Sleep(500)` để mô phỏng một lượng công việc ổn định. Đây chỉ là độ trễ giả lập trong project demo nhằm làm rõ chênh lệch thời gian; không phải logic nghiệp vụ của ứng dụng.

## 2. Chạy và đo thời gian

Mở PowerShell tại thư mục chứa file `.csproj`, chạy:

```powershell
dotnet restore
.un-comparison.ps1
```

Script tự động:
1. Chạy tuần tự bằng `sequential.runsettings`.
2. Chạy song song theo cấu hình NUnit trong `AssemblyInfo.cs`.
3. Đo thời gian thực tế bằng `Stopwatch`.
4. In thời gian, độ chênh lệch và mã thoát của từng lần chạy.
5. Báo lỗi nếu một trong hai lần chạy thất bại.

Có thể chạy thủ công:

```powershell
# Tuần tự
dotnet test --settings sequential.runsettings

# Song song
dotnet test
```

## 3. Bảng so sánh kết quả

Điền số giây thực tế được in từ `run-comparison.ps1`:

| Tiêu chí | Chạy tuần tự | Chạy song song |
|---|---:|---:|
| Cấu hình | MaxCpuCount=1, NumberOfTestWorkers=1 | ParallelScope.Fixtures, LevelOfParallelism(4) |
| Số test dự kiến | 5 | 5 |
| Passed | Ghi kết quả thực tế | Ghi kết quả thực tế |
| Failed | Ghi kết quả thực tế | Ghi kết quả thực tế |
| Thời gian | ... giây | ... giây |

**Nhận xét:** Chạy song song có thể giảm thời gian tổng thể vì các fixture độc lập được thực thi đồng thời. Mức cải thiện thực tế phụ thuộc CPU, môi trường và thời gian khởi động test; không nên tự điền số liệu khi chưa chạy trên máy.

## 4. Kiểm tra không có test rớt thêm

- Đối chiếu số lượng `Passed` và `Failed` ở hai lần chạy.
- Kết quả đạt yêu cầu khi cả hai lần đều có `Failed = 0` và cùng số test được thực thi (dự kiến 5).
- Nếu có test lỗi, đọc thông báo lỗi trước khi kết luận song song an toàn.

## 5. Giải thích thread-safe (2–3 câu)

Thread-safe nghĩa là một đoạn chương trình có thể được nhiều luồng truy cập cùng lúc mà không làm dữ liệu bị sai lệch hoặc phát sinh lỗi do tranh chấp. Trong kiểm thử song song, mỗi test nên dùng dữ liệu và tài nguyên độc lập, tránh chia sẻ biến hoặc WebDriver dùng chung nếu không có cơ chế đồng bộ phù hợp. Nhờ vậy, các test chạy đồng thời vẫn cho kết quả ổn định.

## 6. Ảnh minh chứng cần chụp

1. Terminal sau khi chạy `.un-comparison.ps1`, thấy kết quả tuần tự.
2. Terminal sau khi chạy `.un-comparison.ps1`, thấy kết quả song song và bảng thời gian so sánh.
3. Trong Test Explorer hoặc Terminal, thể hiện cả hai lần đều Passed và Failed = 0.

> Lưu ý: Đây là project demo NUnit độc lập trong ZIP. Chưa thể kết luận các test Selenium ở project khác thread-safe nếu chưa kiểm tra cách chúng khởi tạo và chia sẻ WebDriver.
