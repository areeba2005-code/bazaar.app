using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class CartDrawerTests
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
        public void VerifyCartDrawerOpens()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(5000);

                // Step 1: Pehle koi item add karein taake cart icon active ho jaye
                IWebElement addButton = driver.FindElement(By.XPath("(//div[@data-testid='add-to-cart-test-id']//button)[1]"));
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", addButton);
                Thread.Sleep(3000);

                // Step 2: Top Header mein Cart Icon par click karein
                IWebElement cartIconButton = driver.FindElement(By.XPath("//button[contains(@class, 'relative')]"));
                js.ExecuteScript("arguments[0].click();", cartIconButton);
                Console.WriteLine("Clicked on Header Cart Icon.");

                // Step 3: Verification 
                // Drawer khulne ka wait karein aur "Cart" heading check karein
                Thread.Sleep(4000);

                IWebElement drawerHeading = driver.FindElement(By.XPath("//h1[text()='Cart']"));

                Assert.That(drawerHeading.Displayed, Is.True, "Cart Drawer heading is not visible!");
                Assert.That(drawerHeading.Text, Is.EqualTo("Cart"), $"Expected 'Cart' heading but found: {drawerHeading.Text}");

                Console.WriteLine("Test 8 Passed: Cart Drawer opened and 'Cart' heading verified.");
            }
            catch (Exception ex)
            {
                Assert.Fail("Test 8 Failed: " + ex.Message);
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