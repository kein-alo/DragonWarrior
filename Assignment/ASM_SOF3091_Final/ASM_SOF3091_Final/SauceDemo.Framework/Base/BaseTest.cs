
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
=======
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using SauceDemo.Framework.Config;
using SauceDemo.Framework.Helpers;
using SauceDemo.Framework.Pages;

namespace SauceDemo.Framework.Base;

/// <summary>
/// Y5/Y6: lớp cha của mọi test. Lo khởi tạo / đóng driver, dựng sẵn các Page,
/// ghi log tiến trình từng test và tự chụp ảnh khi test rớt.
/// Mỗi test có driver RIÊNG nên chạy song song an toàn.
/// </summary>
public abstract class BaseTest
{
    private static readonly object LogLock = new();

    protected IWebDriver Driver { get; private set; } = null!;
    protected AppSettings Settings => ConfigReader.Settings;

    protected LoginPage Login { get; private set; } = null!;
    protected InventoryPage Inventory { get; private set; } = null!;
    protected CartPage Cart { get; private set; } = null!;
    protected CheckoutPage Checkout { get; private set; } = null!;

    [SetUp]
    public void BaseSetUp()
    {
        WriteLog($"[START]  {TestContext.CurrentContext.Test.Name}");

        Driver = DriverFactory.Create(Settings);
        Login = new LoginPage(Driver, Settings);
        Inventory = new InventoryPage(Driver, Settings);
        Cart = new CartPage(Driver, Settings);
        Checkout = new CheckoutPage(Driver, Settings);
    }

    [TearDown]
    public void BaseTearDown()
    {
        var result = TestContext.CurrentContext.Result;
        var name = TestContext.CurrentContext.Test.Name;

        if (result.Outcome.Status == TestStatus.Failed)
        {
            CaptureScreenshot(name);
            WriteLog($"[FAILED] {name} | {result.Message?.Split('\n')[0]}");
        }
        else
        {
            WriteLog($"[{result.Outcome.Status.ToString().ToUpperInvariant()}] {name}");
        }

        try { Driver?.Quit(); }
        finally { Driver?.Dispose(); }
    }

    private void CaptureScreenshot(string testName)
    {
        try
        {
            if (Driver is not ITakesScreenshot shooter) return;

            var folder = Path.Combine(AppContext.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(folder);

            var safeName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));
            var file = Path.Combine(folder, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            shooter.GetScreenshot().SaveAsFile(file);
            TestContext.AddTestAttachment(file, "Ảnh màn hình khi test rớt");   // đính kèm vào báo cáo .trx
            WriteLog($"[SCREENSHOT] {file}");
        }
        catch (Exception ex)
        {
            WriteLog($"[ERROR] Không chụp được ảnh màn hình: {ex.Message}");
        }
    }

    /// <summary>Ghi log ra console của test runner và file Logs/test_execution.log (an toàn khi chạy song song).</summary>
    protected static void WriteLog(string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [T{Environment.CurrentManagedThreadId:00}] {message}";
        TestContext.Progress.WriteLine(line);

        lock (LogLock)
        {
            try
            {
                var folder = Path.Combine(AppContext.BaseDirectory, "Logs");
                Directory.CreateDirectory(folder);
                File.AppendAllText(Path.Combine(folder, "test_execution.log"), line + Environment.NewLine);
            }
            catch (IOException)
            {
                // Lỗi I/O nhỏ khi ghi log không được làm rớt test
            }
        }
    }
}
