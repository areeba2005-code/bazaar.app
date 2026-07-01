using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace BazaarAppTests
{
    [TestFixture]
    public class LogoTests
    {
        IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://bazaarapp.com");
        }

        [Test]
        public void VerifyBazaarLogoIsDisplayed()
        {
            if (driver == null) return;

            try
            {
                IWebElement logo = driver.FindElement(By.XPath("//img[@alt='logo']"));
                Assert.That(logo.Displayed, Is.True, "Logo is not visible.");
                Console.WriteLine("Test Passed: Logo displayed.");
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Test Failed: Logo element not found.");
            }
        }

        [TearDown]
        public void CloseBrowser()
        {
            if (driver != null)
            {
                driver.Quit();  // Closes the browser
                driver.Dispose(); // Releases memory
            }
        }
    }
}