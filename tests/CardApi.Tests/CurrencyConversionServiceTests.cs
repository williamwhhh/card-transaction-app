using CardApi.Application.Abstractions;
using CardApi.Application.Common;
using CardApi.Application.Services;
using CardApi.Domain.ValueObjects;
using CardApi.Tests.Fakes;

namespace CardApi.Tests;

public sealed class CurrencyConversionServiceTests
{
    private static readonly IReadOnlyCollection<ExchangeRateQuote> Quotes =
    [
        new("EUR", new DateOnly(2024, 12, 31), 0.91m),
        new("EUR", new DateOnly(2024, 9, 30), 0.92m),
        new("JPY", new DateOnly(2024, 12, 31), 157.20m),
        new("JPY", new DateOnly(2024, 8, 31), 146.15m),
        new("AUD", new DateOnly(2025, 3, 31), 1.59m)
    ];

    [Fact]
    public async Task ConvertUsingHistoricalRateAsync_UsesLatestHistoricalRateOnOrBeforeTransactionDate()
    {
        var provider = new FakeTreasuryExchangeRateProvider(Quotes);
        var service = new CurrencyConversionService(provider);
        var amount = new Money(100m, "EUR");

        var result = await service.ConvertUsingHistoricalRateAsync(
            amount,
            "JPY",
            new DateOnly(2025, 1, 15),
            CancellationToken.None);

        Assert.Equal(17274.73m, result.ConvertedAmount.Amount);
        Assert.Equal(172.747253m, result.ExchangeRateUsed);
    }

    [Fact]
    public async Task ConvertUsingHistoricalRateAsync_ThrowsWhenNoRateExistsWithinSixMonths()
    {
        var provider = new FakeTreasuryExchangeRateProvider(Quotes);
        var service = new CurrencyConversionService(provider);
        var amount = new Money(50m, "THB");

        await Assert.ThrowsAsync<CurrencyConversionException>(() =>
            service.ConvertUsingHistoricalRateAsync(
                amount,
                "JPY",
                new DateOnly(2025, 2, 1),
                CancellationToken.None));
    }

    [Fact]
    public async Task ConvertUsingLatestRateAsync_UsesLatestAvailableRate()
    {
        var provider = new FakeTreasuryExchangeRateProvider(Quotes);
        var service = new CurrencyConversionService(provider);

        var result = await service.ConvertUsingLatestRateAsync(
            new Money(200m, "USD"),
            "AUD",
            CancellationToken.None);

        Assert.Equal(318.00m, result.ConvertedAmount.Amount);
        Assert.Equal(1.59m, result.ExchangeRateUsed);
    }
}
