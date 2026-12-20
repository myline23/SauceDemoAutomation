
using Microsoft.Playwright;
using SauceDemo.UITests.Configuration;

namespace SauceDemo.UITests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        private ILocator UsernameInput => _page.Locator("#user-name");
        private ILocator PasswordInput => _page.Locator("#password");
        private ILocator LoginButton => _page.Locator("#login-button");

        private ILocator AvailableUsers => _page.Locator("#login_credentials");
        private ILocator AvailablePassword => _page.Locator(".login_password");

        public async Task OpenAsync()
        {
            await _page.GotoAsync(TestSettings.BaseUrl);
        }

        public async Task LoginAsync(string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task LoginAsStandardUserAsync()
        {
            string usersText = await AvailableUsers.InnerTextAsync();

            string username = usersText
                .Split(
                    '\n',
                    StringSplitOptions.TrimEntries |
                    StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault(user => user == "standard_user")
                ?? throw new InvalidOperationException(
                    "Standard user not found on the login page.");

            string passwordText = await AvailablePassword.InnerTextAsync();

            string password = passwordText
                .Split(
                    '\n',
                    StringSplitOptions.TrimEntries |
                    StringSplitOptions.RemoveEmptyEntries)
                .Last();

            await LoginAsync(username, password);
        }
    }
}
