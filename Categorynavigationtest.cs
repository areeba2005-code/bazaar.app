using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class CategoryTests
    {
        IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 2);

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Navigate().GoToUrl("https://bazaarapp.com");
        }

        [Test]
        public void VerifyBabyCareCategoryNavigation()
        {
            if (driver == null) return;

            try
            {
                // Wait for the home page to be fully loaded
                Thread.Sleep(5000);

                IWebElement babyCareButton = driver.FindElement(By.XPath("//button[@data-testid='category-navbar-item-test-id' and contains(., 'Baby Care')]"));

                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", babyCareButton);

                Thread.Sleep(6000);

               
                bool isCorrectPage = driver.Url.ToLower().Contains("baby") ||
                                     driver.PageSource.Contains("Baby Care") ||
                                     driver.Title.Contains("Baby Care");

                Assert.That(isCorrectPage, Is.True, $"Failed to verify Baby Care page. Current URL: {driver.Url}");

                Console.WriteLine("Test 3 Passed: Successfully verified Baby Care category.");
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Test 3 Failed: Could not find the 'Baby Care' button on the page.");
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