using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class SocialMediaTests
    {
        IWebDriver? driver;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 2);
            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://bazaarapp.com/");
        }

        [Test]
        public void VerifyInstagramLinkLogic()
        {
            if (driver == null) return;

            try
            {
                // 1. Page load hone ka wait (Ref: User Summary)
                Thread.Sleep(5000);
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;

                // 2. Footer tak scroll (image_865e13.png ke mutabiq)
                js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
                Thread.Sleep(2000);

                // 3. Instagram anchor tag (<a>) dhoondna
                // Hum direct wo link dhoond rahe hain jisme bazaarapp ka URL hai
                IWebElement instagramLink = driver.FindElement(By.XPath("//a[contains(@href, 'instagram.com/bazaarapp.pk')]"));

                // 4. Link verify karna (Ref: image_8646fa.png / image_865d80.png)
                string actualHref = instagramLink.GetAttribute("href");
                Console.WriteLine($"Found Link: {actualHref}");

                // Assertion: Check ke URL sahi address par point kar raha hai
                Assert.That(actualHref, Does.Contain("instagram.com/bazaarapp.pk"),
                    $"Link match nahi hua! Found: {actualHref}");

                Console.WriteLine("Test 13 Passed: Instagram link logic is verified successfully.");
            }
            catch (Exception ex)
            {
                Assert.Fail("Test 13 Failed: " + ex.Message);
            }
        }
        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}