
namespace ClbVo.Framework.Config;

/// <summary>Cấu hình trình duyệt, website và tài khoản kiểm thử từ appsettings/biến môi trường.</summary>
public sealed class AppSettings
{
    public string BaseUrl { get; init; } = "https://vuho123.onrender.com/";
    public string Browser { get; init; } = "Chrome";
    public int TimeoutSeconds { get; init; } = 15;
    public bool Headless { get; init; } = false;
    public string AdminEmail { get; init; } = "";
    public string AdminPassword { get; init; } = "";
    public string MemberEmail { get; init; } = "";
    public string MemberPassword { get; init; } = "";
=======
namespace SauceDemo.Framework.Config;

/// <summary>Cấu hình đọc từ appsettings.json (Y5).</summary>
public class AppSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public int TimeoutSeconds { get; set; } = 10;
    public bool Headless { get; set; }
}
