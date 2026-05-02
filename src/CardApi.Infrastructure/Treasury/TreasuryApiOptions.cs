namespace CardApi.Infrastructure.Treasury;

public sealed class TreasuryApiOptions
{
    public const string SectionName = "TreasuryApi";

    public string BaseUrl { get; init; } = "https://api.fiscaldata.treasury.gov/";

    public string RatesEndpoint { get; init; } =
        "services/api/fiscal_service/v1/accounting/od/rates_of_exchange";
}
