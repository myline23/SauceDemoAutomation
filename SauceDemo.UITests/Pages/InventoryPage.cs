
using Microsoft.Playwright;
using System.Globalization;

namespace SauceDemo.UITests.Pages
{
    public class InventoryPage
    {
        private readonly IPage _page;

        public InventoryPage(IPage page)
        {
            _page = page;
        }

        private ILocator Products => _page.Locator(".inventory_item");
        private ILocator SortDropdown => _page.Locator(".product_sort_container");

        private async Task<List<(string Name, decimal Price)>> GetProductsAsync()
        {
            var products = new List<(string Name, decimal Price)>();

            foreach (var product in await Products.AllAsync())
            {
                string name = await product.Locator(".inventory_item_name").InnerTextAsync();
                string priceText = await product.Locator(".inventory_item_price").InnerTextAsync();

                decimal price = decimal.Parse(
                    priceText.Replace("$", ""),
                    CultureInfo.InvariantCulture);

                products.Add((name, price));
            }

            return products;
        }

        public async Task<(string Cheapest, string MostExpensive)> GetPriceExtremesAsync()
        {
            var products = await GetProductsAsync();

            if (products.Count < 2)
                throw new InvalidOperationException("At least two products are required.");

            var cheapest = products.MinBy(p => p.Price);
            var mostExpensive = products.MaxBy(p => p.Price);

            if (cheapest.Price == mostExpensive.Price)
                throw new InvalidOperationException("Product prices must be different.");

            return (cheapest.Name, mostExpensive.Name);
        }

        public async Task AddProductToCartAsync(string productName)
        {
            var product = Products.Filter(new() { HasText = productName });

            await product.GetByRole(
                AriaRole.Button,
                new() { Name = "Add to cart" }
            ).ClickAsync();
        }

        public async Task SortByNameAscendingAsync()
        {
            await SortDropdown.SelectOptionAsync("az");
        }

        public async Task<bool> AreProductsSortedByNameAsync()
        {
            var products = await GetProductsAsync();

            var names = products.Select(p => p.Name).ToList();

            return names.SequenceEqual(
                names.OrderBy(n => n, StringComparer.Ordinal));
        }

        public async Task<string> GetLastProductNameAsync()
        {
            var products = await GetProductsAsync();

            return products.Last().Name;
        }
    }
}
