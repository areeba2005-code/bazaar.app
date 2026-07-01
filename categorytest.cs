using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class CategoryTileTests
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
        public void VerifyAnyCategoryHeading()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(5000); // Home page load hone ka wait

                // Step 1: Kisi specific category ko target karein (e.g., 'Frozen' ya 'Beverages')
                string categoryToClick = "Frozen"; 

                
                IWebElement categoryTile = driver.FindElement(By.XPath($"//a[@data-testid='category-tile-test-id' and contains(., '{categoryToClick}')]"));

                // Scroll aur Click
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", categoryTile);
                Thread.Sleep(2000);
                js.ExecuteScript("arguments[0].click();", categoryTile);

                Thread.Sleep(5000); // Page load hone ka wait

                /* 
                   Step 2: Verification using Heading (H1)
                */
                IWebElement pageHeading = driver.FindElement(By.XPath("//h1[contains(@class, 'mui-h1')]"));

                string actualHeading = pageHeading.Text;

                Assert.That(actualHeading.Contains(categoryToClick), Is.True,
                    $"Heading mismatch! Expected: {categoryToClick}, but found: {actualHeading}");

                Console.WriteLine($"Test Passed: Clicked on {categoryToClick} and verified heading: {actualHeading}");
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Category tile ya Page heading nahi mili.");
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