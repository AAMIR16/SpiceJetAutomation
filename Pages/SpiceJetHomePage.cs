using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;


namespace SpiceJetAutomation.Pages
{
    public class SpiceJetHomePage
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;

        public SpiceJetHomePage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        //Locators
        private By fromAirport = By.CssSelector("[data-testid = 'to-testID-origin']");
        private By toAirport = By.CssSelector("[data-testid='to-testID-destination']");


        /// <summary>
        /// Fill the From and To airport fields
        /// <param name="from">From Airport</params>
        /// <param name="to">To Airport</params>
        /// </summary>

        public void FillFromAndToAirports(string from, string to)
        {
            _wait.Until(ExpectedConditions.ElementIsVisible(fromAirport));
            _driver.FindElement(fromAirport).Click();
            _driver.FindElement(fromAirport).SendKeys(from);

            _wait.Until(ExpectedConditions.ElementIsVisible(toAirport));
            _driver.FindElement(toAirport).Click();
            _driver.FindElement(toAirport).SendKeys(to);

        }

        public void FillDates(string fromdate, string toDate)
        {

        }
    }
}
