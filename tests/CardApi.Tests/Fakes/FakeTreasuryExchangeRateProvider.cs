using CardApi.Application.Abstractions;

namespace CardApi.Tests.Fakes;

internal sealed class FakeTreasuryExchangeRateProvider(
    IReadOnlyCollection<ExchangeRateQuote> quotes) : ITreasuryExchangeRateProvider
{
    public Task<ExchangeRateQuote?> GetLatestRateAsync(string currencyCode, CancellationToken cancellationToken)
    {
        var match = quotes
            .Where(quote => quote.CurrencyCode == currencyCode)
            .OrderByDescending(quote => quote.RecordDate)
            .FirstOrDefault();

        return Task.FromResult(match);
    }

    public Task<ExchangeRateQuote?> GetHistoricalRateAsync(
        string currencyCode,
        DateOnly onOrBeforeDate,
        DateOnly earliestAllowedDate,
        CancellationToken cancellationToken)
    {
        var match = quotes
            .Where(quote =>
                quote.CurrencyCode == currencyCode &&
                quote.RecordDate <= onOrBeforeDate &&
                quote.RecordDate >= earliestAllowedDate)
            .OrderByDescending(quote => quote.RecordDate)
            .FirstOrDefault();

        return Task.FromResult(match);
    }
}
