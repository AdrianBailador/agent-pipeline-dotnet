Feature: Discount expiry

  Scenario: An active, unexpired discount applies
    Given a product with a base price of 100.00
    And a percentage discount of 20 expiring after 7 days was applied 3 days ago
    When the effective price is checked today
    Then the effective price is 80.00

  Scenario: An expired discount no longer applies
    Given a product with a base price of 100.00
    And a percentage discount of 20 expiring after 7 days was applied 10 days ago
    When the effective price is checked today
    Then the effective price is 100.00

  Scenario: A discount with no expiry never lapses
    Given a product with a base price of 100.00
    And a percentage discount of 20 with no expiry was applied 365 days ago
    When the effective price is checked today
    Then the effective price is 80.00
