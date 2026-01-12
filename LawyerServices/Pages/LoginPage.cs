using OpenQA.Selenium;

namespace LawyerServices.Pages
{
    public class LoginPage : BasePage
    {
        public string Url = "https://localhost:44314/Identity/Account/Login";

        public void Open()
        {
            driver.Navigate().GoToUrl(Url);
        }

        private readonly By emailField = By.Id("exampleInputEmail");
        private readonly By passwordField = By.Id("exampleInputPassword");
        private readonly By loginButton = By.XPath("//button[@type='submit']");
        private readonly By loginErrorMessage = By.XPath("//div[@class='text-danger validation-summary-errors']//li");
        private readonly By emailRequiredError = By.XPath("//span[@id='exampleInputEmail-error']");
        private readonly By passwordRequiredError = By.XPath("//span[@id='exampleInputPassword-error']");

        public LoginPage(IWebDriver driver) : base(driver)
        {
        }
        public void InputUsername(string username)
        {
            Type(emailField, username);
        }
        public void InputPassword(string password)
        {
            Type(passwordField, password);
        }
        public void ClickLoginButton()
        {
            ClickElement(loginButton);
        }
        public string GetLoginErrorMessage()
        {
            return GetText(loginErrorMessage);
        }
        public string GetEmailRequiredError()
        {
            return GetText(emailRequiredError);
        }
        public string GetPasswordRequiredError()
        {
            return GetText(passwordRequiredError);
        }
    }
}
