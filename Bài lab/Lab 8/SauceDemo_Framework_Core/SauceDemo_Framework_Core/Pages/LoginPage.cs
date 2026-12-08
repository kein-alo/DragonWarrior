using OpenQA.Selenium;
using SauceDemo_Framework_Core.Core;

namespace SauceDemo_Framework_Core.Pages;

public class LoginPage : BasePage
{
    private readonly By _username = By.Id("user-name");
    private readonly By _password = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver) : base(driver) { }

    public LoginPage MoTrang()
    {
        Driver.Navigate().GoToUrl(Config.TestConfig.Url);
        return this;
    }

    public void DangNhap(string username, string password)
    {
        Nhap(_username, username);
        Nhap(_password, password);
        Bam(_loginButton);
    }

    public string LayThongBaoLoi() => Tim(_errorMessage).Text;
}
