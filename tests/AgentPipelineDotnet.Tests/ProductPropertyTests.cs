using Domain;
using FsCheck.Xunit;

namespace AgentPipelineDotnet.Tests;

public class ProductPropertyTests
{
    [Property]
    public bool EffectivePrice_NeverExceedsBasePrice(int basePriceCents, int percentage)
    {
        if (basePriceCents < 0 || percentage is <= 0 or > 100) return true; // precondition

        var basePrice = basePriceCents / 100m;
        var product = Product.Create("Test", basePrice);
        product.ApplyDiscount(ProductDiscount.Percentage(percentage));

        return product.EffectivePrice(DateTime.UtcNow) <= basePrice;
    }

    [Property]
    public bool EffectivePrice_IsNeverNegative(int basePriceCents, int percentage)
    {
        if (basePriceCents < 0 || percentage is <= 0 or > 100) return true; // precondition

        var basePrice = basePriceCents / 100m;
        var product = Product.Create("Test", basePrice);
        product.ApplyDiscount(ProductDiscount.Percentage(percentage));

        return product.EffectivePrice(DateTime.UtcNow) >= 0;
    }

    [Property]
    public bool RemovingADiscount_AlwaysRestoresTheBasePrice(int basePriceCents, int percentage)
    {
        if (basePriceCents < 0 || percentage is <= 0 or > 100) return true; // precondition

        var basePrice = basePriceCents / 100m;
        var product = Product.Create("Test", basePrice);
        product.ApplyDiscount(ProductDiscount.Percentage(percentage));
        product.RemoveDiscount();

        return product.EffectivePrice(DateTime.UtcNow) == basePrice;
    }

    [Property]
    public bool ANewDiscount_AlwaysReplacesThePreviousOne(int basePriceCents, int firstPercentage, int secondPercentage)
    {
        if (basePriceCents < 0
            || firstPercentage is <= 0 or > 100
            || secondPercentage is <= 0 or > 100) return true; // precondition

        var product = Product.Create("Test", basePriceCents / 100m);
        product.ApplyDiscount(ProductDiscount.Percentage(firstPercentage));
        product.ApplyDiscount(ProductDiscount.Percentage(secondPercentage));

        return product.ActiveDiscount!.Value == secondPercentage;
    }
}
