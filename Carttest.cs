using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class CartTests
    {
        IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            // Disable location popup to keep the view clear
            options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 2);

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Navigate().GoToUrl("https://bazaarapp.com");
        }

        [Test]
        public void VerifyCartIconIsVisible()
        {
            if (driver == null) return;

            try
            {
                // Wait for the header to load
                Thread.Sleep(3000);

           
                IWebElement cartButton = driver.FindElement(By.XPath("//button[@data-testid='cart-items-counter-test-id']"));

                // Assertion: Check if the cart button is visible to the user
                Assert.That(cartButton.Displayed, Is.True, "Test Failed: Cart icon/button is not visible in the header.");

                Thread.Sleep(2000);

                Console.WriteLine("Test 4 Passed: Cart icon is visible using the correct data-testid.");
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Test 4 Failed: Could not find the cart button using data-testid from image_9393dc.jpg");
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