using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Lab7_PhanC.Pages
{
    public class InventoryPage : BasePage
    {
        private readonly By _cboSapXep = By.CssSelector("[data-test='product-sort-container']");
        private readonly By _lblGia = By.CssSelector("[data-test='inventory-item-price']");
        private readonly By _lnkGioHang = By.CssSelector("[data-test='shopping-cart-link']");
        private readonly By _lblBadge = By.CssSelector("[data-test='shopping-cart-badge']");

        public InventoryPage(IWebDriver driver) : base(driver) { }

        // Nút Add to cart: locator động theo tên sản phẩm
        // vd "Sauce Labs Backpack" -> id "add-to-cart-sauce-labs-backpack"
        private By BtnThemVaoGioTheoTen(string tenSanPham)
        {
            return By.Id("add-to-cart-" + tenSanPham.ToLower().Replace(" ", "-"));
        }

        // value: az | za | lohi | hilo
        public InventoryPage SapXep(string value)
        {
            new SelectElement(Tim(_cboSapXep)).SelectByValue(value);
            return this;
        }

        public List<decimal> LayDanhSachGia()
        {
            Tim(_lblGia); // chờ danh sách giá hiển thị
            return driver.FindElements(_lblGia)
                .Select(e => decimal.Parse(e.Text.Replace("$", "")))
                .ToList();
        }

        public InventoryPage ThemVaoGio(string tenSanPham)
        {
            Tim(BtnThemVaoGioTheoTen(tenSanPham)).Click();
            return this;
        }

        // Badge biến mất khi giỏ rỗng -> trả 0 thay vì chờ timeout
        public int LayBadge()
        {
            var badges = driver.FindElements(_lblBadge);
            return badges.Count == 0 ? 0 : int.Parse(badges[0].Text);
        }

        public CartPage MoGioHang()
        {
            Tim(_lnkGioHang).Click();
            return new CartPage(driver);
        }
    }
}
