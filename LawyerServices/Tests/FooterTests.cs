using LawyerServices.Pages;

namespace LawyerServices.Tests
{
    public class FooterTests : BaseTest
    {
        [Test]
        public void Footer_ShouldBeVisible()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");
            var footer = new Footer(driver);

            Assert.That(footer.IsFooterDisplayed(), Is.True);
        }
        [Test]
        public void Footer_SectionsShouldBeVisible()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");
            var footer = new Footer(driver);

            Assert.That(footer.AreSectionsVisible(), Is.True);
        }
        [Test]
        public void Footer_JoinButton_ShouldNavigate()
        {
            driver.Navigate().GoToUrl("https://localhost:44314/");
            var footer = new Footer(driver);

            footer.ClickJoinButton();

            Assert.That(driver.Url.Contains("submitapplication"), Is.True);
        }
    }
}
