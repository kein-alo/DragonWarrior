using System.Text.Json;
using System.Xml.Linq;

namespace ClbVo.Framework.Config;

/// <summary>Đọc cấu hình ứng dụng và cho phép biến môi trường ghi đè các giá trị nhạy cảm.</summary>
public static class ConfigReader
{
    public static AppSettings Read()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var settings = File.Exists(path)
            ? JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new AppSettings()
            : new AppSettings();
        var giaTriRunSettings = DocBienTuRunSettings();
        string? GiaTri(string tenBien) => Environment.GetEnvironmentVariable(tenBien) ??
            (giaTriRunSettings.TryGetValue(tenBien, out var giaTri) ? giaTri : null);

        return new AppSettings
        {
            BaseUrl = GiaTri("BASE_URL") ?? settings.BaseUrl,
            Browser = GiaTri("CLB_BROWSER") ?? settings.Browser,
            TimeoutSeconds = int.TryParse(GiaTri("CLB_TIMEOUT_SECONDS"), out var timeout) ? timeout : settings.TimeoutSeconds,
            Headless = bool.TryParse(GiaTri("CLB_HEADLESS"), out var headless) ? headless : settings.Headless,
            AdminEmail = GiaTri("CLB_ADMIN_EMAIL") ?? "",
            AdminPassword = GiaTri("CLB_ADMIN_PASSWORD") ?? "",
            MemberEmail = GiaTri("CLB_MEMBER_EMAIL") ?? "",
            MemberPassword = GiaTri("CLB_MEMBER_PASSWORD") ?? ""
        };
    }

    // Lấy giá trị từ biến môi trường trước; nếu VS chưa nạp runsettings thì đọc file cạnh solution.
    public static string? LayBienMoiTruong(string tenBien) =>
        Environment.GetEnvironmentVariable(tenBien) ??
        (DocBienTuRunSettings().TryGetValue(tenBien, out var giaTri) ? giaTri : null);

    private static Dictionary<string, string> DocBienTuRunSettings()
    {
        try
        {
            var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
            while (thuMuc is not null)
            {
                foreach (var tep in Directory.EnumerateFiles(thuMuc.FullName, "*.runsettings", SearchOption.TopDirectoryOnly))
                {
                    var taiLieu = XDocument.Load(tep);
                    var phanTuBien = taiLieu.Descendants().FirstOrDefault(phanTu => phanTu.Name.LocalName == "EnvironmentVariables");
                    if (phanTuBien is null) continue;
                    return phanTuBien.Elements().Where(phanTu => !string.IsNullOrWhiteSpace(phanTu.Name.LocalName))
                        .ToDictionary(phanTu => phanTu.Name.LocalName, phanTu => phanTu.Value, StringComparer.OrdinalIgnoreCase);
                }
                thuMuc = thuMuc.Parent;
            }
        }
        catch (Exception loi)
        {
            // Cấu hình runsettings lỗi không làm hỏng việc đọc cấu hình thường; test sẽ báo thiếu biến cụ thể.
            TestContext.Progress.WriteLine($"Không đọc được biến từ runsettings: {loi.Message}");
        }
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
=======

namespace SauceDemo.Framework.Config;

/// <summary>
/// Đọc appsettings.json một lần duy nhất (thread-safe nhờ Lazy) cho cả lần chạy song song.
/// Cho phép ghi đè bằng biến môi trường (dùng trên CI):
///   HEADLESS=true | BASE_URL=... | BROWSER=chrome|edge | TIMEOUT_SECONDS=15
/// </summary>
public static class ConfigReader
{
    private static readonly Lazy<AppSettings> Cache = new(Load);

    public static AppSettings Settings => Cache.Value;

    private static AppSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            throw new FileNotFoundException($"Không tìm thấy file cấu hình: {path}");

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), options)
                       ?? throw new InvalidDataException("appsettings.json rỗng hoặc sai định dạng.");

        ApplyEnvironmentOverrides(settings);

        if (string.IsNullOrWhiteSpace(settings.BaseUrl))
            throw new InvalidDataException("BaseUrl không được để trống.");
        if (settings.TimeoutSeconds <= 0)
            throw new InvalidDataException("TimeoutSeconds phải > 0.");

        return settings;
    }

    private static void ApplyEnvironmentOverrides(AppSettings s)
    {
        var headless = Environment.GetEnvironmentVariable("HEADLESS");
        if (!string.IsNullOrWhiteSpace(headless))
            s.Headless = headless == "1" || headless.Equals("true", StringComparison.OrdinalIgnoreCase);

        var url = Environment.GetEnvironmentVariable("BASE_URL");
        if (!string.IsNullOrWhiteSpace(url)) s.BaseUrl = url;

        var browser = Environment.GetEnvironmentVariable("BROWSER");
        if (!string.IsNullOrWhiteSpace(browser)) s.Browser = browser;

        var timeout = Environment.GetEnvironmentVariable("TIMEOUT_SECONDS");
        if (int.TryParse(timeout, out var t) && t > 0) s.TimeoutSeconds = t;
    }
}
