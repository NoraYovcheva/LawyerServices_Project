using OpenQA.Selenium;

namespace LawyerServices.Pages
{
    public class Footer : BasePage
    {
        public Footer(IWebDriver driver) : base(driver)
        {
        }

        private readonly By footerSection = By.XPath("//footer[@class='footer']");
        private readonly By followInfo = By.XPath("//div[@class='footer-about-content']");
        private readonly By townsInfo = By.XPath("//div[@class='footer-widget footer-menu']/h2[text()='Градове']");
        private readonly By areasOfLawInfo = By.XPath("//div[@class='footer-widget footer-menu']/h2[text()='Области на правото']");
        private readonly By aboutInfo = By.XPath("//div[@class='footer-widget footer-menu']/h2[text()='За Правен портал']");

        private readonly By joinButton = By.LinkText("Присъединете се");
        private readonly By firstTownLink = By.CssSelector(".footer-menu ul li a");
        private readonly By firstAreaLink = By.CssSelector(".footer-menu ul li a");

        public bool IsFooterDisplayed()
        {
            return FindElement(footerSection).Displayed;
        }
        public bool AreSectionsVisible()
        {
            return FindElement(followInfo).Displayed &&
                   FindElement(townsInfo).Displayed &&
                   FindElement(areasOfLawInfo).Displayed &&
                   FindElement(aboutInfo).Displayed;
        }
        public void ClickJoinButton()
        {
            ClickElement(joinButton);
        }
        public void ClickFirstTown()
        {
            ClickElement(firstTownLink);
        }
        public void ClickFirstAreaOfLaw()
        {
            ClickElement(firstAreaLink);
        }
    }
}
