using System.Text.Json;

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
