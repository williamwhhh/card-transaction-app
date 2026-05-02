using CardApi.Application.Abstractions;
using CardApi.Domain.ValueObjects;

namespace CardApi.Application.Services.Interfaces;

public interface ICurrencyConversionService
{
    Task<MoneyConversionResult> ConvertUsingHistoricalRateAsync(
        Money sourceAmount,
        string targetCurrencyCode,
        DateOnly conversionDate,
        CancellationToken cancellationToken);

    Task<MoneyConversionResult> ConvertUsingLatestRateAsync(
        Money sourceAmount,
        string targetCurrencyCode,
        CancellationToken cancellationToken);
}
