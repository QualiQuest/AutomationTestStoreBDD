using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStoreProjectPractice.FrameworkLayer.TestBase;

namespace TestStoreProjectPractice.FrameworkLayer.Utility
{
    public class ScrollActions:BasePage
    {
        public static void BringElementToPageCenter(IWebElement element) // each methods in the utility folder should be static, declaring it static its defining the scope of the method
         //the scope can be local, global or static. making it static means the method can only be called by the class name.
        {
            Thread.Sleep(1000);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView(({behavior: 'auto',block: 'center',inline: 'center'}))", element);
            Thread.Sleep(1000);
        }

        public static void ScrollDown()
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight)");
        }

        public static void ScrollDown(double desiredHeight) //do you have to state the height distance you need? how do you know the height to give as a param
        {
            ((IJavaScriptExecutor)Driver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight*" + desiredHeight + ")");
        }
    }
}
