using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Pages;

/// <summary>Page Object cho đăng nhập, thông báo validation và tùy chọn ghi nhớ phiên.</summary>
public sealed class LoginPage : BasePage
{
    public LoginPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }
    public void Open() => Driver.Navigate().GoToUrl(BuildUrl("/account/login"));
    public void Login(string email, string password)
    {
        SetValue(By.Id("Email"), email);
        SetValue(By.Id("Password"), password);
        // Lưu trạng thái trước khi gửi vì DOM có thể bị thay ngay khi trang điều hướng.
        var emailHopLeTrongTrinhDuyet = IsInputHopLe("Email");
        Click(By.CssSelector("form button[type='submit'], form input[type='submit']"));

        // Email sai cú pháp bị browser chặn trước khi gửi nên không có navigation hoặc server error để chờ.
        if (!emailHopLeTrongTrinhDuyet) return;

        // Chờ tới khi server điều hướng sau đăng nhập hoặc render validation/lỗi đăng nhập.
        new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds)).Until(trinhDuyet =>
        {
            var duongDan = new Uri(trinhDuyet.Url).AbsolutePath;
            if (!duongDan.Equals("/account/login", StringComparison.OrdinalIgnoreCase)) return true;
            var noiDungLoi = (string)((IJavaScriptExecutor)trinhDuyet).ExecuteScript(
                "return [...document.querySelectorAll('.text-danger,.validation-summary-errors,.field-validation-error,.alert-danger,.alert-error')].map(e=>e.innerText.trim()).filter(Boolean).join(' ');")!;
            return !string.IsNullOrWhiteSpace(noiDungLoi);
        });
    }
    public string CurrentPath => new Uri(Driver.Url).AbsolutePath;
    public bool IsLoginFormVisible() => Driver.FindElements(By.Id("Email")).Any(e => e.Displayed);
    public string GetFeedbackText()
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
        return wait.Until(d =>
        {
            // Đọc trực tiếp DOM mỗi lần poll để tránh stale element khi form được render lại.
            var text = (string)((IJavaScriptExecutor)d).ExecuteScript("return [...document.querySelectorAll('.text-danger,.validation-summary-errors,.field-validation-error,.alert-danger,.alert-error')].map(e=>e.innerText.trim()).filter(Boolean).join(' ');")!;
            return text.Length > 0 ? text : null;
        }) ?? "";
    }
    public bool IsInputHopLe(string id) => (bool)((IJavaScriptExecutor)Driver).ExecuteScript("return document.getElementById(arguments[0]).checkValidity();", id)!;
    public void SetRememberMe(bool checkedState)
    {
        var box = WaitVisible(By.Id("RememberMe"));
        if (box.Selected != checkedState) box.Click();
    }
    public bool IsRememberMeChecked() => WaitVisible(By.Id("RememberMe")).Selected;
using SauceDemo.Framework.Config;

namespace SauceDemo.Framework.Pages;

public class LoginPage : BasePage
{
    // Locator ổn định (data-test), để private - đổi giao diện chỉ sửa tại đây (Y4)
    private readonly By _usernameInput = By.CssSelector("[data-test='username']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _loginButton   = By.CssSelector("[data-test='login-button']");
    private readonly By _errorMessage  = By.CssSelector("[data-test='error']");
    private readonly By _errorClose    = By.CssSelector("[data-test='error-button']");

    public LoginPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }

    public void Open() => Driver.Navigate().GoToUrl(Settings.BaseUrl);

    public void Login(string username, string password)
    {
        EnterText(_usernameInput, username);
        EnterText(_passwordInput, password);
        Click(_loginButton);
    }

    /// <summary>Chờ thông báo lỗi xuất hiện (có độ trễ) rồi trả về nội dung.</summary>
    public string GetErrorMessage() => WaitTextNotEmpty(_errorMessage);

    public void DismissError() => Click(_errorClose);

    public bool IsErrorGone() => WaitInvisible(_errorMessage);
}
