using Lab7_PhanC.Pages;

namespace Lab7_PhanC.Tests
{
    [TestFixture]
    public class CartTests : BaseTest
    {
        [Test]
        public void AddToCart_ShouldIncreaseBadge_WhenClickAddToCart()
        {
            var inventoryPage = new LoginPage(driver)
                .MoTrang()
                .DangNhap("standard_user", "secret_sauce")
                .ThemVaoGio("Sauce Labs Backpack");

            Assert.That(inventoryPage.LayBadge(), Is.EqualTo(1),
                "Badge giỏ hàng phải bằng 1 sau khi thêm 1 sản phẩm.");

            var cartPage = inventoryPage.MoGioHang();

            Assert.That(cartPage.IsLoaded(), Is.True, "Trang Cart chưa được tải.");
            Assert.That(cartPage.GetItemCount(), Is.EqualTo(1),
                "Giỏ hàng phải có đúng 1 sản phẩm.");
        }
    }
}
