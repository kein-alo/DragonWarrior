using OpenQA.Selenium;
using SauceDemo_Framework_Core.Core;

namespace SauceDemo_Framework_Core.Pages;

public class InventoryPage : BasePage
{
    private readonly By _title = By.ClassName("title");

    public InventoryPage(IWebDriver driver) : base(driver) { }

    public bool DaHienThi()
    {
        try { return Tim(_title).Text == "Products"; }
        catch (WebDriverTimeoutException) { return false; }
    }
}
