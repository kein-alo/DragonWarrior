using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemo_Framework_Core.Core;

namespace SauceDemo_Framework_Core.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;

    [SetUp]
    public void SetUp()
    {
        Driver = DriverFactory.CreateDriver();
        Driver.Navigate().GoToUrl(SauceDemo_Framework_Core.Config.TestConfig.Url);
    }

    [TearDown]
    public void TearDown()
    {
        try { Driver?.Quit(); }
        finally { Driver?.Dispose(); }
    }
}
