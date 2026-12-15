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
    }
}
