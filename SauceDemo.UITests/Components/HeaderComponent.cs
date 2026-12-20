
using Microsoft.Playwright;

namespace SauceDemo.UITests.Components
{
    public class HeaderComponent
    {
        private readonly IPage _page;

        public HeaderComponent(IPage page)
        {
            _page = page;
        }

        private ILocator ShoppingCart => _page.Locator(".shopping_cart_link");
        private ILocator ShoppingCartBadge => _page.Locator(".shopping_cart_badge");
        private ILocator MenuButton => _page.Locator("#react-burger-menu-btn");
        private ILocator LogoutLink => _page.Locator("#logout_sidebar_link");

        public async Task OpenCartAsync()
        {
            await ShoppingCart.ClickAsync();
        }

        public async Task<int> GetCartItemsCountAsync()
        {
            if (await ShoppingCartBadge.CountAsync() == 0)
            {
                return 0;
            }

            string count = await ShoppingCartBadge.InnerTextAsync();

            return int.Parse(count);
        }

        public async Task LogoutAsync()
        {
            await MenuButton.ClickAsync();
            await LogoutLink.ClickAsync();
        }
    }
}
