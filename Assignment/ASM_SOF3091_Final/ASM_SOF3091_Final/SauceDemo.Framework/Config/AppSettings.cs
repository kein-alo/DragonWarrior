namespace SauceDemo.Framework.Config;

/// <summary>Cấu hình đọc từ appsettings.json (Y5).</summary>
public class AppSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 10;
    public bool Headless { get; set; }
}
