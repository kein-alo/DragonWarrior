using OpenQA.Selenium;

namespace Lab7_PhanC.Pages
{
    public class CartPage : BasePage
    {
        // Locator private readonly By đúng chuẩn POM
        private readonly By _lblTitle = By.CssSelector("[data-test='title']");
        private readonly By _itemCart = By.CssSelector("[data-test='inventory-item']");
        private readonly By _btnContinueShopping = By.Id("continue-shopping");
        private readonly By _btnCheckout = By.Id("checkout");
        private readonly By _lblBadge = By.CssSelector("[data-test='shopping-cart-badge']");

        public CartPage(IWebDriver driver) : base(driver) { }

        // Nút Remove của từng item: locator động theo tên sản phẩm
        private By BtnRemoveTheoTen(string tenSanPham)
        {
            return By.XPath(
                $"//div[@data-test='inventory-item'][.//div[@data-test='inventory-item-name' and normalize-space()='{tenSanPham}']]//button[starts-with(@id,'remove')]");
        }

        public bool IsLoaded()
        {
            return driver.Url.Contains("/cart.html")
                && Tim(_lblTitle).Text == "Your Cart";
        }

        // FindElements trực tiếp (không chờ) vì giỏ rỗng là trạng thái hợp lệ (0 item)
        public int GetItemCount()
        {
            return driver.FindElements(_itemCart).Count;
        }

        public CartPage RemoveItemByName(string tenSanPham)
        {
            Tim(BtnRemoveTheoTen(tenSanPham)).Click();
            return this;
        }

        public InventoryPage ClickContinueShopping()
        {
            Tim(_btnContinueShopping).Click();
            return new InventoryPage(driver);
        }

        // Trang Checkout chưa có Page Object -> không trả về page
        public void ClickCheckout()
        {
            Tim(_btnCheckout).Click();
        }

        // Badge biến mất khi giỏ rỗng -> trả 0 thay vì chờ timeout
        public int GetBadgeCount()
        {
            var badges = driver.FindElements(_lblBadge);
            return badges.Count == 0 ? 0 : int.Parse(badges[0].Text);
        }
    }
}
