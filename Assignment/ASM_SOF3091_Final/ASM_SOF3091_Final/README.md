# SauceDemo Test Automation Framework (.NET + Selenium + NUnit)

![tests](https://github.com/<USERNAME>/<REPO>/actions/workflows/tests.yml/badge.svg)

Framework kiểm thử tự động cho https://www.saucedemo.com/ — Page Object Model, chờ tường minh,
data-driven, chạy song song, log + ảnh lỗi + báo cáo `.trx`, CI bằng GitHub Actions.

## Công nghệ
.NET 10 · NUnit 4 · Selenium WebDriver 4.52 (Selenium Manager tự tải driver) · GitHub Actions

## Cấu trúc thư mục
```
SauceDemo.Framework/
├── appsettings.json            # Y5: URL, trình duyệt, timeout, headless
├── Config/                     # Y5: AppSettings + ConfigReader (cho phép ghi đè bằng biến môi trường)
├── Base/BaseTest.cs            # Y5/Y6: khởi tạo/đóng driver, log, chụp ảnh khi rớt
├── Helpers/                    # DriverFactory, TestDataLoader
├── Pages/                      # Y4: BasePage (chờ tường minh) + Login/Inventory/Cart/Checkout
├── Data/login_data.json        # Y5: 8 ca Normal / Boundary / Error
└── Tests/                      # Y1 Y2 Y3 Y5 (+ Y6 demo ảnh lỗi, [Explicit])
scripts/                        # run3, compare-parallel, check-no-sleep (.sh + .ps1)
.github/workflows/tests.yml     # CI
screenshots/                    # ảnh minh chứng nộp bài
```

## Cách chạy
Yêu cầu: .NET SDK 10, Google Chrome (hoặc Edge).
```bash
git clone https://github.com/<USERNAME>/<REPO>.git && cd <REPO>
dotnet build
dotnet test                                  # hiện cửa sổ Chrome
HEADLESS=true dotnet test                    # Chrome ẩn (PowerShell: $env:HEADLESS="true"; dotnet test)
dotnet test --logger "trx;LogFileName=results.trx" --results-directory TestResults   # báo cáo .trx
dotnet test --filter "TestCategory=Boundary" # chỉ chạy ca biên
```
Test cố tình rớt để xem ảnh lỗi: `dotnet test --filter "FullyQualifiedName~Y6_FailureScreenshotDemo"`.

## Minh chứng theo yêu cầu
| YC | Cách kiểm tra |
|----|---------------|
| Y1 | `dotnet test --filter "FullyQualifiedName~Y1"` → xanh |
| Y2 | `Y2_ShoppingFlowTests` (đăng nhập + thêm giỏ + mở giỏ) |
| Y3 | `scripts/check-no-sleep.*` → 0 kết quả; `scripts/run3.*` → 3/3 lần xanh |
| Y4 | Đổi locator chỉ sửa 1 chỗ: xem mục dưới |
| Y5 | `appsettings.json`, `login_data.json` (8 ca) qua `[TestCaseSource]` |
| Y6 | `[Parallelizable(ParallelScope.Fixtures)]`, log `Logs/test_execution.log`, `.trx`, `scripts/compare-parallel.*` |

### Lợi ích POM (Y4)
Nếu SauceDemo đổi `data-test='login-button'` thành `data-test='submit-login'`, chỉ cần sửa **một dòng**
`_loginButton` trong `Pages/LoginPage.cs`. Toàn bộ test (Y1, Y2, Y3, Y5 — hơn 15 ca dùng đăng nhập) giữ nguyên.

## Ghi chú
Không commit mật khẩu/token. Tài khoản `standard_user / secret_sauce` là tài khoản demo công khai của SauceDemo.
