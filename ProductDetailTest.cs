using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace BazaarAppTests
{
    [TestFixture]
    public class ProductDetailTests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void VerifyProductTitleIsVisible()
        {
            if (driver == null) return;

            driver.Navigate().GoToUrl("https://bazaarapp.com/product/cif-spray-ultra-hijyen-bottle-400ml");

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            IWebElement productTitle = wait.Until(d => d.FindElement(By.XPath("//h1")));

            string titleText = productTitle.Text;
            Console.WriteLine("Product Title found: " + titleText);

            Assert.That(titleText.Length, Is.GreaterThan(0), "Product title is missing on the page!");
            Console.WriteLine("Test Passed: Product detail page is loading title correctly.");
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