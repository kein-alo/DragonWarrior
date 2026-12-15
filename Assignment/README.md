# CLB Vũ Hổ – Bộ kiểm thử giao diện tự động

[![tests](https://github.com/kein-alo/DragonWarrior/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/kein-alo/DragonWarrior/actions/workflows/tests.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![NUnit](https://img.shields.io/badge/NUnit-4.3.2-22A559)
![Selenium](https://img.shields.io/badge/Selenium%20WebDriver-4.52.0-43B02A?logo=selenium&logoColor=white)
![Tests](https://img.shields.io/badge/ca%20ki%E1%BB%83m%20th%E1%BB%AD-20-blue)

**Mục lục**

1. [Mô tả](#1-mô-tả)
2. [Công nghệ](#2-công-nghệ)
3. [Cấu trúc thư mục](#3-cấu-trúc-thư-mục)
4. [Cách chạy](#4-cách-chạy)
5. [Ảnh minh họa](#5-ảnh-minh-họa)
6. [Danh mục ca kiểm thử](#6-danh-mục-ca-kiểm-thử)
7. [Luồng xử lý (Workflow) của website](#7-luồng-xử-lý-workflow-của-website)
8. [Kiến trúc framework](#8-kiến-trúc-framework)
9. [Cấu hình](#9-cấu-hình)
10. [Báo cáo đầu ra](#10-báo-cáo-đầu-ra)
11. [Xử lý sự cố](#11-xử-lý-sự-cố)
12. [Thông tin dự án](#12-thông-tin-dự-án)

---

## 1. Mô tả

Bộ kiểm thử giao diện tự động (Selenium WebDriver + NUnit trên .NET 10) cho website CLB Võ thuật Vũ Hổ <https://vuho123.onrender.com/>, bao phủ đăng nhập, đăng ký tập thử, phân quyền quản trị và thao tác thêm/sửa/xóa mềm sản phẩm, thành viên, đồng thời tự xuất báo cáo HTML, Excel, PDF kèm ảnh chụp màn hình sau mỗi ca. Luồng xử lý của website, chia nhánh Positive và Negative, được mô tả ở [mục 7](#7-luồng-xử-lý-workflow-của-website).

## 2. Công nghệ

| Thành phần | Phiên bản | Vai trò |
|---|---|---|
| .NET SDK / `net10.0` | 10.0 | Nền tảng build và chạy test |
| C# | 14 (đi kèm SDK 10), `Nullable` + `ImplicitUsings` bật | Ngôn ngữ |
| NUnit | 4.3.2 | Framework kiểm thử |
| NUnit3TestAdapter | 5.0.0 | Cầu nối để `dotnet test` / Visual Studio nhận test NUnit |
| Microsoft.NET.Test.Sdk | 17.14.0 | Test host |
| Selenium.WebDriver | 4.52.0 | Điều khiển trình duyệt (Selenium Manager tự tải driver) |
| ClosedXML | 0.105.0 | Xuất báo cáo Excel (`.xlsx`) |
| NUnit.Analyzers, coverlet.collector | 4.7.0, 6.0.4 | Phân tích mã test, thu thập coverage |
| Google Chrome (headless) | bản mới | Duyệt web khi test; còn dùng để in báo cáo HTML thành PDF |
| Mẫu thiết kế | Page Object Model, data-driven (JSON) | Tổ chức mã test |

Trình duyệt hỗ trợ trong mã: **Chrome** (mặc định), Firefox, Edge.

## 3. Cấu trúc thư mục

```text
DragonWarrior/                                  # kho Git
└── Assignment/
    ├── README.md                               # file này
    └── ASM_SOF3091_Final/ASM_SOF3091_Final/    # thư mục gốc của dự án
        ├── .github/workflows/tests.yml           # CI (tên hiển thị: tests)
        ├── .gitignore
        ├── VuHo.Framework.slnx              # Solution
        ├── VuHo.Framework.runsettings       # Biến môi trường test (tài khoản, headless)
        └── VuHo.Framework/                  # Project test duy nhất
            ├── VuHo.Framework.csproj
            ├── appsettings.json                  # BaseUrl, Browser, TimeoutSeconds, Headless
            ├── Base/
            │   ├── BaseTest.cs                   # Mở/đóng trình duyệt, chụp ảnh, ghi nhận kết quả
            │   └── TestRunSetup.cs               # [SetUpFixture]: xuất báo cáo sau khi chạy xong
            ├── Config/
            │   ├── AppSettings.cs                # Mô hình cấu hình
            │   └── ConfigReader.cs               # Đọc appsettings + biến môi trường + runsettings
            ├── Pages/                            # Page Object
            │   ├── BasePage.cs                   # Chờ phần tử, click, nhập liệu dùng chung
            │   ├── LoginPage.cs
            │   ├── RegistrationPage.cs           # Gồm giải CAPTCHA phép tính
            │   ├── AdminMembersPage.cs
            │   └── AdminProductsPage.cs
            ├── Tests/
            │   ├── DangNhapTests.cs              # 8 ca (7 ca đọc từ JSON + 1 ca "ghi nhớ")
            │   ├── DangKyTests.cs                # 6 ca
            │   ├── AdminThemThanhVienTests.cs    # 3 ca
            │   └── AdminQuanLySanPhamTests.cs    # 3 ca
            ├── TestData/
            │   └── auth_test_cases.json          # Dữ liệu cho các ca đăng nhập
            ├── Helpers/
            │   ├── TestMetadataAttribute.cs      # Gắn tính năng / bước / kết quả mong đợi lên test
            │   ├── TestExecutionTracker.cs       # Gom kết quả an toàn khi chạy song song
            │   ├── ScreenCaptureService.cs       # Chụp ảnh PASSED_/FAILED_<tên ca>_<giờ>.png
            │   ├── ReportGenerator.cs            # Xuất HTML + Excel theo nhóm tính năng
            │   ├── PdfReportGenerator.cs         # HTML → PDF bằng Chrome headless
            │   └── LatestRunLogGenerator.cs      # Ghi LatestTestRun.log
            └── TestResults/CLB_VuHo/             # (tự sinh khi chạy) báo cáo, ảnh, log
```

> Tên project là `VuHo.Framework`; namespace trong mã là `ClbVo.Framework`.

## 4. Cách chạy

### 4.0. Dành cho người mới bắt đầu (đọc phần này trước)

Phần này viết cho người **chưa biết gì về dự án, lập trình hay kiểm thử**. Nếu bạn đã quen với .NET và Selenium, bỏ qua và đi thẳng tới [4.1](#41-yêu-cầu).

**a) Dự án này làm gì, hiểu đơn giản?**

Website CLB Võ thuật Vũ Hổ có nhiều chức năng: đăng nhập, đăng ký tập thử, quản lý thành viên, quản lý sản phẩm. Mỗi lần website được sửa, người kiểm thử phải mở trình duyệt và bấm thử từng chức năng để chắc chắn chúng còn chạy đúng. Việc này lặp đi lặp lại, mất thời gian và dễ sót.

Dự án này giao việc đó cho một **"robot"**: nó tự mở Chrome, tự gõ chữ, tự bấm nút, đối chiếu với kết quả mong đợi, chụp ảnh màn hình rồi xuất báo cáo. Bạn chỉ cần chạy **một lệnh** và chờ khoảng 3 phút.

```text
Bạn chạy 1 lệnh  →  Robot mở Chrome, thao tác như người thật  →  So sánh với kết quả mong đợi  →  Báo cáo Passed / Failed + ảnh chụp
```

**b) Thuật ngữ cần biết**

| Thuật ngữ | Giải thích dễ hiểu |
|---|---|
| **Kiểm thử tự động** | Dùng chương trình để kiểm tra phần mềm thay cho người bấm tay |
| **Ca kiểm thử (test case)** | Một tình huống cụ thể cần kiểm tra, ví dụ "đăng nhập sai mật khẩu thì phải báo lỗi". Dự án có 20 ca |
| **Positive / Negative** | Positive: dùng đúng, mong đợi thành công. Negative: dùng sai (nhập thiếu, sai quyền...), mong đợi bị chặn hoặc báo lỗi |
| **Passed / Failed** | Passed: kết quả thực tế đúng như mong đợi. Failed: khác mong đợi |
| **Selenium** | Thư viện giúp chương trình điều khiển trình duyệt như người thật |
| **NUnit** | Khung viết và chạy các ca kiểm thử bằng C# |
| **.NET SDK** | Bộ công cụ của Microsoft để biên dịch và chạy chương trình C#; lệnh `dotnet` đến từ đây |
| **Terminal / PowerShell** | Cửa sổ gõ lệnh bằng chữ thay vì bấm chuột |
| **Git, clone** | Git là công cụ lưu mã nguồn; *clone* là tải toàn bộ mã nguồn từ GitHub về máy |
| **Headless** | Chạy trình duyệt ngầm, không hiện cửa sổ (dùng trên máy chủ) |
| **CI (GitHub Actions)** | Dịch vụ của GitHub tự chạy kiểm thử mỗi khi có mã mới đẩy lên; kết quả hiện ở tab *Actions* và huy hiệu CI ở đầu trang |

**c) Cài những gì trên máy (làm một lần)**

| # | Phần mềm | Tải ở đâu | Kiểm tra đã cài đúng |
|---|---|---|---|
| 1 | Git | <https://git-scm.com/downloads> | Mở PowerShell, gõ `git --version` → in ra số phiên bản |
| 2 | .NET SDK 10.0 | <https://dotnet.microsoft.com/download/dotnet/10.0> (chọn **SDK**, không chọn Runtime) | `dotnet --version` → in ra `10.x.x` |
| 3 | Google Chrome | <https://www.google.com/chrome/> | Mở được Chrome |
| 4 | *(Tùy chọn)* Visual Studio Code | <https://code.visualstudio.com/> | Dùng để đọc mã và mở báo cáo |

Cài xong .NET SDK hoặc Git, hãy **đóng rồi mở lại PowerShell** để máy nhận lệnh mới. Gõ `dotnet --version` mà báo "không nhận ra lệnh" nghĩa là chưa cài hoặc chưa mở lại cửa sổ.

**d) Cách mở PowerShell đúng thư mục (Windows)**

Mở thư mục cần dùng trong File Explorer → bấm vào **thanh địa chỉ** phía trên → gõ `powershell` → nhấn **Enter**. Cửa sổ lệnh sẽ mở sẵn đúng thư mục đó.

**e) Chạy nhanh trong 5 bước**

1. Cài đủ 3 phần mềm đầu ở mục (c).
2. Tạo thư mục trống, ví dụ `D:\clb-vuho-tests`, mở PowerShell tại đó (mục d) và tải mã nguồn:
   ```powershell
   git clone https://github.com/kein-alo/DragonWarrior.git
   cd DragonWarrior\Assignment\ASM_SOF3091_Final\ASM_SOF3091_Final
   ```
3. Tải các thư viện cần thiết (cần Internet, lần đầu mất vài phút):
   ```powershell
   dotnet restore
   ```
4. Chạy toàn bộ 20 ca kiểm thử:
   ```powershell
   dotnet test VuHo.Framework/VuHo.Framework.csproj --settings VuHo.Framework.runsettings
   ```
5. Khi terminal dừng lại, mở thư mục `VuHo.Framework\TestResults\CLB_VuHo` và bấm đúp một file `BaoCao_*.html` để xem báo cáo.

**f) Khi đang chạy, bạn sẽ thấy gì?**

- Cửa sổ Chrome **tự mở, tự gõ, tự đóng nhiều lần**. Đó là bình thường. Đừng bấm chuột hay gõ phím vào cửa sổ đó, vì sẽ làm ca đang chạy bị lỗi.
- Mỗi ca mất khoảng 3–15 giây, cả lượt chạy khoảng 3 phút.
- Lần đầu có thể chậm hơn vì website miễn phí trên `onrender.com` cần thời gian "thức dậy".

**g) Đọc kết quả thế nào?**

| Bạn thấy | Ý nghĩa |
|---|---|
| Terminal in tổng số ca **Passed** và **Failed** | Tổng kết cả lượt chạy; mong đợi tổng là 20 ca |
| File `BaoCao_*.html` | Báo cáo trực quan: có bộ lọc Tất cả / Đạt / Lỗi, bấm vào ảnh nhỏ để phóng to |
| File `BaoCao_*.xlsx` | Cùng nội dung ở dạng Excel |
| File `BaoCao_*.pdf` | Bản in được, gửi cho người khác |
| Thư mục `Images` | Ảnh chụp cuối mỗi ca: `PASSED_…` là đạt, `FAILED_…` là lỗi |
| File `LatestTestRun.log` | Nhật ký chữ của lượt chạy mới nhất |

**h) Câu hỏi thường gặp**

| Câu hỏi | Trả lời |
|---|---|
| Có ca **Failed** thì mã của mình sai à? | Chưa chắc. Mở ảnh `FAILED_…png` và cột "Lỗi" trong báo cáo để xem nguyên nhân. Lượt chạy gần nhất có 1 ca Failed do **website** trả trang lỗi, không phải do mã kiểm thử (xem [mục 5](#5-ảnh-minh-họa)) |
| Chạy kiểm thử có làm hỏng website không? | Không xóa dữ liệu thật. Nhưng ca đăng ký tập thử và ca thêm thành viên **tạo bản ghi thử** (tên bắt đầu bằng `Kiểm thử`) và không tự xóa; hãy dọn định kỳ |
| Cần tài khoản đăng nhập không? | Không cần tự tạo. Tài khoản kiểm thử đã được cấu hình sẵn trong `VuHo.Framework.runsettings` |
| Chạy lại nhiều lần có sao không? | Không sao. Báo cáo được ghi đè, ảnh mới được thêm vào thư mục `Images` |
| Chỉ muốn chạy một phần thì sao? | Xem các lệnh `--filter` ở [mục 4.4](#44-chạy-toàn-bộ-test) |
| Không muốn thấy cửa sổ Chrome? | Xem chế độ headless ở [mục 4.5](#45-chạy-không-hiện-trình-duyệt-headless-hoặc-trên-linuxmacos) |
| Gặp lỗi lạ? | Tra bảng ở [mục 11](#11-xử-lý-sự-cố) |

### 4.1. Yêu cầu

| Yêu cầu | Kiểm tra |
|---|---|
| [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) | `dotnet --version` phải in ra `10.x.x` |
| Google Chrome bản mới | Mở được Chrome; Selenium Manager sẽ tự tải ChromeDriver tương ứng |
| Internet | Truy cập được `api.nuget.org` (khôi phục gói) và `vuho123.onrender.com` (website được test) |

Đã chạy thực tế trên Windows 10 (10.0.19045) với .NET 10.0.15. Linux/macOS xem mục [4.5](#45-chạy-không-hiện-trình-duyệt-headless-hoặc-trên-linuxmacos).

### 4.2. Lấy mã nguồn vào thư mục trống

Tạo một thư mục trống rồi clone kho về, sau đó đi vào thư mục gốc của dự án (nơi có `VuHo.Framework.slnx`).

**Windows (PowerShell):**

```powershell
mkdir D:\clb-vuho-tests
cd D:\clb-vuho-tests
git clone https://github.com/kein-alo/DragonWarrior.git
cd DragonWarrior\Assignment\ASM_SOF3091_Final\ASM_SOF3091_Final
```

**Linux/macOS:**

```bash
mkdir clb-vuho-tests && cd clb-vuho-tests
git clone https://github.com/kein-alo/DragonWarrior.git
cd DragonWarrior/Assignment/ASM_SOF3091_Final/ASM_SOF3091_Final
```

*(Nếu nhận mã dưới dạng file zip: giải nén vào thư mục trống rồi `cd` tới thư mục có file `VuHo.Framework.slnx`.)*

*(Tùy chọn)* Xóa kết quả build cũ nếu có sẵn để build lại từ đầu:

```powershell
Remove-Item -Recurse -Force .vs, VuHo.Framework\bin, VuHo.Framework\obj -ErrorAction SilentlyContinue
```

```bash
rm -rf .vs VuHo.Framework/bin VuHo.Framework/obj
```

Từ đây, mọi lệnh chạy **tại thư mục gốc dự án vừa `cd` vào** (nơi có file `VuHo.Framework.slnx`).

### 4.3. Khôi phục gói và biên dịch

```bash
dotnet restore
dotnet build --no-restore
```

Kết quả mong đợi: `Build succeeded.` với `0 Error(s)`.

### 4.4. Chạy toàn bộ test

```bash
dotnet test VuHo.Framework/VuHo.Framework.csproj --settings VuHo.Framework.runsettings
```

- File `VuHo.Framework.runsettings` đã chứa tài khoản kiểm thử (`CLB_ADMIN_*`, `CLB_MEMBER_*`) và `CLB_HEADLESS=false`, nên **không cần đặt thêm biến nào**. Chrome sẽ hiện cửa sổ khi chạy.
- Tổng cộng **20 ca**. Mỗi ca mở một phiên Chrome mới; toàn bộ lượt chạy mất khoảng 3 phút (lượt gần nhất: 08:27 → 08:30).
- Khi kết thúc, báo cáo được tạo trong `VuHo.Framework/TestResults/CLB_VuHo/` (xem [mục 10](#10-báo-cáo-đầu-ra)).

**Chạy một phần:**

```bash
# Theo nhóm (Category): DangKy | DangNhapHopLe | DangNhapThatBai | DuLieuBien | TuyChon | AdminThemThanhVien | AdminQuanLySanPham
dotnet test VuHo.Framework/VuHo.Framework.csproj --settings VuHo.Framework.runsettings --filter "TestCategory=DangKy"

# Theo lớp test
dotnet test VuHo.Framework/VuHo.Framework.csproj --settings VuHo.Framework.runsettings --filter "FullyQualifiedName~DangNhapTests"

# Một ca cụ thể
dotnet test VuHo.Framework/VuHo.Framework.csproj --settings VuHo.Framework.runsettings --filter "Name=DN01_Admin_DungThongTin"
```

**Visual Studio:** mở `VuHo.Framework.slnx` → *Test* → *Configure Run Settings* → *Select Solution Wide Runsettings File* → chọn `VuHo.Framework.runsettings` → *Test Explorer* → *Run All Tests*.

### 4.5. Chạy không hiện trình duyệt (headless) hoặc trên Linux/macOS

Biến môi trường trong file `.runsettings` được tiêm vào test host nên có thể ghi đè biến bạn đặt trong shell. Vì vậy, khi muốn đổi `CLB_HEADLESS`, hãy **bỏ tham số `--settings`** và đặt biến trong shell; tài khoản kiểm thử vẫn được `ConfigReader` tự đọc từ file `VuHo.Framework.runsettings` ở thư mục gốc.

**Windows (PowerShell):**

```powershell
$env:CLB_HEADLESS = "true"
dotnet test VuHo.Framework/VuHo.Framework.csproj
```

**Linux/macOS:**

```bash
export CLB_HEADLESS=true
export CHROME_PATH="/usr/bin/google-chrome"   # đường dẫn Chrome thật trên máy bạn, để xuất PDF
dotnet test VuHo.Framework/VuHo.Framework.csproj
```

Hoặc sửa thẳng `<CLB_HEADLESS>true</CLB_HEADLESS>` trong `VuHo.Framework.runsettings` rồi chạy lệnh ở [4.4](#44-chạy-toàn-bộ-test).

> Bước xuất PDF chỉ tự tìm Chrome ở các thư mục cài đặt mặc định của **Windows**. Trên hệ điều hành khác, đặt `CHROME_PATH`; nếu không, PDF bị bỏ qua (có thông báo trên console) còn HTML, Excel và log vẫn được tạo.

### 4.6. Chạy tự động trên CI (GitHub Actions)

Workflow `.github/workflows/tests.yml` (tên hiển thị `tests`) nằm trong **thư mục gốc dự án** `Assignment/ASM_SOF3091_Final/ASM_SOF3091_Final/`, cùng chỗ với `VuHo.Framework.slnx`. GitHub chỉ đọc workflow ở **gốc kho Git**, nên thư mục này phải là gốc của kho thì CI mới chạy. Workflow chạy khi:

- **push lên bất kỳ nhánh nào**;
- **pull request nhắm vào nhánh `main`**.

Job `test` chạy trên `ubuntu-latest` với biến `HEADLESS=true` (Chrome chạy ngầm vì máy ảo không có màn hình), gồm các bước theo thứ tự:

| # | Bước | Lệnh / hành động |
|---|---|---|
| 1 | Checkout | `actions/checkout@v4` |
| 2 | Cài .NET | `actions/setup-dotnet@v4`, phiên bản `10.0.x` |
| 3 | Restore | `dotnet restore VuHo.Framework.slnx` |
| 4 | Build | `dotnet build VuHo.Framework.slnx -c Release --no-restore` |
| 5 | Test | `dotnet test VuHo.Framework.slnx -c Release --no-build --logger "trx;LogFileName=results.trx" --results-directory TestResults` |
| 6 | Upload reports | `actions/upload-artifact@v4`, chạy **kể cả khi test lỗi** (`if: always()`) |

Các lệnh ở bước 3–5 chạy tại thư mục gốc dự án (nơi có `VuHo.Framework.slnx`). Muốn chạy y hệt CI trên máy bạn:

```bash
dotnet restore VuHo.Framework.slnx
dotnet build VuHo.Framework.slnx -c Release --no-restore
HEADLESS=true dotnet test VuHo.Framework.slnx -c Release --no-build \
  --logger "trx;LogFileName=results.trx" --results-directory TestResults
```

**Artifact `test-reports`** gồm các đường dẫn:

| Đường dẫn | Nội dung |
|---|---|
| `TestResults/` | Kết quả dạng TRX (`results.trx`) |
| `**/bin/Release/**/Screenshots/` | Thư mục ảnh chụp màn hình (nếu có) |
| `**/bin/Release/**/Logs/` | Thư mục nhật ký (nếu có) |

> Thư mục `VuHo.Framework/TestResults/CLB_VuHo/` (báo cáo HTML/Excel/PDF, `Images/`, `LatestTestRun.log` ở [mục 10](#10-báo-cáo-đầu-ra)) **không nằm** trong danh sách đường dẫn tải lên ở trên.

> Workflow không truyền `--settings`; tài khoản kiểm thử do `ConfigReader` tự tìm trong file `VuHo.Framework.runsettings` (xem [mục 9](#9-cấu-hình)).

**Xem kết quả CI:** vào tab **Actions** của kho → chọn lượt chạy mới nhất → xem log từng bước; cuối trang, mục *Artifacts*, tải `test-reports` để lấy `results.trx` và các thư mục đính kèm.

**Nếu CI không hiện hoặc huy hiệu bị vỡ**, kiểm tra theo thứ tự:

1. File phải nằm ở `.github/workflows/tests.yml` **ngay gốc kho Git**. Nếu kho là `DragonWarrior` (chứa cả `Assignment/`), GitHub sẽ không thấy workflow nằm sâu bên trong; hãy chuyển thư mục `.github` lên gốc kho và thêm `working-directory` cho các bước, hoặc dùng thư mục dự án làm gốc kho.
2. Đã push lên GitHub chưa. Workflow chạy cho **mọi nhánh khi push**, nhưng với **pull request** chỉ chạy khi nhắm vào `main`.
3. Huy hiệu CI chỉ hiển thị trạng thái của **nhánh mặc định (`main`)**. Cho tới khi workflow được merge vào `main`, huy hiệu sẽ trống; hãy mở Pull Request từ nhánh của bạn vào `main` rồi merge.
4. Kho **Private** sẽ làm ảnh huy hiệu không hiện trong README (GitHub không gửi thông tin đăng nhập cho ảnh nhúng). Khi đó hãy xem trạng thái ở tab Actions, hoặc chuyển kho sang Public sau khi đã gỡ mật khẩu khỏi `runsettings`.

> CI gọi website thật nên kết quả phụ thuộc vào website đang hoạt động; lượt chạy gần nhất có 1 ca lỗi do phía website (xem [mục 5](#5-ảnh-minh-họa)).

## 5. Ảnh minh họa

Ảnh do chính framework chụp và lưu tại một đường dẫn duy nhất `VuHo.Framework/TestResults/CLB_VuHo/Images/` (lượt chạy ngày 08/12/2026); README dẫn thẳng tới các ảnh này.

**Đăng nhập Admin thành công (ca `DN01_Admin_DungThongTin`)** – chuyển vào khu vực `/admin`:

![Dashboard Admin sau khi đăng nhập](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/Images/PASSED_KiemTraDangNhap_083000_595.png)

**Đăng nhập sai mật khẩu (ca `DN03_SaiMatKhau`)** – ở lại trang đăng nhập, báo "Email hoặc mật khẩu không đúng.":

![Đăng nhập sai mật khẩu](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/Images/PASSED_KiemTraDangNhap_083014_725.png)

**Đăng ký tập thử với CAPTCHA sai (ca `DangKyTapThu_CaptchaSai_BaoLoiMayChu`)** – máy chủ giữ form và báo "Kết quả phép tính không đúng.":

![Đăng ký sai CAPTCHA](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/Images/PASSED_DangKyTapThu_CaptchaSai_BaoLoiMayChu_082922_814.png)

**Thêm thành viên (ca `Admin_ThemThanhVienHopLe_ThanhVienHienTrongDanhSach`)** – thành viên mới xuất hiện trong danh sách khi tìm theo tên:

![Danh sách thành viên sau khi thêm](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/Images/PASSED_Admin_ThemThanhVienHopLe_ThanhVienHienTrongDanhSach_082917_467.png)

**Quản lý sản phẩm (ca `Admin_SanPham_TaoSuaVaXoaMem_ThanhCong`)** – sau khi đưa vào thùng rác, sản phẩm thử không còn trong danh sách:

![Quản lý sản phẩm sau khi xóa mềm](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/Images/PASSED_Admin_SanPham_TaoSuaVaXoaMem_ThanhCong_082838_789.png)

**Dữ liệu sai bị chặn tại form (ca `Admin_SanPham_DuLieuBatHopLe_BiChanTaiForm`)** – giá âm `-1` và tên trống không được gửi lên server:

![Form thêm sản phẩm với giá âm](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/Images/PASSED_Admin_SanPham_DuLieuBatHopLe_BiChanTaiForm_082805_636.png)

**Báo cáo tổng hợp** của mỗi lượt chạy (HTML, Excel, PDF), mở trực tiếp trên GitHub: [Đăng ký + Đăng nhập (PDF)](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/BaoCao_DangKy_DangNhap.pdf) · [Quản trị sản phẩm (PDF)](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/BaoCao_Quan_tri_san_pham.pdf) · [Quản trị thành viên (PDF)](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/BaoCao_Quan_tri_thanh_vien.pdf) · [Phân quyền quản trị (PDF)](ASM_SOF3091_Final/ASM_SOF3091_Final/VuHo.Framework/TestResults/CLB_VuHo/BaoCao_Phan_quyen_quan_tri.pdf)

**Kết quả lượt chạy gần nhất (08/12/2026 08:27–08:30): 20 ca – 19 Passed – 1 Failed.**
Ca lỗi là `DangKyTapThu_ThongTinHopLe_ChuyenDenTrangCamOn`: sau khi gửi form hợp lệ, website trả trang "Rất tiếc, đã có lỗi xảy ra" (có mã tham chiếu) thay vì chuyển tới `/dang-ky/cam-on`. Đây là phản hồi lỗi từ phía website được ghi nhận đúng trong báo cáo.

## 6. Danh mục ca kiểm thử

| Nhóm | Ca kiểm thử | Nội dung kiểm tra |
|---|---|---|
| **Đăng nhập** (`DangNhapTests`, dữ liệu từ `auth_test_cases.json`) | `DN01_Admin_DungThongTin` | Admin đăng nhập đúng → vào `/admin` |
| | `DN02_ThanhVien_DungThongTin` | Thành viên đăng nhập đúng → vào `/portal` |
| | `DN03_SaiMatKhau` | Sai mật khẩu → báo "Email hoặc mật khẩu không đúng." |
| | `DN04_EmailKhongTonTai` | Email lạ → cùng thông báo lỗi |
| | `DN05_ThieuMatKhau` / `DN06_ThieuEmail` | Bỏ trống trường → thông báo bắt buộc nhập |
| | `DN07_EmailKhongHopLe` | Email sai cú pháp → trình duyệt chặn, ở lại trang đăng nhập |
| | `GhiNhoDangNhap_HienThiTrangThaiHopLe` | Checkbox "Ghi nhớ đăng nhập" bật/tắt đúng |
| **Đăng ký tập thử** (`DangKyTests`) | `DangKyTapThu_ThongTinHopLe_ChuyenDenTrangCamOn` | Đăng ký hợp lệ → trang cảm ơn |
| | `DangKyTapThu_ThieuHoTen_BaoLoiBatBuoc` | Thiếu họ tên → báo lỗi |
| | `DangKyTapThu_SoDienThoaiSaiDinhDang_BaoLoi` | Số điện thoại sai định dạng Việt Nam |
| | `DangKyTapThu_NguoiDuoiNamTuoi_BiTuChoi` | Dưới 5 tuổi bị từ chối |
| | `DangKyTapThu_EmailSaiDinhDang_BaoLoi` | Email sai cú pháp bị chặn |
| | `DangKyTapThu_CaptchaSai_BaoLoiMayChu` | CAPTCHA sai → máy chủ báo lỗi |
| **Phân quyền & thành viên** (`AdminThemThanhVienTests`) | `Admin_ThemThanhVienHopLe_ThanhVienHienTrongDanhSach` | Admin thêm thành viên và tìm thấy trong danh sách |
| | `Admin_ChuaDangNhap_KhongMoDuocTrangTaoThanhVien` | Khách bị chuyển sang đăng nhập / từ chối truy cập |
| | `Admin_TaiKhoanMember_KhongMoDuocTrangQuanLyThanhVien` | Tài khoản Member không vào được trang quản trị |
| **Quản trị sản phẩm** (`AdminQuanLySanPhamTests`) | `SanPham_KhachChuaDangNhap_BiChanTruyCap` | Khách bị chặn khi mở trang sản phẩm |
| | `Admin_SanPham_TaoSuaVaXoaMem_ThanhCong` | Tạo → tìm → sửa tên/giá/tồn kho → xóa mềm |
| | `Admin_SanPham_DuLieuBatHopLe_BiChanTaiForm` | Tên trống và giá âm bị HTML validation chặn |

> **Phân loại:** 6 ca Positive và 14 ca Negative; sơ đồ và bảng đối chiếu từng ca xem [mục 7](#7-luồng-xử-lý-workflow-của-website).

> **Lưu ý dữ liệu:** các ca đăng ký tập thử và thêm thành viên **tạo bản ghi thật** trên website (tên có tiền tố `Kiểm thử` / `TV kiểm thử`) và không tự xóa; ca sản phẩm tự đưa dữ liệu thử vào thùng rác. Hãy dọn các bản ghi thử định kỳ.

## 7. Luồng xử lý (Workflow) của website

> Các luồng dưới đây được **suy ra từ Page Object và các ca kiểm thử** (đường dẫn URL, trường nhập liệu, thông báo, quy tắc kiểm tra), không phải từ mã nguồn của website. Mỗi luồng chia hai nhánh: **Positive** (dữ liệu và quyền hợp lệ, website xử lý thành công) và **Negative** (dữ liệu hoặc quyền sai, website phải từ chối đúng cách). Nhánh nào có ca kiểm thử thì ghi tên ca ở cuối nhánh.

Quy ước màu trong sơ đồ: 🟩 xanh lá = Positive, 🟥 đỏ = Negative.

### 7.1. Tổng quan: truy cập và phân quyền

| URL | Khách (chưa đăng nhập) | Member | Admin |
|---|---|---|---|
| `/account/login` | Xem được form | – | – |
| `/dang-ky` | Xem và gửi được form | – | – |
| `/portal` | – | Vào được (đích sau đăng nhập) | – |
| `/admin` | – | Bị chặn | Vào được (đích sau đăng nhập) |
| `/admin/members/create`, `/admin/products` | Bị chuyển sang `/account/login` hoặc `/account/access-denied` | Bị chuyển sang `/account/access-denied` hoặc `/account/login` | Vào được |

```mermaid
flowchart TD
    A["Người dùng mở một URL"] --> B{"Đã đăng nhập?"}
    B -- "Chưa" --> C{"URL thuộc khu vực nào?"}
    C -- "Công khai: /dang-ky" --> D["Hiển thị form đăng ký tập thử"]
    C -- "Quản trị: /admin/..." --> E["NEGATIVE: chuyển sang /account/login<br/>hoặc /account/access-denied"]
    B -- "Rồi" --> F{"Vai trò tài khoản"}
    F -- "Admin" --> G["POSITIVE: vào /admin<br/>quản lý thành viên, sản phẩm"]
    F -- "Member" --> H["Vào /portal"]
    H -- "Mở thẳng /admin/..." --> I["NEGATIVE: chuyển sang /account/access-denied<br/>hoặc /account/login"]
    classDef pos fill:#d4edda,stroke:#28a745,color:#000
    classDef neg fill:#f8d7da,stroke:#dc3545,color:#000
    class G pos
    class E,I neg
```

### 7.2. Workflow Đăng nhập (`/account/login`)

```mermaid
flowchart TD
    S["Mở /account/login"] --> N["Nhập Email và Password<br/>bấm nút Đăng nhập"]
    N --> V1{"Email đúng cú pháp?<br/>HTML5 checkValidity"}
    V1 -- "Sai cú pháp" --> X1["NEGATIVE: trình duyệt chặn,<br/>ở lại /account/login, không gửi lên server<br/>Ca DN07"]
    V1 -- "Đúng" --> V2{"Server kiểm tra"}
    V2 -- "Thiếu email hoặc mật khẩu" --> X2["NEGATIVE: ở lại /account/login,<br/>báo Vui lòng nhập email hoặc mật khẩu<br/>Ca DN05, DN06"]
    V2 -- "Sai mật khẩu hoặc email không tồn tại" --> X3["NEGATIVE: ở lại /account/login,<br/>báo Email hoặc mật khẩu không đúng.<br/>Ca DN03, DN04"]
    V2 -- "Đúng, vai trò Admin" --> P1["POSITIVE: chuyển vào /admin,<br/>form đăng nhập biến mất<br/>Ca DN01"]
    V2 -- "Đúng, vai trò Member" --> P2["POSITIVE: chuyển vào /portal,<br/>form đăng nhập biến mất<br/>Ca DN02"]
    classDef pos fill:#d4edda,stroke:#28a745,color:#000
    classDef neg fill:#f8d7da,stroke:#dc3545,color:#000
    class P1,P2 pos
    class X1,X2,X3 neg
```

| Nhánh | Tình huống | Kết quả website | Ca kiểm thử |
|---|---|---|---|
| Positive | Admin nhập đúng email, mật khẩu | Vào `/admin` | `DN01_Admin_DungThongTin` |
| Positive | Member nhập đúng email, mật khẩu | Vào `/portal` | `DN02_ThanhVien_DungThongTin` |
| Positive | Bật rồi tắt "Ghi nhớ đăng nhập" | Checkbox phản ánh đúng trạng thái | `GhiNhoDangNhap_HienThiTrangThaiHopLe` |
| Negative | Sai mật khẩu | Ở lại trang đăng nhập, báo "Email hoặc mật khẩu không đúng." | `DN03_SaiMatKhau` |
| Negative | Email không tồn tại | Cùng thông báo như trên (không tiết lộ email có tồn tại hay không) | `DN04_EmailKhongTonTai` |
| Negative | Bỏ trống mật khẩu | Báo "Vui lòng nhập mật khẩu" | `DN05_ThieuMatKhau` |
| Negative | Bỏ trống email | Báo "Vui lòng nhập email" | `DN06_ThieuEmail` |
| Negative | Email sai cú pháp (`email-sai`) | Trình duyệt chặn ngay tại form | `DN07_EmailKhongHopLe` |

### 7.3. Workflow Đăng ký tập thử (`/dang-ky`)

Form gồm: Họ tên (`FullName`), Số điện thoại (`Phone`), Email, Ngày sinh (`DateOfBirth`), Giới tính, hai điều khoản bắt buộc và CAPTCHA phép tính (`+` hoặc `-`). Khi ngày sinh cho thấy người đăng ký dưới 18 tuổi, form hiện thêm *Người giám hộ* (`GuardianName`, `GuardianPhone`). Bộ test chờ tối thiểu khoảng 1,1 giây sau khi mở trang rồi mới gửi, vì website có cơ chế từ chối form gửi quá nhanh.

```mermaid
flowchart TD
    S["Mở /dang-ky"] --> F["Điền họ tên, điện thoại, email, ngày sinh, giới tính<br/>tick hai điều khoản, giải CAPTCHA"]
    F --> V1{"Trình duyệt kiểm tra<br/>HTML5 hợp lệ?"}
    V1 -- "Email sai cú pháp" --> X1["NEGATIVE: trình duyệt chặn, ở lại /dang-ky<br/>Ca EmailSaiDinhDang"]
    V1 -- "Hợp lệ" --> V2{"Server kiểm tra"}
    V2 -- "Thiếu họ tên" --> X2["NEGATIVE: ở lại /dang-ky, báo lỗi họ tên<br/>Ca ThieuHoTen"]
    V2 -- "Số điện thoại sai định dạng VN" --> X3["NEGATIVE: ở lại /dang-ky, báo<br/>Số điện thoại không đúng định dạng Việt Nam<br/>Ca SoDienThoaiSaiDinhDang"]
    V2 -- "Dưới 5 tuổi" --> X4["NEGATIVE: ở lại /dang-ky, báo<br/>phải từ 5 tuổi trở lên<br/>Ca NguoiDuoiNamTuoi"]
    V2 -- "CAPTCHA sai" --> X5["NEGATIVE: ở lại /dang-ky, báo<br/>kết quả phép tính không đúng<br/>Ca CaptchaSai"]
    V2 -- "Mọi dữ liệu hợp lệ" --> P1["POSITIVE: chuyển /dang-ky/cam-on,<br/>trang có chữ đăng ký<br/>Ca ThongTinHopLe"]
    classDef pos fill:#d4edda,stroke:#28a745,color:#000
    classDef neg fill:#f8d7da,stroke:#dc3545,color:#000
    class P1 pos
    class X1,X2,X3,X4,X5 neg
```

| Nhánh | Tình huống | Kết quả website | Ca kiểm thử (`DangKyTapThu_…`) |
|---|---|---|---|
| Positive | Mọi trường hợp lệ, CAPTCHA đúng | Chuyển tới `/dang-ky/cam-on` | `ThongTinHopLe_ChuyenDenTrangCamOn` |
| Negative | Thiếu họ tên | Báo lỗi bắt buộc nhập họ tên | `ThieuHoTen_BaoLoiBatBuoc` |
| Negative | Số điện thoại `12345` | Báo sai định dạng số điện thoại Việt Nam | `SoDienThoaiSaiDinhDang_BaoLoi` |
| Negative | Ngày sinh cách hôm nay 4 năm | Server từ chối, yêu cầu từ 5 tuổi trở lên | `NguoiDuoiNamTuoi_BiTuChoi` |
| Negative | Email `email-sai` | Trình duyệt chặn | `EmailSaiDinhDang_BaoLoi` |
| Negative | CAPTCHA đúng kiểu số nhưng sai kết quả (đáp án đúng + 1) | Server giữ form, báo phép tính không đúng | `CaptchaSai_BaoLoiMayChu` |

> **Lỗi đang ghi nhận ở nhánh Positive:** lượt chạy gần nhất (xem [mục 5](#5-ảnh-minh-họa)) cho thấy website trả trang "Rất tiếc, đã có lỗi xảy ra" thay vì chuyển tới `/dang-ky/cam-on`. Ca test đúng, lỗi nằm ở phía website.

### 7.4. Workflow Quản trị thành viên (`/admin/members`)

```mermaid
flowchart TD
    L["Đăng nhập Admin"] --> C["Mở /admin/members/create"]
    C --> F["Nhập họ tên, chọn nhóm Boxing,<br/>nhập vai trò, chọn giới tính, bấm Lưu"]
    F --> OK["Website báo Đã thêm thành viên"]
    OK --> Q["Tìm /admin/members?keyword=họ tên"]
    Q --> P1["POSITIVE: tên thành viên mới có trong bảng<br/>Ca Admin_ThemThanhVienHopLe"]
    G["Khách chưa đăng nhập<br/>mở /admin/members/create"] --> X1["NEGATIVE: chuyển /account/login hoặc /account/access-denied,<br/>không thấy form<br/>Ca ChuaDangNhap"]
    M["Đăng nhập Member<br/>mở /admin/members/create"] --> X2["NEGATIVE: chuyển /account/access-denied hoặc /account/login,<br/>không thấy form<br/>Ca TaiKhoanMember"]
    classDef pos fill:#d4edda,stroke:#28a745,color:#000
    classDef neg fill:#f8d7da,stroke:#dc3545,color:#000
    class P1 pos
    class X1,X2 neg
```

| Nhánh | Tình huống | Kết quả website | Ca kiểm thử |
|---|---|---|---|
| Positive | Admin tạo thành viên hợp lệ rồi tìm theo tên | Báo "Đã thêm thành viên", thành viên có trong danh sách | `Admin_ThemThanhVienHopLe_ThanhVienHienTrongDanhSach` |
| Negative | Khách mở thẳng trang tạo | Bị chuyển sang đăng nhập hoặc từ chối truy cập | `Admin_ChuaDangNhap_KhongMoDuocTrangTaoThanhVien` |
| Negative | Tài khoản Member mở trang tạo | Bị từ chối truy cập | `Admin_TaiKhoanMember_KhongMoDuocTrangQuanLyThanhVien` |

### 7.5. Workflow Quản trị sản phẩm (`/admin/products`)

Sản phẩm dùng **xóa mềm**: bấm xóa, xác nhận hộp thoại, sản phẩm vào thùng rác và biến mất khỏi danh sách bán (giữ lại lịch sử đơn hàng).

```mermaid
flowchart TD
    L["Đăng nhập Admin"] --> M["Menu: Cửa hàng và Bán hàng,<br/>chọn Quản lý Sản phẩm /admin/products"]
    M --> N["Bấm Tạo mới /admin/products/create"]
    N --> V{"Form hợp lệ?<br/>Name bắt buộc, Price không âm"}
    V -- "Tên trống, giá âm" --> X1["NEGATIVE: HTML validation chặn,<br/>ở lại /admin/products/create<br/>Ca DuLieuBatHopLe"]
    V -- "Hợp lệ" --> C["Gửi form: báo Đã thêm sản phẩm"]
    C --> S["Tìm theo tên, mở /admin/products/edit/id"]
    S --> U["Sửa tên, giá 150000, tồn kho 12:<br/>báo Đã cập nhật sản phẩm"]
    U --> D["Bấm xóa, đồng ý hộp thoại xác nhận:<br/>báo Đã chuyển sản phẩm vào thùng rác"]
    D --> P1["POSITIVE: tìm lại tên sản phẩm không còn dòng nào<br/>Ca TaoSuaVaXoaMem_ThanhCong"]
    G["Khách chưa đăng nhập<br/>mở /admin/products"] --> X2["NEGATIVE: chuyển /account/login hoặc /account/access-denied,<br/>không thấy form quản trị<br/>Ca KhachChuaDangNhap"]
    classDef pos fill:#d4edda,stroke:#28a745,color:#000
    classDef neg fill:#f8d7da,stroke:#dc3545,color:#000
    class P1 pos
    class X1,X2 neg
```

| Nhánh | Tình huống | Kết quả website | Ca kiểm thử |
|---|---|---|---|
| Positive | Tạo, tìm, sửa tên/giá/tồn kho, xóa mềm | Mỗi bước có thông báo thành công; sản phẩm sau cùng không còn trong danh sách | `Admin_SanPham_TaoSuaVaXoaMem_ThanhCong` |
| Negative | Tên trống và giá `-1` | Form bị chặn, không gửi lên server | `Admin_SanPham_DuLieuBatHopLe_BiChanTaiForm` |
| Negative | Khách mở thẳng danh sách sản phẩm | Bị chặn truy cập | `SanPham_KhachChuaDangNhap_BiChanTruyCap` |

### 7.6. Tổng hợp Positive / Negative

| Workflow | Positive | Negative | Tổng |
|---|---|---|---|
| Đăng nhập | 3 | 5 | 8 |
| Đăng ký tập thử | 1 | 5 | 6 |
| Quản trị thành viên và phân quyền | 1 | 2 | 3 |
| Quản trị sản phẩm | 1 | 2 | 3 |
| **Cộng** | **6** | **14** | **20** |

Hai nơi chặn dữ liệu sai: **phía trình duyệt** (HTML5 validation: email sai cú pháp, tên trống, giá âm; không có request nào tới server) và **phía máy chủ** (thiếu trường, sai định dạng điện thoại, dưới 5 tuổi, CAPTCHA sai, sai mật khẩu, phân quyền). Báo cáo ghi nhận cả hai theo cùng một cách.

### 7.7. Luồng chạy của một lượt kiểm thử

```mermaid
flowchart TD
    A["dotnet test"] --> B["TestRunSetup.OneTimeSetUp<br/>xóa kết quả lượt trước trong tracker"]
    B --> C["BaseTest.SetUp: đọc cấu hình, mở Chrome mới"]
    C --> D["Ca test chạy theo workflow 7.2 đến 7.5<br/>qua Page Object"]
    D --> E["BaseTest.TearDown: chụp ảnh PASSED hoặc FAILED,<br/>đóng trình duyệt, ghi kết quả vào tracker"]
    E --> F{"Còn ca nào?"}
    F -- "Còn" --> C
    F -- "Hết" --> G["TestRunSetup.OneTimeTearDown<br/>ReportGenerator.Generate"]
    G --> H["Xuất HTML, Excel, PDF theo nhóm tính năng<br/>và LatestTestRun.log"]
```

## 8. Kiến trúc framework

```mermaid
flowchart LR
    T[Tests<br/>NUnit] --> P[Pages<br/>Page Object]
    P --> S[Selenium WebDriver]
    S --> W[(Website<br/>vuho123.onrender.com)]
    T --> B[BaseTest<br/>SetUp / TearDown]
    B --> C[ScreenCaptureService<br/>ảnh PASSED/FAILED]
    B --> K[TestExecutionTracker]
    K --> R[ReportGenerator]
    R --> H[HTML + Excel]
    H --> D[PdfReportGenerator<br/>Chrome headless]
    R --> L[LatestTestRun.log]
```

- **Page Object:** mỗi trang là một lớp kế thừa `BasePage` (chờ tường minh bằng `WebDriverWait`, `ImplicitWait = 0`).
- **BaseTest:** `[SetUp]` đọc cấu hình và mở trình duyệt; `[TearDown]` chụp ảnh, đóng trình duyệt và ghi kết quả vào tracker.
- **Metadata:** `[TestMetadata(Feature, Steps, Expected)]` gắn trên từng test, được dùng làm nội dung cho báo cáo.
- **Báo cáo:** `TestRunSetup` (`[SetUpFixture]`) gọi `ReportGenerator.Generate()` sau khi toàn bộ test kết thúc; mỗi bước xuất (HTML, Excel, PDF) có `try/catch` riêng nên một bước lỗi không làm hỏng các bước còn lại hay kết quả test.
- **Data-driven:** các ca đăng nhập đọc từ `TestData/auth_test_cases.json`; giá trị dạng `${TEN_BIEN}` được thay bằng biến môi trường/runsettings tương ứng, nên không lưu mật khẩu trong dữ liệu test.

## 9. Cấu hình

Thứ tự ưu tiên: **biến môi trường** → **file `.runsettings`** (tìm ngược từ thư mục chạy lên thư mục gốc) → **`appsettings.json`** (chỉ áp dụng cho 4 cấu hình đầu).

| Biến | Mặc định | Ý nghĩa |
|---|---|---|
| `BASE_URL` | `https://vuho123.onrender.com/` | Địa chỉ website cần test |
| `CLB_BROWSER` | `Chrome` | `Chrome`, `Firefox` hoặc `Edge` |
| `CLB_TIMEOUT_SECONDS` | `15` | Thời gian chờ phần tử (giây); chờ tải trang tối thiểu 30 giây |
| `CLB_HEADLESS` | `false` | `true` để chạy không hiện cửa sổ trình duyệt |
| `CLB_ADMIN_EMAIL`, `CLB_ADMIN_PASSWORD` | *(bắt buộc)* | Tài khoản Admin của môi trường test |
| `CLB_MEMBER_EMAIL`, `CLB_MEMBER_PASSWORD` | *(bắt buộc)* | Tài khoản Member của môi trường test |
| `CHROME_PATH` | *(tự tìm trên Windows)* | Đường dẫn `chrome` để xuất PDF |

> **Bảo mật:** `VuHo.Framework.runsettings` đang chứa tài khoản dạng văn bản thường. Chỉ dùng **tài khoản dành riêng cho kiểm thử**; nếu đưa mã lên kho công khai, hãy xóa các giá trị này khỏi file và đặt qua biến môi trường.

## 10. Báo cáo đầu ra

Sau mỗi lượt chạy, thư mục `VuHo.Framework/TestResults/CLB_VuHo/` được tạo/ghi đè với:

| Tệp | Nội dung |
|---|---|
| `BaoCao_DangKy_DangNhap.{html,xlsx,pdf}` | Nhóm Đăng ký tập thử + Đăng nhập (14 ca) |
| `BaoCao_Quan_tri_san_pham.{html,xlsx,pdf}` | Nhóm Quản trị sản phẩm (3 ca) |
| `BaoCao_Quan_tri_thanh_vien.{html,xlsx,pdf}` | Nhóm Quản trị thành viên (1 ca) |
| `BaoCao_Phan_quyen_quan_tri.{html,xlsx,pdf}` | Nhóm Phân quyền quản trị (2 ca) |
| `Images/` | Ảnh chụp cuối mỗi ca, đặt tên `PASSED_…png` hoặc `FAILED_…png` |
| `LatestTestRun.log` | Nhật ký văn bản của lượt chạy mới nhất |

- Báo cáo HTML có bộ lọc Tất cả / Đạt / Lỗi và bấm vào ảnh nhỏ để phóng to; Excel gồm 2 sheet `Overview` và `ExecutionDetails` (có liên kết mở ảnh).
- Thư mục `Images/` **không tự dọn** giữa các lượt chạy; xóa thủ công nếu muốn giảm dung lượng.

## 11. Xử lý sự cố

| Hiện tượng | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| `error NU1301 … api.nuget.org` khi `dotnet restore` | Không truy cập được NuGet (mạng, proxy, tường lửa) | Kiểm tra kết nối/proxy rồi chạy lại `dotnet restore` |
| Báo SDK không hỗ trợ `net10.0` | Cài .NET SDK thấp hơn 10 | Cài .NET SDK 10.0, kiểm tra bằng `dotnet --version` |
| Các ca đầu bị timeout / lỗi tải trang | Website trên `onrender.com` có thể đang ở trạng thái "ngủ" do lâu không truy cập | Mở <https://vuho123.onrender.com/> trên trình duyệt, chờ trang tải xong rồi chạy lại |
| `Cần đặt CLB_ADMIN_EMAIL…` / `Thiếu CLB_MEMBER_EMAIL` | Biến tài khoản chưa được nạp | Chạy lệnh tại thư mục gốc có `VuHo.Framework.runsettings` (hoặc đặt biến môi trường) |
| `session not created` / lệch phiên bản driver | Chrome quá cũ so với driver, hoặc Selenium Manager không tải được driver | Cập nhật Chrome, kiểm tra Internet |
| Không có file `.pdf` trong `TestResults/CLB_VuHo/` | Không tìm thấy Chrome để in PDF (ngoài Windows) | Đặt `CHROME_PATH` trỏ tới Chrome; HTML/Excel vẫn được tạo bình thường |
| Chạy trên máy chủ không có màn hình | Chrome không mở được cửa sổ | Dùng chế độ headless ở [mục 4.5](#45-chạy-không-hiện-trình-duyệt-headless-hoặc-trên-linuxmacos) |
| Tab Actions không có workflow CI / huy hiệu CI trống hoặc vỡ | Workflow chưa ở `.github/workflows/` ở gốc kho; chưa push; chưa merge vào `main`; hoặc kho Private | Làm theo 4 điểm kiểm tra ở [mục 4.6](#46-chạy-tự-động-trên-ci-github-actions) |
| `dotnet` / `git` báo "không nhận ra lệnh" | Chưa cài hoặc chưa mở lại PowerShell sau khi cài | Cài theo [mục 4.0](#40-dành-cho-người-mới-bắt-đầu-đọc-phần-này-trước), đóng rồi mở lại PowerShell |
| Chrome đang chạy bỗng bị đóng hoặc ca lỗi bất thường | Bạn bấm chuột/gõ phím vào cửa sổ Chrome do robot điều khiển | Để yên cho tới khi chạy xong, hoặc dùng chế độ headless |
| `DangKyTapThu_ThongTinHopLe_…` thất bại với "Rất tiếc, đã có lỗi xảy ra" | Máy chủ của website trả lỗi khi xử lý đăng ký hợp lệ | Xem mã tham chiếu trong báo cáo/ảnh `FAILED_…png` và báo cho bên vận hành website |

## 12. Thông tin dự án

- **Môn học:** SOF3091 – Kiểm thử nâng cao cùng AI (FPT Polytechnic), bài Assignment.
- **Người thực hiện:** TB01981 – Nguyển Quý Kiên.
- **Đối tượng kiểm thử:** <https://vuho123.onrender.com/>.
