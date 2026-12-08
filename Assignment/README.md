<<<<<<< HEAD
# CLB Vũ Hổ – Bộ kiểm thử giao diện tự động

[![CI](https://github.com/kein-alo/DragonWarrior/actions/workflows/ci.yml/badge.svg)](https://github.com/kein-alo/DragonWarrior/actions/workflows/ci.yml)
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
7. [Kiến trúc framework](#7-kiến-trúc-framework)
8. [Cấu hình](#8-cấu-hình)
9. [Báo cáo đầu ra](#9-báo-cáo-đầu-ra)
10. [Xử lý sự cố](#10-xử-lý-sự-cố)
11. [Thông tin dự án](#11-thông-tin-dự-án)

---

## 1. Mô tả

Bộ kiểm thử giao diện tự động (Selenium WebDriver + NUnit trên .NET 10) cho website CLB Võ thuật Vũ Hổ <https://vuho123.onrender.com/>, bao phủ đăng nhập, đăng ký tập thử, phân quyền quản trị và thao tác thêm/sửa/xóa mềm sản phẩm, thành viên, đồng thời tự xuất báo cáo HTML, Excel, PDF kèm ảnh chụp màn hình sau mỗi ca.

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
├── .github/workflows/ci.yml                    # CI (GitHub chỉ đọc workflow ở gốc kho)
└── Assignment/
    ├── README.md                               # file này
    ├── docs/images/                            # ảnh minh họa dùng trong README
    └── ASM_SOF3091_Final/ASM_SOF3091_Final/    # thư mục gốc của dự án
        ├── .gitignore
        ├── SauceDemo.Framework.slnx              # Solution
        ├── SauceDemo.Framework.runsettings       # Biến môi trường test (tài khoản, headless)
        └── SauceDemo.Framework/                  # Project test duy nhất
            ├── SauceDemo.Framework.csproj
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

> Tên project `SauceDemo.Framework` được giữ lại từ khung ban đầu; namespace trong mã là `ClbVo.Framework`.

## 4. Cách chạy

### 4.1. Yêu cầu

| Yêu cầu | Kiểm tra |
|---|---|
| [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) | `dotnet --version` phải in ra `10.x.x` |
| Google Chrome bản mới | Mở được Chrome; Selenium Manager sẽ tự tải ChromeDriver tương ứng |
| Internet | Truy cập được `api.nuget.org` (khôi phục gói) và `vuho123.onrender.com` (website được test) |

Đã chạy thực tế trên Windows 10 (10.0.19045) với .NET 10.0.15. Linux/macOS xem mục [4.5](#45-chạy-không-hiện-trình-duyệt-headless-hoặc-trên-linuxmacos).

### 4.2. Lấy mã nguồn vào thư mục trống

Tạo một thư mục trống rồi clone kho về, sau đó đi vào thư mục gốc của dự án (nơi có `SauceDemo.Framework.slnx`).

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

*(Nếu nhận mã dưới dạng file zip: giải nén vào thư mục trống rồi `cd` tới thư mục có file `SauceDemo.Framework.slnx`.)*

*(Tùy chọn)* Xóa kết quả build cũ nếu có sẵn để build lại từ đầu:

```powershell
Remove-Item -Recurse -Force .vs, SauceDemo.Framework\bin, SauceDemo.Framework\obj -ErrorAction SilentlyContinue
```

```bash
rm -rf .vs SauceDemo.Framework/bin SauceDemo.Framework/obj
```

Từ đây, mọi lệnh chạy **tại thư mục gốc dự án vừa `cd` vào** (nơi có file `SauceDemo.Framework.slnx`).

### 4.3. Khôi phục gói và biên dịch

```bash
dotnet restore
dotnet build --no-restore
```

Kết quả mong đợi: `Build succeeded.` với `0 Error(s)`.

### 4.4. Chạy toàn bộ test

```bash
dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj --settings SauceDemo.Framework.runsettings
```

- File `SauceDemo.Framework.runsettings` đã chứa tài khoản kiểm thử (`CLB_ADMIN_*`, `CLB_MEMBER_*`) và `CLB_HEADLESS=false`, nên **không cần đặt thêm biến nào**. Chrome sẽ hiện cửa sổ khi chạy.
- Tổng cộng **20 ca**. Mỗi ca mở một phiên Chrome mới; toàn bộ lượt chạy mất khoảng 3 phút (lượt gần nhất: 08:27 → 08:30).
- Khi kết thúc, báo cáo được tạo trong `SauceDemo.Framework/TestResults/CLB_VuHo/` (xem [mục 9](#9-báo-cáo-đầu-ra)).

**Chạy một phần:**

```bash
# Theo nhóm (Category): DangKy | DangNhapHopLe | DangNhapThatBai | DuLieuBien | TuyChon | AdminThemThanhVien | AdminQuanLySanPham
dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj --settings SauceDemo.Framework.runsettings --filter "TestCategory=DangKy"

# Theo lớp test
dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj --settings SauceDemo.Framework.runsettings --filter "FullyQualifiedName~DangNhapTests"

# Một ca cụ thể
dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj --settings SauceDemo.Framework.runsettings --filter "Name=DN01_Admin_DungThongTin"
```

**Visual Studio:** mở `SauceDemo.Framework.slnx` → *Test* → *Configure Run Settings* → *Select Solution Wide Runsettings File* → chọn `SauceDemo.Framework.runsettings` → *Test Explorer* → *Run All Tests*.

### 4.5. Chạy không hiện trình duyệt (headless) hoặc trên Linux/macOS

Biến môi trường trong file `.runsettings` được tiêm vào test host nên có thể ghi đè biến bạn đặt trong shell. Vì vậy, khi muốn đổi `CLB_HEADLESS`, hãy **bỏ tham số `--settings`** và đặt biến trong shell; tài khoản kiểm thử vẫn được `ConfigReader` tự đọc từ file `SauceDemo.Framework.runsettings` ở thư mục gốc.

**Windows (PowerShell):**

```powershell
$env:CLB_HEADLESS = "true"
dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj
```

**Linux/macOS:**

```bash
export CLB_HEADLESS=true
export CHROME_PATH="/usr/bin/google-chrome"   # đường dẫn Chrome thật trên máy bạn, để xuất PDF
dotnet test SauceDemo.Framework/SauceDemo.Framework.csproj
```

Hoặc sửa thẳng `<CLB_HEADLESS>true</CLB_HEADLESS>` trong `SauceDemo.Framework.runsettings` rồi chạy lệnh ở [4.4](#44-chạy-toàn-bộ-test).

> Bước xuất PDF chỉ tự tìm Chrome ở các thư mục cài đặt mặc định của **Windows**. Trên hệ điều hành khác, đặt `CHROME_PATH`; nếu không, PDF bị bỏ qua (có thông báo trên console) còn HTML, Excel và log vẫn được tạo.

### 4.6. Chạy tự động trên CI (GitHub Actions)

Workflow `.github/workflows/ci.yml` (đặt ở **gốc kho** `DragonWarrior`, vì GitHub chỉ đọc workflow ở đó) chạy khi push, mở pull request hoặc bấm *Run workflow*: cài .NET 10, `restore`, `build`, chạy test bằng Chrome headless trong thư mục `Assignment/ASM_SOF3091_Final/ASM_SOF3091_Final` và đăng tải thư mục báo cáo thành artifact `bao-cao-kiem-thu`.

> CI gọi website thật nên kết quả phụ thuộc vào website đang hoạt động; lượt chạy gần nhất có 1 ca lỗi do phía website (xem [mục 5](#5-ảnh-minh-họa)).

## 5. Ảnh minh họa

Ảnh dưới đây lấy từ lượt chạy ngày 08/12/2026.

**Đăng nhập Admin thành công (ca `DN01_Admin_DungThongTin`)** – chuyển vào khu vực `/admin`:

![Dashboard Admin sau khi đăng nhập](docs/images/01-dang-nhap-admin-dashboard.png)

**Đăng nhập sai mật khẩu (ca `DN03_SaiMatKhau`)** – ở lại trang đăng nhập, báo "Email hoặc mật khẩu không đúng.":

![Đăng nhập sai mật khẩu](docs/images/02-dang-nhap-sai-mat-khau.png)

**Đăng ký tập thử với CAPTCHA sai (ca `DangKyTapThu_CaptchaSai_BaoLoiMayChu`)** – máy chủ giữ form và báo "Kết quả phép tính không đúng.":

![Đăng ký sai CAPTCHA](docs/images/03-dang-ky-sai-captcha.png)

**Quản lý sản phẩm (ca `Admin_SanPham_TaoSuaVaXoaMem_ThanhCong`)** – sau khi đưa vào thùng rác, sản phẩm thử không còn trong danh sách:

![Quản lý sản phẩm sau khi xóa mềm](docs/images/04-quan-ly-san-pham.png)

**Báo cáo tổng hợp (nhóm Đăng ký + Đăng nhập, PDF)** – 14 ca, 13 Passed, 1 Failed:

![Báo cáo tổng hợp](docs/images/05-bao-cao-tong-hop.png)

**Bảng kết quả chi tiết trong báo cáo** – mỗi ca có bước thực hiện, kết quả mong đợi/thực tế, thời lượng và ảnh chụp:

![Bảng kết quả chi tiết](docs/images/06-bang-ket-qua-chi-tiet.png)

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

> **Lưu ý dữ liệu:** các ca đăng ký tập thử và thêm thành viên **tạo bản ghi thật** trên website (tên có tiền tố `Kiểm thử` / `TV kiểm thử`) và không tự xóa; ca sản phẩm tự đưa dữ liệu thử vào thùng rác. Hãy dọn các bản ghi thử định kỳ.

## 7. Kiến trúc framework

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

## 8. Cấu hình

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

> **Bảo mật:** `SauceDemo.Framework.runsettings` đang chứa tài khoản dạng văn bản thường. Chỉ dùng **tài khoản dành riêng cho kiểm thử**; nếu đưa mã lên kho công khai, hãy xóa các giá trị này khỏi file và đặt qua biến môi trường.

## 9. Báo cáo đầu ra

Sau mỗi lượt chạy, thư mục `SauceDemo.Framework/TestResults/CLB_VuHo/` được tạo/ghi đè với:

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

## 10. Xử lý sự cố

| Hiện tượng | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| `error NU1301 … api.nuget.org` khi `dotnet restore` | Không truy cập được NuGet (mạng, proxy, tường lửa) | Kiểm tra kết nối/proxy rồi chạy lại `dotnet restore` |
| Báo SDK không hỗ trợ `net10.0` | Cài .NET SDK thấp hơn 10 | Cài .NET SDK 10.0, kiểm tra bằng `dotnet --version` |
| Các ca đầu bị timeout / lỗi tải trang | Website trên `onrender.com` có thể đang ở trạng thái "ngủ" do lâu không truy cập | Mở <https://vuho123.onrender.com/> trên trình duyệt, chờ trang tải xong rồi chạy lại |
| `Cần đặt CLB_ADMIN_EMAIL…` / `Thiếu CLB_MEMBER_EMAIL` | Biến tài khoản chưa được nạp | Chạy lệnh tại thư mục gốc có `SauceDemo.Framework.runsettings` (hoặc đặt biến môi trường) |
| `session not created` / lệch phiên bản driver | Chrome quá cũ so với driver, hoặc Selenium Manager không tải được driver | Cập nhật Chrome, kiểm tra Internet |
| Không có file `.pdf` trong `TestResults/CLB_VuHo/` | Không tìm thấy Chrome để in PDF (ngoài Windows) | Đặt `CHROME_PATH` trỏ tới Chrome; HTML/Excel vẫn được tạo bình thường |
| Chạy trên máy chủ không có màn hình | Chrome không mở được cửa sổ | Dùng chế độ headless ở [mục 4.5](#45-chạy-không-hiện-trình-duyệt-headless-hoặc-trên-linuxmacos) |
| `DangKyTapThu_ThongTinHopLe_…` thất bại với "Rất tiếc, đã có lỗi xảy ra" | Máy chủ của website trả lỗi khi xử lý đăng ký hợp lệ | Xem mã tham chiếu trong báo cáo/ảnh `FAILED_…png` và báo cho bên vận hành website |

## 11. Thông tin dự án

- **Môn học:** SOF3091 – Kiểm thử nâng cao cùng AI (FPT Polytechnic), bài Assignment.
- **Người thực hiện:** TB01981 – Nguyển Quý Kiên.
- **Đối tượng kiểm thử:** <https://vuho123.onrender.com/>.
=======
# 🧪 Dự Án Kiểm Thử Tự Động - Assignment SOF3091 (Giai đoạn Y1 - Y6)

Dự án xây dựng khung kiểm thử tự động (Automation Test Framework) cho hệ thống thương mại điện tử mẫu [**SauceDemo**](https://www.saucedemo.com/) sử dụng ngôn ngữ **C#**, nền tảng **.NET SDK**, **Selenium WebDriver** và **NUnit**. 

Dự án được phân chia thành các module/project độc lập theo từng mốc yêu cầu (từ Y1 đến Y6) để các thành viên dễ dàng phát triển, kiểm thử và quản lý mã nguồn.

## 📋 Mục Lục

1. [Công nghệ sử dụng](#-công-nghệ-sử-dụng)
2. [Cấu trúc thư mục dự án](#-cấu-trúc-thư-mục-dự-án)
3. [Chi tiết các module (Y1 - Y6)](#-chi-tiết-các-module-y1---y6)
4. [Hướng dẫn cài đặt & Chạy kiểm thử](#-hướng-dẫn-cài-đặt--chạy-kiểm-thử)
5. [Báo cáo & Minh chứng](#-báo-cáo--minh-chứng)

---

## 🛠 Công Nghệ Sử Dụng

* **Ngôn ngữ lập trình:** C# (.NET 10.0 SDK)
* **Thư viện tự động hóa:** Selenium WebDriver (`Selenium.WebDriver`, `Selenium.Support`)
* **Test Framework:** NUnit 4 (`NUnit`, `NUnit3TestAdapter`)
* **Quản lý cấu hình & Dữ liệu:** `Microsoft.Extensions.Configuration.Json`, `System.Text.Json` / `Newtonsoft.Json`
* **Quản lý mã nguồn:** Git & GitHub (Phân nhánh theo từng thành viên/yêu cầu và tuân thủ Conventional Commits)

---

## 📂 Cấu Trúc Thư Mục Dự Án

Toàn bộ Solution được chia thành các thư mục project riêng biệt tương ứng với từng yêu cầu từ Y1 đến Y6:

```text
ASM_SOF3091/
├── ASM_SOF3091_Y1/              # Module Y1: Thiết lập môi trường & Test đầu tiên
├── ASM_SOF3091_Y2/              # Module Y2: Tự động hóa luồng cơ bản (Login, Cart)
├── ASM_SOF3091_Y3/              # Module Y3: Xử lý chờ tường minh (WebDriverWait)
├── ASM_SOF3091_Y4/              # Module Y4: Tái cấu trúc theo mô hình POM
├── ASM_SOF3091_Y5/              # Module Y5: Cấu hình (appsettings.json) & Data-Driven (JSON)
├── ASM_SOF3091_Y6/              # Module Y6: Logging, Báo cáo (.trx) & Chạy song song
├── screenshots/                 # Thư mục lưu toàn bộ ảnh minh chứng chạy test (Y1 - Y6)
└── README.md                    # Tài liệu hướng dẫn tổng quan dự án
```

---

## ✅ Chi Tiết Các Module (Y1 - Y6)

### 🔹 `ASM_SOF3091_Y1`: Thiết lập môi trường & Test đầu tiên
* Khởi tạo dự án NUnit trên .NET SDK, tích hợp đầy đủ các gói NuGet của Selenium.
* Viết kịch bản kiểm thử cơ bản truy cập `saucedemo.com` và xác minh tiêu đề trang.
* Áp dụng quy tắc **Conventional Commits** (`feat:`, `fix:`, `docs:`, `refactor:`).

### 🔹 `ASM_SOF3091_Y2`: Tự động hóa luồng với Selenium
* Tự động hóa hoàn chỉnh luồng **Đăng nhập** và luồng **Thêm sản phẩm vào giỏ hàng**.
* Ưu tiên sử dụng các bộ định vị (Locator) bền vững như `By.Id`, `By.CssSelector("[data-test='...']")`, hạn chế XPath phụ thuộc cấu trúc DOM.

### 🔹 `ASM_SOF3091_Y3`: Xử lý tình huống thực tế & Chờ tường minh
* **Cam kết 0% `Thread.Sleep`:** Loại bỏ hoàn toàn lệnh dừng cứng, thay thế bằng cơ chế chờ tường minh **`WebDriverWait`**.
* Đảm bảo tính ổn định: Thực thi kiểm thử **3 lần liên tiếp** đều đạt trạng thái **Passed (Xanh)**.

### 🔹 `ASM_SOF3091_Y4`: OOP & Page Object Model (POM)
* Xây dựng lớp cơ sở **`BasePage.cs`** chứa các phương thức tương tác phần tử kèm `WebDriverWait`.
* Tách biệt giao diện thành các lớp Page riêng (`LoginPage.cs`, `InventoryPage.cs`,...) với toàn bộ Locator được đóng gói ở phạm vi **`private readonly`**.
* **Tối ưu bảo trì:** Khi giao diện thay đổi thuộc tính của một phần tử, chỉ cần cập nhật duy nhất **1 dòng code** tại lớp Page tương ứng mà không phải sửa bất kỳ file Test nào.

### 🔹 `ASM_SOF3091_Y5`: Framework: Cấu hình & Data-Driven
* Tách biệt thông số môi trường (URL, trình duyệt, thời gian chờ) ra file `appsettings.json`.
* Thiết kế kiểm thử hướng dữ liệu (**Data-Driven Testing**) đọc dữ liệu từ file JSON bên ngoài thông qua thuộc tính **`[TestCaseSource]`**, bao phủ đầy đủ ca thường, ca biên và ca ngoại lệ (tối thiểu 6 test cases).

### 🔹 `ASM_SOF3091_Y6`: Test Runner, Báo cáo, Logging & Chạy song song
* Cấu hình thực thi song song theo cấp độ lớp với **`[Parallelizable(ParallelScope.Fixtures)]`** giúp tối ưu thời gian chạy bộ kiểm thử.
* Tích hợp ghi log tiến trình và **tự động chụp ảnh màn hình** lưu vào thư mục `screenshots/` khi có test case gặp lỗi (`Failed`).
* Xuất báo cáo kết quả kiểm thử tự động định dạng chuẩn `.trx`.

---

## 🚀 Hướng Dẫn Cài Đặt & Chạy Kiểm Thử

### 1. Yêu cầu hệ thống
* Đã cài đặt **.NET 10.0 SDK** (hoặc phiên bản .NET tương thích).
* Trình duyệt **Google Chrome** phiên bản mới nhất.

### 2. Các lệnh thực thi qua Terminal / CLI
Di chuyển vào thư mục của từng module (ví dụ `cd ASM_SOF3091_Y4`) hoặc chạy tại thư mục gốc của Solution:

* **Khôi phục gói thư viện & Biên dịch dự án:**
  ```bash
  dotnet restore
  dotnet build
  ```

* **Chạy toàn bộ kịch bản kiểm thử:**
  ```bash
  dotnet test
  ```

* **Chạy kiểm thử cho một module cụ thể (ví dụ Y4):**
  ```bash
  dotnet test ASM_SOF3091_Y4/ASM_SOF3091_Y4.csproj
  ```

* **Chạy kiểm thử và xuất báo cáo định dạng `.trx` (Y6):**
  ```bash
  dotnet test ASM_SOF3091_Y6/ASM_SOF3091_Y6.csproj --logger "trx;LogFileName=TestReport.trx" --results-directory ./Reports
  ```

---

## 📊 Báo Cáo & Minh Chứng

* Toàn bộ hình ảnh minh chứng quá trình thực thi (từ Y1 đến Y6), ảnh cấu trúc POM (`ASM_SOF3091_Y4`), kết quả chạy Data-Driven và bảng so sánh hiệu năng **Chạy tuần tự vs Chạy song song** được lưu trữ đầy đủ trong thư mục [`/screenshots`](./screenshots) và trình bày chi tiết trong file **Báo cáo tổng hợp (Word/PDF)** nộp kèm trên hệ thống.

*Dự án được thực hiện phục vụ môn học Kiểm thử Tự động (SOF3091).*
>>>>>>> 824b2f801a56e9f4bb52e346f32ccc91b5b958fc
