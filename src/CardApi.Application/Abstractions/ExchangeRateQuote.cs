namespace CardApi.Application.Abstractions;

public sealed record ExchangeRateQuote(
    string CurrencyCode,
    DateOnly RecordDate,
    decimal UnitsPerUsd);
