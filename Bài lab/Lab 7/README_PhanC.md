# Lab 7 — Phần C: Sinh code đúng chuẩn framework

**Tính năng chọn:** Giỏ hàng SauceDemo (thêm sản phẩm vào giỏ → kiểm badge → mở trang `/cart.html`)
**Sản phẩm AI sinh:** Page Object `CartPage.cs` + test method `AddToCart_ShouldIncreaseBadge_WhenClickAddToCart` (trong `CartTests.cs`)
**Project:** `Lab7_PhanC` (C# · .NET 10 · Selenium 4.53 · NUnit 5)

---

## 1. Prompt gửi AI (nguyên văn)

> Hai file mẫu `BasePage.cs` và `LoginPage.cs` thật của project đã được dán/đính kèm cùng prompt này.

```text
[Vai trò]
Bạn là Senior Automation Engineer, thành thạo C#, Selenium WebDriver, NUnit và mô hình POM.

[Ngữ cảnh framework]
- Repo kiểm thử SauceDemo (https://www.saucedemo.com), dùng C# + Selenium + NUnit, POM.
- Đã có sẵn: BaseTest (quản lý driver, setup/teardown), BasePage (có hàm Tim() chờ element), LoginPage, InventoryPage.
- Tôi dán kèm 2 file mẫu BasePage.cs và LoginPage.cs bên dưới. Hãy bắt chước đúng phong cách: namespace, locator private readonly By, cách gọi Tim(), cách đặt tên hàm.

[Yêu cầu]
Sinh giúp tôi:
1. File Pages/CartPage.cs — Page Object cho trang /cart.html, gồm:
   - Locator private readonly By: tiêu đề trang, danh sách cart_item, nút Remove từng item, nút Continue Shopping, nút Checkout, badge số lượng.
   - Hàm: IsLoaded(), GetItemCount(), RemoveItemByName(string), ClickContinueShopping(), ClickCheckout(), GetBadgeCount().
2. File Tests/CartTests.cs — test class kế thừa BaseTest, method AddToCart_ShouldIncreaseBadge_WhenClickAddToCart():
   - Login standard_user/secret_sauce bằng LoginPage.
   - Thêm "Sauce Labs Backpack" bằng InventoryPage.
   - Assert badge = 1; mở CartPage; assert item count = 1.

Quy ước BẮT BUỘC:
- Kế thừa BaseTest (test) / BasePage (page object).
- Dùng Tim() có chờ — KHÔNG dùng Thread.Sleep.
- Locator để private readonly By.
- Tái dùng LoginPage, InventoryPage — không viết lại.
- Không tạo driver trong page/test (driver do BaseTest quản lý).
- Bám namespace, naming convention, cấu trúc thư mục repo.
- Chỉ dùng API Selenium hiện hành, không dùng PageFactory lỗi thời.

[Định dạng đầu ra]
Trả về 2 code block C# riêng biệt, mỗi block ghi comment // File: <đường dẫn>. Không giải thích ngoài code.
```

**Đối chiếu 4 thành phần:** Vai trò ✔ · Ngữ cảnh framework ✔ · Yêu cầu rõ ✔ · Định dạng đầu ra ✔
**Đối chiếu quy ước đề bài:** kế thừa BaseTest/BasePage ✔ · `Tim()` có chờ ✔ · locator private ✔ · tái dùng Page Object ✔ · không tạo driver ✔ · không `Thread.Sleep` ✔

---

## 2. Đầu ra AI (bản đã chỉnh cho khớp project)

Lần trả lời đầu của AI dùng tên hàm/namespace đoán mò vì chưa thấy file thật; sau khi đưa `BasePage.cs`, `LoginPage.cs` thật vào, AI sinh lại. Bản dưới là bản cuối đã thẩm định và chỉnh cho khớp namespace `Lab7_PhanC`.

### `Pages/CartPage.cs`

```csharp
using OpenQA.Selenium;

namespace Lab7_PhanC.Pages
{
    public class CartPage : BasePage
    {
        // Locator private readonly By đúng chuẩn POM
        private readonly By _lblTitle = By.CssSelector("[data-test='title']");
        private readonly By _itemCart = By.CssSelector("[data-test='inventory-item']");
        private readonly By _btnContinueShopping = By.Id("continue-shopping");
        private readonly By _btnCheckout = By.Id("checkout");
        private readonly By _lblBadge = By.CssSelector("[data-test='shopping-cart-badge']");

        public CartPage(IWebDriver driver) : base(driver) { }

        // Nút Remove của từng item: locator động theo tên sản phẩm
        private By BtnRemoveTheoTen(string tenSanPham)
        {
            return By.XPath(
                $"//div[@data-test='inventory-item'][.//div[@data-test='inventory-item-name' and normalize-space()='{tenSanPham}']]//button[starts-with(@id,'remove')]");
        }

        public bool IsLoaded()
        {
            return driver.Url.Contains("/cart.html")
                && Tim(_lblTitle).Text == "Your Cart";
        }

        // FindElements trực tiếp (không chờ) vì giỏ rỗng là trạng thái hợp lệ (0 item)
        public int GetItemCount()
        {
            return driver.FindElements(_itemCart).Count;
        }

        public CartPage RemoveItemByName(string tenSanPham)
        {
            Tim(BtnRemoveTheoTen(tenSanPham)).Click();
            return this;
        }

        public InventoryPage ClickContinueShopping()
        {
            Tim(_btnContinueShopping).Click();
            return new InventoryPage(driver);
        }

        // Trang Checkout chưa có Page Object -> không trả về page
        public void ClickCheckout()
        {
            Tim(_btnCheckout).Click();
        }

        // Badge biến mất khi giỏ rỗng -> trả 0 thay vì chờ timeout
        public int GetBadgeCount()
        {
            var badges = driver.FindElements(_lblBadge);
            return badges.Count == 0 ? 0 : int.Parse(badges[0].Text);
        }
    }
}
```

### `Tests/CartTests.cs`

```csharp
using Lab7_PhanC.Pages;

namespace Lab7_PhanC.Tests
{
    [TestFixture]
    public class CartTests : BaseTest
    {
        [Test]
        public void AddToCart_ShouldIncreaseBadge_WhenClickAddToCart()
        {
            var inventoryPage = new LoginPage(driver)
                .MoTrang()
                .DangNhap("standard_user", "secret_sauce")
                .ThemVaoGio("Sauce Labs Backpack");

            Assert.That(inventoryPage.LayBadge(), Is.EqualTo(1),
                "Badge giỏ hàng phải bằng 1 sau khi thêm 1 sản phẩm.");

            var cartPage = inventoryPage.MoGioHang();

            Assert.That(cartPage.IsLoaded(), Is.True, "Trang Cart chưa được tải.");
            Assert.That(cartPage.GetItemCount(), Is.EqualTo(1),
                "Giỏ hàng phải có đúng 1 sản phẩm.");
        }
    }
}
```

> `CartTests` kế thừa `BaseTest` (có `SetUp`/`TearDown` tạo và đóng `ChromeDriver`), nên test **không tự tạo driver**. Các hàm `ThemVaoGio`, `LayBadge`, `MoGioHang` nằm trong `InventoryPage.cs` (bản trong repo cũ chưa có file này nên được bổ sung).

---

## 3. Checklist thẩm định 6 điểm

| # | Tiêu chí | Đã kiểm | Cách kiểm / bằng chứng |
|---|----------|:------:|------------------------|
| 1 | **Locator thật** (tồn tại trên trang) | [x] | Mở DevTools trên saucedemo, Đã Ctrl+F từng selector ở bảng 3.1 bên dưới, tất cả trả đúng số phần tử mong đợi |
| 2 | **Assert đúng nghiệp vụ** | [x] | Thêm 1 sản phẩm → badge = 1 và giỏ có đúng 1 item, khớp yêu cầu đề; dùng `Is.EqualTo(1)` kèm thông báo lỗi |
| 3 | **Dùng wait** (không `Thread.Sleep`) | [x] | Tìm toàn project không có `Thread.Sleep`; thao tác click/đọc text đều qua `Tim()` (`WebDriverWait`) |
| 4 | **Đúng chuẩn khung** | [x] | `CartPage : BasePage`, `CartTests : BaseTest`; locator `private readonly By`; không `new ChromeDriver()` trong Page/Test; không dùng `PageFactory`; tái dùng `LoginPage`/`InventoryPage` |
| 5 | **Không thừa** | [x] | Chỉ có 6 hàm đề yêu cầu + 1 hàm private tạo locator Remove; không thêm using/biến dư |
| 6 | **Hiểu từng dòng** | [x] | Đã đọc bảng giải thích mục 3.2 và giải thích lại được bằng lời của mình |

### 3.1 Locator cần Ctrl+F trên trang thật

| Locator trong code | Trang | Kết quả mong đợi |
|--------------------|-------|------------------|
| `#add-to-cart-sauce-labs-backpack` | `/inventory.html` | 1 phần tử |
| `[data-test='shopping-cart-link']` | `/inventory.html` | 1 phần tử |
| `[data-test='shopping-cart-badge']` | sau khi thêm hàng | 1 phần tử, text `1` |
| `[data-test='title']` | `/cart.html` | 1 phần tử, text `Your Cart` |
| `[data-test='inventory-item']` | `/cart.html` | số item trong giỏ |
| `button[id^='remove']` (nút Remove) | `/cart.html` | 1 nút mỗi item |
| `#continue-shopping` | `/cart.html` | 1 phần tử |
| `#checkout` | `/cart.html` | 1 phần tử |

### 3.2 Giải thích các dòng chính

| Đoạn code | Ý nghĩa |
|-----------|---------|
| `class CartPage : BasePage` | Kế thừa `driver`, `wait`, `Tim()` từ `BasePage`, không tự tạo driver |
| `private readonly By _lblTitle = ...` | Locator chỉ dùng nội bộ, không đổi sau khi khởi tạo (đúng chuẩn POM) |
| `BtnRemoveTheoTen(string)` | Nút Remove mỗi item có id khác nhau nên tạo locator động theo tên sản phẩm, XPath tìm đúng khối item có tên trùng rồi lấy nút `remove` trong khối đó |
| `IsLoaded()` | Kiểm URL chứa `/cart.html` và tiêu đề là `Your Cart`; `Tim()` chờ tiêu đề hiện ra |
| `GetItemCount()` | Dùng `FindElements` không chờ, vì giỏ rỗng (0 item) là trạng thái hợp lệ; `Tim()` sẽ ném timeout nếu không có phần tử |
| `GetBadgeCount()` | Badge biến mất khi giỏ rỗng nên trả `0` khi không tìm thấy, ngược lại `int.Parse` text của badge |
| `RemoveItemByName` / `ClickContinueShopping` | Trả về `this` / `InventoryPage` để viết chuỗi gọi liền mạch (chaining) giống `LoginPage` |
| `CartTests : BaseTest` | `SetUp`/`TearDown` mở và đóng Chrome do `BaseTest` lo |
| `.MoTrang().DangNhap(...).ThemVaoGio(...)` | Chaining: mở trang → đăng nhập (trả `InventoryPage`) → thêm sản phẩm |
| `Assert.That(..., Is.EqualTo(1), "...")` | Kiểm badge và số item bằng 1, kèm thông báo khi fail |

---

## 4. Kết quả `dotnet build` và `dotnet test`

Chạy trong thư mục project:

```bash
dotnet build
dotnet test --filter "FullyQualifiedName~CartTests"
```

| Lệnh | Kết quả | Ảnh |
|------|---------|-----|
| `dotnet build` | Thành công, không lỗi | `screenshots/phanC_build.png` |
| `dotnet test --filter "FullyQualifiedName~CartTests"` | Passed (1 test, đúng kỳ vọng) | `screenshots/phanC_test.png` |

---

## 5. Lỗi AI đã mắc ở lần trả lời đầu (có thể dùng cho Phần E)

| Lỗi | Biểu hiện | Cách phát hiện |
|-----|-----------|----------------|
| Đoán tên thành viên của lớp có sẵn | Dùng `Driver`, `Tims()`, `AddToCartByName`, `OpenCart`, namespace `SauceDemo.Tests` trong khi project dùng `driver`, `Tim()`, `ThemVaoGio`, `MoGioHang`, `FirstTests.Pages` | So với `BasePage.cs`/`LoginPage.cs` thật: build sẽ báo thiếu thành viên |
| Dùng locator CSS cũ | `span.title`, `.cart_item`, `.shopping_cart_badge` | Trang hiện dùng thuộc tính `data-test`; kiểm bằng Ctrl+F trong DevTools |

---

## 6. Commit gợi ý

```bash
git add .
git commit -m "test: them CartPage va ca kiem thu gio hang (AI de xuat, da tham dinh)"
```
