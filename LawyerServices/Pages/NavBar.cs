using OpenQA.Selenium;

namespace LawyerServices.Pages
{
    public class NavBar : BasePage
    {
        public NavBar(IWebDriver driver) : base(driver)
        {
        }

        private readonly By navBarTitle = By.XPath("//nav[@class='navbar navbar-custom navbar-dark bg-dark navbar-expand-sm navbar-toggleable-sm   navbar-fixed-top']");
        private readonly By notaryButton = By.CssSelector("a[href='/notary']");
        private readonly By lawyersButton = By.XPath("//a[text()='Адвокати']");
        private readonly By forLawyersButton = By.XPath("//a[text()='за адвокати']");
        private readonly By loginButton = By.CssSelector("a[href*='Login']");
        private readonly By registerButton = By.XPath("//a[text()='Регистрация']");

        public bool IsNavBarDisplayed()
        {
            return FindElement(navBarTitle).Displayed;
        }
        public void ClickNotary()
        {
            ClickElement(notaryButton);
        }
        public void ClickLawyers()
        {
            ClickElement(lawyersButton);
        }
        public void ClickForLawyers()
        {
            ClickElement(forLawyersButton);
        }
        public void ClickLogin()
        {
            ClickElement(loginButton);
        }
        public void ClickRegister()
        {
            ClickElement(registerButton);
        }
    }
}
