using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class LoginModalTests
    {
        IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            // Geolocation popup ko block karne ke liye
            options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 2);

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Navigate().GoToUrl("https://bazaarapp.com/category/baby-care");
        }

        [Test]
        public void VerifyLoginPopupAppearsOnClick()
        {
            if (driver == null) return;

            try
            {
                Thread.Sleep(5000);

                // Step 1: Cart open karna
                IWebElement addButton = driver.FindElement(By.XPath("(//div[@data-testid='add-to-cart-test-id']//button)[1]"));
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", addButton);
                Thread.Sleep(2000);

                IWebElement cartIcon = driver.FindElement(By.XPath("//button[contains(@class, 'relative')]"));
                js.ExecuteScript("arguments[0].click();", cartIcon);
                Thread.Sleep(4000);

                // Step 2: Black button click karna 
                IWebElement loginProceedButton = driver.FindElement(By.XPath("//button[@data-testid='button-component-test-id']"));
                js.ExecuteScript("arguments[0].click();", loginProceedButton);
                Console.WriteLine("Clicked Log in button.");

                // Step 3: Modal Verification 
                Thread.Sleep(5000); // Modal animation ke liye thora extra time

           
                IWebElement modalText = driver.FindElement(By.XPath("//*[contains(text(), 'Log in or create account')]"));

                // Step 4: JavaScript check (Agar Selenium .Displayed fail kare toh ye kaam aata hai)
                bool isModalVisible = (bool)js.ExecuteScript(
                    "return arguments[0].offsetWidth > 0 && arguments[0].offsetHeight > 0;", modalText);

                // Phone input field dhoondna
                IWebElement phoneInput = driver.FindElement(By.XPath("//input[@type='number'] | //input[contains(@placeholder, '03')]"));

                Assert.Multiple(() =>
                {
                    Assert.That(isModalVisible, Is.True, "Modal text screen par physically maujood nahi hai.");
                    Assert.That(phoneInput.Displayed, Is.True, "Phone number field nazar nahi aa rahi.");
                });

                Console.WriteLine("Test Passed: Login screen is visible!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Details: " + ex.Message);
                Assert.Fail("Test 12 Failed: " + ex.Message);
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