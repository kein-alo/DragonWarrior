# SauceDemo Framework - Core

Framework kiểm thử UI bằng C#, Selenium WebDriver và NUnit (.NET 8).

## Cấu trúc
- `Pages/`: Page Object Model.
- `Tests/`: các test case NUnit.
- `Core/`: BasePage, DriverFactory, BaseTest.
- `Config/`: cấu hình URL, trình duyệt, timeout, headless.
- `Data/`: dữ liệu kiểm thử.
- `Utilities/`: tiện ích dùng chung.

## Chạy trên Windows PowerShell
Mở PowerShell tại thư mục chứa file `.csproj`, sau đó chạy:

```powershell
dotnet restore
dotnet test
```

Chạy tuần tự:
```powershell
dotnet test -- NUnit.NumberOfTestWorkers=0
```

Chạy song song:
```powershell
dotnet test -- NUnit.NumberOfTestWorkers=4
```

Lọc nhóm Smoke:
```powershell
dotnet test --filter "Category=Smoke"
```

## Đổi trình duyệt
Mở `Config/appsettings.json`, sửa `Browser` thành `Chrome` hoặc `Firefox`.
Có thể đổi `Headless` thành `true` để chạy không hiện cửa sổ trình duyệt.

## Ghi chú
- Mỗi test tạo một WebDriver riêng và đóng ở TearDown, tránh dùng chung driver giữa các test.
- Bật chạy song song ở cấp Fixture bằng `[Parallelizable(ParallelScope.Fixtures)]`.
- BasePage dùng WebDriverWait (explicit wait), không dùng `Thread.Sleep`.
- Selenium Manager của Selenium 4 tự tìm/tải driver phù hợp trong môi trường có internet.
- Namespace dùng thống nhất `SauceDemo_Framework_Core` và các namespace con theo thư mục.
