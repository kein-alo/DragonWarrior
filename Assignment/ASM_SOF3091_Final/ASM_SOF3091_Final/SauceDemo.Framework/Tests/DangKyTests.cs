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
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Mở form; nhập họ tên, điện thoại, email, ngày sinh và giới tính; đồng ý chính sách, điều khoản và giải CAPTCHA; gửi", Expected = "Đăng ký thành công và chuyển tới trang cảm ơn")]
    public void DangKyTapThu_ThongTinHopLe_ChuyenDenTrangCamOn()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName($"Kiểm thử tự động {DateTime.Now:MMddHHmmss}");
        _trangDangKy.SetPhone($"09{DateTime.Now:HHmmssfff}"[..10]);
        // Email là tùy chọn; bỏ trống để test không phụ thuộc dịch vụ gửi thư ngoài website.
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky/cam-on"), $"Đăng ký hợp lệ không hoàn tất. URL={Driver.Url}; nội dung trang: {_trangDangKy.BodyText}");
        Assert.That(_trangDangKy.BodyText, Does.Contain("đăng ký" ).IgnoreCase);
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Bỏ trống họ tên; nhập điện thoại, ngày sinh, giới tính, đồng ý chính sách/điều khoản và CAPTCHA; gửi", Expected = "Hiển thị lỗi bắt buộc nhập họ tên")]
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
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Nhập họ tên, điện thoại sai; hoàn thành ngày sinh, giới tính, đồng ý chính sách/điều khoản và CAPTCHA; gửi", Expected = "Hiển thị lỗi định dạng số điện thoại Việt Nam")]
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
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Nhập ngày sinh cho người dưới 5 tuổi; hoàn thành các trường và đồng ý bắt buộc; gửi form", Expected = "Server từ chối đăng ký và báo người đăng ký phải từ 5 tuổi trở lên")]
    public void DangKyTapThu_NguoiDuoiNamTuoi_BiTuChoi()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName("Ca kiểm thử ngoài tuổi");
        _trangDangKy.SetPhone("0912345678");
        _trangDangKy.SetDateOfBirth(DateTime.Today.AddYears(-4));
        _trangDangKy.AnswerCaptchaAndSubmit();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.GetFeedbackText(), Does.Contain("từ 5 tuổi trở lên"), $"Validation ngày sinh không đúng. URL={Driver.Url}; nội dung trang: {_trangDangKy.BodyText}");
    }

    [Test]
    [Category("DangKy")]
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Nhập email sai định dạng; hoàn thành các trường bắt buộc, đồng ý chính sách/điều khoản và CAPTCHA; gửi", Expected = "Trình duyệt chặn email không đúng cú pháp")]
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
    [TestMetadata(Feature = "Đăng ký tập thử", Steps = "Điền các trường bắt buộc, đồng ý chính sách/điều khoản và gửi đáp án CAPTCHA sai", Expected = "Server giữ form và báo kết quả phép tính không đúng")]
    public void DangKyTapThu_CaptchaSai_BaoLoiMayChu()
    {
        _trangDangKy.Open();
        _trangDangKy.SetName("Ca kiểm thử CAPTCHA");
        _trangDangKy.SetPhone("0912345678");
        // Gửi đáp án hợp lệ về kiểu dữ liệu nhưng sai phép tính để xác nhận kiểm tra CAPTCHA trên server.
        _trangDangKy.SubmitWithWrongCaptcha();
        Assert.That(_trangDangKy.CurrentPath, Does.Contain("/dang-ky"));
        Assert.That(_trangDangKy.GetFeedbackText(), Does.Contain("CAPTCHA").IgnoreCase.Or.Contain("phép tính").IgnoreCase);
    }
}
