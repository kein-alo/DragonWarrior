
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using System.Reflection;
using ClbVo.Framework.Config;
using ClbVo.Framework.Helpers;
using ClbVo.Framework.Pages;

namespace ClbVo.Framework.Base;

/// <summary>Khởi tạo trình duyệt cho từng test và ghi nhận kết quả, ảnh chụp sau mỗi ca.</summary>
public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected AppSettings Settings { get; private set; } = null!;
    protected LoginPage Login { get; private set; } = null!;
    private DateTime _batDau;

    [SetUp]
    public void KhoiTaoTrinhDuyet()
    {
        Settings = ConfigReader.Read();
        _batDau = DateTime.UtcNow;
        Driver = TaoTrinhDuyet(Settings);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Math.Max(Settings.TimeoutSeconds, 30));
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        Login = new LoginPage(Driver, Settings);
    }

    [TearDown]
    public void DongTrinhDuyetVaGhiNhan()
    {
        var ketQua = TestContext.CurrentContext.Result;
        var trangThai = ketQua.Outcome.Status.ToString();
        var anhTuongDoi = "";
        try
        {
            if (Driver is ITakesScreenshot chupManHinh)
                anhTuongDoi = new ScreenCaptureService(ReportGenerator.ThuMucBaoCao).Capture(chupManHinh, trangThai, TestContext.CurrentContext.Test.MethodName ?? TestContext.CurrentContext.Test.Name);
        }
        catch (Exception loiAnh) { TestContext.Progress.WriteLine($"Không chụp được ảnh: {loiAnh.Message}"); }
        // Gửi lệnh Quit trước khi Dispose để Chrome và chromedriver được đóng sạch sau từng ca.
        try { Driver?.Quit(); } catch { }
        try { Driver?.Dispose(); } catch { }

        var tenPhuongThuc = TestContext.CurrentContext.Test.MethodName;
        var phuongThuc = tenPhuongThuc is null ? null : GetType().GetMethod(tenPhuongThuc, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        var metadata = phuongThuc?.GetCustomAttribute<TestMetadataAttribute>();
        var loi = ketQua.Message ?? "";
        TestExecutionTracker.GhiNhan(new TestExecutionRecord
        {
            TenCa = TestContext.CurrentContext.Test.Name,
            TinhNang = metadata?.Feature ?? "Chưa phân loại",
            CacBuoc = metadata?.Steps ?? "",
            KetQuaMongDoi = metadata?.Expected ?? "",
            KetQuaThucTe = TaoKetQuaThucTe(trangThai, loi),
            TrangThai = trangThai,
            ThoiLuongGiay = (DateTime.UtcNow - _batDau).TotalSeconds,
            ThongBaoLoi = loi,
            DuongDanAnhTuongDoi = anhTuongDoi,
            ThoiDiemKetThuc = DateTime.Now
        });
    }

    // Ghi kết quả assert thực tế nếu ca lỗi; nếu đạt thì ghi nhận rõ các kiểm tra đã thỏa mãn.
    private static string TaoKetQuaThucTe(string trangThai, string thongBao)
    {
        if (trangThai.Equals("Passed", StringComparison.OrdinalIgnoreCase))
            return "Đạt: các bước kiểm tra thực tế thỏa mãn kết quả mong đợi.";
        if (!string.IsNullOrWhiteSpace(thongBao)) return thongBao.Trim();
        return trangThai.Equals("Skipped", StringComparison.OrdinalIgnoreCase)
            ? "Bỏ qua: " + TestContext.CurrentContext.Result.Message
            : $"Kết quả thực tế: {trangThai}.";
    }

    private static IWebDriver TaoTrinhDuyet(AppSettings settings)
    {
        if (settings.Browser.Equals("Firefox", StringComparison.OrdinalIgnoreCase))
        {
            var options = new FirefoxOptions(); if (settings.Headless) options.AddArgument("-headless"); return new FirefoxDriver(options);
        }
        if (settings.Browser.Equals("Edge", StringComparison.OrdinalIgnoreCase))
        {
            var options = new EdgeOptions(); if (settings.Headless) options.AddArgument("--headless=new"); return new EdgeDriver(options);
        }
        var chrome = new ChromeOptions();
        chrome.AddArgument("--disable-dev-shm-usage"); chrome.AddArgument("--no-sandbox"); chrome.AddArgument("--window-size=1440,1000");
        if (settings.Headless) chrome.AddArgument("--headless=new");
        return new ChromeDriver(chrome);
    }
}
