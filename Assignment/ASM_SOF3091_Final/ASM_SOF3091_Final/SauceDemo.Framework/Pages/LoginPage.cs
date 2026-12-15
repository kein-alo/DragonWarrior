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
        // Form dùng thuộc tính required/email của HTML; trường thiếu hoặc sai cú pháp sẽ bị trình duyệt chặn.
        var bieuMauHopLe = (bool)((IJavaScriptExecutor)Driver).ExecuteScript("return document.querySelector('form').checkValidity();")!;
        if (!bieuMauHopLe) return;
        Click(By.CssSelector("form button[type='submit'], form input[type='submit']"));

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
    public string GetValidationMessage(string id) => (string)((IJavaScriptExecutor)Driver).ExecuteScript("return document.getElementById(arguments[0]).validationMessage;", id)!;
    public void SetRememberMe(bool checkedState)
    {
        var box = WaitVisible(By.Id("RememberMe"));
        if (box.Selected != checkedState) box.Click();
    }
    public bool IsRememberMeChecked() => WaitVisible(By.Id("RememberMe")).Selected;
}
