namespace CardApi.Application.Common;

public static class CurrencyCode
{
    private static readonly HashSet<string> SupportedCodes =
    [
        "AED", "ARS", "AUD", "BRL", "CAD", "CHF", "CLP", "CNY", "COP", "CZK",
        "DKK", "EGP", "EUR", "GBP", "HKD", "HUF", "IDR", "ILS", "INR", "ISK",
        "JPY", "KRW", "KWD", "LKR", "MXN", "MYR", "NOK", "NPR", "NZD", "OMR",
        "PEN", "PHP", "PKR", "PLN", "RUB", "SAR", "SEK", "SGD", "THB", "TRY",
        "TWD", "USD", "VND", "ZAR"
    ];

    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException("Currency code is required.");
        }

        var normalized = value.Trim().ToUpperInvariant();

        if (!SupportedCodes.Contains(normalized))
        {
            throw new ValidationException(
                $"Currency code '{normalized}' is not supported by the Treasury exchange-rate integration.");
        }

        return normalized;
    }
}
