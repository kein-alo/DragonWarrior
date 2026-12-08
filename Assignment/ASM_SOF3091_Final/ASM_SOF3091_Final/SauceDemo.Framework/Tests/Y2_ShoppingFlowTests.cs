using SauceDemo.Framework.Base;
using SauceDemo.Framework.Pages;

namespace SauceDemo.Framework.Tests;

/// <summary>
/// Y2 - Tự động hóa luồng: đăng nhập + thêm sản phẩm vào giỏ và mở giỏ hàng.
/// Locator ổn định (data-test) nằm trong Page; test chỉ gọi hành vi nghiệp vụ.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class Y2_ShoppingFlowTests : BaseTest
{
    [Test]
    public void Login_ValidAccount_GoesToInventoryPage()
    {
        Login.Open();
        Login.Login("standard_user", "secret_sauce");

        Assert.That(Inventory.WaitUntilLoaded(), Is.True);
        Assert.That(Inventory.GetTitle(), Is.EqualTo("Products"));
    }

    [Test]
    public void AddProductsToCart_ThenOpenCart_ShowsCorrectProducts()
    {
        Login.Open();
        Login.Login("standard_user", "secret_sauce");

        Inventory.AddToCart(Products.Backpack);
        Inventory.WaitUntilAdded(Products.Backpack);
        Inventory.AddToCart(Products.BikeLight);
        Inventory.WaitUntilAdded(Products.BikeLight);

        Assert.That(Inventory.WaitCartBadgeIs("2"), Is.True, "Badge phải hiển thị 2 sản phẩm");

        Inventory.OpenCart();

        Assert.That(Cart.WaitUntilLoaded(), Is.True);
        var names = Cart.GetItemNames(expectedCount: 2);
        Assert.That(names, Does.Contain("Sauce Labs Backpack"));
        Assert.That(names, Does.Contain("Sauce Labs Bike Light"));
    }
}
