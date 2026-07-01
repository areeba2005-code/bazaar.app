using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class FooterTests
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
        public void VerifyFooterElements()
        {
            if (driver == null) return;

            try
            {
                // Give the home page time to load its content
                Thread.Sleep(5000);

                // Step 1: Scroll to the bottom
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
                Thread.Sleep(3000);

                
                IWebElement aboutUsHeader = driver.FindElement(By.XPath("//h3[contains(@class, 'mui-h3') and text()='About Us']"));
                Assert.That(aboutUsHeader.Displayed, Is.True, "About Us header not visible.");

               
                IWebElement instagramLink = driver.FindElement(By.XPath("//a[contains(@href, 'instagram.com')]//img[@alt='instagram-handle']"));
                Assert.That(instagramLink.Displayed, Is.True, "Instagram icon not visible.");

              
                IWebElement copyrightText = driver.FindElement(By.XPath("//p[contains(@class, 'BN_QH11') and contains(text(), 'Copyright')]"));
                Assert.That(copyrightText.Displayed, Is.True, "Copyright info not visible.");

                Console.WriteLine("Test 5 Passed: Footer headings, social icons, and copyright verified.");
            }
            catch (NoSuchElementException)
            {
                Assert.Fail("Test 5 Failed: Could not find one of the footer elements. Check if the page scrolled correctly.");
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