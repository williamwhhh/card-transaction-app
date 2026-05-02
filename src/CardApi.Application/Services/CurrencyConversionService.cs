using CardApi.Application.Abstractions;
using CardApi.Application.Common;
using CardApi.Application.Services.Interfaces;
using CardApi.Domain.ValueObjects;

namespace CardApi.Application.Services;

public sealed class CurrencyConversionService(
    ITreasuryExchangeRateProvider exchangeRateProvider) : ICurrencyConversionService
{
    public async Task<MoneyConversionResult> ConvertUsingHistoricalRateAsync(
        Money sourceAmount,
        string targetCurrencyCode,
        DateOnly conversionDate,
        CancellationToken cancellationToken)
    {
        var normalizedTarget = CurrencyCode.Normalize(targetCurrencyCode);
        var normalizedSource = CurrencyCode.Normalize(sourceAmount.CurrencyCode);

        if (normalizedTarget == normalizedSource)
        {
            return new MoneyConversionResult(sourceAmount, sourceAmount, 1m);
        }

        var earliestAllowedDate = conversionDate.AddMonths(-6);
        var sourceRate = await GetHistoricalRateOrDefaultAsync(
            normalizedSource,
            conversionDate,
            earliestAllowedDate,
            cancellationToken);
        var targetRate = await GetHistoricalRateOrDefaultAsync(
            normalizedTarget,
            conversionDate,
            earliestAllowedDate,
            cancellationToken);

        var effectiveRate = Decimal.Round(targetRate / sourceRate, 6, MidpointRounding.AwayFromZero);
        var convertedAmount = new Money(sourceAmount.Amount * effectiveRate, normalizedTarget);

        return new MoneyConversionResult(sourceAmount, convertedAmount, effectiveRate);
    }

    public async Task<MoneyConversionResult> ConvertUsingLatestRateAsync(
        Money sourceAmount,
        string targetCurrencyCode,
        CancellationToken cancellationToken)
    {
        var normalizedSource = CurrencyCode.Normalize(sourceAmount.CurrencyCode);
        var normalizedTarget = CurrencyCode.Normalize(targetCurrencyCode);

        if (normalizedTarget == normalizedSource)
        {
            return new MoneyConversionResult(sourceAmount, sourceAmount, 1m);
        }

        var sourceRate = await GetLatestRateOrDefaultAsync(normalizedSource, cancellationToken);
        var targetRate = await GetLatestRateOrDefaultAsync(normalizedTarget, cancellationToken);

        var effectiveRate = Decimal.Round(targetRate / sourceRate, 6, MidpointRounding.AwayFromZero);
        var convertedAmount = new Money(sourceAmount.Amount * effectiveRate, normalizedTarget);

        return new MoneyConversionResult(sourceAmount, convertedAmount, effectiveRate);
    }

    private async Task<decimal> GetLatestRateOrDefaultAsync(string currencyCode, CancellationToken cancellationToken)
    {
        if (currencyCode == "USD")
        {
            return 1m;
        }

        var quote = await exchangeRateProvider.GetLatestRateAsync(currencyCode, cancellationToken);

        if (quote is null)
        {
            throw new CurrencyConversionException(
                $"No latest exchange rate is available for currency '{currencyCode}'.");
        }

        return quote.UnitsPerUsd;
    }

    private async Task<decimal> GetHistoricalRateOrDefaultAsync(
        string currencyCode,
        DateOnly onOrBeforeDate,
        DateOnly earliestAllowedDate,
        CancellationToken cancellationToken)
    {
        if (currencyCode == "USD")
        {
            return 1m;
        }

        var quote = await exchangeRateProvider.GetHistoricalRateAsync(
            currencyCode,
            onOrBeforeDate,
            earliestAllowedDate,
            cancellationToken);

        if (quote is null)
        {
            throw new CurrencyConversionException(
                $"Transaction cannot be converted to the requested currency because no exchange rate is available for '{currencyCode}' on or before {onOrBeforeDate:yyyy-MM-dd} within the prior 6 months.");
        }

        return quote.UnitsPerUsd;
    }
}
