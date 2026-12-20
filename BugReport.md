# BUG 1: Checkout allows order completion with an empty cart

**Environment:** https://www.saucedemo.com/  
**User:** standard_user  
**Severity:** Medium  
**Priority:** Medium

**Justification:** Checkout allows an empty order to be completed and displays a misleading success message. The normal purchase flow is not blocked. Backend impact has not been verified.

### Steps to Reproduce

1. Log in as `standard_user`.
2. Open the shopping cart without adding any products.
3. Click **Checkout**.
4. Fill in the required fields and click **Continue**.
5. Click **Finish**.

### Actual Result

Checkout completes successfully and displays "Thank you for your order!" despite having no products in the cart.

### Expected Result

The user should not be able to complete checkout with an empty cart, assuming that at least one product is required to place an order.
