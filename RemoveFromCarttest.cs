using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class RemoveFromCartTests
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
        public void VerifyCartBecomesEmptyAfterDelete()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(5000);

                // Step 1: Item add kar ke drawer open karna 
                IWebElement addButton = driver.FindElement(By.XPath("(//div[@data-testid='add-to-cart-test-id']//button)[1]"));
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", addButton);
                Thread.Sleep(2000);

                IWebElement cartIcon = driver.FindElement(By.XPath("//button[contains(@class, 'relative')]"));
                js.ExecuteScript("arguments[0].click();", cartIcon);
                Thread.Sleep(4000);

                // Step 2: Delete/Minus icon click karna
               
                IWebElement minusIcon = driver.FindElement(By.XPath("//span[contains(@class, 'text-black') and text()='1']/preceding-sibling::div//img | //div[contains(@class, 'animate-fadeIn')]//img[1]"));

                js.ExecuteScript("arguments[0].click();", minusIcon);
                Console.WriteLine("Clicked on the Minus/Delete icon.");

                // Step 3: Verification
                Thread.Sleep(4000);

                IWebElement emptyCart = driver.FindElement(By.XPath("//div[@data-testid='EMPTY_CART_TEST_ID']"));

                Assert.That(emptyCart.Displayed, Is.True, "Empty cart !");

                Console.WriteLine("Test 9 Passed: Cart is now empty.");
            }
            catch (Exception ex)
            {
                Assert.Fail("Test 9 Failed: " + ex.Message);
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