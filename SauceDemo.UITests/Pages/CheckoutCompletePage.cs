
using Microsoft.Playwright;

namespace SauceDemo.UITests.Pages
{
    public class CheckoutCompletePage
    {
        private readonly IPage _page;

        public CheckoutCompletePage(IPage page)
        {
            _page = page;
        }

        private ILocator ConfirmationMessage =>
            _page.Locator(".complete-header");

        public async Task<string> GetConfirmationMessageAsync()
        {
            return await ConfirmationMessage.InnerTextAsync();
        }
    }
}
