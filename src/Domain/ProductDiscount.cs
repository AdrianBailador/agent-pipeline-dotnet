namespace Domain;

public sealed record ProductDiscount
{
    public DiscountType Type { get; }
    public decimal Value { get; }
    public int? ExpiresAfterDays { get; }

    private ProductDiscount(DiscountType type, decimal value, int? expiresAfterDays)
    {
        Type = type;
        Value = value;
        ExpiresAfterDays = expiresAfterDays;
    }

    public static ProductDiscount Percentage(decimal value, int? expiresAfterDays = null)
    {
        if (value <= 0 || value > 100)
            throw new DomainException($"Percentage discount must be between 1 and 100. Got: {value}");

        ValidateExpiry(expiresAfterDays);
        return new ProductDiscount(DiscountType.Percentage, value, expiresAfterDays);
    }

    public static ProductDiscount FixedAmount(decimal value, int? expiresAfterDays = null)
    {
        if (value <= 0)
            throw new DomainException($"Fixed amount discount must be positive. Got: {value}");

        ValidateExpiry(expiresAfterDays);
        return new ProductDiscount(DiscountType.FixedAmount, value, expiresAfterDays);
    }

    public decimal AmountFor(decimal basePrice) => Type switch
    {
        DiscountType.Percentage => basePrice * Value / 100,
        DiscountType.FixedAmount => Value,
        _ => throw new ArgumentOutOfRangeException(nameof(Type), Type, "Unknown discount type.")
    };

    private static void ValidateExpiry(int? expiresAfterDays)
    {
        if (expiresAfterDays is <= 0)
            throw new DomainException($"Expiry must be a positive number of days. Got: {expiresAfterDays}");
    }
}
