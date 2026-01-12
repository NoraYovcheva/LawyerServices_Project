using OpenQA.Selenium;

namespace LawyerServices.Pages
{
    internal class NotarySearchPage : BasePage
    {
        public NotarySearchPage(IWebDriver driver) : base(driver)
        {
        }

        private readonly By pageTitle = By.XPath("//h3[text()='Търси нотариус']");

        public bool IsPageLoaded()
        {
            return FindElement(pageTitle).Displayed;
        }
    }
}
