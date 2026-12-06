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
    [TestMetadata(Feature = "Đăng nhập", Steps = "Mở form đăng nhập; nhập email và mật khẩu theo bộ dữ liệu; gửi form", Expected = "Tài khoản hợp lệ vào đúng khu vực; dữ liệu sai/thiếu hiển thị validation phù hợp")]
    public void KiemTraDangNhap(LoginCase caDangNhap, string emailDangNhap, string matKhauDangNhap)
    {
        Login.Open();
        Login.Login(emailDangNhap, matKhauDangNhap);
        if (caDangNhap.CaseName == "DN07_EmailKhongHopLe")
        {
            Assert.That(Login.IsInputHopLe("Email"), Is.False);
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"), "Email sai định dạng phải bị chặn tại form.");
            return;
        }
        if (caDangNhap.CaseName == "DN05_ThieuMatKhau" || caDangNhap.CaseName == "DN06_ThieuEmail")
        {
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"));
            Assert.That(Login.GetFeedbackText(), Does.Contain(caDangNhap.ExpectedError));
            return;
        }
        if (string.IsNullOrEmpty(caDangNhap.ExpectedPath))
        {
            Assert.That(Login.CurrentPath, Does.Contain("/account/login"), "Đăng nhập sai phải ở lại trang đăng nhập.");
            Assert.That(Login.GetFeedbackText(), Does.Contain(caDangNhap.ExpectedError));
        }
        else
        {
            Assert.That(Login.CurrentPath, Does.Contain(caDangNhap.ExpectedPath));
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
