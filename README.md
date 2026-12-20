# SauceDemo QA Engineer Homework

QA homework solution for [SauceDemo](https://www.saucedemo.com/). It contains manual Gherkin test cases, one exploratory defect report, and one automated end-to-end purchase scenario.

## Contents

- `ManualTestCases.feature` — four manual Gherkin scenarios: one positive, two negative, one edge case. These are **not** automated with a BDD framework.
- `BugReport.md` — an empty-cart checkout issue found during exploratory testing.
- `SauceDemo.UITests/Tests/PurchaseFlowTests.cs` — the automated purchase-flow scenario.
- `SauceDemo.UITests/Pages/` — Page Object classes.
- `SauceDemo.UITests/Components/` — shared header interactions.
- `SauceDemo.UITests/Configuration/TestSettings.cs` — application URL and checkout test data.
- `playwright.runsettings` — browser launch settings.

## Tech stack

- C# / .NET 10
- NUnit 4
- Microsoft Playwright for .NET (NUnit integration)
- Page Object Model (POM)

## Prerequisites

- .NET 10 SDK
- Windows with PowerShell (or PowerShell 7)
- Network access to SauceDemo and NuGet for the first setup

## Setup and execution (Windows)

Open PowerShell in the folder containing `SauceDemoAutomation.slnx`.

1. Restore and build the project:

   ```powershell
   dotnet restore .\SauceDemoAutomation.slnx
   dotnet build .\SauceDemoAutomation.slnx
   ```

2. Install the Playwright Chromium browser (first run only):

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\SauceDemo.UITests\bin\Debug\net10.0\playwright.ps1 install chromium
   ```

3. Run the E2E test:

   ```powershell
   dotnet test .\SauceDemoAutomation.slnx --settings .\playwright.runsettings
   ```

In Visual Studio, open `SauceDemoAutomation.slnx` and run `CompletePurchaseFlowTest` from Test Explorer. If necessary, select `playwright.runsettings` under **Test > Configure Run Settings > Select Solution Wide runsettings File**.

**Note:** `playwright.runsettings` launches Chromium in headed mode with a 500 ms slow motion delay. A desktop session is required for headed execution. Adjust the settings if you need to run tests in a headless environment.

## Automated scenario

The test uses the standard account credentials displayed on the SauceDemo login page, instead of hardcoding the password. It then:

1. Logs in as the standard user.
2. Identifies and adds the lowest-priced and highest-priced products dynamically.
3. Removes the highest-priced product and verifies the cart.
4. Sorts products by name (A–Z), adds the last product, and checks the cart again.
5. Proceeds to checkout and submits customer information.
6. Finishes the order and verifies the confirmation.
7. Checks that the cart is empty and logs out.

The test keeps its assertions in the test class. Page Objects handle UI interactions and expose page state. Configurable test data and expected URLs/messages are defined in `TestSettings.cs`.

## Manual testing and reported issue

`ManualTestCases.feature` documents four scenarios for manual assessment. The edge case assumes checkout should not complete when the shopping cart is empty. SauceDemo currently allows the flow to finish with an empty cart; this observation is documented in `BugReport.md`. The assumption is explicitly noted because a formal product requirement was not provided.

## Notes

- No BDD automation framework is required for the manual feature file.
- The demo site is external; changes in its markup, product inventory, or available credentials may affect the automated test.
- The automated E2E test was run successfully by the assignment author in Visual Studio before packaging. The packaged source has not been executed in this environment.
