using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using SauceDemo_Framework_Core.Config;

namespace SauceDemo_Framework_Core.Core;

public static class DriverFactory
{
    public static IWebDriver CreateDriver()
    {
        var options = new ChromeOptions();
        if (TestConfig.Headless)
            options.AddArgument("--headless=new");
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");

        IWebDriver driver = TestConfig.Browser.ToLowerInvariant() switch
        {
            "chrome" => new ChromeDriver(options),
            "firefox" => CreateFirefox(),
            _ => throw new ArgumentException(
                $"Trình duyệt '{TestConfig.Browser}' chưa được hỗ trợ. Chọn Chrome hoặc Firefox.")
        };

        driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
        return driver;
    }

    private static IWebDriver CreateFirefox()
    {
        var options = new FirefoxOptions();
        if (TestConfig.Headless)
        {
            options.AddArgument("--headless=new");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");
        }
        return new FirefoxDriver(options);
    }
}
