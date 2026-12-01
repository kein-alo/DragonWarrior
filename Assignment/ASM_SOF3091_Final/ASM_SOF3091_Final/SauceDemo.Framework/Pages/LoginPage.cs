using OpenQA.Selenium;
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
