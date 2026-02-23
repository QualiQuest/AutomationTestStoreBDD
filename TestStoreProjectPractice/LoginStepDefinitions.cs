using System;
using Reqnroll;

namespace TestStoreProjectPractice
{
    [Binding]
    public class LoginStepDefinitions
    {
      
        [Given("User launch the automation test store site")]
        public void GivenUserLaunchTheAutomationTestStoreSite()
        {
            Console.WriteLine("Setup Completed");
        }

        [Given("User click on login or register button")]
        public void GivenUserClickOnLoginOrRegisterButton()
        {
            Console.WriteLine("Setup Completed");
        }

        [Given("User confirm that i am on the login page")]
        public void GivenUserConfirmThatIAmOnTheLoginPage()
        {
            Console.WriteLine("Setup Completed");
        }

        [When("User enter valid username into the username field")]
        public void WhenUserEnterValidUsernameIntoTheUsernameField()
        {
            Console.WriteLine("Setup Completed");
        }

        [When("User enter valid password into the password field")]
        public void WhenUserEnterValidPasswordIntoThePasswordField()
        {
            Console.WriteLine("Setup Completed");
        }

        [When("User click on login button")]
        public void WhenUserClickOnLoginButton()
        {
            Console.WriteLine("Setup Completed");
        }

        [Then("User should see the logout button to confirm that they have successfully log in into their account")]
        public void ThenUserShouldSeeTheLogoutButtonToConfirmThatTheyHaveSuccessfullyLogInIntoTheirAccount()
        {
            Console.WriteLine("Setup Completed");
        }

    }
}
