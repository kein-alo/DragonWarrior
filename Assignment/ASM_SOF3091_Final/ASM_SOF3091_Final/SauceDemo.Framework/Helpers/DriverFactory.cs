using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;
using SauceDemo.Framework.Config;

namespace SauceDemo.Framework.Helpers;

/// <summary>Tạo WebDriver theo cấu hình. Tách riêng để BaseTest gọn và dễ mở rộng trình duyệt.</summary>
public static class DriverFactory
{
    // Khi chạy song song, nhiều fixture cùng khởi tạo driver một lúc: Selenium Manager có thể
    // tranh chấp khi tải driver lần đầu. Khoá ngắn quanh bước khởi tạo để tránh lỗi ngẫu nhiên.
    private static readonly object CreateLock = new();

    public static IWebDriver Create(AppSettings settings)
    {
        lock (CreateLock)
        {
            IWebDriver driver = settings.Browser.Trim().ToLowerInvariant() switch
            {
                "chrome" => new ChromeDriver(BuildChromeOptions(settings)),
                "edge"   => new EdgeDriver(BuildEdgeOptions(settings)),
                _ => throw new NotSupportedException($"Trình duyệt '{settings.Browser}' chưa được hỗ trợ (Chrome | Edge).")
            };

            if (!settings.Headless)
                driver.Manage().Window.Maximize();

            return driver;
        }
    }

    private static ChromeOptions BuildChromeOptions(AppSettings s)
    {
        var o = new ChromeOptions();
        // Tắt popup lưu / đổi mật khẩu của Chrome (nó che và nuốt mất click)
        o.AddUserProfilePreference("credentials_enable_service", false);
        o.AddUserProfilePreference("profile.password_manager_enabled", false);
        o.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        o.AddArguments("--incognito", "--disable-notifications");
        ApplyHeadless(o, s);
        return o;
    }

    private static EdgeOptions BuildEdgeOptions(AppSettings s)
    {
        var o = new EdgeOptions();
        o.AddUserProfilePreference("credentials_enable_service", false);
        o.AddUserProfilePreference("profile.password_manager_enabled", false);
        o.AddArguments("--inprivate", "--disable-notifications");
        ApplyHeadless(o, s);
        return o;
    }

    private static void ApplyHeadless(ChromiumOptions o, AppSettings s)
    {
        if (!s.Headless) return;
        // Headless không có cửa sổ thật: PHẢI đặt window-size, nếu không trang render ở 800x600 và vỡ layout.
        o.AddArguments("--headless=new", "--window-size=1920,1080",
                       "--no-sandbox", "--disable-dev-shm-usage");
    }
}
