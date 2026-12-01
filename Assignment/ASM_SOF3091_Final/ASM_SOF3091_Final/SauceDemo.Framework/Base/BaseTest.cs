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
