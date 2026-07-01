using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class AddToCartTests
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
            driver.Navigate().GoToUrl("https://bazaarapp.com/category/baby-care");
        }

        [Test]
        public void VerifyHeaderCartBadgeUpdate()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(5000);

                // Step 1: Add icon (+) dhoondhein aur click karein
                IWebElement addButton = driver.FindElement(By.XPath("(//div[@data-testid='add-to-cart-test-id']//button)[1]"));

                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", addButton);
                Thread.Sleep(2000);
                js.ExecuteScript("arguments[0].click();", addButton);

                // Step 2: Verification (Top Right Cart Icon)
                Thread.Sleep(4000);

                /* 
                   Hum header cart button ke andar maujood us span ko target kar rahe hain 
                   jo quantity show karta hai.
                */
                IWebElement cartBadge = driver.FindElement(By.XPath("//button[contains(@class, 'relative')]//span[contains(@class, 'bg-primary')]"));
                string badgeText = cartBadge.Text.Trim();

                // Check karein ke badge mein '1' show ho raha hai
                Assert.That(badgeText, Is.EqualTo("1"), $"Cart badge update nahi hua! Expected '1' but found: '{badgeText}'");

                Console.WriteLine($"Test 7 Passed: Product added successfully. Header cart badge showing: {badgeText}");
            }
            catch (Exception ex)
            {
                Assert.Fail("Test 7 (Header Badge) Failed: " + ex.Message);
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