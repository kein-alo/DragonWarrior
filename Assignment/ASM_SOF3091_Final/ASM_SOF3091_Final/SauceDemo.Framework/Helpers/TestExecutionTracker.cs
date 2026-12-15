using System.Collections.Concurrent;

namespace ClbVo.Framework.Helpers;

/// <summary>Dữ liệu thực tế của một ca, lấy từ NUnit và metadata gắn trên phương thức kiểm thử.</summary>
public sealed class TestExecutionRecord
{
    public string MaDuyNhat { get; init; } = Guid.NewGuid().ToString("N");
    public string TenCa { get; init; } = "";
    public string TinhNang { get; init; } = "";
    public string CacBuoc { get; init; } = "";
    public string KetQuaMongDoi { get; init; } = "";
    public string KetQuaThucTe { get; init; } = "";
    public string TrangThai { get; init; } = "";
    public double ThoiLuongGiay { get; init; }
    public string ThongBaoLoi { get; init; } = "";
    public string DuongDanAnhTuongDoi { get; init; } = "";
    public DateTime ThoiDiemKetThuc { get; init; } = DateTime.Now;
}

/// <summary>Kho lưu an toàn khi NUnit chạy song song; chỉ giữ kết quả trong lượt chạy hiện tại.</summary>
public static class TestExecutionTracker
{
    private static readonly ConcurrentDictionary<string, TestExecutionRecord> CacKetQua = new();
    public static DateTime ThoiDiemBatDau { get; private set; } = DateTime.Now;
    public static string MaLuotChay { get; private set; } = TaoMaLuotChay();

    // Xóa dữ liệu lượt trước để Visual Studio chạy lại trong cùng testhost vẫn chỉ ghi kết quả mới.
    public static void BatDauLuotMoi()
    {
        CacKetQua.Clear();
        ThoiDiemBatDau = DateTime.Now;
        MaLuotChay = TaoMaLuotChay();
    }

    // Mốc thời gian kèm 6 ký tự ngẫu nhiên giữ tên gọn mà vẫn tránh trùng lượt chạy.
    private static string TaoMaLuotChay() => $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}"[..26];

    public static void GhiNhan(TestExecutionRecord banGhi) => CacKetQua[banGhi.MaDuyNhat] = banGhi;
    public static IReadOnlyCollection<TestExecutionRecord> LayBanSaoKetQua() => CacKetQua.Values.ToArray();
}
