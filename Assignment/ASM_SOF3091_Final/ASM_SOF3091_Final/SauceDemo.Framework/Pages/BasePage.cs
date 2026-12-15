using ClbVo.Framework.Config;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ClbVo.Framework.Pages;

/// <summary>Các thao tác Selenium dùng chung, chờ tường minh và thử lại khi DOM cập nhật.</summary>
public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected AppSettings Settings { get; }
    protected TimeSpan DefaultTimeout => TimeSpan.FromSeconds(Settings.TimeoutSeconds);

    protected BasePage(IWebDriver driver, AppSettings settings)
    {
        Driver = driver;
        Settings = settings;
    }

    protected string BuildUrl(string path) => new Uri(new Uri(Settings.BaseUrl), path.TrimStart('/')).ToString();

    private WebDriverWait TaoCho(string thongBao, TimeSpan? timeout = null)
    {
        var cho = new WebDriverWait(Driver, timeout ?? DefaultTimeout)
        {
            PollingInterval = TimeSpan.FromMilliseconds(250),
            Message = thongBao
        };
        cho.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException), typeof(ElementClickInterceptedException));
        return cho;
    }

    protected IWebElement WaitVisible(By locator, TimeSpan? timeout = null) =>
        TaoCho($"Không thấy phần tử hiển thị: {locator}", timeout)
            .Until(driver => { var phanTu = driver.FindElement(locator); return phanTu.Displayed ? phanTu : null; })!;

    protected void SetValue(By locator, string value)
    {
        var phanTu = WaitVisible(locator);
        phanTu.Clear();
        phanTu.SendKeys(value);
    }

    protected void EnterText(By locator, string text) => SetValue(locator, text);

    protected void Click(By locator, TimeSpan? timeout = null) =>
        TaoCho($"Không bấm được phần tử: {locator}", timeout).Until(driver =>
        {
            var phanTu = driver.FindElement(locator);
            if (!phanTu.Displayed || !phanTu.Enabled) return false;
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block:'center',inline:'nearest'});", phanTu);
            phanTu.Click();
            return true;
        });

    protected string GetText(By locator, TimeSpan? timeout = null) => WaitVisible(locator, timeout).Text;

    protected string WaitTextNotEmpty(By locator, TimeSpan? timeout = null) =>
        TaoCho($"Phần tử không có nội dung: {locator}", timeout)
            .Until(driver => { var text = driver.FindElement(locator).Text; return string.IsNullOrWhiteSpace(text) ? null : text; })!;

    protected bool WaitTextIs(By locator, string expected, TimeSpan? timeout = null) =>
        TaoCho($"Text của {locator} không trở thành '{expected}'", timeout)
            .Until(driver => driver.FindElement(locator).Text == expected);

    protected bool WaitInvisible(By locator, TimeSpan? timeout = null) =>
        TaoCho($"Phần tử vẫn còn hiển thị: {locator}", timeout).Until(driver =>
        {
            try { return !driver.FindElement(locator).Displayed; }
            catch (NoSuchElementException) { return true; }
            catch (StaleElementReferenceException) { return true; }
        });

    protected bool WaitUrlContains(string fragment, TimeSpan? timeout = null) =>
        TaoCho($"URL không chứa '{fragment}'", timeout).Until(driver => driver.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));

    protected IReadOnlyCollection<IWebElement> WaitCount(By locator, int expected, TimeSpan? timeout = null) =>
        TaoCho($"Số phần tử {locator} không đạt {expected}", timeout)
            .Until(driver => { var danhSach = driver.FindElements(locator); return danhSach.Count == expected ? danhSach : null; })!;

    public string GetPageTitle() => Driver.Title;
}
