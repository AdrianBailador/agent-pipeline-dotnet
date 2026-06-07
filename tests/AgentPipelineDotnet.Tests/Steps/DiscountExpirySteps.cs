using Domain;
using FluentAssertions;
using Reqnroll;

namespace AgentPipelineDotnet.Tests.Steps;

[Binding]
[Scope(Feature = "Discount expiry")]
public sealed class DiscountExpirySteps
{
    private static readonly DateTime Today = new(2026, 6, 7, 12, 0, 0, DateTimeKind.Utc);

    private Product? _product;

    [Given(@"a product with a base price of (.*)")]
    public void GivenAProductWithABasePriceOf(decimal basePrice) =>
        _product = Product.Create("Test product", basePrice);

    [Given(@"a percentage discount of (.*) expiring after (.*) days? was applied (.*) days? ago")]
    public void GivenAPercentageDiscountExpiringWasApplied(decimal value, int expiresAfterDays, int appliedDaysAgo)
    {
        var discount = ProductDiscount.Percentage(value, expiresAfterDays);
        _product!.ApplyDiscount(discount, Today.AddDays(-appliedDaysAgo));
    }

    [Given(@"a percentage discount of (.*) with no expiry was applied (.*) days? ago")]
    public void GivenAPercentageDiscountWithNoExpiryWasApplied(decimal value, int appliedDaysAgo)
    {
        var discount = ProductDiscount.Percentage(value);
        _product!.ApplyDiscount(discount, Today.AddDays(-appliedDaysAgo));
    }

    [When(@"the effective price is checked today")]
    public void WhenTheEffectivePriceIsCheckedToday() { /* evaluated lazily in the Then step */ }

    [Then(@"the effective price is (.*)")]
    public void ThenTheEffectivePriceIs(decimal expected) =>
        _product!.EffectivePrice(Today).Should().Be(expected);
}
