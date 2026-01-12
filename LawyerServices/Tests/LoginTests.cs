using LawyerServices.Pages;

namespace LawyerServices.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void Login_WithInvalidCredentials_ShowsError()
        {
            Login("test@test.com", "123456");
            var loginPage = new LoginPage(driver);         

            Assert.That(loginPage.GetLoginErrorMessage(), Is.EqualTo("Неуспешен опит за вход."));
        }
        [Test]
        public void Login_WithEmptyEmail_ShowsError()
        {
            Login("", "12345678");
            var loginPage = new LoginPage(driver);
           
            Assert.That(loginPage.GetEmailRequiredError(), Is.EqualTo("Имейлът е задължителен"));
        }
        [Test]
        public void Login_WithEmptyPassword_ShowsError()
        {
            Login("nalexza@abv.bg", "");
            var loginPage = new LoginPage(driver);
        
            Assert.That(loginPage.GetPasswordRequiredError(), Is.EqualTo("Паролата е вадължителна"));
        }
        [Test]
        public void Login_WithEmptyCredentials_ShowsErrors()
        {
            Login("", "");
            var loginPage = new LoginPage(driver);
        
            Assert.Multiple(() =>
            {
                Assert.That(loginPage.GetEmailRequiredError(), Is.EqualTo("Имейлът е задължителен"));
                Assert.That(loginPage.GetPasswordRequiredError(), Is.EqualTo("Паролата е вадължителна"));
            });
        }
        [Test]
        public void Login_WithValidCredentials_Succeeds()
        {
            Login("support@pravenportal.com", "Administrator");
            var dashboardPage = new DashboardPage(driver);

            Assert.That(dashboardPage.IsPageLoaded(), Is.True);
        }
    }
}
