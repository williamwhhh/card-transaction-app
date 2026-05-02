namespace CardApi.Infrastructure.Treasury;

internal static class TreasuryCurrencyCatalog
{
    private static readonly IReadOnlyDictionary<string, string> CurrencyDescriptions =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["AED"] = "United Arab Emirates-Dirham",
            ["ARS"] = "Argentina-Peso",
            ["AUD"] = "Australia-Dollar",
            ["BRL"] = "Brazil-Real",
            ["CAD"] = "Canada-Dollar",
            ["CHF"] = "Switzerland-Franc",
            ["CLP"] = "Chile-Peso",
            ["CNY"] = "China-Yuan",
            ["COP"] = "Colombia-Peso",
            ["CZK"] = "Czech Republic-Koruna",
            ["DKK"] = "Denmark-Krone",
            ["EGP"] = "Egypt-Pound",
            ["EUR"] = "Euro Zone-Euro",
            ["GBP"] = "United Kingdom-Pound",
            ["HKD"] = "Hong Kong-Dollar",
            ["HUF"] = "Hungary-Forint",
            ["IDR"] = "Indonesia-Rupiah",
            ["ILS"] = "Israel-Shekel",
            ["INR"] = "India-Rupee",
            ["ISK"] = "Iceland-Krona",
            ["JPY"] = "Japan-Yen",
            ["KRW"] = "Korea-Won",
            ["KWD"] = "Kuwait-Dinar",
            ["LKR"] = "Sri Lanka-Rupee",
            ["MXN"] = "Mexico-Peso",
            ["MYR"] = "Malaysia-Ringgit",
            ["NOK"] = "Norway-Krone",
            ["NPR"] = "Nepal-Rupee",
            ["NZD"] = "New Zealand-Dollar",
            ["OMR"] = "Oman-Rial",
            ["PEN"] = "Peru-New Sol",
            ["PHP"] = "Philippines-Peso",
            ["PKR"] = "Pakistan-Rupee",
            ["PLN"] = "Poland-Zloty",
            ["RUB"] = "Russia-Ruble",
            ["SAR"] = "Saudi Arabia-Riyal",
            ["SEK"] = "Sweden-Krona",
            ["SGD"] = "Singapore-Dollar",
            ["THB"] = "Thailand-Baht",
            ["TRY"] = "Turkey-Lira",
            ["TWD"] = "Taiwan-New Dollar",
            ["VND"] = "Vietnam-Dong",
            ["ZAR"] = "South Africa-Rand"
        };

    public static bool TryGetDescription(string currencyCode, out string description) =>
        CurrencyDescriptions.TryGetValue(currencyCode, out description!);
}
