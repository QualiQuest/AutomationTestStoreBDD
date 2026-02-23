using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStoreProjectPractice.ApplicationLayer.Pages;
using TestStoreProjectPractice.FrameworkLayer.Utility;

namespace TestStoreProjectPractice.FrameworkLayer.TestBase
{
   public class BasePage
    {
        private Actions _actions; //Actions is a c# class method containing all the actions to be performed.
        public static IWebDriver Driver; //decalre as static to show that we have only one instance of this and it belongs to the base page
        public static string PathToFileVariableFileEnvironment = PathHelper.GetPathToFile("EnvironmentVariables.json", @"FrameworkLayer\Resource");
        public void LaunchBrowser()
        {
            //var pathToFile = PathHelper.GetPathToFile("EnvironmentVariables.json", @"FrameworkLayer\Resource"); //using @ so the complier doesnt read the \ as an escape char.
            var browserToLaunch = VariableValueReader.ReadVariableValue(PathToFileVariableFileEnvironment, "browser");
            switch (browserToLaunch.ToLower()) //convert to lower in case someone types Chrome instead chrome or vice versa, this would catch it.
            {
                case "chrome":
                    Driver = new ChromeDriver();
                    //Driver.Navigate().GoToUrl("https://automationteststore.com/");
                    break;
                case "firefox":
                    Driver = new FirefoxDriver();
                    break;
                case "edge":
                    Driver = new EdgeDriver();
                    break;
                default:
                    Console.WriteLine("The browser type specified is not supported by the framework");
                    break;
            }

            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5.0); //asking the driver to wait for specific amt of time before throwing an error. Selenium declaration. 
            Driver.Manage().Window.Maximize(); //this helps the window to open fully rather it being minimized when it was initially called.
        }

        public IWebElement LocateElement(string xpathOftheElementToLocate) //these are generic framework methods //when you locate an element, it should bring the located element back, hence the return type
        {
            return Driver.FindElement(By.XPath(xpathOftheElementToLocate));
        }


       // these are framework methods, they are selenium methods but i have given it my own name. 
        public void MoveToAnElement(IWebElement elementtoMoveTo) //when you move to an element, it does return any element since we are just moving to it, hence the return type void.
        {
            _actions = new Actions(Driver);
            _actions.MoveToElement(elementtoMoveTo).Perform();
        }

        public void MoveToElementAndClick(IWebElement elementtoMoveTo) //move and clcik does not return an element, we are only moving to it and performing a click action
        {
            _actions = new Actions(Driver);
            _actions.MoveToElement(elementtoMoveTo).Click().Perform(); //we are not only moving to it, we actually want to click on it.
        }
                                            
        public void EnterTextToInputField(IWebElement elementtoEnterTextTo, string textToEnter) // when you input anything into a text, you are not expecting anything back.
        {
            elementtoEnterTextTo.SendKeys(textToEnter);
        }

        public void ClickOnElement(IWebElement elementToClickOn)
        {
            Thread.Sleep(1000);
            elementToClickOn.Click();
        }

        public string GetElementsText(IWebElement elementToGetTextFor) //to get message from the userhomepage
        {
            return elementToGetTextFor.Text;
        }

        public void SelectItemFromDropdown(IWebElement dropdownToSelectFrom, string itemNameToSelect)//just like to locate element
        {
            SelectElement selectElement = new SelectElement(dropdownToSelectFrom); //from the selenium support class.
            selectElement.SelectByText(itemNameToSelect);
        }

        public static void WaitForElement(string elementXpath, int waitTime)
        {
            WebDriverWait waiter = new WebDriverWait(Driver, TimeSpan.FromSeconds(waitTime));
            waiter.Until(ExpectedConditions.ElementIsVisible(By.XPath(elementXpath)));
        }

        /*public LandingPage LaunchSite(string siteUrl)
        {
            Driver.Navigate().GoToUrl(siteUrl);
            return new LandingPage();
        }*/
        public LandingPage LaunchSite() //To read the given value of the chosen runsetting env from the json file
        {
            //the test.parameter will choose the siteurl based on the runsettings environment you have chosen in your test explorer to get the value
            //the testcontext will return the value of siteurl = tst-siteurl from the runsettings while the variablevaluereader will get the value of tst-siteUrl
           // var pathToFile = PathHelper.GetPathToFile("EnvironmentVariables.json", @"FrameworkLayer/Resource");
            var siteToLaunch = VariableValueReader.ReadVariableValue(PathToFileVariableFileEnvironment, TestContext.Parameters["siteUrl"]);
            Driver.Navigate().GoToUrl(siteToLaunch);
            return new LandingPage();
        }

        public void CloseBrowser()
        {
            Driver.Close();
            Driver.Quit();
        }
    }
}

    