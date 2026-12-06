using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemo_Framework_Core.Config;

namespace SauceDemo_Framework_Core.Core;

public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(TestConfig.TimeoutSeconds));
    }

    // Tìm phần tử và chờ đến khi phần tử hiển thị.
    protected IWebElement Tim(By locator)
    {
        return Wait.Until(d =>
        {
            try
            {
                var element = d.FindElement(locator);
                return element.Displayed ? element : null;
            }
            catch (NoSuchElementException) { return null; }
              catch (StaleElementReferenceException) { return null; }
        })!;
    }

    protected void Nhap(By locator, string value)
    {
        var element = Tim(locator);
        element.Clear();
        element.SendKeys(value);
    }

    protected void Bam(By locator) => Tim(locator).Click();
}
