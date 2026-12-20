namespace SauceDemo.UITests.Configuration
{
    public static class TestSettings
    {
        public const string BaseUrl = "https://www.saucedemo.com/";

        public const string InventoryUrl = BaseUrl + "inventory.html";
        public const string CheckoutInformationUrl = BaseUrl + "checkout-step-one.html";
        public const string CheckoutOverviewUrl = BaseUrl + "checkout-step-two.html";
        public const string CheckoutCompleteUrl = BaseUrl + "checkout-complete.html";

        public const string FirstName = "Milen";
        public const string LastName = "Dim";
        public const string PostalCode = "1000";

        public const string OrderConfirmation = "Thank you for your order!";
    }
}
