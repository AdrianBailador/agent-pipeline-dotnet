using Domain;
using FluentAssertions;
using Reqnroll;

namespace AgentPipelineDotnet.Tests.Steps;

[Binding]
[Scope(Feature = "ProductDiscount value object")]
public sealed class DiscountValueObjectSteps
{
    private decimal _value;
    private DiscountType _type;
    private ProductDiscount? _discount;
    private Exception? _thrown;

    [Given(@"a percentage discount of (.*)")]
    public void GivenAPercentageDiscountOf(decimal value)
    {
        _value = value;
        _type = DiscountType.Percentage;
    }

    [Given(@"a fixed amount discount of (.*)")]
    public void GivenAFixedAmountDiscountOf(decimal value)
    {
        _value = value;
        _type = DiscountType.FixedAmount;
    }

    [When(@"the discount is created")]
    public void WhenTheDiscountIsCreated()
    {
        try
        {
            _discount = _type == DiscountType.Percentage
                ? ProductDiscount.Percentage(_value)
                : ProductDiscount.FixedAmount(_value);
        }
        catch (Exception ex)
        {
            _thrown = ex;
        }
    }

    [Then(@"the discount type is {word}")]
    public void ThenTheDiscountTypeIs(string type)
    {
        _discount.Should().NotBeNull();
        _discount!.Type.Should().Be(Enum.Parse<DiscountType>(type));
    }

    [Then(@"the value is (.*)")]
    public void ThenTheValueIs(decimal value)
    {
        _discount.Should().NotBeNull();
        _discount!.Value.Should().Be(value);
    }

    [Then(@"a domain exception is thrown")]
    public void ThenADomainExceptionIsThrown() =>
        _thrown.Should().BeOfType<DomainException>();
}
