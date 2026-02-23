using OpenQA.Selenium;
using TestStoreProjectPractice.FrameworkLayer.TestBase;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    
    public class CreateAnAccountPage:BasePage
    {
        IWebElement clickOnPrivacyPolicyCheckBox => LocateElement("//input[@id = 'AccountFrm_agree']");

        IWebElement subscribeCheckBoxYes => LocateElement("//input[@id = 'AccountFrm_newsletter1']");
        IWebElement subscribeCheckBoxNo => LocateElement("//input[@id = 'AccountFrm_newsletter0']");

        public void PrivacyPolicyCheckBox()
        {
            clickOnPrivacyPolicyCheckBox.Click();
        }

        public void selectSubscribeBox() //ask victor if this correct, how do you select yes or no since we have only one xpath
        {
            //can there be an if statement to say if yes is selected, no should be unselected, something in that line
            subscribeCheckBoxYes.Click();
            Thread.Sleep(1000);

            subscribeCheckBoxNo.Click();
            Thread.Sleep(1000);
        }
    }
}