using Domain;
using FluentAssertions;
using Reqnroll;

namespace AgentPipelineDotnet.Tests.Steps;

[Binding]
[Scope(Feature = "Apply discount to a product")]
public sealed class ApplyDiscountSteps
{
    private Product? _product;
    private ProductDiscount? _pendingDiscount;

    [Given(@"a product with a base price of (.*)")]
    public void GivenAProductWithABasePriceOf(decimal basePrice) =>
        _product = Product.Create("Test product", basePrice);

    [Given(@"a percentage discount of (.*)$")]
    public void GivenAPercentageDiscountOf(decimal value) =>
        _pendingDiscount = ProductDiscount.Percentage(value);

    [Given(@"a fixed amount discount of (.*)$")]
    public void GivenAFixedAmountDiscountOf(decimal value) =>
        _pendingDiscount = ProductDiscount.FixedAmount(value);

    [Given(@"a percentage discount of (.*) is already active")]
    public void GivenAPercentageDiscountOfIsAlreadyActive(decimal value) =>
        _product!.ApplyDiscount(ProductDiscount.Percentage(value));

    [When(@"the discount is applied")]
    public void WhenTheDiscountIsApplied() =>
        _product!.ApplyDiscount(_pendingDiscount!);

    [When(@"a percentage discount of (.*) is applied")]
    public void WhenAPercentageDiscountOfIsApplied(decimal value) =>
        _product!.ApplyDiscount(ProductDiscount.Percentage(value));

    [When(@"the discount is removed")]
    public void WhenTheDiscountIsRemoved() =>
        _product!.RemoveDiscount();

    [Then(@"the effective price is (.*)")]
    public void ThenTheEffectivePriceIs(decimal expected) =>
        _product!.EffectivePrice(DateTime.UtcNow).Should().Be(expected);
}
