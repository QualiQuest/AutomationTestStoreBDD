using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestStoreProjectPractice.ApplicationLayer.Pages;
using TestStoreProjectPractice.FrameworkLayer.TestBase;
using TestStoreProjectPractice.FrameworkLayer.Utility;

namespace TestStoreProjectPractice.TestLayer
{
    public class AutoTest02
    {
        public class Test : BasePage
        {
            private IWebDriver Driver; //webdriver is defined as a global variable so as to make sure its alive (in scope) at each point in time to avoid getting null reference exception error code
            // if its initialized in a method, by the time its out of the method into another method, it will be out of scope hence why you declare it as a global variable.
            // the webdriver is a default constructor that is parameterless.
            private LandingPage landingPage;
            private LoginPage loginPage;
            private UserHomepage userHomepage;
            private ProductPage productPage;
            private ProductsPage productsPage;
            private CartPage cartPage;
            private ScrollActions scrollActions;
            //private CreateAnAccountPage createAnAccountPage; trying method chaining

            [SetUp]
            public void Setup()
            {
                LaunchBrowser(); //this represents the three lines below
                landingPage = LaunchSite();
                /*_driver = new ChromeDriver(); //and then the driver initialized in the setup, it could be chrome, firefox, opera depending on the driver you want launch your application
                _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5.0); //asking the driver to wait for specific amt of time before throwing an error. Selenium declaration. 
                _driver.Manage().Window.Maximize();*/ //this helps the window to open fully rather it being minimized when it was initially called.
                //Driver.Navigate().GoToUrl("https://automationteststore.com/"); //navigates to the url of your chosen site, it must start from http not www.
                //Thread.Sleep(2000); //this helps with synchronization, waitng for the website to launch before accepting the cookies, so its doesnt start looking for the cookies immediately to interact with without waiting for the cookies banner to come up.
                //IWebElement acceptCookieBtn = _driver.FindElement(By.XPath("XPath of the acceptbtn")); used this if you have a cookie present in the application.
                //acceptCookieBtn.Click();
                Thread.Sleep(2000); //core c# declaration and can be used anywhere even in backend automation, performance testing

            }

            [Test]
            public void VerifyThatUserAreAbleSuccessfullyLoginToTheirAccount()
            {
                loginPage = landingPage.GoToLoginPage();
                userHomepage = loginPage.LoginToApplication();
                Thread.Sleep(1000);
                var actualGreetingMessage = userHomepage.GetAccountGreetingMessage();
                var expectedMessage = "Welcome back Jenny";
                Assert.That(actualGreetingMessage.Contains(expectedMessage), Is.True);

                //createAnAccountPage = loginPage.GoToCreateAnAccountPage(); another method chaining example
                //the above reduces the noise which is also called abstraction, removing any hardcoding in the test layer.

                /* var loginPage = new LandingPage().GoToLoginPage();//then user will login to app, but because going to the login page creates a new login page, then before logging to the app with details
                 //but to login to the app, we need to create an object instance of login page but because gotologinpage returns a login page, you can call the method directly
                 Thread.Sleep(1000);
                 var userHomepage = loginPage.LoginToApplication("Jennifer123", "Jenny@testing26");//when you succesfully login, a userhomepage is presented.
                 // no need to create an instance of userhomepage because logintoapp returns a new userhomepage
                 var userHomepageMessage = userHomepage.GetAccountGreetingMessage();
                 var welcomeMessage = "Welcome back Jenny";
                 Assert.That(userHomepageMessage.Contains(welcomeMessage));*/


                /* // var userHomepage = loginPage.LoginToApplication(); 
                 // userHomepageMessage = userHomepage.GetAccountGreetingMessage();
                 var actualGreetingMessage = userHomepage.GetAccountGreetingMessage();
                 var expectedMessage = "Welcome back Jenny";
                 Assert.That(actualGreetingMessage.Contains(expectedMessage), Is.True);
                 //Assert.That(expectedMessage.Contains("Welcome back Jenny"), Is.True);
                 // Assert.That(successfullProductAdditionMessage.Contains(quantitytoSelect), Is.True);*/
            }

            [Test]

            public void VerifyThatUsersAreAbleToSuccessfullyAddProductToCart()
            {
                var loginPage = landingPage.GoToLoginPage();
                var userHomepage = loginPage.LoginToApplication();
                Thread.Sleep(1000);
                var productsPage = userHomepage.SelectProductCategory("Makeup", "Eyes");
                Thread.Sleep(1000);
                var productPage = productsPage.SelectProduct("Waterproof Protective Undereye Concealer");
                Thread.Sleep(1000);
                productPage.SelectProductColour("Ivore");
                Thread.Sleep(1000);
                productPage.EnterProductQuantity("2");
                Thread.Sleep(1000);
                productPage.AddProductToCart();
                Thread.Sleep(1000);

                var isProductInCart = LocateElement("//table[contains(@class,'table')]//tbody/tr[//a[contains (., 'Waterproof Protective Undereye Concealer')]]");
                Assert.That(isProductInCart.Displayed, Is.True);
            }

            [Test]

            public void VerifyThatUsersAreAbleToSuccessfullySortTheirIntendedProducts()
            {
                loginPage = landingPage.GoToLoginPage();
                var userHomepage = loginPage.LoginToApplication();
                Thread.Sleep(1000);
                var productsPage = userHomepage.SelectProductCategory("Fragrance", "Men");
                Thread.Sleep(1000);
                productsPage.SortProductBy("Name A - Z");

                //var productNames = LocateElement("//a[. = 'Acqua Di Gio Pour Homme']");
                var isSortedProductDisplayed = LocateElement("");
            }

            [Test]

            public void VerifyThatUsersAreAbleToSuccessfullyLogoutFromTheirAccount()

            {
                loginPage = landingPage.GoToLoginPage();
                userHomepage = loginPage.LoginToApplication();
                var userAccount = LocateElement("//a//div[. = 'Welcome back Jenny']");
                MoveToAnElement(userAccount);

                // IWebElement logoffBtn = LocateElement("//ul[contains(@class, 'dropdown')]//a[contains(., 'Logoff')]");
                //Thread.Sleep(2000);

                BasePage.WaitForElement("//ul[contains(@class, 'dropdown')]//a[contains(., 'Logoff')]", 10);
                var logoffBtn = LocateElement("//ul[contains(@class, 'dropdown')]//a[contains(., 'Logoff')]");
                ClickOnElement(logoffBtn);
                var isLoginOrRegisterBtnDisplay = LocateElement("//li//a[. = 'Login or register']").Displayed;
                Assert.That(isLoginOrRegisterBtnDisplay, Is.True);
            }


            [TearDown]
            public void CloseResource()
            {
                CloseBrowser();
            }
        }
    }
}
