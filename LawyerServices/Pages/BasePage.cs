using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace LawyerServices.Pages
{
    public class BasePage
    {
        protected IWebDriver driver; 

        protected WebDriverWait wait; 

        public BasePage(IWebDriver driver) 
        {
            this.driver = driver; 
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15)); 
        }
        protected string GenerateRandomEmail()
        {
            return $"test{Guid.NewGuid()}@gmail.com";
        }
        protected IWebElement FindElement(By by)
        { 
            return wait.Until(ExpectedConditions.ElementIsVisible(by)); 
        }
        protected IReadOnlyCollection<IWebElement> FindElements(By by) 
        {
            return driver.FindElements(by); 
        }
        protected IWebElement FindElementClickable(By by)
        {
            return wait.Until(ExpectedConditions.ElementToBeClickable(by));
        }
        protected void ClickElement(By by)
        {
            var element = FindElementClickable(by);

            try
            {
                ScrollToElement(element);

                Thread.Sleep(200);

                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].click();", element);
            }
        }
        protected void Type(By by, string value) 
        {
            var element = FindElement(by); 
            element.Clear(); 
            element.SendKeys(value); 
        }
        protected string GetText(By by) 
        {
             return FindElement(by).Text; 
        }
        protected void ScrollToElement(IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", element);
        }
    }
}


