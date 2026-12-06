using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ClbVo.Framework.Config;

namespace ClbVo.Framework.Pages;

/// <summary>Các thao tác Selenium dùng chung, có chờ phần tử theo timeout thay vì chờ ngầm.</summary>
public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected AppSettings Settings { get; }
    protected BasePage(IWebDriver driver, AppSettings settings) { Driver = driver; Settings = settings; }
    protected string BuildUrl(string path) => new Uri(new Uri(Settings.BaseUrl), path.TrimStart('/')).ToString();
    protected IWebElement WaitVisible(By locator) => new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds)).Until(d => { var e = d.FindElement(locator); return e.Displayed ? e : null; })!;
    protected void SetValue(By locator, string value) { var e = WaitVisible(locator); e.Clear(); e.SendKeys(value); }
    protected void EnterText(By locator, string value) => WaitVisible(locator).SendKeys(value);
    protected void Click(By locator)
    {
        var element = WaitVisible(locator);
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block:'center',inline:'nearest'});", element);
        new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds)).Until(_ => element.Displayed && element.Enabled);
        element.Click();
    }
    protected string GetText(By locator) => WaitVisible(locator).Text;
}
