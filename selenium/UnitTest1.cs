using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Selenium
{
    public class BrowserTests : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public BrowserTests()
        {
            var options = new ChromeOptions();

            options.AddArgument("--headless");
            options.AddArgument("--window-size=1920,1080");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Fact]
        public void TestPageTitle()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/");

            Assert.Equal("Strøm Alert", _driver.Title);
        }

        [Fact]
        public void TestDashboardHeading()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/");

            var heading = _driver.FindElement(By.TagName("h1"));

            Assert.Equal("Dine strømpriser", heading.Text);
        }

        [Fact]
        public void TestProfileNavigation()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/");

            _wait.Until(d => d.FindElement(By.LinkText("Min profil")))
                   .Click();

            _wait.Until(d => d.Url == "http://localhost:5173/profil");

            Assert.Equal("http://localhost:5173/profil", _driver.Url);
        }

        [Fact]
        public void TestCurrentPriceIsDisplayed()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/");

            var price = _driver.FindElement(By.ClassName("price-value"));

            Assert.True(price.Displayed);
        }

        [Fact]
        public void TestRegisterNavigation()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/login");

            _wait.Until(d => d.FindElement(By.LinkText("Opret dig gratis")))
                   .Click();

            _wait.Until(d => d.Url == "http://localhost:5173/register");

            Assert.Equal("http://localhost:5173/register", _driver.Url);
        }
        [Fact]
        public void TestEmptyLoginValidation()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/login");

            var email = _wait.Until(d =>
                d.FindElement(By.CssSelector("input[type='email']")));

            _driver.FindElement(
                By.CssSelector("button[type='submit']")).Click();

            Assert.False(string.IsNullOrEmpty(
                email.GetDomProperty("validationMessage")));
        }
        [Fact]
        public void TestInvalidEmailValidation()
        {
            _driver.Navigate().GoToUrl("http://localhost:5173/login");

            var email = _wait.Until(d =>
                d.FindElement(By.CssSelector("input[type='email']")));

            email.SendKeys("invalid-email");

            Assert.False(string.IsNullOrEmpty(
                email.GetDomProperty("validationMessage")));
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}