using System.Text.Json;

namespace SauceDemo.Framework.Helpers;

/// <summary>Đọc dữ liệu test từ thư mục Data (Y5 - Data-Driven).</summary>
public static class TestDataLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static T Load<T>(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu test: {path}");

        return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options)
               ?? throw new InvalidDataException($"File dữ liệu rỗng hoặc sai định dạng: {fileName}");
    }
}
