using OpenQA.Selenium;
using SpiceJetAutomation.Utilities;

namespace SpiceJetAutomation;

public class HomePageBookingTest
{
    private static IWebDriver _driver;

    [SetUp]
    public void Setup()
    {
        _driver = WebDriverFactory.GetWebDriver("chrome");
        _driver.Navigate().GoToUrl("https://www.spicejet.com/");    
    }

    [Test]
    public void Test1()
    {
        Assert.Pass();
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Close();
        if (_driver != null)
        { 
            _driver.Quit();
        }
        
    }
}
