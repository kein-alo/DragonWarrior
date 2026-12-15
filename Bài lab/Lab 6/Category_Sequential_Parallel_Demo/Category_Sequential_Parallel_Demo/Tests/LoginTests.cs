using System.Threading;
using NUnit.Framework;

namespace Category_Sequential_Parallel_Demo.Tests;

[TestFixture]
[Category("Login")]
public class LoginTests
{
    [Test]
    public void Login_WithValidAccount_ShouldSucceed()
    {
        Thread.Sleep(500); // Mô phỏng thời gian xử lý để đo tuần tự/song song.
        bool loginSuccessful = true;
        Assert.That(loginSuccessful, Is.True);
    }

    [Test]
    public void Login_WithInvalidAccount_ShouldFail()
    {
        Thread.Sleep(500); // Mô phỏng thời gian xử lý để đo tuần tự/song song.
        bool loginSuccessful = false;
        Assert.That(loginSuccessful, Is.False);
    }
}
