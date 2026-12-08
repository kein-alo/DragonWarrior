using System.Text.RegularExpressions;
using OpenQA.Selenium;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Pages;

/// <summary>Page Object cho form đăng ký tập thử, gồm cả giải CAPTCHA phép tính.</summary>
public class RegistrationPage : BasePage
{
    private readonly By _name = By.Id("FullName");
    private readonly By _phone = By.Id("Phone");
    private readonly By _email = By.Id("Email");
    private readonly By _captchaExpression = By.CssSelector(".captcha-expr");
    private readonly By _captchaAnswer = By.Id("captchaAnswer");
    private readonly By _submit = By.CssSelector("form button[type='submit']");

    public RegistrationPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }
    private DateTime _pageOpenedAt;

    public void Open()
    {
        Driver.Navigate().GoToUrl(BuildUrl("/dang-ky"));
        _pageOpenedAt = DateTime.UtcNow;
    }
    public void SetName(string hoTen) => SetValue(_name, hoTen);
    public void SetPhone(string soDienThoai) => SetValue(_phone, soDienThoai);
    public void SetEmail(string emailLienHe) => SetValue(_email, emailLienHe);
    // Phiên bản hiện tại nhận ngày sinh thay cho ô nhập tuổi.
    public void SetDateOfBirth(DateTime ngaySinh)
    {
        var truongNgaySinh = WaitVisible(By.Id("DateOfBirth"));
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value=arguments[1]; arguments[0].dispatchEvent(new Event('input',{bubbles:true})); arguments[0].dispatchEvent(new Event('change',{bubbles:true}));", truongNgaySinh, ngaySinh.ToString("yyyy-MM-dd"));
    }
    public void Submit()
    {
        // Gửi form theo cơ chế HTML chuẩn sau khi cuộn tới form; không phụ thuộc thanh nổi che nút.
        var nutGui = WaitVisible(_submit);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center'}); arguments[0].form.requestSubmit(arguments[0]);", nutGui);
    }
    public string GetCaptchaExpression() => GetText(_captchaExpression);
    public void WaitForSubmissionWindow() => new OpenQA.Selenium.Support.UI.WebDriverWait(Driver, TimeSpan.FromSeconds(5))
        .Until(_ => (DateTime.UtcNow - _pageOpenedAt).TotalSeconds >= 1.1);
    public void AnswerCaptchaAndSubmit()
    {
        FillRequiredFormFields();
        var bieuThuc = GetCaptchaExpression();
        var ketQuaSoKhop = Regex.Match(bieuThuc, @"(-?\d+)\s*([+−-])\s*(-?\d+)");
        if (!ketQuaSoKhop.Success) throw new InvalidOperationException($"Không đọc được CAPTCHA: {bieuThuc}");
        var soThuNhat = int.Parse(ketQuaSoKhop.Groups[1].Value);
        var soThuHai = int.Parse(ketQuaSoKhop.Groups[3].Value);
        var dapAnCaptcha = ketQuaSoKhop.Groups[2].Value switch { "+" => soThuNhat + soThuHai, _ => soThuNhat - soThuHai };
        EnterText(_captchaAnswer, dapAnCaptcha.ToString());
        WaitForSubmissionWindow();
        Submit();
    }
    // Cố ý gửi một đáp án toán học hợp lệ nhưng sai để kiểm tra phản hồi CAPTCHA phía máy chủ.
    public void SubmitWithWrongCaptcha()
    {
        FillRequiredFormFields();
        var bieuThuc = GetCaptchaExpression();
        var khop = Regex.Match(bieuThuc, @"(-?\d+)\s*([+−-])\s*(-?\d+)");
        if (!khop.Success) throw new InvalidOperationException($"Không đọc được CAPTCHA: {bieuThuc}");
        var a = int.Parse(khop.Groups[1].Value); var b = int.Parse(khop.Groups[3].Value);
        var dapAnDung = khop.Groups[2].Value == "+" ? a + b : a - b;
        SetValue(_captchaAnswer, (dapAnDung + 1).ToString());
        WaitForSubmissionWindow();
        Submit();
    }
    private void FillRequiredFormFields()
    {
        // Website hiện yêu cầu ngày sinh, giới tính và xác nhận hai điều khoản.
        foreach (var ngay in Driver.FindElements(By.CssSelector("form input[type='date']")))
            if (ngay.Displayed && string.IsNullOrWhiteSpace(ngay.GetAttribute("value")))
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value='2000-01-01'; arguments[0].dispatchEvent(new Event('input',{bubbles:true})); arguments[0].dispatchEvent(new Event('change',{bubbles:true}));", ngay);

        // Khi ngày sinh cho thấy người đăng ký chưa đủ 18 tuổi, website bật thêm các trường người giám hộ.
        DienNeuHienThi("GuardianName", "Người giám hộ kiểm thử");
        DienNeuHienThi("GuardianPhone", "0912345678");

        foreach (var select in Driver.FindElements(By.CssSelector("form select")))
        {
            if (!select.Displayed || !string.IsNullOrWhiteSpace(select.GetAttribute("value"))) continue;
            var luaChonHopLe = select.FindElements(By.TagName("option"))
                .FirstOrDefault(option => !string.IsNullOrWhiteSpace(option.GetAttribute("value")));
            if (luaChonHopLe is not null)
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].value=arguments[1]; arguments[0].dispatchEvent(new Event('input',{bubbles:true})); arguments[0].dispatchEvent(new Event('change',{bubbles:true}));", select, luaChonHopLe.GetAttribute("value"));
        }
        foreach (var checkbox in Driver.FindElements(By.CssSelector("form input[type='checkbox'][required]")))
            if (checkbox.Displayed && !checkbox.Selected)
                ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", checkbox);
    }
    private void DienNeuHienThi(string id, string giaTri)
    {
        var truong = Driver.FindElements(By.Id(id)).FirstOrDefault(e => e.Displayed);
        if (truong is not null && string.IsNullOrWhiteSpace(truong.GetAttribute("value")))
        {
            truong.Clear();
            truong.SendKeys(giaTri);
        }
    }
    public string GetFeedbackText() => Driver.FindElements(By.CssSelector(".text-danger, .validation-summary-errors, .alert-error"))
        .Where(e => e.Displayed).Select(e => e.Text.Trim()).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t)) ?? "";
    public string CurrentPath => new Uri(Driver.Url).AbsolutePath;
    public string BodyText => Driver.FindElement(By.TagName("body")).Text;
    public bool IsInputHopLe(string tenTruong)
    {
        var phanTu = Driver.FindElement(By.Id(tenTruong));
        return (bool)((IJavaScriptExecutor)Driver).ExecuteScript("return arguments[0].checkValidity();", phanTu)!;
    }
}
