using SauceDemo.Framework.Base;
using SauceDemo.Framework.Pages;

namespace SauceDemo.Framework.Tests;

/// <summary>
/// Y3 - Xử lý tình huống thực tế bằng chờ tường minh (WebDriverWait trong BasePage).
/// Toàn dự án không có lệnh dừng cứng và không trộn chờ ngầm định với chờ tường minh.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class Y3_ExplicitWaitTests : BaseTest
{
    // Tình huống 1: TRANG TẢI CHẬM - performance_glitch_user bị trễ vài giây sau khi bấm Login
    [Test]
    public void Login_SlowUser_WaitsForSlowLoad()
    {
        var slow = TimeSpan.FromSeconds(Settings.TimeoutSeconds * 2);   // timeout riêng cho ca chậm

        Login.Open();
        Login.Login("performance_glitch_user", "secret_sauce");

        Assert.That(Inventory.WaitUntilLoaded(slow), Is.True);
        Assert.That(Inventory.GetTitle(slow), Is.EqualTo("Products"));

        Inventory.AddToCart(Products.Backpack, slow);
        Assert.That(Inventory.WaitCartBadgeIs("1"), Is.True);
    }

    // Tình huống 2: THÔNG BÁO LỖI xuất hiện trễ rồi được tắt đi
    [Test]
    public void Login_LockedOutUser_ShowsErrorThenCanBeDismissed()
    {
        Login.Open();
        Login.Login("locked_out_user", "secret_sauce");

        Assert.That(Login.GetErrorMessage(), Does.Contain("locked out"));

        Login.DismissError();
        Assert.That(Login.IsErrorGone(), Is.True, "Thông báo lỗi phải biến mất sau khi đóng");
    }

    // Tình huống 3: phần tử biến mất sau thao tác (badge mất khi giỏ rỗng)
    [Test]
    public void RemoveLastItem_BadgeDisappears()
    {
        Login.Open();
        Login.Login("standard_user", "secret_sauce");

        Inventory.AddToCart(Products.Backpack);
        Assert.That(Inventory.WaitCartBadgeIs("1"), Is.True);

        Inventory.RemoveFromCart(Products.Backpack);
        Assert.That(Inventory.WaitCartBadgeGone(), Is.True, "Badge phải biến mất khi giỏ rỗng");
    }

    // Tình huống 4: TRANG CHUYỂN BƯỚC (giỏ hàng -> checkout)
    [Test]
    public void Cart_ClickCheckout_WaitsForNextStep()
    {
        Login.Open();
        Login.Login("standard_user", "secret_sauce");

        Inventory.AddToCart(Products.Backpack);
        Inventory.OpenCart();
        Assert.That(Cart.WaitUntilLoaded(), Is.True);

        Cart.ClickCheckout();

        Assert.That(Checkout.WaitUntilStepOne(), Is.True);
        Assert.That(Checkout.GetTitle(), Is.EqualTo("Checkout: Your Information"));
    }
}
