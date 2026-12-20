Feature: SauceDemo shopping functionality
  Verify user authentication, product selection,
  cart management, and checkout behavior.

  @positive
  Scenario: Successful purchase of a product
    Given the user is logged in as a standard user
    And the shopping cart is empty
    When the user clicks "Add to cart" for an available product
    And the user clicks the shopping cart icon
    Then the shopping cart should contain the selected product with quantity 1
    When the user clicks "Checkout"
    And the user enters valid checkout information
    And the user clicks "Continue"
    Then the checkout overview should display the selected product
    When the user clicks "Finish"
    Then the order confirmation message should be displayed
    When the user clicks the shopping cart icon
    Then the shopping cart should be empty

  @negative
  Scenario: Login with an incorrect password
    Given the user is on the login page
    When the user enters a valid username and an incorrect password
    And the user clicks "Login"
    Then an invalid credentials error message should be displayed
    And the user should remain on the login page

  @negative
  Scenario: Checkout with a missing last name
    Given the user is logged in as a standard user
    And the shopping cart contains one product
    When the user clicks the shopping cart icon
    And the user clicks "Checkout"
    And the user enters a valid first name
    And the user leaves the last name empty
    And the user enters a valid postal code
    And the user clicks "Continue"
    Then a required field error should be displayed for the last name
    And the user should remain on the checkout information page

  # Assumption: Checkout requires at least one product in the cart.
  @edge_case
  Scenario: Attempt to checkout with an empty cart
    Given the user is logged in as a standard user
    And the shopping cart is empty
    When the user clicks the shopping cart icon
    And the user attempts to proceed to checkout
    Then checkout should not proceed with an empty cart
