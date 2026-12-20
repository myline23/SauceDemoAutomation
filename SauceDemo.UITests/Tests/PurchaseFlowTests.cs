
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SauceDemo.UITests.Pages;
using SauceDemo.UITests.Components;
using SauceDemo.UITests.Configuration;

namespace SauceDemo.UITests.Tests
{
    public class PurchaseFlowTests : PageTest
    {
        [Test]
        public async Task CompletePurchaseFlowTest()
        {
            var loginPage = new LoginPage(Page);
            var inventoryPage = new InventoryPage(Page);
            var cartPage = new CartPage(Page);
            var header = new HeaderComponent(Page);

            await loginPage.OpenAsync();
            await loginPage.LoginAsStandardUserAsync();

            await Expect(Page).ToHaveURLAsync(
                TestSettings.InventoryUrl);

            var (cheapest, mostExpensive) =
                await inventoryPage.GetPriceExtremesAsync();

            await inventoryPage.AddProductToCartAsync(cheapest);
            await inventoryPage.AddProductToCartAsync(mostExpensive);

            Assert.That(await header.GetCartItemsCountAsync(), Is.EqualTo(2));

            await header.OpenCartAsync();

            Assert.That(await cartPage.GetCartItemsCountAsync(), Is.EqualTo(2));

            await cartPage.RemoveProductAsync(mostExpensive);

            Assert.That(await cartPage.GetCartItemsCountAsync(), Is.EqualTo(1));
            Assert.That(await cartPage.ContainsProductAsync(cheapest), Is.True);
            Assert.That(await cartPage.ContainsProductAsync(mostExpensive), Is.False);

            await cartPage.ContinueShoppingAsync();
            await inventoryPage.SortByNameAscendingAsync();

            Assert.That(
                await inventoryPage.AreProductsSortedByNameAsync(),
                Is.True);

            string lastProduct = await inventoryPage.GetLastProductNameAsync();

            await inventoryPage.AddProductToCartAsync(lastProduct);

            await header.OpenCartAsync();

            Assert.That(await cartPage.GetCartItemsCountAsync(), Is.EqualTo(2));
            Assert.That(await cartPage.ContainsProductAsync(cheapest), Is.True);
            Assert.That(await cartPage.ContainsProductAsync(lastProduct), Is.True);

            await cartPage.ProceedToCheckoutAsync();

            await Expect(Page).ToHaveURLAsync(
                TestSettings.CheckoutInformationUrl);

            var checkoutInformationPage = new CheckoutInformationPage(Page);

            await checkoutInformationPage.FillCustomerInformationAsync(
                TestSettings.FirstName,
                TestSettings.LastName,
                TestSettings.PostalCode);

            await checkoutInformationPage.ContinueAsync();

            await Expect(Page).ToHaveURLAsync(
                TestSettings.CheckoutOverviewUrl);

            var checkoutOverviewPage = new CheckoutOverviewPage(Page);

            await checkoutOverviewPage.FinishOrderAsync();

            await Expect(Page).ToHaveURLAsync(
                TestSettings.CheckoutCompleteUrl);

            var checkoutCompletePage = new CheckoutCompletePage(Page);

            Assert.That(
                await checkoutCompletePage.GetConfirmationMessageAsync(),
                Is.EqualTo(TestSettings.OrderConfirmation));

            Assert.That(await header.GetCartItemsCountAsync(), Is.EqualTo(0));

            await header.OpenCartAsync();

            Assert.That(await cartPage.GetCartItemsCountAsync(), Is.EqualTo(0));

            await header.LogoutAsync();

            await Expect(Page).ToHaveURLAsync(
                TestSettings.BaseUrl);
        }
    }
}
