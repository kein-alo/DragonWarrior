using OpenQA.Selenium;
using SauceDemo.Framework.Config;

namespace SauceDemo.Framework.Pages;

/// <summary>Bước 1 của thanh toán (Checkout: Your Information).</summary>
public class CheckoutPage : BasePage
{
    private readonly By _title = By.CssSelector("[data-test='title']");

    public CheckoutPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }

    public bool WaitUntilStepOne() => WaitUrlContains("checkout-step-one.html");

    public string GetTitle() => GetText(_title);
}
