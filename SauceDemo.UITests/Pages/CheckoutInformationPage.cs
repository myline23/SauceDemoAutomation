
using Microsoft.Playwright;

namespace SauceDemo.UITests.Pages
{
    public class CheckoutInformationPage
    {
        private readonly IPage _page;

        public CheckoutInformationPage(IPage page)
        {
            _page = page;
        }

        private ILocator FirstNameInput => _page.Locator("#first-name");
        private ILocator LastNameInput => _page.Locator("#last-name");
        private ILocator PostalCodeInput => _page.Locator("#postal-code");
        private ILocator ContinueButton => _page.Locator("#continue");

        public async Task FillCustomerInformationAsync(
            string firstName,
            string lastName,
            string postalCode)
        {
            await FirstNameInput.FillAsync(firstName);
            await LastNameInput.FillAsync(lastName);
            await PostalCodeInput.FillAsync(postalCode);
        }

        public async Task ContinueAsync()
        {
            await ContinueButton.ClickAsync();
        }
    }
}
