using Domain;
using FluentAssertions;

namespace AgentPipelineDotnet.Tests;

public class ProductTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_ThrowsDomainException(string name) =>
        FluentActions.Invoking(() => Product.Create(name, 10m))
            .Should().Throw<DomainException>();

    [Fact]
    public void Create_NegativeBasePrice_ThrowsDomainException() =>
        FluentActions.Invoking(() => Product.Create("Coffee", -1m))
            .Should().Throw<DomainException>();

    [Fact]
    public void EffectivePrice_WithoutDiscount_EqualsBasePrice()
    {
        var product = Product.Create("Coffee", 12.50m);

        product.EffectivePrice(DateTime.UtcNow).Should().Be(12.50m);
    }

    [Fact]
    public void ApplyDiscount_WithoutExplicitAppliedAt_DefaultsToNow()
    {
        var product = Product.Create("Coffee", 12.50m);
        var before = DateTime.UtcNow;

        product.ApplyDiscount(ProductDiscount.Percentage(10));

        product.DiscountAppliedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(DateTime.UtcNow);
    }

    [Fact]
    public void RemoveDiscount_ClearsActiveDiscountAndAppliedAt()
    {
        var product = Product.Create("Coffee", 12.50m);
        product.ApplyDiscount(ProductDiscount.Percentage(10));

        product.RemoveDiscount();

        product.ActiveDiscount.Should().BeNull();
        product.DiscountAppliedAt.Should().BeNull();
        product.EffectivePrice(DateTime.UtcNow).Should().Be(12.50m);
    }

    [Fact]
    public void ApplyDiscount_Twice_KeepsOnlyTheMostRecentOne()
    {
        var product = Product.Create("Coffee", 100m);

        product.ApplyDiscount(ProductDiscount.Percentage(10));
        product.ApplyDiscount(ProductDiscount.Percentage(30));

        product.ActiveDiscount!.Value.Should().Be(30);
        product.EffectivePrice(DateTime.UtcNow).Should().Be(70m);
    }

    [Fact]
    public void EffectivePrice_DiscountExactlyAtExpiryBoundary_IsNoLongerActive()
    {
        var appliedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var product = Product.Create("Coffee", 100m);
        product.ApplyDiscount(ProductDiscount.Percentage(20, expiresAfterDays: 7), appliedAt);

        var exactlyAtExpiry = appliedAt.AddDays(7);

        product.EffectivePrice(exactlyAtExpiry).Should().Be(100m);
    }
}
