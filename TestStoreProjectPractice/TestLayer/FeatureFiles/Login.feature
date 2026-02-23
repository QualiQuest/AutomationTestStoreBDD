
Feature: Login

In order to verify that login feature is behaving as expected
   as a quality engineer
      I want to design vairous scenarios that will fully exercise a login feature

#@sanity @regression
#Scenario: LBQuality-254 Verify that user are able to successfully login to their account
#	Given [context]
#	When [action]
#	Then [outcome]

	#@sanity @regression
Scenario:Verify that user are able to successfully login to their account
	Given User launch the automation test store site
	And User click on login or register button
	And User confirm that i am on the login page
	When User enter valid username into the username field
	And User enter valid password into the password field
	And User click on login button
	Then User should see the logout button to confirm that they have successfully log in into their account
	