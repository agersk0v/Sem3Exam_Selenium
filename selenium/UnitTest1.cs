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

            options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1920,1080");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Fact]
        public void TestPageTitle()
        {
            _driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html#/");

            Assert.Equal("Strøm Alert", _driver.Title);
        }

        [Fact]
        public void TestDashboardHeading()
        {
            _driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html#/");

            var heading = _wait.Until(d => d.FindElement(By.TagName("h1")));

            Assert.Equal("Dine strømpriser", heading.Text);
        }

        [Fact]
        public void TestProfileNavigation()
        {
            _driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html#/");

            _wait.Until(d => d.FindElement(By.LinkText("Min profil")))
                   .Click();

            _wait.Until(d => d.Url == "http://127.0.0.1:5500/index.html#/login");

            Assert.Equal("http://127.0.0.1:5500/index.html#/login", _driver.Url);
        }

        [Fact]
        public void TestCurrentPriceIsDisplayed()
        {
            _driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html#/");

            var price = _wait.Until(d =>
                d.FindElement(By.ClassName("price-value")));

            Assert.True(price.Displayed);
        }

        [Fact]
        public void TestRegisterNavigation()
        {
            _driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html#/login");

            _wait.Until(d => d.FindElement(By.LinkText("Opret dig gratis")))
                   .Click();

            _wait.Until(d => d.Url == "http://127.0.0.1:5500/index.html#/register");

            Assert.Equal("http://127.0.0.1:5500/index.html#/register", _driver.Url);
        }
        [Fact]
        public void TestEmptyLoginValidation()
        {
            _driver.Navigate().GoToUrl("http://127.0.0.1:5500/index.html#/login");

            var username = _wait.Until(d =>
                d.FindElement(By.Id("login-username")));

            _driver.FindElement(
                By.CssSelector("button[type='submit']")).Click();

            Assert.False(string.IsNullOrEmpty(
                username.GetDomProperty("validationMessage")));
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}