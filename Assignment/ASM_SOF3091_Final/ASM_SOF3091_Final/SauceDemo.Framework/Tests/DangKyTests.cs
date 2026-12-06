using ClbVo.Framework.Base;
using ClbVo.Framework.Pages;
using ClbVo.Framework.Helpers;

namespace ClbVo.Framework.Tests;

/// <summary>Kiểm tra đăng ký tập thử, dữ liệu biên và các bước chống bot trên form.</summary>
[TestFixture]
[NonParallelizable]
public class DangKyTests : BaseTest
{
    private RegistrationPage _trangDangKy = null!;

    [SetUp]
    public void SetUpRegistrationPage() => _trangDangKy = new RegistrationPage(Driver, Settings);

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Mở form; nhập họ tên, điện thoại, email, tuổi; giải CAPTCHA; gửi", Expected = "Đăng ký thành công và chuyển tới trang cảm ơn")]
    public void DangKyTapThu_ThongTinHopLe_ChuyenDenTrangCamOn()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName($"Kiểm thử tự động {DateTime.Now:MMddHHmmss}");
        _trangDangKy.SetPhone($"09{DateTime.Now:HHmmssfff}"[..10]);
        _trangDangKy.SetEmail($"kiemthu{DateTime.Now:MMddHHmmss}@example.invalid");
        _trangDangKy.SetAge("25");
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky/cam-on"));
        Assert.That(_trangDangKy.BodyText, Does.Contain("đăng ký" ).IgnoreCase);
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Mở form; bỏ trống họ tên; nhập điện thoại và CAPTCHA; gửi", Expected = "Hiển thị lỗi bắt buộc nhập họ tên")]
    public void DangKyTapThu_ThieuHoTen_BaoLoiBatBuoc()
    {
        _trangDangKy.Open();
        _trangDangKy.SetPhone("0912345678");
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.GetFeedbackText(), Does.Contain("họ tên").IgnoreCase);
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Nhập họ tên, số điện thoại không hợp lệ và CAPTCHA; gửi", Expected = "Hiển thị lỗi định dạng số điện thoại Việt Nam")]
    public void DangKyTapThu_SoDienThoaiSaiDinhDang_BaoLoi()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName("Ca kiểm thử số điện thoại sai");
        _trangDangKy.SetPhone("12345");
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.GetFeedbackText(), Does.Contain("Số điện thoại không đúng định dạng Việt Nam"));
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Nhập họ tên, điện thoại hợp lệ, tuổi dưới 5 và CAPTCHA; gửi", Expected = "Hiển thị lỗi độ tuổi phải từ 5 đến 80")]
    public void DangKyTapThu_TuoiNgoaiPhamVi_BaoLoi()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName("Ca kiểm thử ngoài tuổi");
        _trangDangKy.SetPhone("0912345678");
        _trangDangKy.SetAge("4");
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.IsInputHopLe("Age"), Is.False, "Trường tuổi ngoài min=5 phải bị HTML constraint validation chặn.");
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"), "Dữ liệu ngoài giới hạn không được gửi lên server.");
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Nhập email sai định dạng cùng các trường hợp lệ và CAPTCHA; gửi", Expected = "Hiển thị lỗi email không hợp lệ")]
    public void DangKyTapThu_EmailSaiDinhDang_BaoLoi()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName("Ca kiểm thử email sai");
        _trangDangKy.SetPhone("0912345678");
        _trangDangKy.SetEmail("email-sai");
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.IsInputHopLe("Email"), Is.False, "Trình duyệt phải chặn email không đúng cú pháp.");
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Mở form; điền dữ liệu và không nhập đáp án CAPTCHA; gửi", Expected = "Không gửi biểu mẫu khi CAPTCHA bắt buộc còn trống")]
    public void DangKyTapThu_CaptchaSai_BaoLoiMayChu()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName("Ca kiểm thử CAPTCHA");
        _trangDangKy.SetPhone("0912345678");
        _trangDangKy.SetAge("25");
        // Gửi đáp án hợp lệ về kiểu dữ liệu nhưng sai phép tính để xác nhận kiểm tra CAPTCHA trên server.
        _trangDangKy.SubmitWithWrongCaptcha();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.GetFeedbackText(), Does.Contain("CAPTCHA").IgnoreCase.Or.Contain("phép tính").IgnoreCase);
    }
}
