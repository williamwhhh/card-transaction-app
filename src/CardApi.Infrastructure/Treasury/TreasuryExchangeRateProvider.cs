using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using CardApi.Application.Abstractions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CardApi.Infrastructure.Treasury;

public sealed class TreasuryExchangeRateProvider(
    HttpClient httpClient,
    IMemoryCache memoryCache,
    IOptions<TreasuryApiOptions> options) : ITreasuryExchangeRateProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan HistoricalRatesCacheDuration = TimeSpan.FromHours(24);
    private static readonly TimeSpan LatestRatesCacheDuration = TimeSpan.FromHours(1);

    public async Task<ExchangeRateQuote?> GetLatestRateAsync(string currencyCode, CancellationToken cancellationToken)
    {
        var rates = await GetRatesAsync(currencyCode, LatestRatesCacheDuration, cancellationToken);
        return rates.OrderByDescending(rate => rate.RecordDate).FirstOrDefault();
    }

    public async Task<ExchangeRateQuote?> GetHistoricalRateAsync(
        string currencyCode,
        DateOnly onOrBeforeDate,
        DateOnly earliestAllowedDate,
        CancellationToken cancellationToken)
    {
        var rates = await GetRatesAsync(currencyCode, HistoricalRatesCacheDuration, cancellationToken);

        return rates
            .Where(rate => rate.RecordDate <= onOrBeforeDate && rate.RecordDate >= earliestAllowedDate)
            .OrderByDescending(rate => rate.RecordDate)
            .FirstOrDefault();
    }

    private async Task<IReadOnlyCollection<ExchangeRateQuote>> GetRatesAsync(
        string currencyCode,
        TimeSpan cacheDuration,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"treasury-rates:{currencyCode}:{cacheDuration.TotalHours:0}";

        if (memoryCache.TryGetValue<IReadOnlyCollection<ExchangeRateQuote>>(cacheKey, out var cachedRates))
        {
            return cachedRates!;
        }

        if (currencyCode == "USD")
        {
            var usdRates = (IReadOnlyCollection<ExchangeRateQuote>)[new ExchangeRateQuote("USD", DateOnly.FromDateTime(DateTime.UtcNow), 1m)];
            memoryCache.Set(cacheKey, usdRates, cacheDuration);
            return usdRates;
        }

        if (!TreasuryCurrencyCatalog.TryGetDescription(currencyCode, out var description))
        {
            return [];
        }

        var requestUri =
            $"{options.Value.RatesEndpoint}?fields=country_currency_desc,exchange_rate,record_date" +
            $"&filter={Uri.EscapeDataString($"country_currency_desc:eq:{description}")}" +
            "&sort=-record_date&page[size]=1000";

        using var response = await httpClient.GetAsync(requestUri, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var payload = await JsonSerializer.DeserializeAsync<TreasuryRatesResponse>(
            responseStream,
            JsonOptions,
            cancellationToken);

        if (payload?.Data is null)
        {
            return [];
        }

        var rates = payload.Data
            .Where(item => !string.IsNullOrWhiteSpace(item.RecordDate) && !string.IsNullOrWhiteSpace(item.ExchangeRate))
            .Select(item => new ExchangeRateQuote(
                currencyCode,
                DateOnly.ParseExact(item.RecordDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Decimal.Parse(item.ExchangeRate!, CultureInfo.InvariantCulture)))
            .ToArray();

        memoryCache.Set(cacheKey, rates, cacheDuration);

        return rates;
    }

    private sealed class TreasuryRatesResponse
    {
        public List<TreasuryRateItem>? Data { get; init; }
    }

    private sealed class TreasuryRateItem
    {
        [JsonPropertyName("record_date")]
        public string? RecordDate { get; init; }

        [JsonPropertyName("exchange_rate")]
        public string? ExchangeRate { get; init; }
    }
}
