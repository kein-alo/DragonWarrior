using OpenQA.Selenium;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Pages;

/// <summary>Page Object cho danh sách, lọc và biểu mẫu sản phẩm trong khu vực quản trị.</summary>
public sealed class AdminProductsPage : BasePage
{
    private readonly By _tenSanPham = By.Id("Name");
    private readonly By _danhMuc = By.Id("CategoryId");
    private readonly By _giaBan = By.Id("Price");
    private readonly By _tonKho = By.Id("Stock");
    private readonly By _tonKhoChiDoc = By.CssSelector(".admin-form input[type='number'][readonly]");
    private readonly By _donViTinh = By.Id("UnitName");
    private readonly By _nguongTonKho = By.Id("MinimumStock");

    public AdminProductsPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }

    // Đi qua nhóm menu Admin thật, mở nhóm cửa hàng rồi bấm mục Quản lý Sản phẩm.
    public void MoDanhSachTuMenu()
    {
        var nhomCuaHang = WaitVisible(By.XPath("//details[contains(@class,'admin-nav-group')][.//span[contains(normalize-space(),'Cửa hàng & Bán hàng')]]"));
        if (string.IsNullOrWhiteSpace(nhomCuaHang.GetAttribute("open")))
            nhomCuaHang.FindElement(By.TagName("summary")).Click();

        var lienKetSanPham = nhomCuaHang.FindElement(By.CssSelector(".admin-nav-sub a[href*='/admin/products']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", lienKetSanPham);
        // Sidebar có vùng cuộn và footer cố định; click DOM trên đúng link tránh ElementNotInteractable.
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", lienKetSanPham);
    }

    // Dùng riêng cho kiểm thử phân quyền khi người dùng chưa đăng nhập.
    public void MoDanhSachTrucTiep() => Driver.Navigate().GoToUrl(BuildUrl("/admin/products"));

    // Mở form tạo bằng nút của trang danh sách thay vì gọi thẳng URL.
    public void MoTaoMoi() => Click(By.CssSelector("a[href*='/admin/products/create']"));

    // Lọc qua form GET để kiểm tra thao tác tìm kiếm như người dùng Admin.
    public void TimSanPham(string tenSanPham)
    {
        SetValue(By.CssSelector(".admin-panel form[method='get'] input[name='keyword']"), tenSanPham);
        Click(By.CssSelector(".admin-panel form[method='get'] button[type='submit']"));
    }
    public string DuongDanHienTai => new Uri(Driver.Url).AbsolutePath;
    public string NoiDungTrang => Driver.FindElement(By.TagName("body")).Text;
    public bool FormTaoMoiHienThi => Driver.FindElements(_tenSanPham).Any(phanTu => phanTu.Displayed);

    // Điền các trường bắt buộc; dùng danh mục đang hoạt động đầu tiên do mã danh mục thay đổi theo môi trường.
    public void DienSanPham(string tenSanPham, string giaBan, string tonKho, string moTa)
    {
        SetValue(_tenSanPham, tenSanPham);
        var truongDanhMuc = WaitVisible(_danhMuc);
        var danhMucHopLe = truongDanhMuc.FindElements(By.TagName("option"))
            .FirstOrDefault(tuyChon => !string.IsNullOrWhiteSpace(tuyChon.GetAttribute("value")) && tuyChon.Enabled);
        if (danhMucHopLe is null) throw new InvalidOperationException("Biểu mẫu không có danh mục sản phẩm đang hoạt động.");
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value=arguments[1]; arguments[0].dispatchEvent(new Event('change',{bubbles:true}));", truongDanhMuc, danhMucHopLe.GetAttribute("value"));
        SetValue(_giaBan, giaBan);
        // Form sửa chỉ hiển thị tồn kho dạng readonly; số tồn được quản lý bằng luồng nhập kho riêng.
        if (Driver.FindElements(_donViTinh).Any()) SetValue(_donViTinh, "cái");
        if (Driver.FindElements(_nguongTonKho).Any()) SetValue(_nguongTonKho, "3");
        var truongTonKho = Driver.FindElements(_tonKho).FirstOrDefault(phanTu => phanTu.Displayed);
        if (truongTonKho is not null && !string.Equals(truongTonKho.GetAttribute("readonly"), "true", StringComparison.OrdinalIgnoreCase))
        {
            truongTonKho.Clear();
            truongTonKho.SendKeys(tonKho);
        }
        if (Driver.FindElements(By.Id("Description")).Any()) SetValue(By.Id("Description"), moTa);
    }

    // Gửi theo cơ chế requestSubmit để HTML5 validation vẫn chạy mà không phụ thuộc nút bị thanh nổi che.
    public void GuiBieuMau()
    {
        // Chỉ chọn nút trong biểu mẫu sản phẩm, tránh bắt nhầm nút đăng xuất ở layout Admin.
        var nutGui = WaitVisible(By.CssSelector(".admin-form form button[type='submit']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].form.requestSubmit(arguments[0]);", nutGui);
    }

    public bool TruongHopLe(string id) => (bool)((IJavaScriptExecutor)Driver).ExecuteScript("return document.getElementById(arguments[0]).checkValidity();", id)!;
    public void SetValueChoCaDuLieu(string id, string giaTri) => SetValue(By.Id(id), giaTri);
    public string GetCellText(IWebElement dong, int zeroBasedIndex) => dong.FindElements(By.TagName("td")).ElementAt(zeroBasedIndex).Text.Trim();
    // Form sửa hiển thị tồn kho bằng input readonly không gắn asp-for nên không có id Stock.
    public bool TonKhoBiKhoa() => Driver.FindElements(_tonKhoChiDoc).Any(phanTu => phanTu.Displayed && phanTu.GetAttribute("readonly") is not null);

    public IWebElement? TimDongSanPham(string tenSanPham)
    {
        var gioiHanCho = System.Diagnostics.Stopwatch.StartNew();
        while (gioiHanCho.Elapsed < TimeSpan.FromSeconds(Settings.TimeoutSeconds))
        {
            try
            {
                return Driver.FindElements(By.CssSelector("table tbody tr"))
                    .FirstOrDefault(dong => dong.Text.Contains(tenSanPham, StringComparison.OrdinalIgnoreCase));
            }
            catch (StaleElementReferenceException)
            {
                // Bảng được render lại sau khi lọc; đọc lại hàng mới thay vì giữ tham chiếu DOM cũ.
                Thread.Sleep(150);
            }
        }
        return null;
    }

    public void MoSuaSanPham(IWebElement dongSanPham)
    {
        var lienKetSua = dongSanPham.FindElement(By.CssSelector("a[href*='/admin/products/edit/']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].click();", lienKetSua);
    }

    // Xác nhận hộp thoại vì controller dùng soft delete và giữ lại lịch sử đơn hàng.
    public void DuaVaoThungRac(IWebElement dongSanPham)
    {
        var nutXoa = dongSanPham.FindElement(By.CssSelector("form button[type='submit']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'});", nutXoa);
        nutXoa.Click();
        var dongHo = System.Diagnostics.Stopwatch.StartNew();
        while (dongHo.Elapsed < TimeSpan.FromSeconds(Settings.TimeoutSeconds))
        {
            try { _ = Driver.SwitchTo().Alert(); break; }
            catch (NoAlertPresentException) { Thread.Sleep(100); }
        }
        Driver.SwitchTo().Alert().Accept();
    }
}
