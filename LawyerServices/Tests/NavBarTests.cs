using LawyerServices.Pages;
using OpenQA.Selenium.Support.UI;

namespace LawyerServices.Tests
{
    public class NavBarTests : BaseTest
    {
        [Test]
        public void NavBar_AllLinksAreVisible()
        {
            Login("support@pravenportal.com", "Administrator");
            var navBar = new NavBar(driver);

            Assert.That(navBar.IsNavBarDisplayed(), Is.True);
        }
        [Test]
        public void NavBar_ClickNotary_ShouldOpenNotaryPage()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");

            var nav = new NavBar(driver);
            nav.ClickNotary();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.Url.Contains("/notary"));

            Assert.That(driver.Url, Is.EqualTo("https://localhost:44314/notary"));
        }
        [Test]
        public void NavBar_ClickLawyer_ShouldOpenLawyerPage()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");

            var nav = new NavBar(driver);
            nav.ClickLawyers();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.Url.Contains("/lawyer"));

            Assert.That(driver.Url, Is.EqualTo("https://localhost:44314/lawyers"));
        }
        [Test]
        public void NavBar_ClickHome_ShouldOpenForLawyersPage()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");

            var nav = new NavBar(driver);
            nav.ClickForLawyers();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.Url.Contains("/submitapplication"));

            Assert.That(driver.Url, Is.EqualTo("https://localhost:44314/submitapplication"));
        }
        [Test]
        public void NavBar_ClickLogin_ShouldOpenLoginPage()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");

            var nav = new NavBar(driver);
            nav.ClickLogin();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.Url.Contains("/Identity/Account/Login"));

            Assert.That(driver.Url.Contains("/Identity/Account/Login"), Is.True);
        }
        [Test]
        public void NavBar_ClickRegister_ShouldOpenRegisterPage()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");

            var nav = new NavBar(driver);
            nav.ClickRegister();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(driver => driver.Url.Contains("/Identity/Account/Register"));

            Assert.That(driver.Url.Contains("/Identity/Account/Register"), Is.True);
        }
    }
}
