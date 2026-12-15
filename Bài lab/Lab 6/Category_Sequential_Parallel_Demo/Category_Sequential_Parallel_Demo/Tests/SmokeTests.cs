using System.Threading;
using NUnit.Framework;

namespace Category_Sequential_Parallel_Demo.Tests;

[TestFixture]
[Category("Smoke")]
public class SmokeTests
{
    [Test]
    public void HomePage_ShouldLoad()
    {
        Thread.Sleep(500); // Mô phỏng thời gian xử lý để đo tuần tự/song song.
        Assert.That("Home", Is.Not.Empty);
    }

    [Test]
    public void ProductName_ShouldBeDisplayed()
    {
        Thread.Sleep(500); // Mô phỏng thời gian xử lý để đo tuần tự/song song.
        Assert.That("Laptop", Is.EqualTo("Laptop"));
    }
}
