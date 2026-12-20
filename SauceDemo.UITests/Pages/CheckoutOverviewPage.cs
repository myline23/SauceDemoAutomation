
using Microsoft.Playwright;

namespace SauceDemo.UITests.Pages
{
    public class CheckoutOverviewPage
    {
        private readonly IPage _page;

        public CheckoutOverviewPage(IPage page)
        {
            _page = page;
        }

        private ILocator FinishButton => _page.Locator("#finish");

        public async Task FinishOrderAsync()
        {
            await FinishButton.ClickAsync();
        }
    }
}
