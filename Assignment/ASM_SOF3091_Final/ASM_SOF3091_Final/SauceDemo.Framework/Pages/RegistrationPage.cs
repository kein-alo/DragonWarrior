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
    private readonly By _age = By.Id("Age");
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
    public void SetAge(string doTuoi) => SetValue(_age, doTuoi);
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
        var bieuThuc = GetCaptchaExpression();
        var khop = Regex.Match(bieuThuc, @"(-?\d+)\s*([+−-])\s*(-?\d+)");
        if (!khop.Success) throw new InvalidOperationException($"Không đọc được CAPTCHA: {bieuThuc}");
        var a = int.Parse(khop.Groups[1].Value); var b = int.Parse(khop.Groups[3].Value);
        var dapAnDung = khop.Groups[2].Value == "+" ? a + b : a - b;
        SetValue(_captchaAnswer, (dapAnDung + 1).ToString());
        WaitForSubmissionWindow();
        Submit();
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
