using SauceDemo.Framework.Base;

namespace SauceDemo.Framework.Tests;

/// <summary>
/// Y6 - Minh hoạ "tự chụp ảnh màn hình khi test rớt".
/// [Explicit]: KHÔNG chạy trong lần chạy thường (để main luôn xanh). Chạy riêng khi cần chụp minh chứng:
///   dotnet test --filter "FullyQualifiedName~Y6_FailureScreenshotDemo"
/// Ảnh nằm ở bin/.../Screenshots và được đính kèm trong file .trx.
/// </summary>
[TestFixture, Explicit("Cố tình rớt để minh hoạ chụp ảnh màn hình (Y6)")]
[Parallelizable(ParallelScope.Fixtures)]
public class Y6_FailureScreenshotDemo : BaseTest
{
    [Test]
    public void DeliberatelyFailing_TakesScreenshot()
    {
        Login.Open();

        Assert.That(Login.GetPageTitle(), Is.EqualTo("Tiêu đề sai cố tình"));
    }
}
