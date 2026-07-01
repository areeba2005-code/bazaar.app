using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class NegativeTests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://bazaarapp.com/");
        }

        [Test]
        public void VerifyInvalidPhoneFlowVisual()
        {
            if (driver == null) return;

            try
            {
                // 1. Home Page Load hone ka intezar
                Thread.Sleep(5000);
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

                // STEP 1: Profile Icon par click karna 
             
                IWebElement profileBtn = wait.Until(d => d.FindElement(By.XPath("//button[@data-testid='profile-icon-test-id']")));

                // Highlight karne ke liye thora rukna
                Thread.Sleep(2000);
                profileBtn.Click();
                Console.WriteLine("Profile icon clicked.");

                // STEP 2: Login Modal ka intezar 
                // Modal khulne ke baad 3 second rukein taake aap 'Log in or create account' dekh saken
                Thread.Sleep(3000);
                Console.WriteLine("Login modal is now visible.");

                // STEP 3: Phone Number field mein type karna 
                IWebElement phoneInput = driver.FindElement(By.XPath("//input[@data-testid='input-component-test-id']"));

                phoneInput.Clear();
                Thread.Sleep(1000);

                // Aik aik karke number dalty hue dikhane ke liye loop (Visual Effect)
                string invalidNumber = "03001";
                foreach (char c in invalidNumber)
                {
                    phoneInput.SendKeys(c.ToString());
                    Thread.Sleep(500); // Har digit ke baad aadha second rukay ga
                }

                Console.WriteLine("Invalid phone number typed.");
                Thread.Sleep(3000); 

                // STEP 4: Submit Button click karna
                IWebElement sendSmsBtn = driver.FindElement(By.XPath("//div[@data-testid='otp-send-button-test-id']"));
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", sendSmsBtn);

                Console.WriteLine("Send SMS clicked with invalid number.");
                Thread.Sleep(4000); 

                // Final Assertion
                bool isNextPage = driver.PageSource.Contains("Enter code");
                Assert.That(isNextPage, Is.False, "System should not move to OTP screen with 5 digits!");
            }
            catch (Exception ex)
            {
                Assert.Fail("Visual Test Failed: " + ex.Message);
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