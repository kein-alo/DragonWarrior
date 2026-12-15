using System.Text.Json;
using ClbVo.Framework.Base;
using ClbVo.Framework.Config;
using ClbVo.Framework.Helpers;

namespace ClbVo.Framework.Tests;

/// <summary>Các ca đăng nhập đúng/sai và kiểm tra trường ghi nhớ đăng nhập.</summary>
[TestFixture]
[NonParallelizable]
public class DangNhapTests : BaseTest
{
    public sealed class LoginCase
    {
        public string CaseName { get; set; } = "";
        public string Category { get; set; } = "";
        public string Account { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string ExpectedPath { get; set; } = "";
        public string ExpectedError { get; set; } = "";
    }

    public static IEnumerable<TestCaseData> Cases()
    {
        var duongDanDuLieu = Path.Combine(AppContext.BaseDirectory, "TestData", "auth_test_cases.json");
        var cacCaDangNhap = JsonSerializer.Deserialize<List<LoginCase>>(File.ReadAllText(duongDanDuLieu)) ?? [];
        foreach (var caDangNhap in cacCaDangNhap)
        {
            var emailDangNhap = Resolve(caDangNhap.Email);
            var matKhauDangNhap = Resolve(caDangNhap.Password);
            yield return new TestCaseData(caDangNhap, emailDangNhap, matKhauDangNhap).SetName(caDangNhap.CaseName).SetCategory(caDangNhap.Category);
        }
    }

    [TestCaseSource(nameof(Cases))]
    [TestMetadata(Feature = "Đăng nhập", Steps = "Mở form; nhập dữ liệu theo ca; kiểm tra HTML validation hoặc phản hồi máy chủ và quyền truy cập sau xác thực", Expected = "Tài khoản đúng vào đúng khu vực (hoặc bước xác nhận chính sách); dữ liệu thiếu/sai không được xác thực")]
    public void KiemTraDangNhap(LoginCase caDangNhap, string emailDangNhap, string matKhauDangNhap)
    {
        Login.Open();
        Login.Login(emailDangNhap, matKhauDangNhap);
        if (caDangNhap.CaseName == "DN05_ThieuMatKhau")
        {
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"));
            Assert.That(Login.GetFeedbackText(), Does.Contain(caDangNhap.ExpectedError), "Website phải báo thiếu mật khẩu sau khi gửi form.");
            return;
        }
        if (caDangNhap.CaseName == "DN06_ThieuEmail")
        {
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"));
            Assert.That(Login.GetFeedbackText(), Does.Contain(caDangNhap.ExpectedError), "Website phải báo thiếu email sau khi gửi form.");
            return;
        }
        if (caDangNhap.CaseName == "DN07_EmailKhongHopLe")
        {
            Assert.That(Login.IsInputHopLe("Email"), Is.False);
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"), "Email sai định dạng phải bị chặn tại form.");
            return;
        }
        if (string.IsNullOrEmpty(caDangNhap.ExpectedPath))
        {
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"), "Đăng nhập sai phải ở lại trang đăng nhập.");
            Assert.That(Login.GetFeedbackText(), Does.Contain(caDangNhap.ExpectedError));
        }
        else
        {
            var duongDanChoPhep = caDangNhap.Account == "Member"
                ? new[] { "/portal", "/dong-y-chinh-sach" }
                : new[] { caDangNhap.ExpectedPath };
            Assert.That(duongDanChoPhep.Any(duongDan => Login.CurrentPath.StartsWith(duongDan, StringComparison.OrdinalIgnoreCase)), Is.True,
                $"Đăng nhập hợp lệ phải vào đúng khu vực hoặc bước chính sách bắt buộc. URL={Driver.Url}");
            Assert.That(Login.IsLoginFormVisible(), Is.False);
        }
    }

    [Test]
    [Category("TuyChon")]
    [TestMetadata(Feature = "Đăng nhập", Steps = "Mở form; bật rồi tắt Ghi nhớ đăng nhập", Expected = "Checkbox phản ánh đúng trạng thái được chọn")]
    public void GhiNhoDangNhap_HienThiTrangThaiHopLe()
    {
        Login.Open();
        Login.SetRememberMe(true);
        Assert.That(Login.IsRememberMeChecked(), Is.True);
        Login.SetRememberMe(false);
        Assert.That(Login.IsRememberMeChecked(), Is.False);
    }

    private static string Resolve(string giaTri)
    {
        if (giaTri.Length > 3 && giaTri.StartsWith("${") && giaTri.EndsWith("}"))
            return ConfigReader.LayBienMoiTruong(giaTri[2..^1]) ?? "";
        return giaTri;
    }
}
