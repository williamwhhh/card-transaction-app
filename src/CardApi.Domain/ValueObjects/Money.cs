using CardApi.Domain.Exceptions;

namespace CardApi.Domain.ValueObjects;

public sealed record Money
{
    private Money()
    {
    }

    public Money(decimal amount, string currencyCode)
    {
        Amount = Decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        CurrencyCode = CurrencyCodeNormalizer.Normalize(currencyCode);
    }

    public decimal Amount { get; init; }

    public string CurrencyCode { get; init; } = "USD";

    public static Money Zero(string currencyCode) => new(0m, currencyCode);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, CurrencyCode);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, CurrencyCode);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (!StringComparer.OrdinalIgnoreCase.Equals(CurrencyCode, other.CurrencyCode))
        {
            throw new DomainRuleViolationException(
                $"Cannot combine money values with different currencies: '{CurrencyCode}' and '{other.CurrencyCode}'.");
        }
    }
}
