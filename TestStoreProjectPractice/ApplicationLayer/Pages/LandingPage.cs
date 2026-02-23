using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStoreProjectPractice.FrameworkLayer.TestBase;

namespace TestStoreProjectPractice.ApplicationLayer.Pages
{
    public class LandingPage:BasePage
    {
        IWebElement logInElement => LocateElement("//li//a[.= 'Login or register']"); //this was moved here because its on the landing page and not the login page
        //the loginelement was declared globally because you can click on directly, the rest of the interactable elements you can only move to them and they have dropdowns
       
        //any action that you perfome on the page should be a method in the class
        public LoginPage GoToLoginPage()
        { 
            //Gotologinpage will launch the loginpage, hence the return type will be loginpage which is known as METHOD CHAINING
            ClickOnElement(logInElement);
            return new LoginPage(); //means returning the instance of a login page when called
        }
    }
}
