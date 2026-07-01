using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class SearchTests
    {
        IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Navigate().GoToUrl("https://bazaarapp.com");
        }

        [Test]
        public void VerifySearchFunctionality()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(2000); // Wait for page load

                
                IWebElement searchInput = driver.FindElement(By.XPath("//div[@data-testid='search-input-for-web-test-id']//input"));

                searchInput.Click();

                // Typing "Mobile" slowly for visualization
                string product = "Mobile";
                foreach (char c in product)
                {
                    searchInput.SendKeys(c.ToString());
                    Thread.Sleep(200);
                }

                Thread.Sleep(2000); // Pause to see text
                searchInput.SendKeys(Keys.Enter);
                Thread.Sleep(5000); // Pause to see results

                Assert.That(driver.Url.ToLower().Contains("search"), "Search failed to navigate.");
                Console.WriteLine("Search Test Passed.");
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Search bar was not found.");
            }
        }

        [TearDown]
        public void CloseBrowser()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose(); 
            }
        }
    }
}