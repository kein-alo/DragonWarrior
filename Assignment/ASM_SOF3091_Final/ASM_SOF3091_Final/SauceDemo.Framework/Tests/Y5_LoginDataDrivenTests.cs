using SauceDemo.Framework.Base;
using SauceDemo.Framework.Data;
using SauceDemo.Framework.Helpers;

namespace SauceDemo.Framework.Tests;

/// <summary>
/// Y5 - Data-Driven: dữ liệu ở Data/login_data.json (8 ca: Normal / Boundary / Error), chạy qua [TestCaseSource].
/// Y6 - Fixture này chạy song song với các Fixture khác.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class Y5_LoginDataDrivenTests : BaseTest
{
    public static IEnumerable<TestCaseData> LoginCases()
    {
        foreach (var data in TestDataLoader.Load<List<LoginTestData>>("login_data.json"))
        {
            yield return new TestCaseData(data)
                .SetName(data.CaseName)
                .SetCategory(data.Category);
        }
    }

    [TestCaseSource(nameof(LoginCases))]
    public void Login_DataDriven(LoginTestData data)
    {
        WriteLog($"Dữ liệu: user='{data.Username}', pass='{(data.Password.Length == 0 ? "" : "***")}', kỳ vọng thành công={data.IsSuccess}");

        Login.Open();
        Login.Login(data.Username, data.Password);

        if (data.IsSuccess)
        {
            var slow = TimeSpan.FromSeconds(Settings.TimeoutSeconds * 2);   // performance_glitch_user chậm vài giây
            Assert.That(Inventory.WaitUntilLoaded(slow), Is.True);
            Assert.That(Inventory.GetTitle(slow), Is.EqualTo(data.ExpectedMessage));
        }
        else
        {
            Assert.That(Login.GetErrorMessage(), Does.Contain(data.ExpectedMessage));
        }
    }
}
