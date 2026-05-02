namespace CardApi.Domain.ValueObjects;

public static class CurrencyCodeNormalizer
{
    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Currency code is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }
}
