using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Lab7_PhanC.Tests
{
    public abstract class BaseTest
    {
        protected IWebDriver driver = null!;

        [SetUp]
        public void SetUp() => driver = new ChromeDriver();

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}
