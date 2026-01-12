using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace LawyerServices.Pages
{
    public class RegistrationPage : BasePage
    {
        public string Url = "https://localhost:44314/Identity/Account/Register";

        public RegistrationPage(IWebDriver driver) : base(driver)
        {
        }

        public void Open()
        {
            driver.Navigate().GoToUrl(Url);
        }

        private readonly By nameField = By.Id("Input_FirstName");
        private readonly By surnameField = By.Id("Input_LastName");
        private readonly By telephoneField = By.Id("Input_Phone");
        private readonly By emailField = By.Id("Input_Email");
        private readonly By passwordField = By.Id("Input_Password");
        private readonly By confirmPasswordField = By.Id("Input_ConfirmPassword");
        private readonly By registerButton = By.Id("registerSubmit");

        private readonly By registrationSuccessMessage = By.XPath("//h1");
        private readonly By registrationErrorMessage = By.XPath("//span[text()='Приемете общите условия !']");
        private readonly By invalidEmailMessage = By.CssSelector("[data-valmsg-for='Input.Email']");
        private readonly By passwordMismatchMessage = By.CssSelector("span[data-valmsg-for='Input.ConfirmPassword']");
        private readonly By firstNameError = By.CssSelector("span[data-valmsg-for='Input.FirstName']");
        private readonly By lastNameError = By.CssSelector("span[data-valmsg-for='Input.LastName']");
        private readonly By phoneError = By.CssSelector("span[data-valmsg-for='Input.Phone']");
        private readonly By missingEmailError = By.CssSelector("span[data-valmsg-for='Input.Email']");
        private readonly By takenEmailMessage = By.CssSelector("#registerForm ul li");

        private readonly By loginMessage = By.XPath("//a[@class='small']");

        public void InputName(string name) => Type(nameField, name);
        public void InputSurname(string surname) => Type(surnameField, surname);
        public void InputTelephone(string telephone) => Type(telephoneField, telephone);
        public void InputEmail(string email) => Type(emailField, email);
        public void InputPassword(string password) => Type(passwordField, password);
        public void InputConfirmPassword(string confirmPassword) => Type(confirmPasswordField, confirmPassword);

        public void ClickRegisterButton()
        {
            ClickElement(registerButton);
        }
        public string GetRegistrationSuccessMessage()
        {
            return GetText(registrationSuccessMessage);
        }
        public string GetRegistrationErrorMessage()
        {
            return GetText(registrationErrorMessage);
        }
        public string GetPasswordMismatchMessage()
        {
            return GetText(passwordMismatchMessage);
        }
        public string GetInvalidEmailMessage()
        {
            return GetText(invalidEmailMessage);
        }
        public string GetFirstNameErrorMessage()
        {
            return GetText(firstNameError);
        }
        public string GetLastNameErrorMessage()
        {
            return GetText(lastNameError);
        }
        public string GetPhoneErrorMessage()
        {
            return GetText(phoneError);
        }
        public string GetMissingEmailErrorMessage()
        {
            return GetText(missingEmailError);
        }
        public string GetTakenEmailErrorMessage()
        {
            return GetText(takenEmailMessage);
        }
        public string GetLoginMessage()
        {
            return GetText(loginMessage);
        }
        public string GenerateEmail()
        {
            return GenerateRandomEmail();
        }
    }
}
