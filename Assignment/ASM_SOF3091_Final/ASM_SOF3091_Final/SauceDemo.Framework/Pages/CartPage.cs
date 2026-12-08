using OpenQA.Selenium;
using SauceDemo.Framework.Config;

namespace SauceDemo.Framework.Pages;

public class CartPage : BasePage
{
    private readonly By _itemName       = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }

    public bool WaitUntilLoaded() => WaitUrlContains("cart.html");

    /// <summary>Chờ đủ số sản phẩm mong đợi rồi trả về tên các sản phẩm.</summary>
    public List<string> GetItemNames(int expectedCount) =>
        WaitCount(_itemName, expectedCount).Select(e => e.Text).ToList();

    public void ClickCheckout() => Click(_checkoutButton);
}
