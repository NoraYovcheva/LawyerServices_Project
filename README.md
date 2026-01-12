LawyerServices UI Automation (Selenium + C#)

This repository contains an automated UI test suite for a private web application.  
The tested website runs in a local development environment and cannot be publicly accessed. 
Only the automated UI framework and test code are included in this repository.


Technologies Used

- C# .NET 8
- Selenium WebDriver
- NUnit
- ChromeDriver
- Page Object Model (POM) design pattern


Project Description

This project represents a full UI automation test suite covering the key user flows of the LawyerServices web application.

The framework follows a clean Page Object Model architecture, separating:
- Pages (UI elements and actions)
- Tests (business logic verification)
- Base classes (shared setup, utilities, waits)

A total of 24 automated UI tests are included, covering both positive and negative scenarios.


Project Structure

/Pages
- BasePage.cs
- DashboardPage.cs
- Footer.cs
- LoginPage.cs
- NavBar.cs
- NotarySearchPage.cs
- RegistrationPage.cs

/Tests
- BaseTest.cs
- DashboardTests.cs
- FooterTests.cs
- LoginTests.cs
- NavBarTests.cs
- RegistrationTests.cs

README.md

Covered Test Scenarios

Authentication
- Valid login
- Invalid login
- Empty email
- Empty password
- Validation message checks

Registration
- Successful registration with random email
- Invalid email formatting
- Password mismatch
- Missing required fields
- Already taken email

Navigation (NavBar)
- Notary search navigation
- Lawyers search navigation
- For Lawyers page
- Login button
- Registration button

Dashboard
- Welcome message
- Cards visibility
- Page load validation

Footer
- Footer visibility
- Footer sections displayed
- Join button navigation
- Basic link verification


How to Run the Tests

Requirements:
- Visual Studio 2022
- .NET 8 SDK
- Chrome browser
- ChromeDriver (handled automatically)

Steps:
1. Clone the repository  
2. Open the solution in Visual Studio  
3. Start the local development server of the tested application  
4. Open Test Explorer  
5. Run All Tests


Notes

The web application under test is not publicly available.  
It runs locally in development mode and cannot be accessed from the Internet.

This repository showcases:
- automation skills  
- POM architecture  
- test design  
- code readability  
- real-world UI testing techniques  


Author

Nora Yovcheva (QA Automation Engineer)  
Selenium | C# | Playwright | QA | Manual Testing | Automation Frameworks


