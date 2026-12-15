using ClosedXML.Excel;
using System.Net;
using System.Text;

namespace ClbVo.Framework.Helpers;

/// <summary>Tạo dashboard HTML và workbook Excel từ các kết quả thật được ghi trong tracker.</summary>
public static class ReportGenerator
{
    private const string NguoiThucHien = "TB01981-Nguyển Quý Kiên";
    private static readonly string ThuMucDuAn = FindProjectDirectory();
    public static string ThuMucBaoCao => Path.Combine(ThuMucDuAn, "TestResults", "CLB_VuHo");

    public static void Generate()
    {
        try
        {
            Directory.CreateDirectory(ThuMucBaoCao);
            Directory.CreateDirectory(Path.Combine(ThuMucBaoCao, "Images"));
            var cacNhomBaoCao = TestExecutionTracker.LayBanSaoKetQua()
                .GroupBy(ketQua => XacDinhNhomBaoCao(ketQua.TinhNang))
                .OrderBy(nhom => nhom.Key);
            var tatCaKetQua = TestExecutionTracker.LayBanSaoKetQua()
                .OrderBy(ketQua => ketQua.ThoiDiemKetThuc).ToArray();
            var maLuotChay = TestExecutionTracker.MaLuotChay;
            foreach (var nhomBaoCao in cacNhomBaoCao)
            {
                var danhSachKetQua = nhomBaoCao.OrderBy(ketQua => ketQua.ThoiDiemKetThuc).ToArray();
                var tenBaoCao = $"BaoCao_{nhomBaoCao.Key}_{maLuotChay}";
                var duongDanHtml = Path.Combine(ThuMucBaoCao, tenBaoCao + ".html");
                ThuXuatBaoCao("HTML", duongDanHtml, duongDan => WriteHtml(danhSachKetQua, nhomBaoCao.Key, duongDan));
                ThuXuatBaoCao("Excel", Path.Combine(ThuMucBaoCao, tenBaoCao + ".xlsx"), duongDan => WriteExcel(danhSachKetQua, nhomBaoCao.Key, duongDan));
                ThuXuatBaoCao("PDF", Path.Combine(ThuMucBaoCao, tenBaoCao + ".pdf"), duongDan => PdfReportGenerator.Generate(duongDanHtml, duongDan));
            }
            if (tatCaKetQua.Length > 0)
            {
                var tenTongHop = $"BaoCao_TongHop_{maLuotChay}";
                var duongDanHtmlTongHop = Path.Combine(ThuMucBaoCao, tenTongHop + ".html");
                ThuXuatBaoCao("HTML tổng hợp", duongDanHtmlTongHop, duongDan => WriteHtml(tatCaKetQua, "TongHop", duongDan));
                ThuXuatBaoCao("Excel tổng hợp", Path.Combine(ThuMucBaoCao, tenTongHop + ".xlsx"), duongDan => WriteExcel(tatCaKetQua, "Tổng hợp toàn bộ tính năng", duongDan));
                ThuXuatBaoCao("PDF tổng hợp", Path.Combine(ThuMucBaoCao, tenTongHop + ".pdf"), duongDan => PdfReportGenerator.Generate(duongDanHtmlTongHop, duongDan));
            }
            try { LatestRunLogGenerator.Generate(); }
            catch (Exception loiLog) { TestContext.Progress.WriteLine($"Ghi log lượt chạy thất bại: {loiLog.Message}"); }
            TestContext.Progress.WriteLine($"Báo cáo đã xử lý xong tại: {ThuMucBaoCao}");
        }
        catch (Exception loi)
        {
            // Không để lỗi hệ thống tệp làm thay đổi kết quả các test vừa chạy.
            TestContext.Progress.WriteLine($"Không thể khởi tạo thư mục báo cáo: {loi.Message}");
        }
    }

    // Đăng ký và đăng nhập được gom thành một báo cáo xác thực; từng feature CRUD có bộ file riêng.
    private static string XacDinhNhomBaoCao(string tinhNang)
    {
        if (tinhNang is "Đăng ký tập thử" or "Đăng nhập") return "DangKy_DangNhap";
        var tenNhom = string.Concat(tinhNang.Normalize(NormalizationForm.FormD)
            .Where(kyTu => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(kyTu) != System.Globalization.UnicodeCategory.NonSpacingMark))
            .Normalize(NormalizationForm.FormC);
        tenNhom = string.Concat(tenNhom.Select(kyTu => char.IsLetterOrDigit(kyTu) ? kyTu : '_'));
        while (tenNhom.Contains("__", StringComparison.Ordinal)) tenNhom = tenNhom.Replace("__", "_");
        return string.IsNullOrWhiteSpace(tenNhom) ? "Khac" : tenNhom.Trim('_');
    }

    private static void ThuXuatBaoCao(string dinhDang, string duongDan, Action<string> hamXuat)
    {
        try
        {
            hamXuat(duongDan);
            TestContext.Progress.WriteLine($"Đã tạo báo cáo {dinhDang}: {duongDan}");
        }
        catch (Exception loi)
        {
            TestContext.Progress.WriteLine($"Xuất báo cáo {dinhDang} thất bại: {loi.Message}");
        }
    }

    // Tạo dashboard HTML kèm bộ lọc, thanh tỷ lệ và ảnh thu nhỏ có thể phóng lớn.
    private static void WriteHtml(IReadOnlyCollection<TestExecutionRecord> danhSachKetQua, string tenNhomBaoCao, string duongDanBaoCao)
    {
        var soCaDat = danhSachKetQua.Count(ketQua => ketQua.TrangThai.Equals("Passed", StringComparison.OrdinalIgnoreCase));
        var soCaLoi = danhSachKetQua.Count(ketQua => ketQua.TrangThai.Equals("Failed", StringComparison.OrdinalIgnoreCase));
        var soCaBoQua = danhSachKetQua.Count - soCaDat - soCaLoi;
        var tiLeDat = danhSachKetQua.Count == 0 ? 0 : soCaDat * 100d / danhSachKetQua.Count;
        var cacDongBang = new StringBuilder();
        foreach (var ketQua in danhSachKetQua)
        {
            var trangThai = ketQua.TrangThai.ToUpperInvariant();
            var duongDanAnh = LayDuongDanAnhHopLe(ketQua.DuongDanAnhTuongDoi);
            var anh = duongDanAnh is null
                ? "<span>Không có ảnh</span>"
                : $"<a href=\"{E(duongDanAnh)}\" class=\"zoom\"><img class=\"thumb\" src=\"{E(duongDanAnh)}\" alt=\"Ảnh {E(ketQua.TenCa)}\"></a>";
            cacDongBang.Append($"<tr data-status=\"{E(trangThai)}\"><td><b>{E(ketQua.TenCa)}</b><small>{E(ketQua.TinhNang)}</small></td><td>{E(ketQua.CacBuoc)}</td><td>{E(ketQua.KetQuaMongDoi)}</td><td>{E(ketQua.KetQuaThucTe)}</td><td><span class=\"badge {E(trangThai.ToLowerInvariant())}\">{E(trangThai)}</span></td><td>{ketQua.ThoiLuongGiay:F2}s</td><td>{E(ketQua.ThongBaoLoi)}</td><td>{anh}</td></tr>");
        }
        var dongTrong = danhSachKetQua.Count == 0 ? "<tr><td colspan=\"8\" class=\"empty\">Chưa có kết quả test trong lượt chạy này.</td></tr>" : cacDongBang.ToString();
        var html = "<!doctype html><html lang=\"vi\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>Summary Report - CLB Vu Ho</title>" +
            "<style>@page{size:A3 landscape;margin:10mm}:root{color-scheme:light;--bg:#f3f6fa;--card:#fff;--ink:#152238;--muted:#637187;--line:#e2e8f0;--green:#12a46f;--red:#dc3545}*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--ink);font:14px/1.5 Segoe UI,Arial,sans-serif}.wrap{max-width:1500px;margin:auto;padding:34px}.top{display:flex;justify-content:space-between;align-items:end;margin-bottom:22px}.eyebrow{color:#155eef;font-weight:700;letter-spacing:.12em;text-transform:uppercase;font-size:11px}h1{margin:5px 0;font-size:30px}.muted,small{color:var(--muted)}.stats{display:grid;grid-template-columns:repeat(4,1fr);gap:15px;margin-bottom:16px}.card{background:var(--card);border:1px solid var(--line);border-radius:15px;padding:18px;box-shadow:0 10px 30px #172b4d0d}.num{font-size:29px;font-weight:750}.progress{height:12px;border-radius:99px;background:#e8edf4;overflow:hidden;display:flex;margin-top:10px}.bar{height:100%}.passbar{background:var(--green);width:" + tiLeDat.ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%}.failbar{background:var(--red);width:" + (danhSachKetQua.Count == 0 ? 0 : soCaLoi * 100d / danhSachKetQua.Count).ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%}.skipbar{background:#a7b2c2;width:" + (danhSachKetQua.Count == 0 ? 0 : soCaBoQua * 100d / danhSachKetQua.Count).ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%}.filters{display:flex;gap:8px;margin:15px 0}.filters button{border:1px solid var(--line);background:#fff;border-radius:8px;padding:8px 14px;cursor:pointer}.filters .active{background:var(--ink);color:white}.tablecard{padding:0;overflow:auto}table{width:100%;min-width:1100px;border-collapse:collapse}th,td{text-align:left;vertical-align:middle;padding:12px;border-bottom:1px solid var(--line)}th{background:#f9fbfd;color:var(--muted);font-size:11px;text-transform:uppercase}small{display:block}.badge{border-radius:99px;padding:4px 9px;font-weight:750;font-size:10px}.passed{background:#d9f7ea;color:#08734d}.failed{background:#fee4e5;color:#b42332}.skipped,.inconclusive{background:#fff0cc;color:#775513}.thumb{width:88px;height:58px;object-fit:cover;border:1px solid var(--line);border-radius:7px}.empty{text-align:center;padding:25px}.modal{display:none;position:fixed;inset:0;background:#081426dd;align-items:center;justify-content:center;padding:25px;z-index:5}.modal.open{display:flex}.modal img{max-width:94vw;max-height:90vh;border-radius:10px}.modal button{position:absolute;right:20px;top:18px;font-size:25px}@media(max-width:750px){.wrap{padding:17px}.stats{grid-template-columns:repeat(2,1fr)}.top{display:block}}@media print{*{-webkit-print-color-adjust:exact!important;print-color-adjust:exact!important}.wrap{max-width:none;padding:0}.tablecard{overflow:visible}table{width:100%;min-width:0;table-layout:fixed;font-size:8px}th,td{padding:5px;overflow-wrap:anywhere;word-break:break-word}th{font-size:8px}.thumb{width:42px;height:30px}.filters,.modal{display:none!important}.card{box-shadow:none;break-inside:avoid}tr{break-inside:avoid}body{background:#fff}}</style></head><body><main class=\"wrap\"><header class=\"top\"><div><div class=\"eyebrow\">CLB Vu Ho · Test automation · " + E(tenNhomBaoCao) + "</div><h1>Summary Report</h1><div class=\"muted\">Người kiểm thử: " + E(NguoiThucHien) + "</div></div><div class=\"muted\">Tạo lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "</div></header>" +
            "<section class=\"stats\"><article class=\"card\">Người kiểm thử<div class=\"num\" style=\"font-size:18px\">" + E(NguoiThucHien) + "</div></article><article class=\"card\">Tổng test<div class=\"num\">" + danhSachKetQua.Count + "</div></article><article class=\"card\">Passed<div class=\"num\" style=\"color:var(--green)\">" + soCaDat + "</div></article><article class=\"card\">Failed<div class=\"num\" style=\"color:var(--red)\">" + soCaLoi + "</div></article><article class=\"card\">Tỷ lệ Passed<div class=\"num\">" + tiLeDat.ToString("F1") + "%</div></article></section><section class=\"card\">Phân bố kết quả<div class=\"progress\"><i class=\"bar passbar\"></i><i class=\"bar failbar\"></i><i class=\"bar skipbar\"></i></div></section>" +
            "<nav class=\"filters\"><button class=\"active\" data-filter=\"ALL\">Tất cả (" + danhSachKetQua.Count + ")</button><button data-filter=\"PASSED\">Đạt (" + soCaDat + ")</button><button data-filter=\"FAILED\">Lỗi (" + soCaLoi + ")</button></nav><section class=\"card tablecard\"><table><thead><tr><th>Ca kiểm thử / Tính năng</th><th>Các bước</th><th>Kết quả mong đợi</th><th>Kết quả thực tế</th><th>Trạng thái</th><th>Thời lượng</th><th>Lỗi</th><th>Ảnh</th></tr></thead><tbody>" + dongTrong + "</tbody></table></section></main><div id=\"modal\" class=\"modal\"><button>×</button><img alt=\"Ảnh phóng to\"></div><script>const bs=[...document.querySelectorAll('.filters button')];bs.forEach(b=>b.onclick=()=>{bs.forEach(x=>x.classList.toggle('active',x===b));document.querySelectorAll('tbody tr[data-status]').forEach(r=>r.hidden=b.dataset.filter!=='ALL'&&r.dataset.status!==b.dataset.filter)});const m=document.getElementById('modal');document.querySelectorAll('.zoom').forEach(a=>a.onclick=e=>{e.preventDefault();m.querySelector('img').src=a.href;m.classList.add('open')});m.onclick=e=>{if(e.target===m||e.target.tagName==='BUTTON')m.classList.remove('open')};</script></body></html>";
        using (var tepHtml = new FileStream(duongDanBaoCao, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        using (var writer = new StreamWriter(tepHtml, new UTF8Encoding(true)))
            writer.Write(html);
    }

    // Tạo bảng tổng hợp và bảng từng ca, tô trạng thái và tạo liên kết tới ảnh.
    private static void WriteExcel(IReadOnlyCollection<TestExecutionRecord> danhSachKetQua, string tenNhomBaoCao, string duongDanBaoCao)
    {
        using var sachExcel = new XLWorkbook();
        var tongQuan = sachExcel.Worksheets.Add("Overview");
        tongQuan.Cell("A1").Value = "SUMMARY REPORT - CLB VŨ HỔ";
        tongQuan.Range("A1:B1").Merge();
        tongQuan.Cell("A1").Style.Font.Bold = true;
        tongQuan.Cell("A1").Style.Font.FontSize = 16;
        var cacDongTongHop = new (string Nhon, object GiaTri)[]
        {
            ("Thông tin người thực hiện", NguoiThucHien),
            ("Nhóm tính năng", tenNhomBaoCao),
            ("Môi trường", $"{Environment.OSVersion} · .NET {Environment.Version} · {Environment.MachineName}"),
            ("Website", Environment.GetEnvironmentVariable("BASE_URL") ?? "https://vuho123.onrender.com/"),
            ("Thời gian tạo", DateTime.Now),
            ("Tổng số test", danhSachKetQua.Count),
            ("Passed", danhSachKetQua.Count(ketQua => ketQua.TrangThai.Equals("Passed", StringComparison.OrdinalIgnoreCase))),
            ("Failed", danhSachKetQua.Count(ketQua => ketQua.TrangThai.Equals("Failed", StringComparison.OrdinalIgnoreCase))),
            ("Skipped", danhSachKetQua.Count(ketQua => !ketQua.TrangThai.Equals("Passed", StringComparison.OrdinalIgnoreCase) && !ketQua.TrangThai.Equals("Failed", StringComparison.OrdinalIgnoreCase))),
            ("Tỷ lệ Passed", danhSachKetQua.Count == 0 ? 0 : danhSachKetQua.Count(ketQua => ketQua.TrangThai.Equals("Passed", StringComparison.OrdinalIgnoreCase)) / (double)danhSachKetQua.Count)
        };
        for (var chiSoDong = 0; chiSoDong < cacDongTongHop.Length; chiSoDong++)
        {
            tongQuan.Cell(chiSoDong + 3, 1).Value = cacDongTongHop[chiSoDong].Nhon;
            tongQuan.Cell(chiSoDong + 3, 2).Value = XLCellValue.FromObject(cacDongTongHop[chiSoDong].GiaTri);
        }
        tongQuan.Cell(12, 2).Style.NumberFormat.Format = "0.0%";
        tongQuan.Column(1).Style.Font.Bold = true;
        tongQuan.Columns().AdjustToContents();

        var chiTiet = sachExcel.Worksheets.Add("ExecutionDetails");
        var tieuDeCot = new[] { "Ca kiểm thử", "Tính năng", "Các bước", "Kết quả mong đợi", "Kết quả thực tế", "Trạng thái", "Thời lượng (giây)", "Thông báo lỗi", "Ảnh chụp" };
        for (var chiSo = 0; chiSo < tieuDeCot.Length; chiSo++) chiTiet.Cell(1, chiSo + 1).Value = tieuDeCot[chiSo];
        var dong = 2;
        foreach (var ketQua in danhSachKetQua)
        {
            chiTiet.Cell(dong, 1).Value = ketQua.TenCa;
            chiTiet.Cell(dong, 2).Value = ketQua.TinhNang;
            chiTiet.Cell(dong, 3).Value = ketQua.CacBuoc;
            chiTiet.Cell(dong, 4).Value = ketQua.KetQuaMongDoi;
            chiTiet.Cell(dong, 5).Value = ketQua.KetQuaThucTe;
            chiTiet.Cell(dong, 6).Value = ketQua.TrangThai.ToUpperInvariant();
            chiTiet.Cell(dong, 7).Value = ketQua.ThoiLuongGiay;
            chiTiet.Cell(dong, 8).Value = ketQua.ThongBaoLoi;
            var duongDanAnh = LayDuongDanAnhHopLe(ketQua.DuongDanAnhTuongDoi);
            if (duongDanAnh is not null)
            {
                var oLienKetAnh = chiTiet.Cell(dong, 9);
                oLienKetAnh.Value = "Mở ảnh";
                // Relative URI + IsExternal tạo liên kết file hợp lệ, tính từ workbook để cả thư mục có thể di chuyển.
                oLienKetAnh.SetHyperlink(new XLHyperlink(new Uri(duongDanAnh, UriKind.Relative)) { IsExternal = true });
                oLienKetAnh.Style.Font.Underline = XLFontUnderlineValues.Single;
                oLienKetAnh.Style.Font.FontColor = XLColor.Blue;
            }
            chiTiet.Row(dong).Style.Fill.BackgroundColor = ketQua.TrangThai.Equals("Passed", StringComparison.OrdinalIgnoreCase) ? XLColor.FromHtml("#E2F6EC") : ketQua.TrangThai.Equals("Failed", StringComparison.OrdinalIgnoreCase) ? XLColor.FromHtml("#FDE8E8") : XLColor.FromHtml("#FFF5D9");
            chiTiet.Row(dong).Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            dong++;
        }
        chiTiet.Row(1).Style.Font.Bold = true;
        chiTiet.Row(1).Style.Fill.BackgroundColor = XLColor.FromHtml("#DCE8F8");
        chiTiet.SheetView.FreezeRows(1);
        chiTiet.RangeUsed()?.SetAutoFilter();
        chiTiet.Columns().AdjustToContents(1, 60);
        chiTiet.Column(1).Width = 38;
        chiTiet.Column(2).Width = 24;
        chiTiet.Column(3).Width = 42;
        chiTiet.Column(4).Width = 42;
        chiTiet.Column(5).Width = 48;
        chiTiet.Column(6).Width = 14;
        chiTiet.Column(7).Width = 16;
        chiTiet.Column(8).Width = 48;
        chiTiet.Column(9).Width = 20;
        chiTiet.Columns(3, 5).Style.Alignment.WrapText = true;
        chiTiet.Column(8).Style.Alignment.WrapText = true;
        chiTiet.Rows().AdjustToContents();
        using var noiDungExcel = new MemoryStream();
        sachExcel.SaveAs(noiDungExcel);
        noiDungExcel.Position = 0;
        using var tepExcel = new FileStream(duongDanBaoCao, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        noiDungExcel.CopyTo(tepExcel);
    }

    private static string E(string? noiDung) => WebUtility.HtmlEncode(noiDung ?? "");
    // Chỉ đưa ảnh tồn tại trong thư mục báo cáo vào HTML/Excel, tránh tạo liên kết hỏng.
    private static string? LayDuongDanAnhHopLe(string? duongDanTuongDoi)
    {
        if (string.IsNullOrWhiteSpace(duongDanTuongDoi) || Path.IsPathRooted(duongDanTuongDoi)) return null;
        var duongDanChuan = duongDanTuongDoi.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        var duongDanTuyetDoi = Path.GetFullPath(Path.Combine(ThuMucBaoCao, duongDanChuan));
        var gocBaoCao = Path.GetFullPath(ThuMucBaoCao) + Path.DirectorySeparatorChar;
        if (!duongDanTuyetDoi.StartsWith(gocBaoCao, StringComparison.OrdinalIgnoreCase) || !File.Exists(duongDanTuyetDoi)) return null;
        return Path.GetRelativePath(ThuMucBaoCao, duongDanTuyetDoi).Replace('\\', '/');
    }
    private static string FindProjectDirectory()
    {
        var thuMucHienTai = new DirectoryInfo(AppContext.BaseDirectory);
        while (thuMucHienTai != null)
        {
            if (File.Exists(Path.Combine(thuMucHienTai.FullName, "VuHo.Framework.csproj"))) return thuMucHienTai.FullName;
            thuMucHienTai = thuMucHienTai.Parent;
        }
        return AppContext.BaseDirectory;
    }
}
