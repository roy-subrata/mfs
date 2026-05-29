namespace MFS.SharedKernel.Domain;

/// <summary>Monetary value in BDT (Bangladeshi Taka).</summary>
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; } = "BDT";

    private Money() { }

    private Money(decimal amount, string currency = "BDT")
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.");
        Amount = Math.Round(amount, 2);
        Currency = currency;
    }

    public static Money Of(decimal amount) => new(amount);
    public static Money Zero => new(0);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new(Amount - other.Amount, Currency);
    }

    public Money Multiply(decimal factor) => new(Amount * factor, Currency);

    public bool IsGreaterThan(Money other) => Amount > other.Amount;
    public bool IsLessThan(Money other) => Amount < other.Amount;

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException($"Cannot operate on different currencies: {Currency} vs {other.Currency}");
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}
