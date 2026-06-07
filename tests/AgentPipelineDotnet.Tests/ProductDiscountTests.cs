using Domain;
using FluentAssertions;

namespace AgentPipelineDotnet.Tests;

public class ProductDiscountTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void Percentage_OutOfRange_ThrowsDomainException(decimal value) =>
        FluentActions.Invoking(() => ProductDiscount.Percentage(value))
            .Should().Throw<DomainException>();

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void FixedAmount_NotPositive_ThrowsDomainException(decimal value) =>
        FluentActions.Invoking(() => ProductDiscount.FixedAmount(value))
            .Should().Throw<DomainException>();

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Expiry_NotPositive_ThrowsDomainException_ForPercentage(int days) =>
        FluentActions.Invoking(() => ProductDiscount.Percentage(10, days))
            .Should().Throw<DomainException>();

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Expiry_NotPositive_ThrowsDomainException_ForFixedAmount(int days) =>
        FluentActions.Invoking(() => ProductDiscount.FixedAmount(10, days))
            .Should().Throw<DomainException>();

    [Fact]
    public void Percentage_AtUpperBoundaryOf100_IsAccepted() =>
        ProductDiscount.Percentage(100).Value.Should().Be(100);

    [Fact]
    public void AmountFor_Percentage_IsProportionalToBasePrice() =>
        ProductDiscount.Percentage(25).AmountFor(200m).Should().Be(50m);

    [Fact]
    public void AmountFor_FixedAmount_IsConstantRegardlessOfBasePrice() =>
        ProductDiscount.FixedAmount(15).AmountFor(200m).Should().Be(15m);
}
