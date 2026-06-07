Feature: Apply discount to a product

  Scenario: Apply a percentage discount
    Given a product with a base price of 100.00
    And a percentage discount of 20
    When the discount is applied
    Then the effective price is 80.00

  Scenario: Apply a fixed amount discount
    Given a product with a base price of 50.00
    And a fixed amount discount of 12.50
    When the discount is applied
    Then the effective price is 37.50

  Scenario: Price cannot go below zero
    Given a product with a base price of 10.00
    And a fixed amount discount of 50.00
    When the discount is applied
    Then the effective price is 0.00

  Scenario: Applying a second discount replaces the first
    Given a product with a base price of 100.00
    And a percentage discount of 10 is already active
    When a percentage discount of 25 is applied
    Then the effective price is 75.00

  Scenario: Removing a discount restores the base price
    Given a product with a base price of 60.00
    And a percentage discount of 50 is already active
    When the discount is removed
    Then the effective price is 60.00
