using SauceDemo.Framework.Base;

namespace SauceDemo.Framework.Tests;

/// <summary>Y1 - Test đầu tiên: mở saucedemo và kiểm tra tiêu đề trang.</summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class Y1_FirstTest : BaseTest
{
    [Test]
    public void OpenSauceDemo_TitleIsSwagLabs()
    {
        Login.Open();

        Assert.That(Login.GetPageTitle(), Is.EqualTo("Swag Labs"));
    }
}
