using NUnit.Framework;
using SauceDemo_Framework_Core.Pages;

namespace SauceDemo_Framework_Core.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LoginTests : BaseTest
{
    [Test]
    [Category("Smoke")]
    public void DangNhapHopLe_MoTrangProducts()
    {
        var login = new LoginPage(Driver);
        login.DangNhap("standard_user", "secret_sauce");

        Assert.That(new InventoryPage(Driver).DaHienThi(), Is.True);
    }

    [Test]
    [Category("Login")]
    public void SaiMatKhau_HienThiThongBaoLoi()
    {
        var login = new LoginPage(Driver);
        login.DangNhap("standard_user", "sai_mat_khau");

        Assert.That(login.LayThongBaoLoi(), Does.Contain("Username and password do not match"));
    }

    [Test]
    [Category("Login")]
    public void TaiKhoanBiKhoa_HienThiThongBao()
    {
        var login = new LoginPage(Driver);
        login.DangNhap("locked_out_user", "secret_sauce");

        Assert.That(login.LayThongBaoLoi(), Does.Contain("locked out"));
    }
}
