namespace Domain;

public sealed class Product
{
    public string Name { get; }
    public decimal BasePrice { get; }
    public ProductDiscount? ActiveDiscount { get; private set; }
    public DateTime? DiscountAppliedAt { get; private set; }

    private Product(string name, decimal basePrice)
    {
        Name = name;
        BasePrice = basePrice;
    }

    public static Product Create(string name, decimal basePrice)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");

        if (basePrice < 0)
            throw new DomainException($"Base price cannot be negative. Got: {basePrice}");

        return new Product(name, basePrice);
    }

    /// <summary>Replaces any existing discount — a product holds at most one active discount.</summary>
    public void ApplyDiscount(ProductDiscount discount, DateTime? appliedAt = null)
    {
        ActiveDiscount = discount;
        DiscountAppliedAt = appliedAt ?? DateTime.UtcNow;
    }

    public void RemoveDiscount()
    {
        ActiveDiscount = null;
        DiscountAppliedAt = null;
    }

    public decimal EffectivePrice(DateTime now)
    {
        if (!IsDiscountActive(now)) return BasePrice;
        return ApplyDiscountTo(BasePrice, ActiveDiscount!);
    }

    private bool IsDiscountActive(DateTime now)
    {
        if (ActiveDiscount is null) return false;
        if (ActiveDiscount.ExpiresAfterDays is null) return true;

        var expiresAt = DiscountAppliedAt!.Value.AddDays(ActiveDiscount.ExpiresAfterDays.Value);
        return now < expiresAt;
    }

    private static decimal ApplyDiscountTo(decimal basePrice, ProductDiscount discount)
    {
        var amount = discount.AmountFor(basePrice);
        return Math.Max(0, basePrice - amount);
    }
}
