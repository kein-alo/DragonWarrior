using Lab7_PhanC.Pages;

namespace Lab7_PhanC.Tests
{
    [TestFixture]
    public class SortPriceTests : BaseTest
    {
        [Test]
        public void SapXepGiaTangDan_Chaining_ThanhCong()
        {
            var danhSachGia = new LoginPage(driver)
                .MoTrang("https://www.saucedemo.com/")
                .DangNhap("standard_user", "secret_sauce")
                .SapXep("lohi")
                .LayDanhSachGia();

            Assert.That(danhSachGia, Is.Ordered);
        }
    }
}
