using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ClbVo.Framework.Config;
namespace ClbVo.Framework.Pages;

/// <summary>Các thao tác Selenium dùng chung, có chờ phần tử theo timeout thay vì chờ ngầm.</summary>
using SauceDemo.Framework.Config;

namespace SauceDemo.Framework.Pages;

/// <summary>
/// Y4: lớp cha của mọi Page. Mọi thao tác tìm / bấm / đọc phần tử đều đi qua chờ tường minh (WebDriverWait).
/// Page con chỉ gọi các hàm này, không bao giờ tự tìm phần tử "trần".
/// </summary>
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

    protected TimeSpan DefaultTimeout => TimeSpan.FromSeconds(Settings.TimeoutSeconds);

    protected BasePage(IWebDriver driver, AppSettings settings)
    {
        Driver = driver;
        Settings = settings;
    }

    private WebDriverWait NewWait(string message, TimeSpan? timeout)
    {
        var wait = new WebDriverWait(Driver, timeout ?? DefaultTimeout)
        {
            PollingInterval = TimeSpan.FromMilliseconds(250),
            Message = message
        };
        // Bỏ qua lỗi tạm thời khi React đang render lại DOM
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException),
                                  typeof(StaleElementReferenceException),
                                  typeof(ElementClickInterceptedException));
        return wait;
    }

    /// <summary>Chờ phần tử xuất hiện VÀ hiển thị.</summary>
    protected IWebElement WaitVisible(By locator, TimeSpan? timeout = null) =>
        NewWait($"Không thấy phần tử hiển thị: {locator}", timeout)
            .Until(d => { var e = d.FindElement(locator); return e.Displayed ? e : null; })!;

    /// <summary>Chờ phần tử bấm được rồi bấm (thử lại nếu DOM render lại giữa chừng).</summary>
    protected void Click(By locator, TimeSpan? timeout = null) =>
        NewWait($"Không bấm được phần tử: {locator}", timeout)
            .Until(d =>
            {
                var e = d.FindElement(locator);
                if (!e.Displayed || !e.Enabled) return false;
                e.Click();
                return true;
            });

    protected void EnterText(By locator, string text)
    {
        var element = WaitVisible(locator);
        element.Clear();
        element.SendKeys(text);
    }

    protected string GetText(By locator, TimeSpan? timeout = null) => WaitVisible(locator, timeout).Text;

    /// <summary>Chờ phần tử có nội dung khác rỗng rồi trả về (thông báo hiện trễ).</summary>
    protected string WaitTextNotEmpty(By locator, TimeSpan? timeout = null) =>
        NewWait($"Phần tử không có nội dung: {locator}", timeout)
            .Until(d => { var t = d.FindElement(locator).Text; return string.IsNullOrWhiteSpace(t) ? null : t; })!;

    /// <summary>Chờ text của phần tử đúng bằng expected (vd badge 1 -> 2). Hết giờ sẽ ném WebDriverTimeoutException.</summary>
    protected bool WaitTextIs(By locator, string expected, TimeSpan? timeout = null) =>
        NewWait($"Text của {locator} không trở thành '{expected}'", timeout)
            .Until(d => d.FindElement(locator).Text == expected);

    /// <summary>Chờ phần tử biến mất (hoặc không còn trong DOM).</summary>
    protected bool WaitInvisible(By locator, TimeSpan? timeout = null) =>
        NewWait($"Phần tử vẫn còn hiển thị: {locator}", timeout)
            .Until(d =>
            {
                try { return !d.FindElement(locator).Displayed; }
                catch (NoSuchElementException) { return true; }
                catch (StaleElementReferenceException) { return true; }
            });

    /// <summary>Chờ URL chứa chuỗi (trang SPA đổi route chứ không tải lại).</summary>
    protected bool WaitUrlContains(string fragment, TimeSpan? timeout = null) =>
        NewWait($"URL không chứa '{fragment}'", timeout)
            .Until(d => d.Url.Contains(fragment));

    /// <summary>Chờ số phần tử đúng bằng expected rồi trả về danh sách.</summary>
    protected IReadOnlyCollection<IWebElement> WaitCount(By locator, int expected, TimeSpan? timeout = null) =>
        NewWait($"Số phần tử {locator} không đạt {expected}", timeout)
            .Until(d => { var l = d.FindElements(locator); return l.Count == expected ? l : null; })!;

    public string GetPageTitle() => Driver.Title;
}
