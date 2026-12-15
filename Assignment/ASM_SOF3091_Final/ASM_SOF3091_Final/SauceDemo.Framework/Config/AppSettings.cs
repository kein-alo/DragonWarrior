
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
}
