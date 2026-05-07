Feature: User flow on the website

Background:
  Given I open the homepage "https://en.ehu.lt/"

Scenario: Full user flow
  When I go to the "About" section
  Then the page title contains "About"
  
  When I return to the homepage
  And I open the search
  And I search for "study programs"
  Then the resulting URL contains "/?s=study+programs"
  
  When I switch the language to Lithuanian
  Then the URL starts with "https://lt.ehu.lt/"
  
  When I go to the contact page "https://en.ehu.lt/contact/"
  Then the contact information includes email and phone numbers