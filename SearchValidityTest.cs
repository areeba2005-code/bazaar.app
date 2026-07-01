using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class SearchValidityTests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://bazaarapp.com/");
        }

        [Test]
        public void VerifyValidSearchReturnsResults()
        {
            if (driver == null) return;

            Thread.Sleep(5000);

            // 1. Search bar dhoondna aur 'Milk' type karna
            IWebElement searchBar = driver.FindElement(By.XPath("//input[contains(@placeholder, 'looking for')]"));
            searchBar.SendKeys("Milk");
            searchBar.SendKeys(Keys.Enter);
            Thread.Sleep(4000);

            // 2. Verification: Check karein ke page par 'Milk' likha aa raha hai ya nahi
            bool isResultFound = driver.PageSource.ToLower().Contains("milk");

            Assert.That(isResultFound, Is.True, "Search results did not contain the keyword 'Milk'");
            Console.WriteLine("Test Passed: Search is working correctly for valid products.");
        }

        [TearDown]
        public void CloseBrowser()
        {
            if (driver != null)
            {
                driver.Quit(); // Ye line browser ko band karegi aur error khatam kar degi
                driver.Dispose();
            }
        }
    }
}