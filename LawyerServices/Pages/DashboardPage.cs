using OpenQA.Selenium;

namespace LawyerServices.Pages
{
    public class DashboardPage : BasePage
    {
        public DashboardPage(IWebDriver driver) : base(driver)
        {
        }

        private readonly By dashboardWelcomeMessage = By.XPath("//h3[text()='Welcome Admin!']");
        private readonly By dashboardName = By.XPath("//li[text()='Dashboard']");
        private readonly By cards = By.XPath("//div[@class='dash-widget-header']");
        private readonly By cardsCounter = By.XPath("//div[@class='dash-count']");
        public bool IsPageLoaded()
        {
            return FindElement(dashboardWelcomeMessage).Displayed;          
        }
        public string GetDashboardName()
        {
            return GetText(dashboardName);
        }
        public bool AreCardsDisplayed()
        {
            return FindElement(cards).Displayed;
        }
        public int GetCardsCount()
        {
            return FindElements(cards).Count;
        }
        public bool AreAllCountersVisible()
        {
            var counters = FindElements(cardsCounter);

            foreach (var counter in counters)
            {
                if (!counter.Displayed || string.IsNullOrEmpty(counter.Text))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
