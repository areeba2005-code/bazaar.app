using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class QuantityUpdateTests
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
        public void VerifyAmountChangesOnQuantityIncrease()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(5000);

                // Step 1: Add item and open cart
                IWebElement addButton = driver.FindElement(By.XPath("(//div[@data-testid='add-to-cart-test-id']//button)[1]"));
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", addButton);
                Thread.Sleep(2000);

                IWebElement cartIcon = driver.FindElement(By.XPath("//button[contains(@class, 'relative')]"));
                js.ExecuteScript("arguments[0].click();", cartIcon);
                Thread.Sleep(4000);

                // Step 2: Pehla amount capture karein 
                IWebElement totalAmountElement = driver.FindElement(By.XPath("//span[contains(@class, 'u0Ez91t')]"));
                string firstPrice = totalAmountElement.Text.Trim();
                Console.WriteLine($"Price before click: {firstPrice}");

                // Step 3: Plus (+) click karein 
                IWebElement plusIcon = driver.FindElement(By.XPath("//img[@src='/icons/plus.svg']"));
                js.ExecuteScript("arguments[0].click();", plusIcon);
                Console.WriteLine("Clicked Plus button.");

                // Step 4: Amount change hone ka wait karein
                Thread.Sleep(4000);

                // Naya amount capture karein
                string updatedPrice = totalAmountElement.Text.Trim();
                Console.WriteLine($"Price after click: {updatedPrice}");

                // Step 5: Final Assertion
                // Hum check kar rahe hain ke pehla price aur doosra price barabar NAHI hain
                Assert.That(updatedPrice, Is.Not.EqualTo(firstPrice),
                    $"Fail! Amount change nahi hua. Purana: {firstPrice}, Naya: {updatedPrice}");

                Console.WriteLine("Test Passed: Amount successfully changed after adding item!");
            }
            catch (Exception ex)
            {
                Assert.Fail("Test 10 Failed: " + ex.Message);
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