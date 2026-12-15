using System.Diagnostics;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Helpers;

/// <summary>Kết xuất từng báo cáo HTML thành PDF bằng Chrome chạy nền, không bật thêm cửa sổ.</summary>
public static class PdfReportGenerator
{
    public static void Generate(string duongDanHtml, string duongDanPdf)
    {
        if (!File.Exists(duongDanHtml)) throw new FileNotFoundException("Không tìm thấy báo cáo HTML để kết xuất PDF.", duongDanHtml);
        var duongDanChrome = TimDuongDanChrome();
        if (duongDanChrome is null)
            throw new FileNotFoundException("Không tìm thấy Chrome. Đặt biến CHROME_PATH trỏ tới chrome.exe để xuất PDF.");

        var tepPdfTam = duongDanPdf + ".tmp.pdf";
        var thuMucHoSo = Path.Combine(Path.GetTempPath(), "ClbVoPdf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(thuMucHoSo);
        try
        {
            if (File.Exists(tepPdfTam)) File.Delete(tepPdfTam);
            var thongTinTienTrinh = new ProcessStartInfo
            {
                FileName = duongDanChrome,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            thongTinTienTrinh.ArgumentList.Add("--headless=new");
            thongTinTienTrinh.ArgumentList.Add("--disable-gpu");
            thongTinTienTrinh.ArgumentList.Add("--disable-extensions");
            thongTinTienTrinh.ArgumentList.Add("--no-first-run");
            thongTinTienTrinh.ArgumentList.Add("--no-pdf-header-footer");
            thongTinTienTrinh.ArgumentList.Add("--no-sandbox");
            thongTinTienTrinh.ArgumentList.Add("--user-data-dir=" + thuMucHoSo);
            thongTinTienTrinh.ArgumentList.Add("--print-to-pdf=" + tepPdfTam);
            thongTinTienTrinh.ArgumentList.Add(new Uri(Path.GetFullPath(duongDanHtml)).AbsoluteUri);

            using var tienTrinh = Process.Start(thongTinTienTrinh)
                ?? throw new InvalidOperationException("Không khởi chạy được Chrome để xuất PDF.");
            if (!tienTrinh.WaitForExit(60000))
            {
                tienTrinh.Kill(entireProcessTree: true);
                throw new TimeoutException("Chrome quá thời gian 60 giây khi kết xuất PDF.");
            }
            if (tienTrinh.ExitCode != 0 || !File.Exists(tepPdfTam) || new FileInfo(tepPdfTam).Length < 1000)
                throw new InvalidOperationException($"Chrome không tạo được PDF hợp lệ (mã thoát {tienTrinh.ExitCode}).");

            File.Move(tepPdfTam, duongDanPdf, overwrite: false);
        }
        finally
        {
            if (File.Exists(tepPdfTam)) File.Delete(tepPdfTam);
            try { if (Directory.Exists(thuMucHoSo)) Directory.Delete(thuMucHoSo, recursive: true); }
            catch (IOException) { /* Hồ sơ Chrome tạm sẽ tự được hệ điều hành dọn sau nếu còn bị khóa. */ }
            catch (UnauthorizedAccessException) { /* Không để dọn hồ sơ tạm làm hỏng việc xuất báo cáo. */ }
        }
    }

    private static string? TimDuongDanChrome()
    {
        var duongDanCauHinh = ConfigReader.LayBienMoiTruong("CHROME_PATH");
        var cacDuongDan = new[]
        {
            duongDanCauHinh,
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google", "Chrome", "Application", "chrome.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Google", "Chrome", "Application", "chrome.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google", "Chrome", "Application", "chrome.exe")
        };
        return cacDuongDan.FirstOrDefault(duongDan => !string.IsNullOrWhiteSpace(duongDan) && File.Exists(duongDan));
    }
}
