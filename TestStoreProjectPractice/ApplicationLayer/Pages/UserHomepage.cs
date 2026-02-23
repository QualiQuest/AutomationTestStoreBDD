using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStoreProjectPractice.FrameworkLayer.TestBase;
using TestStoreProjectPractice.FrameworkLayer.Utility;
using static NUnit.Framework.Internal.OSPlatform;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    public class UserHomepage : BasePage
    {
        IWebElement myAccountBtn => LocateElement("//h1[.//span[normalize-space()='My Account']]"); //check with Victor on the Xpath

        IWebElement userAccountGreetingMessageElement => LocateElement("//div[.='Welcome back Jenny']"); //this is declared globally because no action was performed to identify it

        public string GetAccountGreetingMessage()
        {
            var userAccountGreetingMessage = GetElementsText(userAccountGreetingMessageElement); // this will get the text after it locates the element
            return userAccountGreetingMessage;
        }

        public ProductsPage SelectProductCategory(string productTabName, string productCategory)
        {
            /* MoveToAnElement(LocateElement($"//ul[contains(@class,'categorymenu')]//a[contains(., '{productTabName}')]"));
             Thread.Sleep(1000);
             // MoveToElementAndClick(LocateElement($"//div[@class = 'subcategories']//li//a[contains(., '{productCategory}')]"));*/
            //MoveToElementAndClick(LocateElement($"ul[contains(@class, 'categorymenu')]//a[contains(.,'{productCategory}')]/following-sibling::div//ul//a[contains(.,'{productTabName}')]"));
            var productName = LocateElement($"//ul[contains(@class,'categorymenu')]//a[contains(.,'{productTabName}')]");
            MoveToAnElement(productName);
            var productSubCategory = (LocateElement($"//ul[contains(@class,'categorymenu')]//a[contains(.,'{productTabName}')]/ancestor::li//a[contains(.,'{productCategory}')]"));
            ClickOnElement(productSubCategory);
            //MoveToElementAndClick(LocateElement($"//ul[contains(@class,'categorymenu')]//a[contains(.,'{productTabName}')]/ancestor::li//a[contains(.,'{productCategory}')]"));
            //ul[contains(@class, 'categorymenu')]//a[contains(.,'{productTabName}')]/following-sibling::div//ul//a[contains(.,'{productCategory}')]"));
            //ul[contains(@class,'categorymenu')]//a[contains(.,'Makeup')]/ancestor::li//a[contains(.,'Eyes')]
            return new ProductsPage();
        }
    }
}
