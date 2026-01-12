using LawyerServices.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V140.Overlay;

namespace LawyerServices.Tests
{   
    public class RegistrationTests : BaseTest
    {
        [Test]
        public void Register_WithRandomEmail_ShouldSucceed()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("Nora");
            page.InputSurname("Aleksandrova");
            page.InputTelephone("0888123456");
            page.InputEmail(randomEmail);
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetRegistrationSuccessMessage(), Does.Contain("Моля, Отворете имeйла си и последвайте линка за да потвърдите вашият имейл !"));
        }
        [Test]
        public void Register_WithInvalidEmail_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            page.InputName("Nora");
            page.InputSurname("Aleksandrova");
            page.InputTelephone("0888123456");
            page.InputEmail("koko.bg");
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetInvalidEmailMessage().Contains("Въведете валиден имейл"));
        }
        [Test]
        public void Register_WithMismatchedPasswords_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("Nora");
            page.InputSurname("Aleksandrova");
            page.InputTelephone("0888123456");
            page.InputEmail(randomEmail);
            page.InputPassword("12345678");
            page.InputConfirmPassword("123456");

            page.ClickRegisterButton();

            Assert.That(page.GetPasswordMismatchMessage().Contains("Паролата и паролата за потвърждение не съвпадат."));
        }
        [Test]
        public void Register_WithMissingFirstName_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("");
            page.InputSurname("Aleksandrova");
            page.InputTelephone("0888123456");
            page.InputEmail(randomEmail);
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetFirstNameErrorMessage().Contains("Името е задължително"));
        }
        [Test]
        public void Register_WithMissingSurnameName_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("Nora");
            page.InputSurname("");
            page.InputTelephone("0888123456");
            page.InputEmail(randomEmail);
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetLastNameErrorMessage().Contains("Фамилията е задължителна"));
        }
        [Test]
        public void Register_WithMissingTelephoneNumber_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("Nora");
            page.InputSurname("Alex");
            page.InputTelephone("");
            page.InputEmail(randomEmail);
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetPhoneErrorMessage().Contains("Телефонът е задължителен"));
        }
        [Test]
        public void Register_WithMissingEmail_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("Nora");
            page.InputSurname("Alex");
            page.InputTelephone("0854510544");
            page.InputEmail("");
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetMissingEmailErrorMessage().Contains("Имейлът е задължителен"));
        }
        [Test]
        public void Register_WithExistingEmail_ShouldShowError()
        {
            var page = new RegistrationPage(driver);
            page.Open();

            string randomEmail = page.GenerateEmail();

            page.InputName("Nora");
            page.InputSurname("Aleksandrova");
            page.InputTelephone("0888123456");
            page.InputEmail("nalexza@abv.bg");
            page.InputPassword("12345678");
            page.InputConfirmPassword("12345678");

            page.ClickRegisterButton();

            Assert.That(page.GetTakenEmailErrorMessage().Contains("Username 'nalexza@abv.bg' is already taken."));
        }
    }
}

