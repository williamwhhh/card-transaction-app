using CardApi.Domain.ValueObjects;

namespace CardApi.Application.Abstractions;

public sealed record MoneyConversionResult(
    Money OriginalAmount,
    Money ConvertedAmount,
    decimal ExchangeRateUsed);
