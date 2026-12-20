SauceDemo QA Engineer Homework
QA homework solution for SauceDemo, covering manual test design, exploratory testing, defect reporting, and UI automation.
Deliverables
- ManualTestCases.feature — four manual Gherkin scenarios (one positive, two negative, one edge case); no BDD automation framework is used.
- BugReport.md — an exploratory defect report about checkout with an empty cart.
- SauceDemo.UITests/ — one automated end-to-end purchase test, using Page Object Model.
Tech stack
C# / .NET 10, NUnit 4, Microsoft Playwright for .NET (Chromium).
Run the automated test (Windows)
Prerequisites: .NET 10 SDK, PowerShell, and network access for the initial setup.

Open PowerShell in the repository root (the folder containing SauceDemoAutomation.slnx) and run:
dotnet restore .\SauceDemoAutomation.slnx
dotnet build .\SauceDemoAutomation.slnx
Install Chromium for Playwright (first run only):
powershell -ExecutionPolicy Bypass -File .\SauceDemo.UITests\bin\Debug\net10.0\playwright.ps1 install chromium
Run the test:
dotnet test .\SauceDemoAutomation.slnx --settings .\playwright.runsettings
Alternatively, open SauceDemoAutomation.slnx in Visual Studio and run CompletePurchaseFlowTest in Test Explorer. To apply the browser settings there, select playwright.runsettings under Test > Configure Run Settings > Select Solution Wide runsettings File.

Note: playwright.runsettings runs Chromium in headed mode with a 500 ms slow-motion delay; a desktop session is required.
Automated scenario
The test reads the standard-user credentials from the SauceDemo login page, dynamically selects the cheapest and most expensive products, removes the most expensive one, sorts products A–Z and adds the last product. It then completes checkout, verifies the order confirmation and empty cart, and logs out.

Page Objects encapsulate UI interactions; assertions remain in the test. URLs, checkout data, and the expected confirmation message are centralized in TestSettings.cs.
Exploratory finding
The reported issue is that SauceDemo permits checkout with an empty cart. The expected behavior is explicitly marked as an assumption because no formal business rule was provided.

The automated E2E test was executed successfully in Visual Studio after extracting the final project package. Changes to the external demo site may affect future test runs.
