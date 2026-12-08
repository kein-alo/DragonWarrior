using OpenQA.Selenium;
using SauceDemo.Framework.Config;

namespace SauceDemo.Framework.Pages;

public class InventoryPage : BasePage
{
    private readonly By _title     = By.CssSelector("[data-test='title']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _cartLink  = By.CssSelector("[data-test='shopping-cart-link']");

    public InventoryPage(IWebDriver driver, AppSettings settings) : base(driver, settings) { }

    private static By AddButton(string slug)    => By.CssSelector($"[data-test='add-to-cart-{slug}']");
    private static By RemoveButton(string slug) => By.CssSelector($"[data-test='remove-{slug}']");

    public bool WaitUntilLoaded(TimeSpan? timeout = null) => WaitUrlContains("inventory.html", timeout);

    public string GetTitle(TimeSpan? timeout = null) => GetText(_title, timeout);

    public void AddToCart(string slug, TimeSpan? timeout = null) => Click(AddButton(slug), timeout);

    public void RemoveFromCart(string slug) => Click(RemoveButton(slug));

    /// <summary>Chờ nút đổi sang "Remove" - xác nhận thao tác thêm đã được ghi nhận.</summary>
    public void WaitUntilAdded(string slug) => WaitVisible(RemoveButton(slug));

    public bool WaitCartBadgeIs(string count) => WaitTextIs(_cartBadge, count);

    public bool WaitCartBadgeGone() => WaitInvisible(_cartBadge);

    public void OpenCart() => Click(_cartLink);
}
