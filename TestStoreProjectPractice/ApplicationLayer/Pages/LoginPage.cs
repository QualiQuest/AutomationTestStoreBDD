using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStoreProjectPractice.FrameworkLayer.TestBase;
using TestStoreProjectPractice.FrameworkLayer.Utility;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    public class LoginPage:BasePage
    {
        //private Actions _actions = new Actions(Driver); // not needed again
        IWebElement logInElement => LocateElement("//li//a[.= 'Login or register']"); //this is moved here to make a POM framework, every interactable elements are first located.
        IWebElement userLoginNameField => LocateElement("//input[@id= 'loginFrm_loginname']"); //use a lamda operator =>
        IWebElement userPasswordField => LocateElement("//input[@id= 'loginFrm_password']");
        IWebElement logInBtn => LocateElement("//button[@title='Login']"); //confirm with victor if this xpath works
        IWebElement forgotPasswordLink => LocateElement("//div//a[.= 'Forgot your password?']");
        IWebElement forgotLoginLink => LocateElement("//div//a[.='Forgot your login?']");
        IWebElement continueToCreateAnAccountLink => LocateElement("//button[normalize-space()='Continue']");
        public UserHomepage     LoginToApplication() //because after logging in, the user homepage is presented to you as the return type, method chaining
        {

            /*MoveToAnElement(logInElement); //moved to the landing page, because you see it once you get to the landing page, not login page
            Thread.Sleep(1000);*/

            /*IWebElement signInItem = LocateElement(""); //since i dont have to hover and move to signin as it takes me directing to the userinputfield
            MoveToAnElement(signInItem);*/
            /*EnterTextToInputField(userLoginNameField, "Jennifer123");
            EnterTextToInputField(userPasswordField, "Jenny@testing26");
            ClickOnElement(logInBtn);

            return new UserHomepage();*/

            //var PathHelper = new PathHelper(); we dont need instance because its static (pathtoenvironment)
            
            //text context helps reading the username and password with pointers from the runsettings to the json file
           // var pathToFile = PathHelper.GetPathToFile("EnvironmentVariables.json", @"FrameworkLayer/Resource");
            var loginUsername = VariableValueReader.ReadVariableValue(PathToFileVariableFileEnvironment, TestContext.Parameters["loginUsername"]);
            var loginPassword = VariableValueReader.ReadVariableValue(PathToFileVariableFileEnvironment, TestContext.Parameters["loginPassword"]);
            EnterTextToInputField(userLoginNameField, loginUsername);
            EnterTextToInputField(userPasswordField, loginPassword);
            ClickOnElement(logInBtn);


            return new UserHomepage();

        }

        public ForgottenPasswordPage GoToForgottenPasswordPage()
        {
            ClickOnElement(forgotPasswordLink);
            return new ForgottenPasswordPage();
        }

        public ForgottenLoginPage GoToForgottenLoginPage()
        {
            ClickOnElement(forgotLoginLink);
            return new ForgottenLoginPage();
        }

        public CreateAnAccountPage GoToCreateAnAccountPage()
        {
            ClickOnElement(continueToCreateAnAccountLink);
            return new CreateAnAccountPage();
        }
    }
}
