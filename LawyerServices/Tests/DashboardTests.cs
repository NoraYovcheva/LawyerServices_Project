using LawyerServices.Pages;

namespace LawyerServices.Tests
{
    public class DashboardTests : BaseTest
    {
        [Test]
        public void Dashboard_CorrectNumberOfCards()
        {
            Login("support@pravenportal.com", "Administrator");
            var dashboardPage = new DashboardPage(driver);

            Assert.That(dashboardPage.GetCardsCount(), Is.EqualTo(4));
        }
        [Test]
        public void Dashboard_AllCountersVisible()
        {
            Login("support@pravenportal.com", "Administrator");
            var dashboardPage = new DashboardPage(driver);

            Assert.That(dashboardPage.AreAllCountersVisible(), Is.True);
        }
    }
}
