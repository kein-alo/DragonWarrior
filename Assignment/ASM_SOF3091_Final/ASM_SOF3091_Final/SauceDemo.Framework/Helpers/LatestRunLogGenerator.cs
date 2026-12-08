using System.Globalization;
using System.Text;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Helpers;

/// <summary>Tạo nhật ký văn bản rõ ràng cho lượt kiểm thử gần nhất và ghi đè log cũ.</summary>
public static class LatestRunLogGenerator
{
    public static string DuongDanLog => Path.Combine(ReportGenerator.ThuMucBaoCao, "LatestTestRun.log");

    public static void Generate()
    {
        var ketQua = TestExecutionTracker.LayBanSaoKetQua()
            .OrderBy(ketQua => ketQua.ThoiDiemKetThuc)
            .ToArray();
        var soDat = ketQua.Count(ketQua => TrangThaiLa(ketQua, "Passed"));
        var soLoi = ketQua.Count(ketQua => TrangThaiLa(ketQua, "Failed"));
        var soBoQua = ketQua.Count(ketQua => TrangThaiLa(ketQua, "Skipped"));
        var soKhac = ketQua.Length - soDat - soLoi - soBoQua;
        var settings = ConfigReader.Read();
        var noiDung = new StringBuilder();

        noiDung.AppendLine("================================================================================");
        noiDung.AppendLine("                    NHẬT KÝ KIỂM THỬ CLB VŨ HỔ");
        noiDung.AppendLine("================================================================================");
        noiDung.AppendLine($"Bắt đầu       : {TestExecutionTracker.ThoiDiemBatDau:dd/MM/yyyy HH:mm:ss}");
        noiDung.AppendLine($"Kết thúc      : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        noiDung.AppendLine($"Người kiểm thử: TB01981-Nguyển Quý Kiên");
        noiDung.AppendLine($"Website       : {settings.BaseUrl}");
        noiDung.AppendLine($"Trình duyệt   : {settings.Browser} (hiển thị: {(!settings.Headless ? "Có" : "Không")})");
        noiDung.AppendLine($"Máy chạy      : {Environment.MachineName} · {Environment.OSVersion} · .NET {Environment.Version}");
        noiDung.AppendLine("--------------------------------------------------------------------------------");
        noiDung.AppendLine($"TỔNG KẾT: {ketQua.Length} ca | Đạt: {soDat} | Lỗi: {soLoi} | Bỏ qua: {soBoQua} | Khác: {soKhac}");
        noiDung.AppendLine("================================================================================");

        if (ketQua.Length == 0)
        {
            noiDung.AppendLine("Không có kết quả kiểm thử được ghi nhận trong lượt chạy này.");
        }
        else
        {
            var soThuTu = 0;
            foreach (var banGhi in ketQua)
            {
                soThuTu++;
                noiDung.AppendLine();
                noiDung.AppendLine($"[{soThuTu:00}] {BieuTuongTrangThai(banGhi.TrangThai)} {banGhi.TrangThai.ToUpperInvariant()}  |  {banGhi.TenCa}");
                noiDung.AppendLine($"     Tính năng       : {banGhi.TinhNang}");
                noiDung.AppendLine($"     Thời lượng     : {banGhi.ThoiLuongGiay.ToString("F2", CultureInfo.InvariantCulture)} giây");
                noiDung.AppendLine($"     Kết quả mong đợi: {GiaTriHoacKhongCo(banGhi.KetQuaMongDoi)}");
                noiDung.AppendLine($"     Kết quả thực tế: {GiaTriHoacKhongCo(banGhi.KetQuaThucTe)}");
                noiDung.AppendLine($"     Các bước       : {GiaTriHoacKhongCo(banGhi.CacBuoc)}");
                noiDung.AppendLine($"     Ảnh chụp       : {GiaTriHoacKhongCo(banGhi.DuongDanAnhTuongDoi)}");
                noiDung.AppendLine("     Thông báo lỗi  :");
                ThemNoiDungThutLe(noiDung, banGhi.ThongBaoLoi);
                noiDung.AppendLine("--------------------------------------------------------------------------------");
            }
        }

        // Ghi file tạm rồi thay thế để không để lại log bị ghi dở nếu lượt chạy bị ngắt.
        Directory.CreateDirectory(ReportGenerator.ThuMucBaoCao);
        var duongDanTam = DuongDanLog + ".tmp";
        File.WriteAllText(duongDanTam, noiDung.ToString(), new UTF8Encoding(false));
        File.Move(duongDanTam, DuongDanLog, true);
        TestContext.Progress.WriteLine($"Đã ghi log lượt chạy mới nhất: {DuongDanLog}");
    }

    private static bool TrangThaiLa(TestExecutionRecord ketQua, string trangThai) =>
        ketQua.TrangThai.Equals(trangThai, StringComparison.OrdinalIgnoreCase);

    private static string BieuTuongTrangThai(string trangThai) => trangThai.ToUpperInvariant() switch
    {
        "PASSED" => "[✓]",
        "FAILED" => "[✗]",
        "SKIPPED" => "[–]",
        _ => "[!]"
    };

    private static string GiaTriHoacKhongCo(string? giaTri) =>
        string.IsNullOrWhiteSpace(giaTri) ? "(không có)" : giaTri.Trim();

    private static void ThemNoiDungThutLe(StringBuilder noiDung, string? vanBan)
    {
        if (string.IsNullOrWhiteSpace(vanBan))
        {
            noiDung.AppendLine("       (không có)");
            return;
        }

        foreach (var dong in vanBan.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
            noiDung.AppendLine($"       {dong.TrimEnd()}");
    }
}
