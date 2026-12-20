
using Microsoft.Playwright;

namespace SauceDemo.UITests.Pages
{
    public class CartPage
    {
        private readonly IPage _page;

        public CartPage(IPage page)
        {
            _page = page;
        }

        private ILocator CartItems => _page.Locator(".cart_item");
        private ILocator ContinueShoppingButton =>
    _page.Locator("#continue-shopping");

        private ILocator CheckoutButton => _page.Locator("#checkout");

        public async Task<int> GetCartItemsCountAsync()
        {
            return await CartItems.CountAsync();
        }

        public async Task<bool> ContainsProductAsync(string productName)
        {
            var product = CartItems.Filter(new() { HasText = productName });

            return await product.CountAsync() > 0;
        }

        public async Task RemoveProductAsync(string productName)
        {
            var product = CartItems.Filter(new() { HasText = productName });

            await product.GetByRole(
                AriaRole.Button,
                new() { Name = "Remove" }
            ).ClickAsync();
        }
        public async Task ContinueShoppingAsync()
        {
            await ContinueShoppingButton.ClickAsync();
        }

        public async Task ProceedToCheckoutAsync()
        {
            await CheckoutButton.ClickAsync();
        }
    }
}
