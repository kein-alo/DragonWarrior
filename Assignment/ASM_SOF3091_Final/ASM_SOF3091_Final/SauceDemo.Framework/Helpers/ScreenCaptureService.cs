using OpenQA.Selenium;

namespace ClbVo.Framework.Helpers;

/// <summary>Chụp ảnh trang cuối của từng ca, đặt tên theo trạng thái và trả về đường dẫn tương đối.</summary>
public sealed class ScreenCaptureService
{
    private readonly string _thuMucBaoCao;
    private readonly string _thuMucAnh;
    private static long _mocThoiGianCuoi;

    public ScreenCaptureService(string thuMucBaoCao)
    {
        _thuMucBaoCao = thuMucBaoCao;
        _thuMucAnh = Path.Combine(thuMucBaoCao, "Images", TestExecutionTracker.MaLuotChay);
    }

    public string Capture(ITakesScreenshot trinhDuyet, string trangThai, string tenCaTest)
    {
        Directory.CreateDirectory(_thuMucAnh);
        var tenAnToan = string.Concat(tenCaTest.Select(kyTu => Path.GetInvalidFileNameChars().Contains(kyTu) ? '_' : kyTu));
        var trangThaiAnToan = trangThai.ToUpperInvariant() switch
        {
            "PASSED" => "PASSED",
            "FAILED" => "FAILED",
            "SKIPPED" or "INCONCLUSIVE" => "SKIPPED",
            _ => "UNKNOWN"
        };
        // Tạo mốc thời gian tăng dần để các test song song không ghi đè ảnh cùng mili giây.
        var mocTicks = DateTime.Now.Ticks;
        while (true)
        {
            var mocTruoc = Interlocked.Read(ref _mocThoiGianCuoi);
            mocTicks = Math.Max(mocTicks, mocTruoc + 1);
            if (Interlocked.CompareExchange(ref _mocThoiGianCuoi, mocTicks, mocTruoc) == mocTruoc) break;
        }
        var thoiDiem = new DateTime(mocTicks).ToString("HHmmss_fff");
        var tenTep = $"{trangThaiAnToan}_{tenAnToan}_{thoiDiem}.png";
        var duongDanTuyetDoi = Path.Combine(_thuMucAnh, tenTep);
        using (new FileStream(duongDanTuyetDoi, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
        trinhDuyet.GetScreenshot().SaveAsFile(duongDanTuyetDoi);
        TestContext.AddTestAttachment(duongDanTuyetDoi, $"Ảnh màn hình {trangThaiAnToan}");
        return Path.GetRelativePath(_thuMucBaoCao, duongDanTuyetDoi).Replace('\\', '/');
    }
}
