namespace CardApi.Application.Abstractions;

public interface ITreasuryExchangeRateProvider
{
    Task<ExchangeRateQuote?> GetLatestRateAsync(string currencyCode, CancellationToken cancellationToken);

    Task<ExchangeRateQuote?> GetHistoricalRateAsync(
        string currencyCode,
        DateOnly onOrBeforeDate,
        DateOnly earliestAllowedDate,
        CancellationToken cancellationToken);
}
